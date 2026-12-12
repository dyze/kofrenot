using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Kofrenot.Core.Graph;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Sheets;
using Kofrenot.Core.Storage;

namespace Kofrenot.UI.Views;

/// <summary>A version offered in a sheet's conflict: the button shows when it was saved, and its size.</summary>
public sealed record SheetConflictChoice(SheetConflictVersion Version)
{
    public string Label => Version.At.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture)
        + (Version.Sheet is { } sheet ? $" ({sheet.Columns.Count} columns, {sheet.Rows.Count} rows)" : " (not synced yet)");

    public bool CanKeep => Version.Sheet is not null;
}

/// <summary>
/// The grid of the sheet shown in the details (a view of <see cref="SheetPlanner"/>): read when the
/// sheet is opened, saved by Ctrl+S, the save button, or when the sheet is left. Its columns and
/// rows are changed in SheetEditor.Structure.
/// </summary>
public partial class SheetEditor : UserControl
{
    private KnowledgeGraph? _graph;
    private Node? _node;
    private SheetState? _state;
    private Func<Guid, string?> _read = _ => null;

    // The grid as edited here, and as it was last read or saved.
    private Sheet _sheet = Sheet.Empty;
    private string _saved = Sheet.Empty.ToJson();
    private bool _isEditingCell;

    public SheetEditor()
    {
        InitializeComponent();
        ColumnKind.ItemsSource = ColumnKinds;
        Cells.BeginningEdit += (_, _) => _isEditingCell = true;
        Cells.CellEditEnding += (_, _) => _isEditingCell = false;
    }

    /// <summary>Where a version's content stands, while it is not here: not synced, being downloaded, or not downloaded.</summary>
    public Func<Guid, ContentState> StateOf { get; set; } = _ => ContentState.NotHere;

    /// <summary>Writes a version with its grid; false when it could not.</summary>
    public Func<SheetEdited, Sheet, bool>? Save { get; set; }

    public ILog Log { get; set; } = NullLog.Instance;

    /// <summary>The sheet shown, or null.</summary>
    public Node? Node => _node;

    /// <summary>The keyboard is in the sheet: the details leave its keys alone.</summary>
    public bool IsEditing => IsKeyboardFocusWithin;

    /// <summary>A cell is being typed in: Esc cancels it before it leaves the sheet.</summary>
    public bool IsEditingCell => _isEditingCell;

    /// <summary>The sheet was changed since it was read or saved, a cell being typed included.</summary>
    public bool IsDirty
    {
        get
        {
            if (_state?.Sheet is null)
            {
                return false;
            }

            CommitCell();
            return _sheet.ToJson() != _saved;
        }
    }

    /// <summary>Shows a sheet, reading its content. The sheet shown before is saved first if it was changed.</summary>
    /// <param name="read">Reads a version's content; null when its file is not there.</param>
    public void Open(KnowledgeGraph graph, Node node, Func<Guid, string?> read)
    {
        SaveIfChanged();
        _graph = graph;
        _node = node;
        _read = read;
        HideColumnForm();
        Load();
    }

    /// <summary>
    /// The graph changed (a save, or changes from elsewhere): reads the sheet again, unless it is
    /// being changed here: its edit is kept, and saving it keeps any version saved meanwhile as a conflict.
    /// </summary>
    public void Refresh()
    {
        if (_node is not null && !_isEditingCell && !IsDirty)
        {
            Load();
        }
    }

    /// <summary>Saves the sheet if it was changed (when it is left). False when that save failed.</summary>
    public bool SaveIfChanged() => !IsDirty || Write(_sheet);

    /// <summary>Forgets the sheet (the vault closed); nothing is saved.</summary>
    public void Close()
    {
        _graph = null;
        _node = null;
        _state = null;
        _isEditingCell = false;
    }

    private void Load()
    {
        _state = new SheetPlanner(_graph!).Load(_node!, _read);
        _saved = (_state.Sheet ?? Sheet.Empty).ToJson();
        ConflictVersions.ItemsSource = _state.Conflict.Select(version => new SheetConflictChoice(version)).ToList();
        ConflictPanel.Visibility = _state.Conflict.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        var canEdit = _state.Sheet is not null;
        Cells.IsReadOnly = !canEdit;
        AddRowButton.IsEnabled = AddColumnButton.IsEnabled = ImportTextButton.IsEnabled = SaveButton.IsEnabled = canEdit;
        Show(_state.Sheet ?? Sheet.Empty);
    }

    private void CommitCell()
    {
        if (_isEditingCell)
        {
            Cells.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
            _isEditingCell = false;
        }
    }

    /// <summary>What a cell holds once <paramref name="typed"/> is typed in it; what it held when that does not fit its column.</summary>
    private string Type(int row, int column, string typed)
    {
        var input = _sheet.SetCell(row, column, typed);
        if (input.Sheet is not { } sheet)
        {
            StatusText.Text = input.Error;
            return _sheet.Rows[row][column];
        }

        _sheet = sheet;
        ShowStatus();
        return _sheet.Rows[row][column];
    }

    private void ShowStatus() => StatusText.Text = _state switch
    {
        { IsUnreadable: true } => "Made by a newer kofrenot: update kofrenot to see this sheet.",
        { Sheet: null } missing => StateOf(missing.Versions[^1].Id).Describe("this sheet"),
        _ when _sheet.ToJson() != _saved => "Not saved: Ctrl+S saves, and so does leaving the sheet.",
        _ when _sheet.Columns.Count == 0 => "Empty sheet: add a column.",
        { Versions.Count: 0 } => "Empty sheet.",
        _ => "Saved.",
    };

    private bool Write(Sheet sheet)
    {
        if (_graph is null || _node is null || _state?.Sheet is null || new SheetPlanner(_graph).Save(_node, sheet, _state) is not { } version)
        {
            return true;
        }

        if (Save?.Invoke(version, sheet) != true)
        {
            return false;
        }

        Load();
        return true;
    }

    private void Editor_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SaveIfChanged();
            e.Handled = true;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e) => SaveIfChanged();

    private void KeepVersion_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: SheetConflictChoice { Version.Sheet: { } sheet } })
        {
            _isEditingCell = false;
            Write(sheet);
        }
    }
}
