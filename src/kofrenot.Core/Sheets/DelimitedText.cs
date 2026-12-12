using System.Text;

namespace Kofrenot.Core.Sheets;

/// <summary>How a text is split into cells: at any of <see cref="Separators"/>, several in a row counting as one or not.</summary>
public sealed record TextSplit(string Separators, bool MergeRepeated = false);

/// <summary>
/// Text made of lines of cells, as copied from a spreadsheet or written in a CSV file: a cell in
/// quotes may hold separators, line breaks and doubled quotes; a quote anywhere else is a character.
/// </summary>
public static class DelimitedText
{
    private const char Quote = '"';

    // A space is left out: it would split sentences.
    private static readonly char[] Guessed = ['\t', ';', ','];

    /// <summary>The lines' cells; blank lines are left out.</summary>
    public static IReadOnlyList<IReadOnlyList<string>> Read(string text, TextSplit split)
    {
        var lines = new List<IReadOnlyList<string>>();
        var cells = new List<string>();
        var position = 0;
        while (position < text.Length)
        {
            cells.Add(ReadCell(text, split, ref position));
            if (position < text.Length && split.Separators.Contains(text[position]))
            {
                position++;
                while (split.MergeRepeated && position < text.Length && split.Separators.Contains(text[position]))
                {
                    position++;
                }

                if (position == text.Length)
                {
                    cells.Add(string.Empty);
                }
            }
            else
            {
                if (position < text.Length)
                {
                    position += text[position] == '\r' && position + 1 < text.Length && text[position + 1] == '\n' ? 2 : 1;
                }

                End(lines, ref cells);
            }
        }

        End(lines, ref cells);
        return lines;
    }

    /// <summary>
    /// The separator a text most likely uses: the tab when it has one, else the semicolon or the comma
    /// that splits the most lines into the same number of cells; the tab (one column) when neither does.
    /// </summary>
    public static TextSplit Guess(string text)
    {
        if (text.Contains('\t'))
        {
            return new("\t");
        }

        var best = Guessed
            .Select(separator => (Separator: separator, Score: Read(text, new(separator.ToString()))
                .Where(line => line.Count > 1)
                .GroupBy(line => line.Count)
                .Select(sameCount => sameCount.Count())
                .DefaultIfEmpty()
                .Max()))
            .MaxBy(candidate => candidate.Score);
        return new(best.Score == 0 ? "\t" : best.Separator.ToString());
    }

    /// <summary>A file's text: as its byte order mark says, else UTF-8, else Latin-1 (every byte a character).</summary>
    public static string Decode(byte[] bytes)
    {
        if (bytes is [0xFF, 0xFE, ..])
        {
            return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
        }

        if (bytes is [0xFE, 0xFF, ..])
        {
            return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
        }

        var skipped = bytes is [0xEF, 0xBB, 0xBF, ..] ? 3 : 0;
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes, skipped, bytes.Length - skipped);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(bytes);
        }
    }

    private static void End(List<IReadOnlyList<string>> lines, ref List<string> cells)
    {
        if (cells.Any(cell => !string.IsNullOrWhiteSpace(cell)))
        {
            lines.Add(cells);
        }

        cells = [];
    }

    // The cell at the position, which is left on the separator or line break that ends it.
    private static string ReadCell(string text, TextSplit split, ref int position)
    {
        if (ReadQuoted(text, split, ref position) is { } quoted)
        {
            return quoted;
        }

        var start = position;
        while (position < text.Length && !IsEnd(text[position], split))
        {
            position++;
        }

        return text[start..position];
    }

    // A cell in quotes: null when it does not start with one, or no quote closes it at the end of the cell.
    private static string? ReadQuoted(string text, TextSplit split, ref int position)
    {
        if (position >= text.Length || text[position] != Quote)
        {
            return null;
        }

        var cell = new StringBuilder();
        for (var at = position + 1; at < text.Length; at++)
        {
            if (text[at] != Quote)
            {
                cell.Append(text[at]);
            }
            else if (at + 1 < text.Length && text[at + 1] == Quote)
            {
                cell.Append(Quote);
                at++;
            }
            else if (at + 1 == text.Length || IsEnd(text[at + 1], split))
            {
                position = at + 1;
                return cell.ToString();
            }
            else
            {
                break;
            }
        }

        return null;
    }

    private static bool IsEnd(char character, TextSplit split) => character is '\r' or '\n' || split.Separators.Contains(character);
}
