namespace Kofrenot.Core.Tests.Sheets;

public sealed class SheetTests
{
    private static Sheet Trip { get; } = Sheet.Empty.WithColumn("Item", FieldKind.Text).WithColumn("Amount", FieldKind.Number).WithRow().WithRow();

    [Fact]
    public void AnEmptySheet_HasNoColumnNorRow()
    {
        Assert.Empty(Sheet.Empty.Columns);
        Assert.Empty(Sheet.Empty.Rows);
    }

    [Fact]
    public void Columns_AndRows_KeepACellForEachOther()
    {
        var sheet = Cell(Trip, 0, 0, "Train").WithColumn(" When ", FieldKind.Date);

        Assert.Equal([new SheetColumn("Item", FieldKind.Text), new SheetColumn("Amount", FieldKind.Number), new SheetColumn("When", FieldKind.Date)], sheet.Columns);
        Assert.Equal(["Train", "", ""], sheet.Rows[0]);
        Assert.Equal(["", "", ""], sheet.WithRow().Rows[2]);
    }

    [Fact]
    public void AColumn_IsRenamed_Moved_AndRemoved_WithItsCells()
    {
        var sheet = Cell(Cell(Trip, 0, 0, "Train"), 0, 1, "84").RenameColumn(0, "What");

        Assert.Equal(["What", "Amount"], sheet.Columns.Select(column => column.Name));
        Assert.Equal(["84", "Train"], sheet.MoveColumn(0, 1).Rows[0]);
        Assert.Equal(["Amount", "What"], sheet.MoveColumn(1, -1).Columns.Select(column => column.Name));
        Assert.Equal(["84"], sheet.WithoutColumn(0).Rows[0]);
        Assert.Same(sheet, sheet.MoveColumn(0, -1));
        Assert.Same(sheet, sheet.MoveColumn(1, 1));
    }

    [Fact]
    public void ARow_IsMoved_AndRemoved()
    {
        var sheet = Cell(Cell(Trip, 0, 0, "Train"), 1, 0, "Hotel");

        Assert.Equal(["Hotel", "Train"], sheet.MoveRow(0, 1).Rows.Select(row => row[0]));
        Assert.Equal(["Hotel"], sheet.WithoutRow(0).Rows.Select(row => row[0]));
        Assert.Same(sheet, sheet.MoveRow(0, -1));
        Assert.Same(sheet, sheet.MoveRow(1, 1));
    }

    [Fact]
    public void ACell_IsWrittenAsItsColumnsKind_AndBlankEmptiesIt()
    {
        var sheet = Sheet.Empty.WithColumn("Done", FieldKind.Checkbox).WithColumn("Site", FieldKind.Url).WithRow();

        var filled = Cell(Cell(sheet, 0, 0, "yes"), 0, 1, "example.com");

        Assert.Equal(["true", "https://example.com"], filled.Rows[0]);
        Assert.Equal(["", "https://example.com"], Cell(filled, 0, 0, "  ").Rows[0]);
        Assert.Equal(["", ""], sheet.Rows[0]);
    }

    [Fact]
    public void AValueThatDoesNotFit_IsRefused()
    {
        var input = Trip.SetCell(0, 1, "cheap");

        Assert.Null(input.Sheet);
        Assert.Contains("number", input.Error);
    }

    [Theory]
    [InlineData("", "Type a name")]
    [InlineData(" item ", "A column is named “item” already")]
    public void AColumnName_MustBeNew(string name, string error)
    {
        Assert.Equal(error, Trip.NameError(name));
        Assert.Throws<ArgumentException>(() => Trip.WithColumn(name, FieldKind.Text));
        Assert.Throws<ArgumentException>(() => Trip.RenameColumn(1, name));
    }

    [Fact]
    public void AColumn_KeepsItsOwnName() => Assert.Null(Trip.NameError("ITEM", column: 0));

    [Fact]
    public void AColumn_CannotHoldAnyKind() => Assert.Throws<ArgumentException>(() => Sheet.Empty.WithColumn("Cover", FieldKind.Image));

    [Fact]
    public void ASheet_IsReadBackFromItsContent()
    {
        var sheet = Cell(Trip, 0, 0, "Train");

        var read = Sheet.Parse(sheet.ToJson())!;

        Assert.Equal(sheet.Columns, read.Columns);
        Assert.Equal(sheet.Rows, read.Rows);
        Assert.Equal("""{"columns":[{"name":"Item","kind":"text"}],"rows":[]}""", Sheet.Empty.WithColumn("Item", FieldKind.Text).ToJson());
    }

    [Theory]
    [InlineData("# A note")]
    [InlineData("null")]
    [InlineData("""{"rows":[]}""")]
    [InlineData("""{"columns":[]}""")]
    [InlineData("""{"columns":[null],"rows":[]}""")]
    [InlineData("""{"columns":[{"kind":"text"}],"rows":[]}""")]
    [InlineData("""{"columns":[{"name":"A","kind":"formula"}],"rows":[]}""")]
    [InlineData("""{"columns":[{"name":"A","kind":"text"}],"rows":[[]]}""")]
    [InlineData("""{"columns":[{"name":"A","kind":"text"}],"rows":[null]}""")]
    [InlineData("""{"columns":[{"name":"A","kind":"text"}],"rows":[[null]]}""")]
    public void ContentThatIsNoSheet_IsNotRead(string content) => Assert.Null(Sheet.Parse(content));

    private static Sheet Cell(Sheet sheet, int row, int column, string typed) => sheet.SetCell(row, column, typed).Sheet!;
}
