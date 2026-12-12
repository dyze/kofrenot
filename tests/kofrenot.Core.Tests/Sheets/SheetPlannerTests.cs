namespace Kofrenot.Core.Tests.Sheets;

public sealed class SheetPlannerTests
{
    private readonly ManualClock _clock = new();
    private readonly KnowledgeGraph _graph = new();
    private readonly Dictionary<Guid, string> _contents = [];
    private readonly SheetPlanner _planner;
    private readonly Node _trip;

    public SheetPlannerTests()
    {
        _planner = new SheetPlanner(_graph, _clock);
        _trip = new Node(Guid.NewGuid(), TypeCatalog.Sheet.Id, "Trip", _clock.Now);
        _graph.Add(_trip);
    }

    [Fact]
    public void ASheetNeverSaved_IsEmpty_AndTheSameGridHasNothingToSave()
    {
        var state = Load();

        Assert.Empty(state.Sheet!.Columns);
        Assert.Empty(state.Versions);
        Assert.Empty(state.Conflict);
        Assert.False(state.IsUnreadable);
        Assert.Null(_planner.Save(_trip, Sheet.Empty, state));
    }

    [Fact]
    public void ASave_ReplacesTheVersionsLoaded()
    {
        var first = Save(Columns("Item"), Load());

        Assert.Equal((_trip.Id, _clock.Now), (first.Node, first.At));
        Assert.Empty(first.Replaces);

        var second = Save(Columns("What"), Load());

        Assert.Equal([first.Id], second.Replaces);
        Assert.Equal("What", Load().Sheet!.Columns[0].Name);
        Assert.Null(_planner.Save(_trip, Columns("What"), Load()));
    }

    [Fact]
    public void TwoSavesFromTheSameVersion_MakeAConflict_ThatKeepingOneResolves()
    {
        var loaded = Load();
        var mine = Save(Columns("Mine"), loaded);
        _clock.Advance(TimeSpan.FromMinutes(1));
        var theirs = Save(Columns("Theirs"), loaded);

        var conflict = Load();

        Assert.Equal([mine, theirs], conflict.Versions);
        Assert.Equal(["Mine", "Theirs"], conflict.Conflict.Select(version => version.Sheet!.Columns[0].Name));

        var kept = Save(conflict.Conflict[0].Sheet!, conflict);

        Assert.Equal([mine.Id, theirs.Id], kept.Replaces);
        Assert.Empty(Load().Conflict);
        Assert.Equal("Mine", Load().Sheet!.Columns[0].Name);
    }

    [Fact]
    public void AVersionNotSyncedYet_CannotBeSaved()
    {
        _graph.Apply(new SheetEdited(Guid.NewGuid(), _clock.Now, _trip.Id, []));
        _graph.Apply(new SheetEdited(Guid.NewGuid(), _clock.Now, _trip.Id, []));

        var state = Load();

        Assert.Null(state.Sheet);
        Assert.False(state.IsUnreadable);
        Assert.All(state.Conflict, version => Assert.Null(version.Sheet));
        Assert.Throws<InvalidOperationException>(() => _planner.Save(_trip, Sheet.Empty, state));
    }

    [Fact]
    public void AGridThisVersionCannotRead_IsSaidSo()
    {
        var version = new SheetEdited(Guid.NewGuid(), _clock.Now, _trip.Id, []);
        _graph.Apply(version);
        _contents[version.Id] = """{"columns":[{"name":"A","kind":"formula"}],"rows":[]}""";

        var state = Load();

        Assert.Null(state.Sheet);
        Assert.True(state.IsUnreadable);
    }

    private static Sheet Columns(string name) => Sheet.Empty.WithColumn(name, FieldKind.Text);

    private SheetState Load() => _planner.Load(_trip, _contents.GetValueOrDefault);

    private SheetEdited Save(Sheet sheet, SheetState loaded)
    {
        var version = _planner.Save(_trip, sheet, loaded)!;
        _contents[version.Id] = sheet.ToJson();
        _graph.Apply(version);
        return version;
    }
}
