using Kofrenot.Core;
using Kofrenot.Core.Browse;
using Kofrenot.Core.Datasets;
using Kofrenot.Core.Graph;
using Kofrenot.Core.Input;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Server;
using Kofrenot.Core.Sheets;
using Kofrenot.Core.Settings;
using Kofrenot.Core.Storage;
using Kofrenot.Core.Views;

namespace Kofrenot.Core.Session;

/// <summary>
/// The vault kofrenot works on: the one selected among the registered vaults, opened with its
/// remembered key or its pass phrase (created when the folder is empty), watched for the changes
/// of other apps. One vault is open at a time.
/// </summary>
public sealed partial class VaultSession : IDisposable
{
    private const string Category = "Vault";

    private readonly SettingsStore _settings;
    private readonly AppFiles _files;
    private readonly KeyMemory _keys;
    private readonly VaultNameMemory _names;
    private readonly ServerConnection _server;
    private readonly SyncService _sync;
    private readonly ILog _log;
    private readonly HashSet<Guid> _importing = [];
    private readonly IUiThread _ui;
    private readonly IVaultWatcher _watching;
    private readonly IThumbnailMaker _thumbnails;
    private readonly TimeProvider _time;
    private readonly OfflineNodes _offline;
    private readonly int _keyIterations;
    private IDisposable? _watcher;
    private string? _keptName;

    // Set while a locked vault is unlocked: its pass phrase is asked, even when remembered.
    private bool _askPassPhrase;

    /// <param name="ui">The client's UI thread, where <see cref="Changed"/> is raised.</param>
    /// <param name="watching">Watches a folder vault for the changes of other apps.</param>
    /// <param name="thumbnails">Makes an image's thumbnail when it is imported.</param>
    /// <param name="keyIterations">The key derivation's rounds for a pass phrase set here; fewer only in tests.</param>
    /// <param name="time">Runs the timers; null for the system's.</param>
    /// <param name="mode">What this client may change: the vault's nodes only for kofrenot for Android.</param>
    public VaultSession(SettingsStore settings, AppFiles files, KeyMemory keys, VaultNameMemory names, ServerConnection server, SyncService sync, IUiThread ui, IVaultWatcher watching, IThumbnailMaker thumbnails, ILog log, int keyIterations = KeyWrap.DefaultIterations, TimeProvider? time = null, ClientMode mode = ClientMode.Full)
    {
        _keyIterations = keyIterations;
        _time = time ?? TimeProvider.System;
        Mode = mode;
        _ui = ui;
        _watching = watching;
        _thumbnails = thumbnails;
        _settings = settings;
        _files = files;
        _keys = keys;
        _names = names;
        _server = server;
        _sync = sync;
        _log = log;
        _upgrades = new VaultUpgrades(files.VaultUpgrades, log);
        _offline = new OfflineNodes(files.OfflineNodes, log);
        _sync.Changed += AfterSync;
    }

    /// <summary>Raised on the UI thread when the vault is opened or closed, or has new changes.</summary>
    public event Action? Changed;

    /// <summary>The open vault, or null (none chosen, locked, or cannot be opened).</summary>
    public Vault? Current { get; private set; }

    /// <summary>A file is being imported into this dataset (<see cref="SaveDataset"/>).</summary>
    public bool IsImporting(Guid dataset) => _importing.Contains(dataset);

    /// <summary>How many files are being imported (<see cref="SaveDataset"/>).</summary>
    public int ImportsRunning => _importing.Count;

    /// <summary>
    /// The format of the vault when it was written by a newer kofrenot: it stays closed until
    /// kofrenot is upgraded. Null otherwise.
    /// </summary>
    public int? NewerFormat { get; private set; }

    /// <summary>
    /// Opens the vault of the settings, asking its pass phrase unless it is remembered, then its
    /// upgrade when it needs one. Does nothing when one is open, waits for its upgrade (<see cref="Upgrade"/>), or is locked (<see cref="Unlock(ISessionQuestions)"/>).
    /// </summary>
    public void Open(ISessionQuestions ask)
    {
        if (Current is not null || _notUpgraded is not null || IsLocked || Folder is not { } folder)
        {
            return;
        }

        NewerFormat = null;
        if (OpenFolder(ask, folder) is { } vault)
        {
            Use(ask, folder, vault);
        }

        Changed?.Invoke();
    }

