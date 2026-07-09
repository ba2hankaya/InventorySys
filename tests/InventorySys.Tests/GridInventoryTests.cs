namespace InventorySys.Tests;
using static TestsHelper;
public class GridInventoryTests
{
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
    public void RotateClockwiseSingleItemUsesRotatedShapeInInventory()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(3, 3);
        ItemInstance? displacedItem = null;

        testItems[TestItemType.Tetris].RotateClockwise();

        int result = inventory.Insert(testItems[TestItemType.Tetris], 0, 0, out displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 1, 0, 0 },
            new List<int> { 1, 1, 0 },
            new List<int> { 1, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.Tetris] }
        }));
    }

    [Fact]
    public void RotateClockwiseMultipleItemsDisplaceOnCollision()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 3);
        ItemInstance? displacedItem = null;

        ItemInstance firstItem = testItems[TestItemType.DoubleCell];
        firstItem.RotateClockwise();
        int firstResult = inventory.Insert(firstItem, 0, 0, out displacedItem);

        Assert.Equal(0, firstResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 1, 0, 0, 0 },
            new List<int> { 1, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, firstItem }
        }));

        ItemInstance secondItem = testItems[TestItemType.Tetris];
        secondItem.RotateClockwise();
        int secondResult = inventory.Insert(secondItem, 0, 0, out displacedItem);

        Assert.Equal(0, secondResult);
        Assert.NotNull(displacedItem);
        Assert.True(ReferenceEquals(displacedItem, firstItem));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 2, 0, 0, 0 },
            new List<int> { 2, 2, 0, 0 },
            new List<int> { 2, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 2, secondItem }
        }));
    }

    [Fact]
    public void RotateClockwiseMultipleTimesStillDisplacesOnCollision()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 2);
        ItemInstance? displacedItem = null;

        ItemInstance firstItem = testItems[TestItemType.DoubleCell];
        firstItem.RotateClockwise();
        firstItem.RotateClockwise();
        firstItem.RotateClockwise();
        int firstResult = inventory.Insert(firstItem, 0, 0, out displacedItem);

        Assert.Equal(0, firstResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 1, 0, 0, 0 },
            new List<int> { 1, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, firstItem }
        }));

        ItemInstance secondItem = testItems[TestItemType.Tetris];
        secondItem.RotateClockwise();
        secondItem.RotateClockwise();
        int secondResult = inventory.Insert(secondItem, 0, 0, out displacedItem);

        Assert.Equal(0, secondResult);
        Assert.NotNull(displacedItem);
        Assert.True(ReferenceEquals(displacedItem, firstItem));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 2, 2, 2, 0 },
            new List<int> { 0, 2, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 2, secondItem }
        }));
    }

    [Fact]
    public void RotatedItemsPlacedSideBySideDoNotCollide()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(6, 3);
        ItemInstance? displacedItem = null;

        ItemInstance firstItem = testItems[TestItemType.DoubleCell];
        firstItem.RotateClockwise();
        int firstResult = inventory.Insert(firstItem, 2, 1, out displacedItem);

        Assert.Equal(0, firstResult);
        Assert.Null(displacedItem);

        ItemInstance secondItem = testItems[TestItemType.Tetris];
        secondItem.RotateClockwise();
        secondItem.RotateClockwise();
        int secondResult = inventory.Insert(secondItem, 2, 0, out displacedItem);

        Assert.Equal(0, secondResult);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 2, 2, 2, 0 },
            new List<int> { 0, 0, 1, 2, 0, 0 },
            new List<int> { 0, 0, 1, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, firstItem },
            { 2, secondItem }
        }));
    }

    [Fact]
    public void AddColumnOnEmptyInventoryKeepsEmptyLayout()
    {
        GridInventory inventory = new(2, 2);

        inventory.AddColumn();

        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0 },
            new List<int> { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance>()));
        Assert.Equal(3, inventory.SizeX);
        Assert.Equal(2, inventory.SizeY);
    }

    [Fact]
    public void AddRowOnEmptyInventoryKeepsEmptyLayout()
    {
        GridInventory inventory = new(2, 2);

        inventory.AddRow();

        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0 },
            new List<int> { 0, 0 },
            new List<int> { 0, 0 }
        }, new Dictionary<int, ItemInstance>()));
        Assert.Equal(2, inventory.SizeX);
        Assert.Equal(3, inventory.SizeY);
    }

    [Fact]
    public void AddColumnAllowsPlacingItemInNewColumn()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(2, 2);
        inventory.AddColumn();

        int result = inventory.Insert(testItems[TestItemType.SingleCell], 2, 0, out ItemInstance? displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 1 },
            new List<int> { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] }
        }));
    }

    [Fact]
    public void AddRowAllowsPlacingItemInNewRow()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(2, 2);
        inventory.AddRow();

        int result = inventory.Insert(testItems[TestItemType.SingleCell], 0, 2, out ItemInstance? displacedItem);

        Assert.Equal(0, result);
        Assert.Null(displacedItem);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0 },
            new List<int> { 0, 0 },
            new List<int> { 1, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, testItems[TestItemType.SingleCell] }
        }));
    }

    [Fact]
    public void RemoveItemAtRemovesItemAtCoordinates()
    {
        Dictionary<TestItemType, ItemInstance> testItems = createTestItems();
        GridInventory inventory = new(4, 4);

        inventory.Insert(testItems[TestItemType.SingleCell], 1, 1, out _);
        ItemInstance? removedItem = inventory.RemoveItemAt(1, 1);

        Assert.True(ReferenceEquals(removedItem, testItems[TestItemType.SingleCell]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance>()));
    }

    [Fact]
    public void RemoveItemAtReturnsNullForEmptyOrOutOfBoundsCoordinates()
    {
        GridInventory inventory = new(2, 2);

        Assert.Null(inventory.RemoveItemAt(0, 0));
        Assert.Null(inventory.RemoveItemAt(-1, 0));
        Assert.Null(inventory.RemoveItemAt(0, 2));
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