using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Kofrenot.Core.Fields;
using Kofrenot.Core.Logging;
using Kofrenot.Core.Sheets;

namespace Kofrenot.UI.Views;

/// <summary>The sheet's columns and rows: shown as the grid's, added under it, changed from its menu.</summary>
public partial class SheetEditor
{
    private const string Category = "Action";

    // The column being renamed in the form; null when it adds one.
    private int? _renamed;

    private static IReadOnlyList<ColumnKindChoice> ColumnKinds { get; } =
        Sheet.Kinds.Select(kind => new ColumnKindChoice(kind)).ToList();


    private static Style CellTextStyle { get; } = new(typeof(TextBlock))
    {
        Setters =
        {
            new Setter(VerticalAlignmentProperty, VerticalAlignment.Center),
            new Setter(MarginProperty, new Thickness(6, 2, 6, 2)),
        },
    };

    private void Show(Sheet sheet)
    {
        _sheet = sheet;
        Cells.ItemsSource = null;
        Cells.Columns.Clear();
        foreach (var (column, index) in sheet.Columns.Select((column, index) => (column, index)))
        {
            Cells.Columns.Add(column.Kind == FieldKind.Url ? AddressColumnOf(column, index) : ColumnOf(column, index));
        }

        Cells.ItemsSource = sheet.Rows.Select((cells, row) => new SheetRowView(
            cells.Select((value, column) => new SheetCellView(value, typed => Type(row, column, typed))).ToList())).ToList();
        ShowStatus();
    }

    private static TextBlock HeaderOf(SheetColumn column) =>
        new() { Text = column.Name, ToolTip = $"{new ColumnKindChoice(column.Kind)} · right-click to rename, change the type, move or remove" };

    private static DataGridColumn ColumnOf(SheetColumn column, int index)
    {
        var header = HeaderOf(column);
        if (column.Kind != FieldKind.Checkbox)
        {
            return TextColumn(new DataGridTextColumn(), header, index);
        }

        // A template, so one click ticks it (a DataGridCheckBoxColumn needs two).
        var box = new FrameworkElementFactory(typeof(CheckBox));
        box.SetBinding(ToggleButton.IsCheckedProperty, new Binding($"Cells[{index}].IsChecked") { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        box.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
        box.SetValue(MinWidthProperty, 0.0);
        return new DataGridTemplateColumn { Header = header, CellTemplate = new DataTemplate { VisualTree = box }, MinWidth = 60 };
    }

    private AddressColumn AddressColumnOf(SheetColumn column, int index) =>
        TextColumn(new AddressColumn(index, (Style)FindResource("FlatButton"), row => OpenAddress(Cells.Items.IndexOf(row), index)), HeaderOf(column), index);

    private static T TextColumn<T>(T column, TextBlock header, int index) where T : DataGridTextColumn
    {
        column.Header = header;
        column.Binding = new Binding($"Cells[{index}].Value") { Mode = BindingMode.TwoWay };
        column.ElementStyle = CellTextStyle;
        column.MinWidth = 90;
        return column;
    }

    private void OpenAddress(int row, int column)
    {
        if (_sheet.LinkAt(row, column) is { } link)
        {
            LinkOpener.Open(Window.GetWindow(this), Log, link);
        }
    }

    // A change of structure: the grid drawn again, saved later.
    private void Change(Sheet sheet, string action)
    {
        Show(sheet);
        Log.Info(Category, action);
    }

    private void AddRow_Click(object sender, RoutedEventArgs e)
    {
        CommitCell();
        if (_sheet.Columns.Count == 0)
        {
            StatusText.Text = "Add a column first.";
            return;
        }

        Change(_sheet.WithRow(), "Sheet row added");
        Cells.ScrollIntoView(Cells.Items[^1]);
    }

    private void AddColumn_Click(object sender, RoutedEventArgs e) => ShowColumnForm(renamed: null);

    private void ShowColumnForm(int? renamed)
    {
        CommitCell();
        _renamed = renamed;
        ColumnName.Text = renamed is { } column ? _sheet.Columns[column].Name : string.Empty;
        ColumnKind.SelectedIndex = 0;
        ColumnKind.Visibility = renamed is null ? Visibility.Visible : Visibility.Collapsed;
        ColumnOk.Content = renamed is null ? "Add" : "Rename";
        ColumnForm.Visibility = Visibility.Visible;
        AddColumnButton.Visibility = Visibility.Collapsed;
        ColumnName.SelectAll();
        ColumnName.Focus();
    }

    private void HideColumnForm()
    {
        ColumnForm.Visibility = Visibility.Collapsed;
        AddColumnButton.Visibility = Visibility.Visible;
    }

    private void ColumnOk_Click(object sender, RoutedEventArgs e)
    {
        if (_sheet.NameError(ColumnName.Text, _renamed) is { } error)
        {
            StatusText.Text = error;
            return;
        }

        var kind = ((ColumnKindChoice)ColumnKind.SelectedItem).Kind;
        HideColumnForm();
        if (_renamed is { } column)
        {
            Change(_sheet.RenameColumn(column, ColumnName.Text), "Sheet column renamed");
        }
        else
        {
            Change(_sheet.WithColumn(ColumnName.Text, kind), "Sheet column added");
        }
    }

    private void ColumnCancel_Click(object sender, RoutedEventArgs e)
    {
        HideColumnForm();
        ShowStatus();
    }

    private void ColumnForm_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ColumnOk_Click(sender, e);
            e.Handled = true;
        }
    }

