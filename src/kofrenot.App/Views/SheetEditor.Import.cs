using System.Windows;
using System.Windows.Input;
using Kofrenot.Core.Sheets;
using Kofrenot.UI.Platform;

namespace Kofrenot.UI.Views;

/// <summary>Text imported into the sheet: by its button, or pasted on the grid when it holds several cells.</summary>
public partial class SheetEditor
{
    private void Import_Click(object sender, RoutedEventArgs e) => ImportText();

    private void Cells_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // A cell being typed in takes what is pasted, as any text box does.
        if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control && !_isEditingCell
            && WindowsClipboard.ReadText().AsSpan().Trim().ContainsAny('\t', '\n'))
        {
            ImportText();
            e.Handled = true;
        }
    }

    private void ImportText()
    {
        CommitCell();
        HideColumnForm();
        if (_state?.Sheet is not null && _node is { } node
            && SheetImportDialog.Ask(Window.GetWindow(this), node.Name, _sheet) is { } imported)
        {
            Change(imported, "Text imported into a sheet");
        }
    }
}
