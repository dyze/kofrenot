using System.Globalization;
using System.Text.RegularExpressions;
using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Sheets;

/// <summary>
/// A column of the text imported (<see cref="Source"/>, its name there), and where it goes:
/// <see cref="Destination"/> is a column of the sheet by position, <see cref="SheetImport.NewColumn"/>
/// or <see cref="SheetImport.Skip"/>. <see cref="Name"/> and <see cref="Kind"/> are those of the column it goes to.
/// </summary>
public sealed record ImportColumn(string Source, int Destination, string Name, FieldKind Kind)
{
    public bool IsNew => Destination == SheetImport.NewColumn;

    public bool IsSkipped => Destination == SheetImport.Skip;
}

/// <summary>A cell of an import: the text read, and what the sheet will hold; null when it does not fit its column, left empty.</summary>
public sealed record ImportCell(string Text, string? Value)
{
    public bool Fits => Value is not null;
}

/// <summary>
/// What importing a text into a sheet does, before it is done: each column of the text goes to the
/// sheet's column of the same name (without a header, of the same position), to a new one, or nowhere,
/// and its lines are added as rows at the end. Nothing is replaced.
/// </summary>
public sealed partial class SheetImport
{
    /// <summary>A destination: a column added to the sheet.</summary>
    public const int NewColumn = -1;

    /// <summary>A destination: the column is not imported.</summary>
    public const int Skip = -2;

    private readonly Sheet _into;

    private SheetImport(Sheet into, IReadOnlyList<ImportColumn> columns, IReadOnlyList<IReadOnlyList<ImportCell>> rows)
    {
        _into = into;
        Columns = columns;
        Rows = rows;
    }

    /// <summary>The columns of the text.</summary>
    public IReadOnlyList<ImportColumn> Columns { get; }

    /// <summary>The rows added, each with <see cref="Columns"/>.Count cells.</summary>
    public IReadOnlyList<IReadOnlyList<ImportCell>> Rows { get; }

    /// <summary>The values that do not fit their column.</summary>
    public int RefusedCount => Rows.Sum(row => row.Count(cell => !cell.Fits));

    /// <param name="chosenDestinations">The destinations chosen, by column of the text; a sheet's column goes to the first that has it.</param>
    /// <param name="chosenKinds">The kinds chosen for new columns, by column of the text; the others are guessed.</param>
    public static SheetImport Of(
        Sheet into,
        string text,
        TextSplit split,
        bool hasHeader,
        IReadOnlyDictionary<int, int>? chosenDestinations = null,
        IReadOnlyDictionary<int, FieldKind>? chosenKinds = null,
        CultureInfo? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        var lines = DelimitedText.Read(text, split);
        var header = hasHeader && lines.Count > 0 ? lines[0] : [];
        var data = hasHeader ? lines.Skip(1).ToList() : lines;
        var width = lines.Count == 0 ? 0 : lines.Max(line => line.Count);

        var sources = Enumerable.Range(0, width).Select(index => CellAt(header, index)).ToList();
        var destinations = Destinations(into, sources, hasHeader, chosenDestinations);
        var names = into.Columns.Select(column => column.Name).ToList();
        var columns = new List<ImportColumn>();
        for (var index = 0; index < width; index++)
        {
            var source = sources[index].Length > 0 ? sources[index] : $"Column {index + 1}";
            var destination = destinations[index];
            if (destination == NewColumn)
            {
                var kind = chosenKinds?.TryGetValue(index, out var chosen) == true
                    ? chosen
                    : GuessKind(data.Select(line => CellAt(line, index)), culture);
                var name = FreeName(source, names);
                names.Add(name);
                columns.Add(new ImportColumn(source, destination, name, kind));
            }
            else
            {
                columns.Add(destination == Skip
                    ? new ImportColumn(source, destination, string.Empty, FieldKind.Text)
                    : new ImportColumn(source, destination, into.Columns[destination].Name, into.Columns[destination].Kind));
            }
        }

        var rows = data
            .Select(line => (IReadOnlyList<ImportCell>)columns.Select((column, index) => Read(column, CellAt(line, index), culture)).ToList())
            .ToList();
        return new SheetImport(into, columns, rows);
    }

    /// <summary>Whether the first line likely names the columns: none of its cells is a number or a date.</summary>
    public static bool GuessHeader(string text, TextSplit split, CultureInfo? culture = null) =>
        DelimitedText.Read(text, split) is [var first, ..]
        && first.All(cell => string.IsNullOrWhiteSpace(cell)
            || GuessKind([cell], culture ?? CultureInfo.CurrentCulture) is not (FieldKind.Number or FieldKind.Date));

