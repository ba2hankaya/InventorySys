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
        Assert.True(IsGridEmpty(player.Inventory));
    }

    [Fact]
    public void PlayerInitialization()
    {
        var player = new Player();
        Assert.NotNull(player);
        Assert.NotNull(player.Stash);
        Assert.NotNull(player.Inventory);
    }

    [Fact]
    public void PlayerStatsInitialization()
    {
        var player = new Player();
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            Assert.Equal(0f, player.Stats[stat]);
        }
    }
    [Fact]
    public void PlayerStatsChange()
    {
        var player = new Player();
        player.ChangeStatTo(StatType.HP_FLAT, 100f);
        Assert.Equal(100f, player.Stats[StatType.HP_FLAT]);
        player.ChangeStatBy(StatType.HP_FLAT, -10f);
        Assert.Equal(90f, player.Stats[StatType.HP_FLAT]);
        player.ResetStats();
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            Assert.Equal(0f, player.Stats[stat]);
        }
    }
    [Fact]
    public void MoveItemToStash()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Inventory.Insert(item, 0, 0, out _);
        Assert.True(IsItemInGrid(player.Inventory, item));
        Assert.False(player.Stash.Contains(item));
        bool moved = player.Inventory.MoveItemToStash(item, player.Stash);
        Assert.True(moved);
        Assert.False(IsItemInGrid(player.Inventory, item));
        Assert.True(player.Stash.Contains(item));
    }

    [Fact]
    public void MoveItemFromStashToInventory()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Stash.Add(item);
        Assert.True(player.Stash.Contains(item));
        Assert.False(IsItemInGrid(player.Inventory, item));
        bool moved = player.Stash.SendItemToInventory(item, player.Inventory);
        Assert.True(moved);
        Assert.False(player.Stash.Contains(item));
        Assert.True(IsItemInGrid(player.Inventory, item));
    }

    [Fact]
    public void MoveItemToStashAndBack()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Inventory.Insert(item, 0, 0, out _);
        Assert.True(IsItemInGrid(player.Inventory, item));
        Assert.False(player.Stash.Contains(item));
        bool movedToStash = player.Inventory.MoveItemToStash(item, player.Stash);
        Assert.True(movedToStash);
        Assert.False(IsItemInGrid(player.Inventory, item));
        Assert.True(player.Stash.Contains(item));
        bool movedBackToInventory = player.Stash.SendItemToInventory(item, player.Inventory);
        Assert.True(movedBackToInventory);
        Assert.False(player.Stash.Contains(item));
        Assert.True(IsItemInGrid(player.Inventory, item));
    }

    [Fact]
    public void ItemInInventoryAffectsPlayerStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));
        player.Inventory.RemoveItem(item);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void ItemInStashDoesNotAffectPlayerStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Stash.Add(item);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void MoveItemToStashRemovesStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));
        player.Inventory.MoveItemToStash(item, player.Stash);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void MoveItemFromStashToInventoryAddsStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Stash.Add(item);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
        player.Stash.SendItemToInventory(item, player.Inventory);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));
    }

    [Fact]
    public void MoveItemToStashAndBackMaintainsStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.SingleCell];
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));
        player.Inventory.MoveItemToStash(item, player.Stash);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
        player.Stash.SendItemToInventory(item, player.Inventory);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));
    }

    [Fact]
    public void GemCannotBeInsertedIntoInventory()
    {
        var player = new Player();
        var Items = createTestItems();
        var gemItem = Items[TestItemType.CritGem];
        int insertResult = player.Inventory.Insert(gemItem, 0, 0, out _);
        Assert.Equal(-1, insertResult);
        Assert.False(IsItemInGrid(player.Inventory, gemItem));
    }

    [Fact]
    public void ItemWithGemReflectsAllStatsInPlayer()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.Tetris];
        item.SocketGem(Items[TestItemType.CritGem]);
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
    }

    [Fact]
    public void ItemWithGemMovedToStashRemovesStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.Tetris];
        item.SocketGem(Items[TestItemType.CritGem]);
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
        player.Inventory.MoveItemToStash(item, player.Stash);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f), (StatType.CRIT_CHANCE_FLAT, 0f));
    }

    [Fact]
    public void ItemWithGemMovedFromStashAddsStats()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.Tetris];
        item.SocketGem(Items[TestItemType.CritGem]);
        player.Stash.Add(item);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f), (StatType.CRIT_CHANCE_FLAT, 0f));
        player.Stash.SendItemToInventory(item, player.Inventory);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
    }

    [Fact]
    public void ItemWithMultipleGemsAffectsPlayerStatsCorrectly()
    {
        var player = new Player();
        var Items = createTestItems();
        var item = Items[TestItemType.WeirdShape];
        item.SocketGem(Items[TestItemType.HealthGem]);
        item.SocketGem(Items[TestItemType.AttackGem]);
        player.Inventory.Insert(item, 0, 0, out _);
        AssertPlayerStats(player, (StatType.HP_FLAT, 55f), (StatType.ATK_FLAT, 5f));
        player.Inventory.MoveItemToStash(item, player.Stash);
        AssertPlayerStats(player, (StatType.HP_FLAT, 0f), (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void SocketingAndRemovingGemUpdatesItemAndPlayerStatsWhenEquipped()
    {
        var player = new Player();
        var items = createTestItems();
        var item = items[TestItemType.Tetris];
        var gem = items[TestItemType.CritGem];

        player.Inventory.Insert(item, 0, 0, out _);
        AssertItemStats(item, (StatType.ATK_FLAT, 30f));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f));

        item.SocketGem(gem);
        AssertItemStats(item, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));

        item.RemoveSocketedGem(gem);
        AssertItemStats(item, (StatType.ATK_FLAT, 30f));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 30f));
    }

    [Fact]
    public void TrySendItemToFullInventoryFromStash()
    {
        var player = new Player();
        var Items = createTestItems();
        var item1 = Items[TestItemType.WeirdShape];
        var item2 = Items[TestItemType.WeirdShape2];
        player.Inventory.Insert(item1, 0, 1, out _);
        Assert.True(MatchesLayout(player.Inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1, 0 },
            new List<int> { 1, 1, 1, 0, 0 },
            new List<int> { 1, 0, 0, 1, 0 },
            new List<int> { 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, Items[TestItemType.WeirdShape] }
        }));
        Assert.True(IsItemInGrid(player.Inventory, item1));

        player.Stash.Add(item2);
        bool moved = player.Stash.SendItemToInventory(item2, player.Inventory);
        Assert.False(moved);
        Assert.True(player.Stash.Contains(item2));
        Assert.False(IsItemInGrid(player.Inventory, item2));
    }

}