    /// <summary>Makes an unlocked vault the current one, once its upgrade is agreed when it needs one, and watches its folder.</summary>
    private void Use(ISessionQuestions ask, string folder, Vault vault)
    {
        if (!CanUseHere(ask, folder, vault) || !AgreesToUpgrade(ask, vault))
        {
            return;
        }

        // A server vault still opening with its own pass phrase moves to its account's, when the
        // server can be asked; else at a later opening.
        if (!IsPhone && _server.IsSignedIn && _server.TooOld is null)
        {
            AttachToAccount(ask, folder, vault);
        }

        Current = vault;
        KeepName();
        KeepRole();
        RetrySkippedChanges();
        _ = SettleMembers(ask);
        _ = KeepOfflineAsync();
        try
        {
            _watcher = _watching.Watch(folder, Refresh);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException)
        {
            _log.Warn(Category, $"The vault folder cannot be watched ({ex.Message}): changes of other apps are read when the window is shown");
        }
    }

    /// <summary>
    /// Reads the changes other apps have added. A change written by a newer kofrenot closes the
    /// vault, or makes it read only when this one may read it (<see cref="Vault.IsReadOnly"/>).
    /// </summary>
    public void Refresh()
    {
        try
        {
            var wasReadOnly = Current?.IsReadOnly;
            if (Current?.Refresh() > 0 || Current?.IsReadOnly != wasReadOnly)
            {
                KeepName();
                KeepRole();
                Changed?.Invoke();
            }

            RetrySkippedChanges();
        }
        catch (NewerVaultFormatException ex)
        {
            NeedsNewerKofrenot(ex);
            Close();
        }
    }

    private void NeedsNewerKofrenot(NewerVaultFormatException ex)
    {
        NewerFormat = ex.Format;
        _log.Warn(Category, ex.Message);
    }

    /// <summary>
    /// Shows the creation screen for a request with <paramref name="ask"/>, then adds what it
    /// says. The plan added; null when no vault is open, or the user cancels, or it cannot be written.
    /// </summary>
    /// <param name="choices">The homonyms already chosen (by the input box); the types default to generic.</param>
    public AddPlan? Create(ISessionQuestions ask, InputRequest request, AddChoices? choices = null) =>
        Current is { } vault ? Create(ask, vault, new CreationForm(vault.Graph, request, choices)) : null;

    /// <summary>As <see cref="Create(Window, InputRequest, AddChoices?)"/>, for one new node whose name is typed on the creation screen.</summary>
    /// <param name="type">The new node's type, fixed; chosen on the screen when null.</param>
    /// <param name="under">In a tree: the node it is added under.</param>
    /// <param name="file">A file dropped for a new dataset, chosen on the screen; its name is the node's to begin with.</param>
    public AddPlan? CreateNode(ISessionQuestions ask, NodeType? type = null, ParentLink? under = null, string? file = null) =>
        Current is { } vault ? Create(ask, vault, CreationForm.NewNode(vault.Graph, type, under, file is null ? null : Path.GetFileName(file)), file) : null;

    /// <summary>As <see cref="CreateNode"/>, for a new view showing what <paramref name="query"/> finds (<see cref="CreationForm.QueryView"/>).</summary>
    public AddPlan? CreateQueryView(ISessionQuestions ask, string query) =>
        Current is { } vault ? Create(ask, vault, CreationForm.QueryView(vault.Graph, query)) : null;

    private AddPlan? Create(ISessionQuestions ask, Vault vault, CreationForm form, string? file = null)
    {
        if (!CanWrite(ask))
        {
            return null;
        }

        if (!ask.AskCreation(form, file))
        {
            _log.Info("Action", "Creation cancelled");
            return null;
        }

        return Add(ask, vault, form);
    }

    /// <summary>
    /// Adds what a creation form filled elsewhere says (kofrenot for Android shows its own screen).
    /// The plan added; null when no vault is open, the form cannot add, or it cannot be written (the user is told).
    /// </summary>
    public AddPlan? Add(ISessionQuestions ask, CreationForm form) =>
        Current is { } vault && form.CanAdd && CanWrite(ask) ? Add(ask, vault, form) : null;

