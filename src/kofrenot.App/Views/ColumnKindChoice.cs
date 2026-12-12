using Kofrenot.Core.Fields;

namespace Kofrenot.UI.Views;

/// <summary>A kind offered for a sheet's column, shown by its name.</summary>
public sealed record ColumnKindChoice(FieldKind Kind)
{
    public override string ToString() => Kind == FieldKind.Url ? "Web address" : Kind.ToString();
}
