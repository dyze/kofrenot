using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Kofrenot.Core.Fields;
using Kofrenot.Core.Sheets;

namespace Kofrenot.UI.Views;

/// <summary>
/// The import as it will be: the text's columns, each with where it goes (a column of the sheet, a new
/// one with its kind, or nowhere), and its first rows, a value that does not fit marked.
/// </summary>
public partial class SheetImportDialog
{
    private const int ShownRows = 200;

    // What was chosen, by column of the text; the rest is matched and guessed.
    private readonly Dictionary<int, int> _destinations = [];
    private readonly Dictionary<int, FieldKind> _kinds = [];
    private SheetImport? _import;

    private sealed record DestinationChoice(int Destination, string Label)
    {
        public override string ToString() => Label;
    }

    // The columns change with the split: what was chosen for the ones before no longer applies.
    private void Resplit()
    {
        // The text box raises its change while the window is being built.
        if (_into is null)
        {
            return;
        }

        _destinations.Clear();
        _kinds.Clear();
        ShowImport();
    }

    private void Header_Click(object sender, RoutedEventArgs e) => ShowImport();

    private void ShowImport()
    {
        _import = SheetImport.Of(_into, _text, Split(), HeaderBox.IsChecked == true, _destinations, _kinds);
        Preview.ItemsSource = null;
        Preview.Columns.Clear();
        foreach (var (column, index) in _import.Columns.Select((column, index) => (column, index)))
        {
            Preview.Columns.Add(ColumnOf(column, index));
        }

        Preview.ItemsSource = _import.Rows.Take(ShownRows).ToList();
        ImportButton.IsEnabled = _import.Columns.Any(column => !column.IsSkipped) && (_import.Rows.Count > 0 || _import.Columns.Any(column => column.IsNew));
        StatusText.Text = Summary(_import);
    }

    private static string Summary(SheetImport import)
    {
        var rows = import.Rows.Count;
        var columns = import.Columns.Count(column => !column.IsSkipped);
        var summary = $"{columns} {(columns == 1 ? "column" : "columns")} imported, {rows} {(rows == 1 ? "row" : "rows")} added";
        if (rows > ShownRows)
        {
            summary += $" (the first {ShownRows} shown)";
        }

        return import.RefusedCount switch
        {
            0 => summary,
            1 => $"{summary} · 1 value does not fit its column: left empty",
            var refused => $"{summary} · {refused} values do not fit their column: left empty",
        };
    }

    private DataGridTextColumn ColumnOf(ImportColumn column, int index)
    {
        var style = new Style(typeof(TextBlock));
        style.Setters.Add(new Setter(MarginProperty, new Thickness(6, 2, 6, 2)));
        if (column.IsSkipped)
        {
            style.Setters.Add(new Setter(OpacityProperty, 0.4));
        }

        var refused = new DataTrigger { Binding = new Binding($"[{index}].Fits"), Value = false };
        refused.Setters.Add(new Setter(TextBlock.TextDecorationsProperty, TextDecorations.Strikethrough));
        refused.Setters.Add(new Setter(TextBlock.ForegroundProperty, new DynamicResourceExtension("SystemFillColorCautionBrush")));
        refused.Setters.Add(new Setter(ToolTipProperty, "Does not fit the column: left empty"));
        style.Triggers.Add(refused);
        return new DataGridTextColumn
        {
            Header = HeaderOf(column, index),
            Binding = new Binding($"[{index}].Text"),
            ElementStyle = style,
            MinWidth = 140,
            MaxWidth = 480,
        };
    }

    // The column's name in the text, where it goes, and the kind there.
    private StackPanel HeaderOf(ImportColumn column, int index)
    {
        var header = new StackPanel { Margin = new Thickness(0, 2, 0, 2) };
        header.Children.Add(new TextBlock { Text = column.Source, FontWeight = FontWeights.SemiBold });

        List<DestinationChoice> destinations =
        [
            .. _into.Columns.Select((other, position) => new DestinationChoice(position, $"→ {other.Name}")),
            new(SheetImport.NewColumn, "→ New column"),
            new(SheetImport.Skip, "Don't import"),
        ];
        header.Children.Add(Choice(destinations, destinations.FindIndex(choice => choice.Destination == column.Destination), choice => GoTo(index, choice.Destination)));

        if (column.IsNew)
        {
            var kinds = Sheet.Kinds.Select(kind => new ColumnKindChoice(kind)).ToList();
            header.Children.Add(Choice(kinds, kinds.FindIndex(choice => choice.Kind == column.Kind), choice => _kinds[index] = choice.Kind));
        }
        else if (!column.IsSkipped)
        {
            header.Children.Add(new TextBlock { Text = new ColumnKindChoice(column.Kind).ToString(), Opacity = 0.7 });
        }

        return header;
    }

    private ComboBox Choice<T>(List<T> choices, int selected, Action<T> choose)
    {
        var box = new ComboBox { Margin = new Thickness(0, 2, 0, 0), MinWidth = 120, ItemsSource = choices, SelectedIndex = selected };
        box.SelectionChanged += (_, _) =>
        {
            choose((T)box.SelectedItem!);
            ShowImport();
        };
        return box;
    }

    // A column of the sheet takes one column of the text: the one that had it becomes a new one.
    private void GoTo(int index, int destination)
    {
        if (destination >= 0)
        {
            foreach (var (other, position) in _import!.Columns.Select((other, position) => (other, position)))
            {
                if (other.Destination == destination)
                {
                    _destinations[position] = SheetImport.NewColumn;
                }
            }
        }

        _destinations[index] = destination;
    }
}