    private AddPlan? Add(ISessionQuestions ask, Vault vault, CreationForm form)
    {
        var notes = form.NotesToSave();
        var withNotes = notes.Count > 0 ? $", {notes.Count} with content" : string.Empty;
        var added = Append(ask, vault, [.. form.Plan.Changes, .. form.LinksToSave(), .. form.ViewsToSave()], form.Plan switch
        {
            LinkPlan { IsUpdate: true } link => $"Link updated ({link.Type.Id}, {link.Qualifiers.Count} qualifiers)",
            LinkPlan link => $"Link added ({link.Type.Id}, {link.Qualifiers.Count} qualifiers, {(link.Left.IsNew ? 1 : 0) + (link.Right?.IsNew == true ? 1 : 0)} new nodes{withNotes})",
            NodePlan node => $"Node added ({node.Type.Id}{(node.NeedsConfirmation ? ", a duplicate" : string.Empty)}{withNotes})",
            _ => "Added",
        }, notes);
        if (!added)
        {
            return null;
        }

        // The nodes are there: their files follow, each in the background (the user is told if one fails).
        foreach (var dataset in form.DatasetsToSave())
        {
            _ = SaveDataset(ask, dataset.Version, () => File.OpenRead(dataset.Path));
        }

        return form.Plan;
    }

    /// <summary>
    /// Saves a dataset version: its files (an image's thumbnail, then the file, read from
    /// <paramref name="open"/>) written off the UI thread, then its change. False when no vault is
    /// open, it closed meanwhile, or a file cannot be read or written (the user is told).
    /// <paramref name="progress"/> is told the bytes sealed so far.
    /// </summary>
    public Task<bool> SaveDataset(ISessionQuestions ask, DatasetEdited version, Func<Stream> open, IProgress<long>? progress = null)
    {
        var replaced = version.Replaces.Count > 1 ? $", a conflict of {version.Replaces.Count} versions resolved" : string.Empty;
        return SaveFile(ask, version, open, progress, version, $"Dataset imported ({version.File.Size} bytes{replaced})");
    }

    /// <summary>
    /// Saves an image chosen for an image field (<see cref="FieldPlanner.SetImage"/>): its files (its
    /// thumbnail, then the image, read from <paramref name="open"/>) written off the UI thread, as a
    /// dataset's are, then its change. False as <see cref="SaveDataset"/>.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="value"/> has no image.</exception>
    public Task<bool> SaveImage(ISessionQuestions ask, FieldSet value, Func<Stream> open)
    {
        var image = value.Image ?? throw new ArgumentException("The value has no image", nameof(value));
        return SaveFile(ask, image, open, progress: null, value, $"Field image set ({image.File.Size} bytes)");
    }

    // Writes a file as a dataset version's off the UI thread, then the change that has it.
    private async Task<bool> SaveFile(ISessionQuestions ask, DatasetEdited file, Func<Stream> open, IProgress<long>? progress, Change change, string action)
    {
        if (Current is not { } vault || !CanWrite(ask, vault, [change]) || !_importing.Add(file.Node))
        {
            return false;
        }

        Changed?.Invoke();
        try
        {
            await Task.Run(() => vault.WriteDataset(file, open, _thumbnails, progress));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // The message names the file: shown, not logged.
            _log.Warn("Action", $"Cannot import the file ({ex.GetType().Name})");
            ask.Tell($"Cannot import the file.\n\n{ex.Message}");
            return false;
        }
        finally
        {
            _importing.Remove(file.Node);
            Changed?.Invoke();
        }

        return Current == vault && Append(ask, vault, [change], action);
    }

    /// <summary>
    /// Exports a dataset version's file to <paramref name="target"/>, downloaded first when it is not
    /// here, off the UI thread. False when it could not (the user is told).
    /// </summary>
    public Task<bool> ExportDataset(ISessionQuestions ask, DatasetEdited version, string target) =>
        ExportDataset(ask, version, datasets => datasets.Export(version.Id, target));

    /// <summary>Exports a dataset version's file to <paramref name="target"/>, left open, as <see cref="ExportDataset(ISessionQuestions, DatasetEdited, string)"/> does to a file.</summary>
    public Task<bool> ExportDataset(ISessionQuestions ask, DatasetEdited version, Stream target) =>
        ExportDataset(ask, version, datasets => datasets.Export(version.Id, target));

