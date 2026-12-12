using Kofrenot.Core.Graph;

namespace Kofrenot.Core.Sheets;

/// <summary>A version of a sheet shown in a conflict: when it was saved, and its grid (null while not synced, or unreadable).</summary>
public sealed record SheetConflictVersion(Guid Id, DateTimeOffset At, Sheet? Sheet);

/// <summary>
/// A sheet as loaded in its details. <see cref="Sheet"/> is the grid of its latest current version:
/// empty before the first save, null while that version's file is not synced yet or when this
/// version cannot read it (<see cref="IsUnreadable"/>): the sheet cannot be edited then.
/// <see cref="Conflict"/> lists the current versions when it was edited on two devices before they synced.
/// </summary>
public sealed record SheetState(IReadOnlyList<SheetEdited> Versions, Sheet? Sheet, IReadOnlyList<SheetConflictVersion> Conflict, bool IsUnreadable = false);

/// <summary>
/// Loads a sheet's grid on demand, and turns an edit into the version that saves it. A version
/// replaces every version loaded, as a note's does: saving a sheet in conflict (keeping one
/// version) resolves it.
/// </summary>
public sealed class SheetPlanner(KnowledgeGraph graph, TimeProvider? clock = null)
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    /// <param name="read">Reads a version's content; null when its file is not there.</param>
    public SheetState Load(Node node, Func<Guid, string?> read)
    {
        var versions = graph.SheetVersionsOf(node.Id);
        var content = versions.Count == 0 ? null : read(versions[^1].Id);
        var sheet = versions.Count == 0 ? Sheet.Empty : content is null ? null : Sheet.Parse(content);
        IReadOnlyList<SheetConflictVersion> conflict = versions.Count > 1
            ? versions.Select(version => new SheetConflictVersion(version.Id, version.At, read(version.Id) is { } json ? Sheet.Parse(json) : null)).ToList()
            : [];
        return new SheetState(versions, sheet, conflict, IsUnreadable: content is not null && sheet is null);
    }

    /// <summary>
    /// The version saving <paramref name="sheet"/>, or null when there is nothing to save: the sheet
    /// is the one loaded and there is no conflict to resolve.
    /// </summary>
    /// <exception cref="InvalidOperationException">The loaded content is missing: saving would replace a version not seen.</exception>
    public SheetEdited? Save(Node node, Sheet sheet, SheetState loaded)
    {
        if (loaded.Sheet is null)
        {
            throw new InvalidOperationException("The sheet's content is not here.");
        }

        return sheet.ToJson() == loaded.Sheet.ToJson() && loaded.Conflict.Count == 0
            ? null
            : new SheetEdited(Guid.NewGuid(), _clock.GetUtcNow(), node.Id, loaded.Versions.Select(version => version.Id).ToList());
    }
}
