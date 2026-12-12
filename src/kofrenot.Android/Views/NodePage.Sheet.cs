using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Kofrenot.Core.Fields;
using Kofrenot.Core.Graph;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Sheets;
using Kofrenot.Core.Storage;

namespace Kofrenot.Phone.Views;

/// <summary>
/// A sheet on the phone, read only: its grid as a table, each column as wide as its widest cell (at
/// most <see cref="MaxCellWidth"/>, longer text wrapped), scrolled sideways when wider than the
/// screen. It is changed in kofrenot on Windows.
/// </summary>
public sealed partial class NodePage
{
    private const double MaxCellWidth = 200;

    private void ShowSheet(Vault vault, Node node)
    {
        var state = new SheetPlanner(vault.Graph).Load(node, vault.ReadNote);
        SheetGrid.Children.Clear();
        var problem = state switch
        {
            { IsUnreadable: true } => "Made by a newer kofrenot: update kofrenot to see this sheet.",
            { Sheet: null } => vault.StateOf(state.Versions[^1].Id).Describe("this sheet"),
            { Conflict.Count: > 0 } => $"{state.Conflict.Count} versions, in conflict: the latest is shown, keep one in kofrenot on Windows.",
            { Sheet.Columns.Count: 0 } => "Empty sheet: it is filled in kofrenot on Windows.",
            _ => null,
        };
        if (problem is not null)
        {
            ShowText(problem);
        }

        if (state.Sheet is { Columns.Count: > 0 } sheet)
        {
            Fill(sheet);
            SheetScroll.IsVisible = true;
        }
    }

    // The header, then the rows.
    private void Fill(Sheet sheet)
    {
        SheetGrid.ColumnDefinitions = [.. sheet.Columns.Select(_ => new ColumnDefinition(GridLength.Auto))];
        SheetGrid.RowDefinitions = [.. Enumerable.Range(0, sheet.Rows.Count + 1).Select(_ => new RowDefinition(GridLength.Auto))];
        for (var column = 0; column < sheet.Columns.Count; column++)
        {
            Place(Cell(sheet.Columns[column].Name, isHeader: true), row: 0, column);
            for (var row = 0; row < sheet.Rows.Count; row++)
            {
                var value = sheet.Rows[row][column];
                var shown = value.Length == 0 ? string.Empty : FieldValue.Display(sheet.Columns[column].Kind, value);
                var cell = Cell(shown, isHeader: false);
                if (sheet.LinkAt(row, column) is { } link)
                {
                    MakeLink(cell, link);
                }

                Place(cell, row + 1, column);
            }
        }
    }

    // Tapped, the address is handed to the browser; it is the user's, it is not logged.
    private void MakeLink(Border cell, Uri link)
    {
        cell.Background = Brushes.Transparent;
        cell.Child!.Classes.Add("link");
        cell.Tapped += (_, _) =>
        {
            _shell.Services.Log.Info("Action", "Link opened");
            try
            {
                _shell.Services.Chooser.OpenLink(link);
            }
            catch (Android.Content.ActivityNotFoundException)
            {
                ShowText("No app on this phone opens this address.");
            }
        };
    }

    private void Place(Control cell, int row, int column)
    {
        Grid.SetRow(cell, row);
        Grid.SetColumn(cell, column);
        SheetGrid.Children.Add(cell);
    }

    private static Border Cell(string text, bool isHeader)
    {
        var block = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = MaxCellWidth, VerticalAlignment = VerticalAlignment.Center };
        if (isHeader)
        {
            block.FontWeight = FontWeight.SemiBold;
        }

        return new Border { Child = block, Classes = { "cell" } };
    }
}
