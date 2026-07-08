namespace InventorySys.Tests;

public class GemApplicationTests
{
    private Dictionary<TestItemType, ItemInstance> createTestItems()
    {
        ItemDefinition singleCellItem = new()
        {
            Id = "singleCell",
            Name = "Single Cell Item",
            Description = "test description",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        singleCellItem.BaseStats[StatType.ATK_FLAT] = 10f;

        ItemDefinition doubleCellItem = new()
        {
            Id = "doubleCell",
            Name = "Double Cell Item",
            Description = "test description double",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] { { 1, 1 } },
            MaxGemSocketCount = 0
        };
        doubleCellItem.BaseStats[StatType.ATK_FLAT] = 15f;
        doubleCellItem.BaseStats[StatType.CRIT_CHANCE_FLAT] = 1.5f;
        doubleCellItem.BaseStats[StatType.HP_FLAT] = 20f;

        ItemDefinition tetrisItem = new()
        {
            Id = "tetrisItem",
            Name = "Tetris Item",
            Description = "test description tetris",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] 
            { 
                {0, 1, 0},
                {1, 1, 1} 
            },
            MaxGemSocketCount = 5
        };
        tetrisItem.BaseStats[StatType.ATK_FLAT] = 30f;

        ItemDefinition weirdShape = new()
        {
            Id = "weirdItem",
            Name = "Weird Item",
            Description = "test description weird",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] 
            { 
                {0, 1, 0, 1},
                {1, 1, 1, 0},
                {1, 0, 0, 1} 
            },
            MaxGemSocketCount = 3
        };
        weirdShape.BaseStats[StatType.HP_FLAT] = 50f;

        ItemDefinition critGem = new()
        {
            Id = "critGem",
            Name = "Critical Gem",
            Description = "test description crit gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        critGem.BaseStats[StatType.CRIT_CHANCE_FLAT] = 5f;

        ItemDefinition attackGem = new()
        {
            Id = "attackGem",
            Name = "Attack Gem",
            Description = "test description attack gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        attackGem.BaseStats[StatType.ATK_FLAT] = 5;

        ItemDefinition healthGem = new()
        {
            Id = "healthGem",
            Name = "Health Gem",
            Description = "test description health gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        healthGem.BaseStats[StatType.HP_FLAT] = 5;

        Dictionary<TestItemType, ItemInstance> ret = new();

        var weirdShapeInstance = new ItemInstance(weirdShape);
        var tetrisInstance = new ItemInstance(tetrisItem);
        var doubleCellInstance = new ItemInstance(doubleCellItem);
        var singleCellInstance = new ItemInstance(singleCellItem);
        var critGemInstance = new ItemInstance(critGem);
        var attackGemInstance = new ItemInstance(attackGem);
        var healthGemInstance = new ItemInstance(healthGem);
        var healthGemInstance2 = new ItemInstance(healthGem);

        ret[TestItemType.SingleCell] = singleCellInstance;
        ret[TestItemType.DoubleCell] = doubleCellInstance;
        ret[TestItemType.Tetris] = tetrisInstance;
        ret[TestItemType.WeirdShape] = weirdShapeInstance;
        ret[TestItemType.CritGem] = critGemInstance;
        ret[TestItemType.AttackGem] = attackGemInstance;
        ret[TestItemType.HealthGem] = healthGemInstance;
        ret[TestItemType.HealthGem2] = healthGemInstance2;

        return ret;
    }

    private enum TestItemType
    {
        SingleCell,
        DoubleCell,
        Tetris,
        WeirdShape,
        CritGem,
        AttackGem,
        HealthGem,
        HealthGem2
    }

    private void AssertItemInGrid(GridInventory grid, ItemInstance expectedItem)
    {
        bool itemPresent = false;
        for (int y = 0; y < grid.ItemMatrix.Count; y++)
        {
            for (int x = 0; x < grid.ItemMatrix[y].Count; x++)
            {
                if (ReferenceEquals(grid.ItemMatrix[y][x], expectedItem))
                {
                    itemPresent = true;
                }
                else if(!ReferenceEquals(grid.ItemMatrix[y][x], ItemInstance.EMPTY_SLOT))
                {
                    Assert.Fail($"Unexpected item found in grid at position ({x}, {y}).");
                }
            }
        }
        Assert.True(itemPresent, $"Item not found in grid.");
    }

    private void AssertItemStats(ItemInstance item, params (StatType stat, float expectedValue)[] expectedStats)
    {
        var actualStats = item.GetStats();

        foreach (var (stat, expectedValue) in expectedStats)
        {
            Assert.True(actualStats.ContainsKey(stat), $"Stat {stat} not found in item stats.");
            Assert.Equal(expectedValue, actualStats[stat]);
        }
    }

    private void IsGridEmpty(GridInventory grid)
    {
        foreach (var row in grid.ItemMatrix)
        {
            foreach (var item in row)
            {
                Assert.True(ReferenceEquals(item, ItemInstance.EMPTY_SLOT), "Expected all slots to be empty.");
            }
        }
    }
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
        IsGridEmpty(gemApplyTable.GemSlot);

        AssertItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.Tetris]);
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
        IsGridEmpty(gemApplyTable.GemSlot);
        AssertItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.WeirdShape]);

        // Insert another gem and apply it.
        gemApplyTable.GemSlot.Insert(testItems[TestItemType.HealthGem2], 0, 0, out _);
        bool result2 = gemApplyTable.ApplyGem();
        Assert.True(result2);
        AssertItemStats(testItems[TestItemType.WeirdShape], (StatType.HP_FLAT, 55f), (StatType.ATK_FLAT, 5f));
        IsGridEmpty(gemApplyTable.GemSlot);

        AssertItemInGrid(gemApplyTable.ItemSlot, testItems[TestItemType.WeirdShape]);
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

        IsGridEmpty(gemApplyTable.ItemSlot);
        IsGridEmpty(gemApplyTable.GemSlot);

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

        IsGridEmpty(gemApplyTable.ItemSlot);
        IsGridEmpty(gemApplyTable.GemSlot);

        Assert.True(player.Stash.Contains(testItems[TestItemType.Tetris]), "Tetris item should be in the stash after closing the gem application table.");
        Assert.False(player.Stash.Contains(testItems[TestItemType.CritGem]), "Crit gem should not be in the stash after closing the gem application table.");

        ItemInstance? itemInStash = player.Stash.Items.FirstOrDefault(i => i.ItemDefinition.Id == "tetrisItem");
        Assert.NotNull(itemInStash);

        Assert.Contains(itemInStash.SocketedGems, gem => gem.ItemDefinition.Id == "critGem");
        AssertItemStats(itemInStash, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));

        Assert.True(player.Stash.Items.Count == 1, "There should be exactly one item in the stash after closing the gem application table.");
    }
}