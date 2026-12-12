using System.Globalization;
using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Tests.Sheets;

public class SheetImportTests
{
    private static readonly TextSplit Tab = new("\t");
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");

    private const string Parts =
        "qty\tdescription\n1\tdisplay EA LED94x67-W\n2\tpi zero 2 W\n1\tIDUINO LED 3W 6000°K Module\n" +
        "1\t2.8\" TFT LCD with Touchscreen Breakout Board w/MicroSD Socket - ILI9341\n";

    private static Sheet Stock() => Sheet.Empty
        .WithColumn("Description", FieldKind.Text)
        .WithColumn("Qty", FieldKind.Number)
        .WithColumn("link", FieldKind.Url);

    private static SheetImport Import(Sheet into, string text, bool hasHeader = true, Dictionary<int, int>? destinations = null, CultureInfo? culture = null) =>
        SheetImport.Of(into, text, Tab, hasHeader, destinations, culture: culture ?? English);

    [Fact]
    public void APastedList_FillsAnEmptySheet()
    {
        Assert.Equal(Tab, DelimitedText.Guess(Parts));
        Assert.True(SheetImport.GuessHeader(Parts, Tab, English));

        var import = Import(Sheet.Empty, Parts);

        Assert.Equal(
            [
                new ImportColumn("qty", SheetImport.NewColumn, "qty", FieldKind.Number),
                new ImportColumn("description", SheetImport.NewColumn, "description", FieldKind.Text),
            ],
            import.Columns);
        Assert.Equal(0, import.RefusedCount);
        var sheet = import.Result();
        Assert.Equal(4, sheet.Rows.Count);
        Assert.Equal(["2", "pi zero 2 W"], sheet.Rows[1]);
        Assert.StartsWith("2.8\" TFT", sheet.Rows[3][1]);
    }

    [Fact]
    public void ColumnsGoWhereTheirNameIs_WhateverTheOrder()
    {
        var import = Import(Stock(), Parts);

        Assert.Equal([1, 0], import.Columns.Select(column => column.Destination));
        Assert.Equal([FieldKind.Number, FieldKind.Text], import.Columns.Select(column => column.Kind));
        var sheet = import.Result();
        Assert.Equal(3, sheet.Columns.Count);
        Assert.Equal(["pi zero 2 W", "2", ""], sheet.Rows[1]);
    }

    [Fact]
    public void AnUnknownName_AndASecondOfTheSame_AreNewColumns()
    {
        var into = Stock().WithRow();

        var import = Import(into, "n\tqty\tQty\nmany\t3\tfour\n");

        Assert.Equal([SheetImport.NewColumn, 1, SheetImport.NewColumn], import.Columns.Select(column => column.Destination));
        Assert.Equal(["n", "Qty", "Qty 2"], import.Columns.Select(column => column.Name));
        var sheet = import.Result();
        Assert.Equal(["", "", "", "", ""], sheet.Rows[0]);
        Assert.Equal(["", "3", "", "many", "four"], sheet.Rows[1]);
    }

    [Fact]
    public void WithoutNames_ColumnsGoByPosition()
    {
        var import = Import(Stock(), "a\t2\tb.org\tmore", hasHeader: false);

        Assert.Equal([0, 1, 2, SheetImport.NewColumn], import.Columns.Select(column => column.Destination));
        Assert.Equal(["Column 1", "Column 2", "Column 3", "Column 4"], import.Columns.Select(column => column.Source));
    }

    [Fact]
    public void ADestinationChosen_ComesFirst()
    {
        // The description goes to the link, the quantity to the description; a third column is left out.
        var import = Import(Stock(), "qty\tdescription\tnote\nmany\tb.org\tx\n", destinations: new() { [0] = 0, [1] = 2, [2] = SheetImport.Skip });

        Assert.Equal([0, 2, SheetImport.Skip], import.Columns.Select(column => column.Destination));
        Assert.Equal(["many", "", "https://b.org"], import.Result().Rows[0]);
    }

    [Fact]
    public void AColumnIsTakenOnce_AndOneThatIsNotThereIsNew()
    {
        var import = Import(Stock(), "a\tb\tqty\n1\t2\t3\n", destinations: new() { [0] = 1, [1] = 1, [2] = 9 });

        Assert.Equal([1, SheetImport.NewColumn, SheetImport.NewColumn], import.Columns.Select(column => column.Destination));
    }

    [Fact]
    public void AValueThatDoesNotFit_IsLeftEmpty()
    {
        var import = Import(Stock(), "qty\nmany\n");

        Assert.Equal(1, import.RefusedCount);
        Assert.Equal(new ImportCell("many", null), import.Rows[0][0]);
        Assert.Equal(["", "", ""], import.Result().Rows[0]);
    }

    [Theory]
    [InlineData("1\n-2.5\n0", FieldKind.Number)]
    [InlineData("-2,5", FieldKind.Text)]
    [InlineData("007\n008", FieldKind.Text)]
    [InlineData("3,000", FieldKind.Text)]
    [InlineData("yes\nNo\ntrue", FieldKind.Checkbox)]
    [InlineData("2026-10-27\n2026-10\n12/27/2026", FieldKind.Date)]
    [InlineData("2026-99-99", FieldKind.Text)]
    [InlineData("https://a.org\nwww.b.org", FieldKind.Url)]
    [InlineData("example.com", FieldKind.Text)]
    public void AColumnsKind_IsGuessedOnlyWhenNothingIsLost(string text, FieldKind kind) =>
        Assert.Equal(kind, Import(Sheet.Empty, text, hasHeader: false).Columns[0].Kind);

    [Fact]
    public void ADecimalComma_IsReadWhereItIsWritten() =>
        Assert.Equal("2.5", Import(Sheet.Empty, "2,50", hasHeader: false, culture: French).Result().Rows[0][0]);

    [Fact]
    public void ChosenKinds_ReplaceTheGuess()
    {
        var import = SheetImport.Of(Sheet.Empty, "1\t\n", Tab, false, chosenKinds: new Dictionary<int, FieldKind> { [0] = FieldKind.Text });

        Assert.Equal([FieldKind.Text, FieldKind.Text], import.Columns.Select(column => column.Kind));
    }

    [Fact]
    public void ALineOfValues_IsNoHeader()
    {
        Assert.False(SheetImport.GuessHeader("1\tpi", Tab, English));
        Assert.False(SheetImport.GuessHeader("", Tab));
        Assert.True(SheetImport.GuessHeader("qty\t", Tab));
    }

    [Fact]
    public void NothingToImport_LeavesTheSheet()
    {
        var into = Stock();

        Assert.Same(into, Import(into, " \n").Result());
        Assert.Same(into, Import(into, "qty\n1", destinations: new() { [0] = SheetImport.Skip }).Result());
    }
}
