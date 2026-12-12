using System.ComponentModel;
using Kofrenot.Core.Fields;

namespace Kofrenot.UI.Views;

/// <summary>A row of the sheet shown, as its grid binds it.</summary>
public sealed record SheetRowView(IReadOnlyList<SheetCellView> Cells);

/// <summary>A cell of the sheet shown: <paramref name="type"/> takes what is typed and gives what the cell then holds.</summary>
public sealed class SheetCellView(string value, Func<string, string> type) : INotifyPropertyChanged
{
    private string _value = value;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Value
    {
        get => _value;
        set
        {
            _value = type(value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
        }
    }

    public bool IsChecked
    {
        get => FieldValue.IsChecked(_value);
        set => Value = FieldValue.Of(value);
    }
}
