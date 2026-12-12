using System.Text;

namespace Kofrenot.Core.Tests.Sheets;

public class DelimitedTextTests
{
    private static string Shown(string text, string separators, bool merge = false) =>
        string.Join(" / ", DelimitedText.Read(text, new TextSplit(separators, merge)).Select(line => string.Join("|", line)));

    [Theory]
    [InlineData("a\tb\r\nc\td\r\n", "\t", "a|b / c|d")]
    [InlineData("a;b\nc;d", ";", "a|b / c|d")]
    [InlineData("a,b\rc,d", ",", "a|b / c|d")]
    [InlineData("a;b,c", ";,", "a|b|c")]
    [InlineData("a;\n;b\n\n ; \n", ";", "a| / |b")]
    [InlineData("a;", ";", "a|")]
    [InlineData("\"a;b\";c", ";", "a;b|c")]
    [InlineData("\"say \"\"hi\"\"\";\"two\nlines\"", ";", "say \"hi\"|two\nlines")]
    [InlineData("2.8\" TFT;\"open", ";", "2.8\" TFT|\"open")]
    [InlineData("\"a\" b;c", ";", "\"a\" b|c")]
    public void Lines_AreSplitIntoCells(string text, string separators, string shown) =>
        Assert.Equal(shown, Shown(text, separators));

    [Fact]
    public void SeparatorsInARow_CanCountAsOne() => Assert.Equal("1|pi|zero", Shown("1   pi zero", " ", merge: true));

    [Theory]
    [InlineData("qty\tdescription\n1\ta, b; c", "\t")]
    [InlineData("a;b\n1,5;2\n3;4", ";")]
    [InlineData("a,b\n1,2", ",")]
    [InlineData("just a line of words", "\t")]
    [InlineData("", "\t")]
    public void TheSeparator_IsGuessed(string text, string separators) =>
        Assert.Equal(new TextSplit(separators), DelimitedText.Guess(text));

    [Fact]
    public void AFile_IsReadAsItsBytesSay()
    {
        Assert.Equal("é", DelimitedText.Decode(Encoding.UTF8.GetBytes("é")));
        Assert.Equal("é", DelimitedText.Decode([0xEF, 0xBB, 0xBF, .. Encoding.UTF8.GetBytes("é")]));
        Assert.Equal("é", DelimitedText.Decode([0xFF, 0xFE, .. Encoding.Unicode.GetBytes("é")]));
        Assert.Equal("é", DelimitedText.Decode([0xFE, 0xFF, .. Encoding.BigEndianUnicode.GetBytes("é")]));
        Assert.Equal("é", DelimitedText.Decode([0xE9]));
    }
}