    // The cell or header right-clicked, so the menu acts on it.
    private (int? Row, int? Column) _clicked;

    private void Cells_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        CommitCell();
        var element = e.OriginalSource as DependencyObject;
        while (element is not null and not DataGridCell and not DataGridColumnHeader)
        {
            element = VisualTreeHelper.GetParent(element);
        }

        _clicked = element switch
        {
            DataGridCell { DataContext: SheetRowView row } cell => (Cells.Items.IndexOf(row), cell.Column.DisplayIndex),
            DataGridColumnHeader { Column: { } column } => (null, column.DisplayIndex),
            _ => (null, null),
        };
    }

    private void Cells_ContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        CellMenu.Items.Clear();
        var (row, column) = _clicked;
        if (_state?.Sheet is null || column is null)
        {
            e.Handled = true;
            return;
        }

        if (row is { } at)
        {
            if (_sheet.LinkAt(at, column.Value) is not null)
            {
                Offer("Open address", true, () => OpenAddress(at, column.Value));
                CellMenu.Items.Add(new Separator());
            }

            Offer("Move row up", at > 0, () => Change(_sheet.MoveRow(at, -1), "Sheet row moved"));
            Offer("Move row down", at < _sheet.Rows.Count - 1, () => Change(_sheet.MoveRow(at, 1), "Sheet row moved"));
            Offer("Remove row…", true, () => RemoveRow(at));
            CellMenu.Items.Add(new Separator());
        }

        var index = column.Value;
        Offer("Rename column…", true, () => ShowColumnForm(index));
        CellMenu.Items.Add(KindMenu(index));
        Offer("Move column left", index > 0, () => Change(_sheet.MoveColumn(index, -1), "Sheet column moved"));
        Offer("Move column right", index < _sheet.Columns.Count - 1, () => Change(_sheet.MoveColumn(index, 1), "Sheet column moved"));
        Offer("Remove column…", true, () => RemoveColumn(index));
    }

    private MenuItem KindMenu(int column)
    {
        var menu = new MenuItem { Header = "Change type" };
        foreach (var kind in Sheet.Kinds)
        {
            var item = new MenuItem { Header = new ColumnKindChoice(kind).ToString(), IsChecked = kind == _sheet.Columns[column].Kind };
            item.Click += (_, _) => ChangeKind(column, kind);
            menu.Items.Add(item);
        }

        return menu;
    }

    // Values that do not fit the new kind are emptied: asked first.
    private void ChangeKind(int column, FieldKind kind)
    {
        if (_sheet.Columns[column].Kind == kind)
        {
            return;
        }

        var change = _sheet.ChangeKind(column, kind);
        var emptied = change.Emptied == 1 ? "1 value does not fit and will be emptied" : $"{change.Emptied} values do not fit and will be emptied";
        var question = $"Change the column “{_sheet.Columns[column].Name}” to {new ColumnKindChoice(kind)}? {emptied}.";
        if (change.Emptied == 0 || MessageDialog.Confirm(Window.GetWindow(this), question, "Change"))
        {
            Change(change.Sheet, "Sheet column type changed");
        }
    }

    private void Offer(string header, bool isEnabled, Action act)
    {
        var item = new MenuItem { Header = header, IsEnabled = isEnabled };
        item.Click += (_, _) => act();
        CellMenu.Items.Add(item);
    }

    private void RemoveRow(int row)
    {
        var first = _sheet.Rows[row].FirstOrDefault(cell => cell.Length > 0);
        var named = first is null ? $"row {row + 1}" : $"row {row + 1} (“{first}”)";
        if (MessageDialog.Confirm(Window.GetWindow(this), $"Remove {named} from the sheet?", "Remove"))
        {
            Change(_sheet.WithoutRow(row), "Sheet row removed");
        }
    }

    private void RemoveColumn(int column)
    {
        var values = _sheet.Rows.Count(row => row[column].Length > 0);
        var held = values == 0 ? string.Empty : values == 1 ? " and its value" : $" and its {values} values";
        if (MessageDialog.Confirm(Window.GetWindow(this), $"Remove the column “{_sheet.Columns[column].Name}”{held} from the sheet?", "Remove"))
        {
            Change(_sheet.WithoutColumn(column), "Sheet column removed");
        }
    }
}
