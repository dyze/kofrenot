using Kofrenot.Core.Browse;
using Kofrenot.Core.Graph;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Sheets;

namespace Kofrenot.UI.Views;

/// <summary>The grid of a sheet, under its properties, as a note's content is (NodeDetailsPanel.Note).</summary>
public partial class NodeDetailsPanel
{
    /// <summary>Writes a sheet version with its grid; false when it could not.</summary>
    public Func<SheetEdited, Sheet, bool>? SaveSheet
    {
        set => SheetBox.Save = value;
    }

    private void ShowSheet(NodeDetails details)
    {
        var isSheet = details.Node.Type == TypeCatalog.Sheet.Id && ContentShown;
        SheetBox.Visibility = isSheet ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        if (!isSheet)
        {
            CloseSheet();
        }
        else if (SheetBox.Node?.Id == details.Node.Id)
        {
            SheetBox.Refresh();
        }
        else
        {
            SheetBox.Log = Log;
            SheetBox.Open(Browser.Graph!, details.Node, ReadNote ?? (_ => null));
            Log.Info("Action", "Sheet opened");
        }
    }

    private void CloseSheet()
    {
        SheetBox.SaveIfChanged();
        SheetBox.Close();
    }
}
