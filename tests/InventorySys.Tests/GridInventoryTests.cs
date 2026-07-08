namespace InventorySys.Tests;

public class GridInventoryTests
{
    private static void AssertPlayerStats(Player player, params (StatType StatType, float ExpectedValue)[] expectedStats)
    {
        foreach (var (statType, expectedValue) in expectedStats)
        {
            Assert.Equal(expectedValue, player.Stats[statType]);
        }
    }

    private static bool MatchesLayout(GridInventory inventory, IReadOnlyList<IReadOnlyList<int>> expectedLayout, IReadOnlyDictionary<int, ItemInstance> expectedItems)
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

        ItemDefinition doubleCellItem = new()
        {
            Id = "doubleCell",
            Name = "Double Cell Item",
            Description = "test description double",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] { { 1, 1 } },
            MaxGemSocketCount = 0
        };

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
            MaxGemSocketCount = 0
        };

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
            MaxGemSocketCount = 0
        };
        Dictionary<TestItemType, ItemInstance> ret = new();

        var weirdShapeInstance = new ItemInstance(weirdShape);
        var tetrisInstance = new ItemInstance(tetrisItem);
        var doubleCellInstance = new ItemInstance(doubleCellItem);
        var singleCellInstance = new ItemInstance(singleCellItem);

        ret[TestItemType.SingleCell] = singleCellInstance;
        ret[TestItemType.DoubleCell] = doubleCellInstance;
        ret[TestItemType.Tetris] = tetrisInstance;
        ret[TestItemType.WeirdShape] = weirdShapeInstance;

        return ret;
    }

    private enum TestItemType
    {
        SingleCell,
        DoubleCell,
        Tetris,
        WeirdShape
    }

    [Fact]
    public void PlaceSingleCellItem()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(3, 3);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.SingleCell], 1, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0 },
            new List<int> { 0, 1, 0 },
            new List<int> { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] }
        }));

    }
    [Fact]
    public void PlaceWeirdShapeItem()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));

    }
    [Fact]
    public void PlaceMultipleShapes()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 5);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 2, out displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));

        int secondResult = inventory.Insert(testItems[TestItemType.SingleCell], 2, 2, out displacedItem);
        Assert.Equal(0, secondResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 2, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] },
            { 2, testItems[TestItemType.SingleCell] }
        }));

        int thirdResult = inventory.Insert(testItems[TestItemType.DoubleCell], 1, 4, out displacedItem);
        Assert.Equal(0, thirdResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 2, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 3, 3, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] },
            { 2, testItems[TestItemType.SingleCell] },
            { 3, testItems[TestItemType.DoubleCell] }
        }));

        int fourthResult = inventory.Insert(testItems[TestItemType.Tetris], 0, 0, out displacedItem);
        Assert.Equal(0, fourthResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 4, 0, 0 },
            new List<int> { 4, 4, 4, 0 },
            new List<int> { 0, 1, 2, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 3, 3, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] },
            { 2, testItems[TestItemType.SingleCell] },
            { 3, testItems[TestItemType.DoubleCell] },
            { 4, testItems[TestItemType.Tetris] }
        }));
    }

    [Fact]
    public void RemoveItem()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));
        Assert.Null(displacedItem);
        ItemInstance? removedItem = inventory.RemoveItem(testItems[TestItemType.WeirdShape]);
        Assert.True(ReferenceEquals(removedItem, testItems[TestItemType.WeirdShape]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
        }));
    }
    [Fact]
    public void DisplaceItem()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));
        Assert.Null(displacedItem);

        int secondResult = inventory.Insert(testItems[TestItemType.SingleCell], 1, 1, out displacedItem);
        Assert.Equal(0, secondResult);

        Assert.NotNull(displacedItem);
        Assert.True(ReferenceEquals(displacedItem, testItems[TestItemType.WeirdShape]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] }
        }));
    }

    [Fact]
    public void TryPlaceItemOutOfBounds()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 1, 1, out displacedItem);

        Assert.Equal(-1, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
        }));
    }

    [Fact]
    public void DisplaceMultipleCoincidingCells()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));
        Assert.Null(displacedItem);

        int secondResult = inventory.Insert(testItems[TestItemType.Tetris], 0, 1, out displacedItem);
        Assert.Equal(0, secondResult);

        Assert.True(ReferenceEquals(displacedItem, testItems[TestItemType.WeirdShape]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 2, 0, 0 },
            new List<int> { 2, 2, 2, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 2, testItems[TestItemType.Tetris] }
        }));
    }

    [Fact]
    public void TryInsertOnMultipleItems()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));
        Assert.Null(displacedItem);

        int secondResult = inventory.Insert(testItems[TestItemType.SingleCell], 2, 1, out displacedItem);
        Assert.Equal(0, secondResult);

        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 2, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] },
            { 2, testItems[TestItemType.SingleCell] }
        }));

        int thirdResult = inventory.Insert(testItems[TestItemType.DoubleCell], 1, 1, out displacedItem);
        Assert.Equal(-1, thirdResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 2, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] },
            { 2, testItems[TestItemType.SingleCell] }
        }));
    }

    [Fact]
    public void DisplacementAndPlacement()
    {
        
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);
        ItemInstance? displacedItem = null;
        int result = inventory.Insert(testItems[TestItemType.WeirdShape], 0, 1, out displacedItem);

        Assert.Equal(0, result);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 1 },
            new List<int> { 1, 1, 1, 0 },
            new List<int> { 1, 0, 0, 1 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.WeirdShape] }
        }));
        Assert.Null(displacedItem);

        int secondResult = inventory.Insert(testItems[TestItemType.SingleCell], 1, 1, out displacedItem);
        Assert.Equal(0, secondResult);

        Assert.NotNull(displacedItem);
        Assert.True(ReferenceEquals(displacedItem, testItems[TestItemType.WeirdShape]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] }
        }));

        int thirdResult = inventory.Insert(testItems[TestItemType.Tetris], 1, 1, out displacedItem);
        Assert.Equal(0, thirdResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 2, 0 },
            new List<int> { 0, 2, 2, 2 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] },
            { 2, testItems[TestItemType.Tetris] }
        }));

        int fourthResult = inventory.Insert(testItems[TestItemType.DoubleCell], 0, 2, out displacedItem);
        Assert.Equal(0, fourthResult);
        Assert.True(ReferenceEquals(displacedItem, testItems[TestItemType.Tetris]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 1, 0, 0 },
            new List<int> { 2, 2, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] },
            { 2, testItems[TestItemType.DoubleCell] }
        }));
    }
}