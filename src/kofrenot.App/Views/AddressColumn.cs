using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Kofrenot.UI.Views;

/// <summary>
/// A sheet's web address column: a text column, edited as one, whose filled cells have a button that
/// opens their address.
/// </summary>
public sealed class AddressColumn(int column, Style button, Action<object> open) : DataGridTextColumn
{
    protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
    {
        var openButton = new Button
        {
            Content = new IconView { Kind = "open", Size = 14 },
            ToolTip = "Open this address",
            Focusable = false,
            Padding = new Thickness(3),
            Margin = new Thickness(4, 0, 2, 0),
            Style = OpenButtonStyle(),
        };
        openButton.Click += (_, _) => open(openButton.DataContext);
        DockPanel.SetDock(openButton, Dock.Right);
        var content = new DockPanel();
        content.Children.Add(openButton);
        content.Children.Add(base.GenerateElement(cell, dataItem));
        return content;
    }

    // Flat as the details' buttons, and only beside an address.
    private Style OpenButtonStyle()
    {
        var style = new Style(typeof(Button), button);
        var empty = new DataTrigger { Binding = new Binding($"Cells[{column}].Value"), Value = string.Empty };
        empty.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed));
        style.Triggers.Add(empty);
        return style;
    }
}