    private async Task<bool> ExportDataset(ISessionQuestions ask, DatasetEdited version, Action<DatasetFiles> export)
    {
        if (Current is not { } vault || !await Fetch(ask, vault, [version], "export"))
        {
            return false;
        }

        try
        {
            await Task.Run(() => export(vault.Datasets));
            _log.Info("Action", $"Dataset exported ({version.File.Size} bytes)");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _log.Warn("Action", $"Cannot export the dataset's file ({ex.GetType().Name})");
            ask.Tell($"Cannot export the file.\n\n{ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Downloads the content of versions that is not here yet (a server vault), for an action of the
    /// user: a download that failed before is tried again. False when one could not be (the user is told).
    /// </summary>
    private async Task<bool> Fetch(ISessionQuestions ask, Vault vault, IReadOnlyList<ContentEdited> versions, string action)
    {
        foreach (var version in versions)
        {
            if (!await vault.FetchAsync(version, retry: true))
            {
                var state = vault.StateOf(version.Id);
                _log.Warn("Action", $"Cannot {action}: content {version.Id} not here ({state.Level})");
                ask.Tell($"Cannot {action}.\n\n{state.Describe(version switch { DatasetEdited => "the file", SheetEdited => "the sheet", _ => "the note" })}");
                return false;
            }
        }

        return true;
    }

    /// <summary>Renames a node. False when no vault is open, or it cannot be written (the user is told).</summary>
    public bool Rename(ISessionQuestions ask, NodeRenamed rename) =>
        Current is { } vault
        && Append(ask, vault, [rename], rename.Replaces.Count > 1 ? $"Node renamed (a conflict of {rename.Replaces.Count} names resolved)" : "Node renamed");

    /// <summary>
    /// Writes a change planned elsewhere (an alias, a pin), logging <paramref name="action"/>. False
    /// when no vault is open, or it cannot be written (the user is told).
    /// </summary>
    public bool Write(ISessionQuestions ask, Change change, string action) => Write(ask, [change], action);

    /// <summary>
    /// Shows a view's name and what it shows, to edit them, then saves a new version and the
    /// rename. False when no vault is open, the user cancels, nothing changed, or it cannot be
    /// written (the user is told).
    /// </summary>
    public bool EditView(ISessionQuestions ask, Node view)
    {
        if (Current is not { } vault)
        {
            return false;
        }

        var planner = new ViewPlanner(vault.Graph);
        var loaded = planner.Load(view);
        if (ask.AskView(vault.Graph, view, loaded) is not { } edit)
        {
            _log.Info("Action", "View edit cancelled");
            return false;
        }

        var version = planner.Save(view, edit.Definition, loaded);
        Change?[] planned = [edit.Rename, version];
        var changes = planned.OfType<Change>().ToList();
        var action = version is null
            ? "View renamed"
            : (loaded.IsConflict ? $"View edited (a conflict of {loaded.Versions.Count} versions resolved)" : "View edited")
                + (edit.Rename is null ? string.Empty : " and renamed");
        return changes.Count > 0 && Current == vault && Append(ask, vault, changes, action);
    }

    /// <summary>
    /// Adds a type to a node, or takes one out (<see cref="TypeSetPlanner"/>). A view asks first what
    /// it shows, and its first version is written with the type. False when no vault is open, the
    /// plan changes nothing, the user cancels, or it cannot be written (the user is told).
    /// </summary>
    public bool ChangeTypes(ISessionQuestions ask, TypeSetPlan plan)
    {
        if (Current is not { } vault || vault.Graph.FindNode(plan.Node.Id) is not { } node || plan.Changes.Count == 0)
        {
            return false;
        }

        var changes = plan.Changes;
        if (plan.IsAdded && plan.Type == TypeCatalog.View)
        {
            var view = node with { Type = TypeCatalog.View.Id };
            var planner = new ViewPlanner(vault.Graph);
            var loaded = planner.Load(view);
            if (ask.AskView(vault.Graph, view, loaded) is not { } edit)
            {
                _log.Info("Action", "Node type change cancelled");
                return false;
            }

            Change?[] planned = [.. plan.Changes, planner.Save(view, edit.Definition, loaded), edit.Rename];
            changes = planned.OfType<Change>().ToList();
        }

        var action = plan.IsAdded ? $"Node type added ({plan.Type.Id})" : $"Node type removed ({plan.Type.Id})";
        return Current == vault && Append(ask, vault, changes, action);
    }

    /// <summary>Writes changes planned elsewhere (a move, a deletion), in their order, as <see cref="Write(Window, Change, string)"/>.</summary>
    public bool Write(ISessionQuestions ask, IReadOnlyList<Change> changes, string action) =>
        Current is { } vault && Append(ask, vault, changes, action);

    /// <summary>
    /// Writes a copy: the content of its notes and datasets written again off the UI thread (a
    /// dataset may be large), then its changes. False when no vault is open, it closed meanwhile,
    /// or a file cannot be read or written (the user is told).
    /// </summary>
    public Task<bool> Copy(ISessionQuestions ask, CopyPlan plan) =>
        WriteWithContents(ask, plan.Contents, plan.Changes, "copy", $"Nodes copied ({plan.Nodes.Count}, {plan.Contents.Count} with content)");

    /// <summary>
    /// Writes the content of <paramref name="contents"/> again (downloaded first when it is not
    /// here) off the UI thread, then <paramref name="changes"/>. False when no vault is open, it
    /// closed meanwhile, or a file cannot be read or written (the user is told they cannot <paramref name="verb"/>).
    /// </summary>
    /// <param name="source">Another vault the content is read from (downloaded there first when needed); null: the open one.</param>
    private async Task<bool> WriteWithContents(ISessionQuestions ask, IReadOnlyList<ContentCopy> contents, IReadOnlyList<Change> changes, string verb, string action, Vault? source = null)
    {
        if (Current is not { } vault || !CanWrite(ask, vault, changes) || !await Fetch(ask, source ?? vault, contents.Select(copy => copy.From).ToList(), verb))
        {
            return false;
        }

        try
        {
            await Task.Run(() => vault.WriteCopies(contents, _thumbnails, source));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _log.Warn("Action", $"Cannot {verb}: content not written ({ex.GetType().Name})");
            ask.Tell($"Cannot {verb}.\n\n{ex.Message}");
            return false;
        }

        return Current == vault && Append(ask, vault, changes, action);
    }

    /// <summary>Saves a note version with its content. False when no vault is open, or it cannot be written (the user is told).</summary>
    public bool SaveNote(ISessionQuestions ask, NoteEdited version, string content) =>
        Current is { } vault
        && Append(ask, vault, [], version.Replaces.Count > 1 ? $"Note saved (a conflict of {version.Replaces.Count} versions resolved)" : "Note saved", [new NoteToSave(version, content)]);

    /// <summary>Saves a sheet version with its grid, as <see cref="SaveNote"/> does a note's.</summary>
    public bool SaveSheet(ISessionQuestions ask, SheetEdited version, Sheet sheet)
    {
        if (Current is not { } vault || !CanWrite(ask, vault, [version]))
        {
            return false;
        }

        try
        {
            vault.Save(version, sheet);
            _log.Info("Action", version.Replaces.Count > 1 ? $"Sheet saved (a conflict of {version.Replaces.Count} versions resolved)" : "Sheet saved");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TellWriteFailed(ask, ex);
            return false;
        }
        finally
        {
            KeepName();
            Changed?.Invoke();
        }
    }

    private void TellWriteFailed(ISessionQuestions ask, Exception ex)
    {
        _log.Error("Action", "Cannot write to the vault", ex);
        ask.Tell($"Cannot write to the vault.\n\n{ex.Message}");
    }

    /// <summary>Writes the changes, then the note versions (each content file, then its change).</summary>
    private bool Append(ISessionQuestions ask, Vault vault, IReadOnlyList<Change> changes, string action, IReadOnlyList<NoteToSave>? notes = null)
    {
        if (!CanWrite(ask, vault, [.. changes, .. (notes ?? []).Select(note => note.Version)]))
        {
            return false;
        }

        try
        {
            foreach (var change in changes)
            {
                vault.Append(change);
            }

            foreach (var note in notes ?? [])
            {
                vault.Save(note.Version, note.Content);
            }

            _log.Info("Action", action);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TellWriteFailed(ask, ex);
            return false;
        }
        finally
        {
            KeepName();
            Changed?.Invoke();
        }
    }

    /// <summary>A server vault's notes and datasets are downloaded when needed, with the account's client while signed in to its server.</summary>
    /// <param name="vault">The vault of <paramref name="folder"/>: the one selected by default.</param>
    private ContentFetcher? FetcherOf(string folder, RegisteredVault? vault = null) =>
        (vault ?? Selected)?.Location.Store is { } store
            ? new ContentFetcher(folder, store.Id, () => _server.Client is { Session: not null } client && _server.Account?.Server == store.Server ? client : null, _log)
            : null;

    /// <summary>Once its downloads are over, what shows the vault reads its content again.</summary>
    private void AfterFetch(Vault vault) => _ui.Post(() =>
    {
        if (Current == vault && !vault.IsFetching)
        {
            Changed?.Invoke();
        }
    });

    public void Close()
    {
        _watcher?.Dispose();
        _watcher = null;
        _keptName = null;
        _access = null;
        _retries = 0;
        _retryTimer?.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        if (Current is not null || _notUpgraded is not null)
        {
            Current = null;
            _notUpgraded = null;
            _log.Info(Category, "Vault closed");
            Changed?.Invoke();
        }
    }

    public void Dispose()
    {
        _watcher?.Dispose();
        _retryTimer?.Dispose();
    }

    private Vault? OpenFolder(ISessionQuestions ask, string folder)
    {
        switch (VaultFolder.Inspect(folder))
        {
            // A vault opened before, out of reach (a file share offline): never a new vault there.
            case FolderKind.Empty when Selected?.Id is not null:
                _log.Warn(Category, $"Vault {Selected.Id} cannot be reached in {folder}");
                ask.Tell($"The vault cannot be reached in {folder}.\n\nCheck that the folder, or the file share it is on, is available.");
                return null;
            // A server vault not downloaded yet: never a new vault in its mirror (CreateVault makes those).
            case FolderKind.Empty when Selected?.Location is { IsOnServer: true } location:
                _log.Warn(Category, $"Server vault {location.Store!.Id} not downloaded yet");
                ask.Tell($"This vault is not downloaded yet ({_sync.StatusOf(location.Store).Describe()}).\n\nkofrenot downloads it once the server can be reached and you are signed in (Settings > Server).");
                return null;
            case FolderKind.Empty:
                return Create(ask, folder);
            case FolderKind.Vault:
                return Unlock(ask, folder);
            default:
                _log.Warn(Category, $"Not a vault folder: {folder}");
                ask.Tell($"{folder} holds other files.\n\nChoose an empty folder for a new vault, or the folder of a kofrenot vault.");
                return null;
        }
    }

    private Vault? Create(ISessionQuestions ask, string folder)
    {
        if (RefusesChanges(ask))
        {
            return null;
        }

        (VaultAccess Access, RecoveryKey Recovery)? created = null;
        var answer = ask.AskNewPassPhrase(folder, new VaultLocation(folder).FolderName, passPhrase =>
        {
            created = VaultFolder.Create(folder, passPhrase, _keyIterations);
            return true;
        });
        if (answer is null || created is not { } vault)
        {
            _log.Info("Action", "Vault creation cancelled");
            return null;
        }

        _log.Info("Action", $"Vault {vault.Access.Header.Id} created in {folder}");
        ask.ShowRecoveryKey(folder, vault.Recovery);
        var opened = Open(ask, folder, vault.Access, answer.Remember);
        if (opened is not null)
        {
            NameNew(ask, opened, answer.Name);
        }

        return opened;
    }

    /// <summary>Writes a new vault's first change: the name chosen on its creation, so every device shows it.</summary>
    private void NameNew(ISessionQuestions ask, Vault vault, string name)
    {
        if (new VaultNamePlanner(vault.Graph).Plan(name).Change is { } change)
        {
            Append(ask, vault, [change], "Vault named");
        }
    }

    private Vault? Unlock(ISessionQuestions ask, string folder)
    {
        VaultHeader header;
        try
        {
            header = VaultHeader.Read(VaultFolder.HeaderOf(folder));
        }
        catch (NewerVaultFormatException ex)
        {
            NeedsNewerKofrenot(ex);
            return null;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            _log.Error(Category, $"Cannot read the vault in {folder}", ex);
            ask.Tell($"The vault in {folder} cannot be opened.\n\n{ex.Message}");
            return null;
        }

        return UnlockKeys(ask, Selected, folder, header) is { } unlocked ? Open(ask, folder, unlocked.Access, unlocked.Remember) : null;
    }

    private Vault? Open(ISessionQuestions ask, string folder, VaultAccess access, bool remember)
    {
        try
        {
            Identify(access.Header);
            if (remember)
            {
                _keys.Remember(access);
            }

            var vault = Vault.Open(folder, access.Header, access.Keys, _files.Cache, _log, FetcherOf(folder));
            vault.ContentFetched += () => AfterFetch(vault);
            _access = access;
            return vault;
        }
        catch (NewerVaultFormatException ex)
        {
            NeedsNewerKofrenot(ex);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException)
        {
            _log.Error(Category, $"Cannot open the vault in {folder}", ex);
            ask.Tell($"The vault in {folder} cannot be opened.\n\n{ex.Message}");
            return null;
        }
    }
}