    /// <summary>The sheet once imported; unchanged when there is nothing to add.</summary>
    public Sheet Result()
    {
        var added = Columns.Where(column => column.IsNew).Select(column => new SheetColumn(column.Name, column.Kind)).ToList();
        if (Columns.All(column => column.IsSkipped))
        {
            return _into;
        }

        // Where each column of the text lands in the sheet once extended.
        var next = _into.Columns.Count;
        var targets = Columns.Select(column => column.IsNew ? next++ : column.Destination).ToList();
        var rows = Rows.Select(row =>
        {
            var cells = Enumerable.Repeat(string.Empty, _into.Columns.Count + added.Count).ToArray();
            for (var index = 0; index < targets.Count; index++)
            {
                if (targets[index] >= 0)
                {
                    cells[targets[index]] = row[index].Value ?? string.Empty;
                }
            }

            return (IReadOnlyList<string>)cells;
        }).ToList();
        return _into.Extended(added, rows);
    }

    // The chosen ones first; then, for the others, the sheet's column of their name (or position) when none has it.
    private static int[] Destinations(Sheet into, IReadOnlyList<string> sources, bool hasHeader, IReadOnlyDictionary<int, int>? chosen)
    {
        var destinations = new int?[sources.Count];
        var taken = new HashSet<int>();
        for (var index = 0; index < sources.Count; index++)
        {
            if (chosen?.TryGetValue(index, out var destination) != true)
            {
                continue;
            }

            var isColumn = destination >= 0 && destination < into.Columns.Count;
            destinations[index] = destination == Skip || (isColumn && taken.Add(destination)) ? destination : NewColumn;
        }

        for (var index = 0; index < sources.Count; index++)
        {
            if (destinations[index] is not null)
            {
                continue;
            }

            var matching = Enumerable.Range(0, into.Columns.Count)
                .Where(column => hasHeader
                    ? string.Equals(into.Columns[column].Name, sources[index], StringComparison.CurrentCultureIgnoreCase)
                    : column == index)
                .Where(column => !taken.Contains(column))
                .ToList();
            destinations[index] = matching is [var match, ..] ? match : NewColumn;
            if (matching.Count > 0)
            {
                taken.Add(matching[0]);
            }
        }

        return destinations.Select(destination => destination!.Value).ToArray();
    }

    private static string CellAt(IReadOnlyList<string> line, int index) => index < line.Count ? line[index].Trim() : string.Empty;

    private static ImportCell Read(ImportColumn column, string text, CultureInfo culture) =>
        new(text, text.Length == 0 || column.IsSkipped ? string.Empty : FieldValue.Parse(column.Kind, text, culture: culture).Value);

    // The wanted name, numbered when a column has it already.
    private static string FreeName(string wanted, IReadOnlyList<string> names)
    {
        var name = wanted;
        for (var number = 2; names.Contains(name, StringComparer.CurrentCultureIgnoreCase); number++)
        {
            name = $"{wanted} {number}";
        }

        return name;
    }

    // A kind only when no value loses anything read as it: "007" or a part number stays a text.
    private static FieldKind GuessKind(IEnumerable<string> cells, CultureInfo culture)
    {
        var values = cells.Where(value => value.Length > 0).ToList();
        if (values.Count == 0)
        {
            return FieldKind.Text;
        }

        if (values.All(value => value.ToLowerInvariant() is "true" or "false" or "yes" or "no"))
        {
            return FieldKind.Checkbox;
        }

        if (values.All(value => IsNumber(value, culture)))
        {
            return FieldKind.Number;
        }

        if (values.All(value => DatePattern().IsMatch(value) && FieldValue.Parse(FieldKind.Date, value, culture: culture).IsValid))
        {
            return FieldKind.Date;
        }

        return values.All(value => WebPattern().IsMatch(value) && FieldValue.Parse(FieldKind.Url, value).IsValid)
            ? FieldKind.Url
            : FieldKind.Text;
    }

    // Read as written: "3,000" is not a number where the comma groups thousands, nor three.
    private static bool IsNumber(string value, CultureInfo culture) =>
        NumberPattern().IsMatch(value)
        && decimal.TryParse(value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var written)
        && FieldValue.Parse(FieldKind.Number, value, culture: culture).Value is { } read
        && decimal.Parse(read, CultureInfo.InvariantCulture) == written;

    [GeneratedRegex(@"^-?(0|[1-9][0-9]{0,27})([.,][0-9]+)?$")]
    private static partial Regex NumberPattern();

    [GeneratedRegex(@"^([0-9]{4}-[0-9]{2}(-[0-9]{2})?|[0-9]{1,2}[/.][0-9]{1,2}[/.][0-9]{4})$")]
    private static partial Regex DatePattern();

    [GeneratedRegex(@"^(https?://|www\.)", RegexOptions.IgnoreCase)]
    private static partial Regex WebPattern();
}
