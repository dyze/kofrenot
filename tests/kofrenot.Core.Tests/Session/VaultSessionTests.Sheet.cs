namespace Kofrenot.Core.Tests.Session;

public sealed partial class VaultSessionTests
{
    [Fact]
    public async Task ASheet_IsSaved_ItsConflictResolved_AndAnOldGridRestored()
    {
        _device.CreateFolderVault();
        var node = AddNode("Trip", TypeCatalog.Sheet.Id);
        var columns = Sheet.Empty.WithColumn("Item", FieldKind.Text);
        var first = new SheetEdited(Guid.NewGuid(), Start, node.Id, []);
        var other = new SheetEdited(Guid.NewGuid(), Start.AddMinutes(1), node.Id, []);
        var graph = _device.Vault.Graph;

        Assert.True(Session.SaveSheet(Ask, first, columns));
        Assert.True(Session.SaveSheet(Ask, other, columns.WithRow()));
        Assert.True(Session.SaveSheet(Ask, new SheetEdited(Guid.NewGuid(), Start.AddMinutes(2), node.Id, [first.Id, other.Id]), columns));
        var entry = Assert.Single(NodeHistory.Of(graph, node), entry => entry.Id == other.Id);
        Assert.True(await Session.Restore(Ask, new RestorePlanner(graph).Plan(node, entry)!));

        Assert.Single(new SheetPlanner(graph).Load(node, _device.Vault.ReadNote).Sheet!.Rows);
        Assert.Contains(_device.Log.Entries, log => log.Message == "Sheet saved (a conflict of 2 versions resolved)");
        Assert.Contains(_device.Log.Entries, log => log.Message == "Version restored (Sheet)");
    }

    [Fact]
    public void WithoutAVault_NoSheetIsSaved() =>
        Assert.False(Session.SaveSheet(Ask, new SheetEdited(Guid.NewGuid(), Start, Guid.NewGuid(), []), Sheet.Empty));

    [Fact]
    public void ASheetThatCannotBeWritten_IsTold()
    {
        _device.CreateFolderVault();
        var version = new SheetEdited(Guid.NewGuid(), Start, AddNode("Trip", TypeCatalog.Sheet.Id).Id, []);
        Assert.True(Session.SaveSheet(Ask, version, Sheet.Empty));

        // The same version again: its file is there, and files are only added.
        Assert.False(Session.SaveSheet(Ask, version, Sheet.Empty));
        Assert.Contains(_device.Log.Entries, log => log.Message.StartsWith("Cannot write to the vault"));
    }
}
