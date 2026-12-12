using System.Windows;
using System.Windows.Input;
using Kofrenot.Core.Browse;
using Kofrenot.Core.Graph;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Storage;

namespace Kofrenot.UI.Views;

/// <summary>
/// The content of a note, under its properties: read when the note is shown, saved when it is left.
/// What leaves a note leaves a sheet too (NodeDetailsPanel.Sheet).
/// </summary>
public partial class NodeDetailsPanel
{
    /// <summary>Reads a note version's content; null when its file is not there.</summary>
    public Func<Guid, string?>? ReadNote { get; set; }

    /// <summary>Where a note version's content stands while it is not here.</summary>
    public Func<Guid, ContentState> ContentStateOf
    {
        set => NoteBox.StateOf = SheetBox.StateOf = value;
    }

    /// <summary>Writes a note version with its content; false when it could not.</summary>
    public Func<NoteEdited, string, bool>? SaveNote
    {
        set => NoteBox.Save = value;
    }

    /// <summary>Saves the note or sheet shown if it was changed: when it is left, or the window hidden.</summary>
    public void LeaveContent()
    {
        NoteBox.SaveIfChanged();
        SheetBox.SaveIfChanged();
    }

    /// <summary>What has unsaved changes (<c>note "Dune"</c>); null for nothing.</summary>
    public string? Unsaved =>
        NoteBox.IsDirty ? $"note \"{NoteBox.Node?.Name}\""
        : SheetBox.IsDirty ? $"sheet \"{SheetBox.Node?.Name}\""
        : null;

    private void ShowNote(NodeDetails details)
    {
        var isNote = details.Node.Type == TypeCatalog.Note.Id && ContentShown;
        NoteBox.Visibility = isNote ? Visibility.Visible : Visibility.Collapsed;
        if (!isNote)
        {
            CloseNote();
        }
        else if (NoteBox.Node?.Id == details.Node.Id)
        {
            NoteBox.Refresh();
        }
        else
        {
            NoteBox.Open(Browser.Graph!, details.Node, ReadNote ?? (_ => null));
            Log.Info("Action", "Note opened");
        }
    }

    private void CloseNote()
    {
        NoteBox.SaveIfChanged();
        NoteBox.Close();
    }

    /// <summary>While typing in the note, Esc leaves it (saving it); the other keys are the text box's.</summary>
    private bool HandleNoteKey(Key key)
    {
        if (key != Key.Escape)
        {
            return false;
        }

        LeaveContent();
        Focus();
        return true;
    }
}
