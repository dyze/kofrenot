using System.Text.Json.Nodes;

namespace Kofrenot.Core.Tests.Sheets;

/// <summary>A sheet node among the rest of Core: its change (format 13), its content in the vault, and what nodes with content do.</summary>
public sealed class SheetNodeTests : IDisposable
{
    private static readonly DateTimeOffset Start = new(2026, 10, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly ManualClock _clock = new() { Now = Start.AddHours(1) };
    private readonly TempFolder _temp = new();
    private readonly VaultHeader _header;
    private readonly KeyRing _keys;
    private readonly Vault _vault;
    private readonly Node _trip = new(Guid.NewGuid(), TypeCatalog.Sheet.Id, "Trip", Start);
    private readonly Sheet _grid = Sheet.Empty.WithColumn("Item", FieldKind.Text).WithColumn("Amount", FieldKind.Number).WithRow();

    public SheetNodeTests()
    {
        (_header, _keys, _) = VaultFolder.Create(_temp.Sub("vault"), "secret", iterations: 10).Access;
        _vault = Vault.Open(_temp.Sub("vault"), _header, _keys);
        _vault.Append(new NodeAdded(Guid.NewGuid(), Start, _trip));
    }

    private KnowledgeGraph Graph => _vault.Graph;

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void ASheetVersion_HasTheDocumentedShape_ReadableByOlderFormats()
    {
        var codec = new ChangeCodec(new KeyedBox(_keys));
        var change = new SheetEdited(Guid.NewGuid(), Start, _trip.Id, [Guid.NewGuid()]);

        var read = Assert.IsType<SheetEdited>(codec.Decode(change.Id, codec.Encode(change)));
        var json = JsonNode.Parse(new KeyedBox(_keys).Open(SealKind.Change, codec.Encode(change), change.Id.ToByteArray()))!;

        Assert.Equal((change.Node, change.Replaces[0]), (read.Node, read.Replaces[0]));
        Assert.Equal((13, 10, 11, "editSheet"), ((int)json["format"]!, (int)json["oldestReader"]!, (int)json["oldestWriter"]!, (string)json["op"]!));
        Assert.Equal($"{{\"node\":\"{_trip.Id}\",\"replaces\":[\"{change.Replaces[0]}\"]}}", json["sheet"]!.ToJsonString());
    }

    [Fact]
    public void ASheet_IsSaved_AndReadAgainByAnotherApp()
    {
        var version = Save(_grid);

        var other = Vault.Open(_temp.Sub("vault"), _header, _keys);
        var state = new SheetPlanner(other.Graph).Load(_trip, other.ReadNote);

        Assert.Equal([version.Id], state.Versions.Select(saved => saved.Id));
        Assert.Equal(_grid.ToJson(), state.Sheet!.ToJson());
        Assert.True(other.HasContent(version));
        Assert.Equal([version.Id], other.ContentOf([_trip.Id]).Select(content => content.Id));
    }

    [Fact]
    public void ItsHistory_ListsEachGrid_AndOneIsRestored()
    {
        var first = Save(_grid);
        _clock.Advance(TimeSpan.FromMinutes(1));
        var second = Save(_grid.WithRow());
        var entry = Assert.Single(NodeHistory.Of(Graph, _trip), entry => entry.Id == first.Id);

        var plan = new RestorePlanner(Graph, _clock).Plan(_trip, entry)!;

        Assert.Equal((VersionKind.Sheet, "Grid"), (entry.Kind, entry.What));
        var restored = Assert.IsType<SheetEdited>(Assert.Single(plan.Changes));
        Assert.Equal([second.Id], restored.Replaces);
        Assert.Equal((first.Id, restored.Id), (plan.Contents[0].From.Id, plan.Contents[0].To.Id));
        _vault.WriteCopies(plan.Contents);
        _vault.Append(restored);
        Assert.Single(new SheetPlanner(Graph).Load(_trip, _vault.ReadNote).Sheet!.Rows);
    }

    [Fact]
    public void ACopy_HasTheGrid()
    {
        var folder = new Node(Guid.NewGuid(), TypeCatalog.Generic.Id, "Holidays", Start);
        _vault.Append(new NodeAdded(Guid.NewGuid(), Start, folder));
        var version = Save(_grid);

        var plan = new CopyPlanner(Graph, TypeCatalog.Contains.Id, _clock).Plan(_trip, folder, _vault.HasContent);

        var copy = Assert.Single(plan.Changes.OfType<SheetEdited>());
        Assert.NotEqual(_trip.Id, copy.Node);
        Assert.Equal((version.Id, copy.Id), (plan.Contents[0].From.Id, plan.Contents[0].To.Id));
    }

    [Fact]
    public void ASheet_IsATypeWithContent_WhoseGridIsHiddenByAnother()
    {
        Save(_grid);

        var plan = new TypeSetPlanner(Graph).Add(_trip, TypeCatalog.Note);
        var removal = new TypeSetPlanner(Graph).Remove(_trip, TypeCatalog.Sheet);

        Assert.True(TypeCatalog.Sheet.HasContent);
        Assert.Contains("grid is hidden", plan.Hidden);
        Assert.Contains("grid is hidden", removal.Hidden);
        Assert.Empty(NodeFields.Of(Graph, _trip.Id));
    }

    [Fact]
    public void ItIsPicturedAsASheet()
    {
        var visual = NodeVisual.Of(Graph, _trip);

        Assert.Equal(NodeIcon.Sheet, visual.Icon);
        Assert.Equal("sheet", IconPaths.NameOf(visual));
        Assert.NotEqual(IconPaths.PathOf(IconPaths.Fallback), IconPaths.PathOf("sheet"));
    }

    [Fact]
    public void ItsCard_SaysItsColumnsAndRows()
    {
        Assert.Equal(new TextCardBody("Empty sheet"), Card().Body);

        Save(_grid);
        Assert.Equal(new TextCardBody("Item · Amount\n1 row"), Card().Body);

        Save(_grid.WithRow());
        Assert.Equal(new TextCardBody("Item · Amount\n2 rows"), Card().Body);

        Assert.IsType<MissingCardBody>(NodeCard.Of(Graph, _trip, _ => null).Body);
        Assert.Equal(new TextCardBody("Made by a newer kofrenot"), NodeCard.Of(Graph, _trip, _ => "?").Body);
    }

    private NodeCard Card() => NodeCard.Of(Graph, _trip, _vault.ReadNote);

    private SheetEdited Save(Sheet sheet)
    {
        var planner = new SheetPlanner(Graph, _clock);
        var version = planner.Save(_trip, sheet, planner.Load(_trip, _vault.ReadNote))!;
        _vault.Save(version, sheet);
        return version;
    }
}
