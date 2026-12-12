using System.Globalization;
using System.Text.Json;
using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Sheets;

/// <summary>A column of a sheet: its name, and what its cells hold (one of <see cref="Sheet.Kinds"/>).</summary>
public sealed record SheetColumn(string Name, FieldKind Kind);

/// <summary>A cell typed: the sheet holding it, or why the value does not fit its column (<see cref="Sheet"/> is then null).</summary>
public sealed record CellInput(Sheet? Sheet, string? Error);

/// <summary>A column's kind changed: the sheet then, and the values that did not fit it, emptied.</summary>
public sealed record KindChange(Sheet Sheet, int Emptied);

/// <summary>
/// The content of a sheet node: columns, and rows with a cell per column, written as a field's value
/// is (<see cref="FieldValue"/>), empty for none. Immutable: each operation gives another sheet.
/// </summary>
public sealed class Sheet
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private Sheet(IReadOnlyList<SheetColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        Columns = columns;
        Rows = rows;
    }

    /// <summary>The kinds a column can have.</summary>
    public static IReadOnlyList<FieldKind> Kinds { get; } =
        [FieldKind.Text, FieldKind.Number, FieldKind.Date, FieldKind.Checkbox, FieldKind.Url];

    public static Sheet Empty { get; } = new([], []);

    public IReadOnlyList<SheetColumn> Columns { get; }

    /// <summary>The rows, each with <see cref="Columns"/>.Count cells.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

    /// <summary>Why <paramref name="name"/> cannot name a column (the one at <paramref name="column"/>, or a new one); null when it can.</summary>
    public string? NameError(string name, int? column = null)
    {
        var typed = name.Trim();
        if (typed.Length == 0)
        {
            return "Type a name";
        }

        return Columns.Where((other, index) => index != column && string.Equals(other.Name, typed, StringComparison.CurrentCultureIgnoreCase)).Any()
            ? $"A column is named “{typed}” already"
            : null;
    }

    /// <summary>A column added at the right, its cells empty.</summary>
    /// <exception cref="ArgumentException">A name in use or empty, or a kind a column cannot have.</exception>
    public Sheet WithColumn(string name, FieldKind kind)
    {
        EnsureName(name);
        EnsureKind(kind);
        return new([.. Columns, new SheetColumn(name.Trim(), kind)], Rows.Select(row => (IReadOnlyList<string>)[.. row, string.Empty]).ToList());
    }

    /// <exception cref="ArgumentException">A name in use or empty.</exception>
    public Sheet RenameColumn(int column, string name)
    {
        EnsureName(name, column);
        return new(Columns.Select((other, index) => index == column ? other with { Name = name.Trim() } : other).ToList(), Rows);
    }

    /// <summary>The column made to hold <paramref name="kind"/>: each value read as it, emptied when it does not fit.</summary>
    /// <exception cref="ArgumentException">A kind a column cannot have.</exception>
    public KindChange ChangeKind(int column, FieldKind kind, CultureInfo? culture = null)
    {
        EnsureKind(kind);
        var emptied = 0;
        var rows = Rows.Select(row =>
        {
            var cells = row.ToList();
            var value = cells[column];
            // One written as the vault writes this kind is kept: "1.5" is not read again as typed.
            if (value.Length > 0 && !FieldValue.IsValid(kind, value))
            {
                var input = FieldValue.Parse(kind, value, culture: culture);
                cells[column] = input.Value ?? string.Empty;
                emptied += input.IsValid ? 0 : 1;
            }

            return (IReadOnlyList<string>)cells;
        }).ToList();
        var columns = Columns.Select((other, index) => index == column ? other with { Kind = kind } : other).ToList();
        return new KindChange(new Sheet(columns, rows), emptied);
    }

    public Sheet WithoutColumn(int column) =>
        new(Without(Columns, column), Rows.Select(row => (IReadOnlyList<string>)Without(row, column)).ToList());

    /// <summary>The column swapped with its neighbour, <paramref name="step"/> to the right; unchanged at an edge.</summary>
    public Sheet MoveColumn(int column, int step) =>
        CanMove(column, step, Columns.Count)
            ? new(Swapped(Columns, column, column + step), Rows.Select(row => (IReadOnlyList<string>)Swapped(row, column, column + step)).ToList())
            : this;

    /// <summary>An empty row added at the end.</summary>
    public Sheet WithRow() => new(Columns, [.. Rows, Enumerable.Repeat(string.Empty, Columns.Count).ToList()]);

    public Sheet WithoutRow(int row) => new(Columns, Without(Rows, row));

    /// <summary>The row swapped with its neighbour, <paramref name="step"/> down; unchanged at an edge.</summary>
    public Sheet MoveRow(int row, int step) => CanMove(row, step, Rows.Count) ? new(Columns, Swapped(Rows, row, row + step)) : this;

    /// <summary>
    /// What a cell of a web address column opens; null for another column, an empty cell, or a value
    /// that is not an address as the vault writes one (a local file, say).
    /// </summary>
    public Uri? LinkAt(int row, int column) =>
        Columns[column].Kind == FieldKind.Url && FieldValue.IsValid(FieldKind.Url, Rows[row][column])
            ? FieldValue.LinkOf(FieldKind.Url, Rows[row][column])
            : null;

    /// <summary>The sheet with <paramref name="typed"/> in a cell, read as its column's kind; blank empties it.</summary>
    public CellInput SetCell(int row, int column, string typed)
    {
        var value = string.Empty;
        if (!string.IsNullOrWhiteSpace(typed))
        {
            var input = FieldValue.Parse(Columns[column].Kind, typed);
            if (!input.IsValid)
            {
                return new CellInput(null, input.Error);
            }

            value = input.Value!;
        }

        var rows = Rows.ToList();
        var cells = rows[row].ToList();
        cells[column] = value;
        rows[row] = cells;
        return new CellInput(new Sheet(Columns, rows), null);
    }

    // Columns and rows added at once (an import), the rows there before filled with empty cells.
    internal Sheet Extended(IReadOnlyList<SheetColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        var empty = Enumerable.Repeat(string.Empty, columns.Count).ToList();
        return columns.Count == 0 && rows.Count == 0
            ? this
            : new([.. Columns, .. columns], [.. Rows.Select(row => (IReadOnlyList<string>)[.. row, .. empty]), .. rows]);
    }

    public string ToJson() => JsonSerializer.Serialize(
        new Data(Columns.Select(column => new ColumnData(column.Name, FieldKinds.NameOf(column.Kind))).ToList(), Rows),
        Options);

    /// <summary>The sheet of a version's content; null when this version cannot read it (not a sheet, or a column of a kind it does not know).</summary>
    public static Sheet? Parse(string json)
    {
        Data? data;
        try
        {
            data = JsonSerializer.Deserialize<Data>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }

        if (data is not { Columns: { } columns, Rows: { } rows })
        {
            return null;
        }

        var parsed = new List<SheetColumn>();
        foreach (var column in columns)
        {
            if (column is not { Name: { } name } || Kinds.Where(kind => FieldKinds.NameOf(kind) == column.Kind).ToList() is not [var found])
            {
                return null;
            }

            parsed.Add(new SheetColumn(name, found));
        }

        return rows.All(row => row is not null && row.Count == parsed.Count && row.All(cell => cell is not null))
            ? new Sheet(parsed, rows)
            : null;
    }

    private static void EnsureKind(FieldKind kind)
    {
        if (!Kinds.Contains(kind))
        {
            throw new ArgumentException($"A column cannot hold a {FieldKinds.NameOf(kind)}", nameof(kind));
        }
    }

    private void EnsureName(string name, int? column = null)
    {
        if (NameError(name, column) is { } error)
        {
            throw new ArgumentException(error, nameof(name));
        }
    }

    private static bool CanMove(int index, int step, int count) => index + step >= 0 && index + step < count;

    private static List<T> Without<T>(IReadOnlyList<T> items, int index)
    {
        var result = items.ToList();
        result.RemoveAt(index);
        return result;
    }

    private static List<T> Swapped<T>(IReadOnlyList<T> items, int first, int second)
    {
        var result = items.ToList();
        (result[first], result[second]) = (result[second], result[first]);
        return result;
    }

    private sealed record Data(List<ColumnData>? Columns, IReadOnlyList<IReadOnlyList<string>>? Rows);

    private sealed record ColumnData(string? Name, string? Kind);
}
