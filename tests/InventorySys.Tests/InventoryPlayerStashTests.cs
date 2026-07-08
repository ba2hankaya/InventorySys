namespace InventorySys.Tests;
using static TestsHelper;
public class InventoryPlayerStashTests
{
    [Fact]
    public void StashInitialization()
    {
        var player = new Player();
        Assert.NotNull(player.Stash);
        Assert.Empty(player.Stash.Items);
    }

    [Fact]
    public void InventoryInitialization()
    {
        var player = new Player();
        Assert.NotNull(player.Inventory);
        AssertGridEmpty(player.Inventory);
    }
}
