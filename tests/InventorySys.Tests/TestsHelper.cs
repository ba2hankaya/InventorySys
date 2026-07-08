public static class TestsHelper
{
    public static Dictionary<TestItemType, ItemInstance> createTestItems()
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

    public enum TestItemType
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

    public static void AssertItemInGrid(GridInventory grid, ItemInstance expectedItem)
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

    public static void AssertItemStats(ItemInstance item, params (StatType stat, float expectedValue)[] expectedStats)
    {
        var actualStats = item.GetStats();

        foreach (var (stat, expectedValue) in expectedStats)
        {
            Assert.True(actualStats.ContainsKey(stat), $"Stat {stat} not found in item stats.");
            Assert.Equal(expectedValue, actualStats[stat]);
        }
    }

    public static void AssertGridEmpty(GridInventory grid)
    {
        foreach (var row in grid.ItemMatrix)
        {
            foreach (var item in row)
            {
                Assert.True(ReferenceEquals(item, ItemInstance.EMPTY_SLOT), "Expected all slots to be empty.");
            }
        }
    }
    public static void AssertPlayerStats(Player player, params (StatType StatType, float ExpectedValue)[] expectedStats)
    {
        foreach (var (statType, expectedValue) in expectedStats)
        {
            Assert.Equal(expectedValue, player.Stats[statType]);
        }
    }

    public static bool MatchesLayout(GridInventory inventory, IReadOnlyList<IReadOnlyList<int>> expectedLayout, IReadOnlyDictionary<int, ItemInstance> expectedItems)
    {
        if (expectedLayout.Count != inventory.ItemMatrix.Count)
        {
            return false;
        }

        for (int row = 0; row < expectedLayout.Count; row++)
        {
            if (expectedLayout[row].Count != inventory.ItemMatrix[row].Count)
            {
                return false;
            }

            for (int col = 0; col < expectedLayout[row].Count; col++)
            {
                int expectedToken = expectedLayout[row][col];
                ItemInstance actualItem = inventory.ItemMatrix[row][col];

                if (expectedToken == 0)
                {
                    if (!ReferenceEquals(actualItem, ItemInstance.EMPTY_SLOT))
                    {
                        return false;
                    }

                    continue;
                }

                if (!expectedItems.TryGetValue(expectedToken, out ItemInstance? expectedItem))
                {
                    return false;
                }

                if (!ReferenceEquals(actualItem, expectedItem))
                {
                    return false;
                }
            }
        }

        return true;
    }
}