using System.Globalization;
using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Tests.Sheets;

public class SheetKindTests
{
    private static Sheet Column(params string[] values)
    {
        var sheet = Sheet.Empty.WithColumn("qty", FieldKind.Text);
        foreach (var (value, row) in values.Select((value, row) => (value, row)))
        {
            sheet = sheet.WithRow().SetCell(row, 0, value).Sheet!;
        }

        return sheet;
    }

    [Fact]
    public void ValuesAreReadAsTheNewKind_ThoseThatDoNotFitEmptied()
    {
        var change = Column("2", "007", "", "many").ChangeKind(0, FieldKind.Number, CultureInfo.InvariantCulture);

        Assert.Equal(1, change.Emptied);
        Assert.Equal(FieldKind.Number, change.Sheet.Columns[0].Kind);
        Assert.Equal(["2", "7", "", ""], change.Sheet.Rows.Select(row => row[0]));
    }

    [Fact]
    public void AValueWrittenAsTheKindWritesIt_IsNotReadAsTyped() =>
        Assert.Equal("1.5", Column("1.5").ChangeKind(0, FieldKind.Number, CultureInfo.GetCultureInfo("de-DE")).Sheet.Rows[0][0]);

    [Fact]
    public void AKindAColumnCannotHave_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Column("a").ChangeKind(0, FieldKind.Image));
}
