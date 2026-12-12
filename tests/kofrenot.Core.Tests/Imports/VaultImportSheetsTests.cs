namespace Kofrenot.Core.Tests.Imports;

/// <summary>A sheet's grid imported from another vault, as a note's text is.</summary>
public sealed class VaultImportSheetsTests
{
    private readonly TwoVaults _vaults = new();

    [Fact]
    public void ASheetsGrid_IsImported_ThenUpdatedOnlyWhenItDiffers()
    {
        var trip = TwoVaults.Add(_vaults.Source, "Trip", "sheet");
        Grid(Sheet.Empty.WithColumn("Item", FieldKind.Text));

        var added = _vaults.Plan([trip]);
        _vaults.Write(added);

        Assert.Equal(["Sheet", "sheet"], Assert.Single(added.Items).Details);
        Assert.Single(_vaults.Target.SheetVersionsOf(trip.Id));
        Assert.Single(_vaults.Plan([trip]).Of(RecordOutcome.Unchanged));

        Grid(Sheet.Empty.WithColumn("What", FieldKind.Text));
        var updated = _vaults.Plan([trip]);

        Assert.Equal(["sheet changed"], Assert.Single(updated.Items).Details);

        void Grid(Sheet sheet)
        {
            var version = new SheetEdited(Guid.NewGuid(), TwoVaults.Start, trip.Id, _vaults.Source.SheetVersionsOf(trip.Id).Select(current => current.Id).ToList());
            _vaults.Source.Apply(version);
            _vaults.Notes[version.Id] = sheet.ToJson();
        }
    }
}
