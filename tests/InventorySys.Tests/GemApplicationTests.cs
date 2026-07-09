namespace InventorySys.Tests;
using static TestsHelper;
public class GemApplicationTests
{
    [Fact]
    public void ItemCanBeDisplaced()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int insertResult = gemApplyTable.ItemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        Assert.Equal(0, insertResult);

        int secondInsertResult = gemApplyTable.ItemSlot.Insert(testItems[TestItemType.DoubleCell], 0, 0, out ItemInstance? displacedItem);
        Assert.Equal(0, secondInsertResult);

        Assert.NotNull(displacedItem);
        Assert.Equal(testItems[TestItemType.SingleCell], displacedItem);
    }

    [Fact]
    public void TwoItemsCannotBeInsertedToItemGrid()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int firstInsertResult = gemApplyTable.ItemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        Assert.Equal(0, firstInsertResult);

        int secondInsertResult = gemApplyTable.ItemSlot.Insert(testItems[TestItemType.DoubleCell], 1, 0, out _);
        Assert.Equal(-1, secondInsertResult);
    }
    [Fact]
    public void GemCannotBeInsertedToItemGrid()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int insertResult = gemApplyTable.ItemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        Assert.Equal(-1, insertResult);
    }

    [Fact]
    public void GemCanBeDisplaced()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int firstInsertResult = gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        Assert.Equal(0, firstInsertResult);

        int secondInsertResult = gemApplyTable.GemSlot.Insert(testItems[TestItemType.AttackGem], 0, 0, out ItemInstance? displacedItem);
        Assert.Equal(0, secondInsertResult);
        Assert.NotNull(displacedItem);
        Assert.Equal(testItems[TestItemType.CritGem], displacedItem);
    }

    [Fact]
    public void TwoGemsCannotBeInsertedToGemGrid()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int firstInsertResult = gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        Assert.Equal(0, firstInsertResult);

        int secondInsertResult = gemApplyTable.GemSlot.Insert(testItems[TestItemType.AttackGem], 1, 0, out _);
        Assert.Equal(-1, secondInsertResult);
    }
    [Fact]
    public void ItemCannotBeInsertedToGemGrid()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        int insertResult = gemApplyTable.GemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        Assert.Equal(-1, insertResult);
    }

    [Fact]
    public void TestGemApplicationWithNoItem()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        // Place a crit gem in the gem slot without placing any item in the item slot.
        gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.CritGem], (StatType.CRIT_CHANCE_FLAT, 5f));

        // Attempt to apply the gem. This should fail because there is no item to apply it to.
        bool result = gemApplyTable.ApplyGem();
        Assert.False(result);
        AssertItemStats(testItems[TestItemType.CritGem], (StatType.CRIT_CHANCE_FLAT, 5f));
    }

    [Fact]
    public void TestGemApplicationWithNoGem()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        // Place a single cell item in the item slot without placing any gem in the gem slot.
        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.SingleCell], (StatType.ATK_FLAT, 10f));

        // Attempt to apply the gem. This should fail because there is no gem to apply to the item.
        bool result = gemApplyTable.ApplyGem();
        Assert.False(result);
        AssertItemStats(testItems[TestItemType.SingleCell], (StatType.ATK_FLAT, 10f));
    }

    [Fact]
    public void TestGemApplicationWithNoSlotOnItem()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        // Place a single cell item in the item slot and a crit gem in the gem slot.
        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.SingleCell], (StatType.ATK_FLAT, 10f));

        gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.CritGem], (StatType.CRIT_CHANCE_FLAT, 5f));

        // Attempt to apply the gem to the item. This should fail because the item has no available gem slots.
        bool result = gemApplyTable.ApplyGem();
        Assert.False(result);
        AssertItemStats(testItems[TestItemType.SingleCell], (StatType.ATK_FLAT, 10f));
        AssertItemStats(testItems[TestItemType.CritGem], (StatType.CRIT_CHANCE_FLAT, 5f));
    }

    [Fact]
    public void TestSingleGemApplication()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.Tetris], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.Tetris], (StatType.ATK_FLAT, 30f));

        gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.CritGem], (StatType.CRIT_CHANCE_FLAT, 5f));

        bool result = gemApplyTable.ApplyGem();
        Assert.True(result);

        AssertItemStats(testItems[TestItemType.Tetris], (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
        Assert.True(IsGridEmpty(gemApplyTable.GemSlot));

        Assert.True(IsItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.Tetris]));
    }

    [Fact]
    public void TestMultipleGemApplication()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.WeirdShape], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.WeirdShape], (StatType.HP_FLAT, 50f));

        gemApplyTable.GemSlot.Insert(testItems[TestItemType.AttackGem], 0, 0, out _);
        AssertItemStats(testItems[TestItemType.AttackGem], (StatType.ATK_FLAT, 5f));

        bool result1 = gemApplyTable.ApplyGem();
        Assert.True(result1);
        AssertItemStats(testItems[TestItemType.WeirdShape], (StatType.HP_FLAT, 50f), (StatType.ATK_FLAT, 5f));
        Assert.True(IsGridEmpty(gemApplyTable.GemSlot));
        Assert.True(IsItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.WeirdShape]));

        // Insert another gem and apply it.
        gemApplyTable.GemSlot.Insert(testItems[TestItemType.HealthGem2], 0, 0, out _);
        bool result2 = gemApplyTable.ApplyGem();
        Assert.True(result2);
        AssertItemStats(testItems[TestItemType.WeirdShape], (StatType.HP_FLAT, 55f), (StatType.ATK_FLAT, 5f));
        Assert.True(IsGridEmpty(gemApplyTable.GemSlot));

        Assert.True(IsItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.WeirdShape]));
    }

    [Fact]
    public void CloseWorksCorrectlyBeforeApplication()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.SingleCell], 0, 0, out _);
        gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);

        gemApplyTable.Close();

        Assert.True(IsGridEmpty(gemApplyTable.ItemSlot));
        Assert.True(IsGridEmpty(gemApplyTable.GemSlot));

        ItemInstance? itemInStash = player.Stash.Items.FirstOrDefault(i => i.ItemDefinition.Id == "singleCell");
        Assert.NotNull(itemInStash);
        AssertItemStats(itemInStash, (StatType.ATK_FLAT, 10f));

        ItemInstance? gemInStash = player.Stash.Items.FirstOrDefault(i => i.ItemDefinition.Id == "critGem");
        Assert.NotNull(gemInStash);
        AssertItemStats(gemInStash, (StatType.CRIT_CHANCE_FLAT, 5f));

        Assert.True(player.Stash.Items.Count == 2, "There should be exactly two items in the stash after closing the gem application table.");
    }

    [Fact]
    public void CloseWorksCorrectlyAfterApplication()
    {
        var player = new Player();
        GemApplyTable gemApplyTable = new GemApplyTable(player, 5, 5, 2, 2);

        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();

        gemApplyTable.ItemSlot.Insert(testItems[TestItemType.Tetris], 0, 0, out _);
        gemApplyTable.GemSlot.Insert(testItems[TestItemType.CritGem], 0, 0, out _);

        bool result = gemApplyTable.ApplyGem();
        Assert.True(result);

        gemApplyTable.Close();

        Assert.True(IsGridEmpty(gemApplyTable.ItemSlot));
        Assert.True(IsGridEmpty(gemApplyTable.GemSlot));

        Assert.True(player.Stash.Contains(testItems[TestItemType.Tetris]), "Tetris item should be in the stash after closing the gem application table.");
        Assert.False(player.Stash.Contains(testItems[TestItemType.CritGem]), "Crit gem should not be in the stash after closing the gem application table.");

        ItemInstance? itemInStash = player.Stash.Items.FirstOrDefault(i => i.ItemDefinition.Id == "tetrisItem");
        Assert.NotNull(itemInStash);

        Assert.Contains(itemInStash.SocketedGems, gem => gem.ItemDefinition.Id == "critGem");
        AssertItemStats(itemInStash, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));

        Assert.True(player.Stash.Items.Count == 1, "There should be exactly one item in the stash after closing the gem application table.");
    }

    [Fact]
    public void SocketingAndRemovingGemUpdatesItemStats()
    {
        var player = new Player();
        var testItems = createTestItems();
        var item = testItems[TestItemType.Tetris];
        var gem = testItems[TestItemType.CritGem];

        AssertItemStats(item, (StatType.ATK_FLAT, 30f));

        item.SocketGem(gem);
        Assert.Contains(item.SocketedGems, socketedGem => ReferenceEquals(socketedGem, gem));
        AssertItemStats(item, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));

        item.RemoveSocketedGem(gem);
        Assert.Empty(item.SocketedGems);
        AssertItemStats(item, (StatType.ATK_FLAT, 30f));
    }
}