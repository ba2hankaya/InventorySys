namespace InventorySys.Tests;
using static TestsHelper;

public class CursorTests
{
    [Fact]
    public void CursorCanPickUpItemFromInventoryAtCoordinates()
    {
        var items = createTestItems();
        var inventory = new GridInventory(3, 3);
        var cursor = new CursorHolder();

        inventory.Insert(items[TestItemType.SingleCell], 1, 1, out _);

        bool result = cursor.Click(inventory, 1, 1);

        Assert.True(result);
        Assert.True(cursor.HasItem());
        Assert.True(ReferenceEquals(cursor.CurrentItem, items[TestItemType.SingleCell]));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0 },
            new List<int> { 0, 0, 0 },
            new List<int> { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance>()));
    }

    [Fact]
    public void CursorCanPlaceHeldItemIntoInventoryAndReturnDisplacedItem()
    {
        var items = createTestItems();
        var inventory = new GridInventory(3, 3);
        var cursor = new CursorHolder();

        inventory.Insert(items[TestItemType.SingleCell], 0, 0, out _);
        Assert.True(cursor.Click(inventory, 0, 0));
        Assert.True(cursor.HasItem());

        bool placeResult = cursor.Click(inventory, 1, 1);

        Assert.True(placeResult);
        Assert.True(ReferenceEquals(cursor.CurrentItem, null));
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0 },
            new List<int> { 0, 1, 0 },
            new List<int> { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            { 1, items[TestItemType.SingleCell] }
        }));
    }

    [Fact]
    public void CursorPreservesClickedOffsetWhenMovingMultiCellItem()
    {
        var items = createTestItems();
        var inventory = new GridInventory(6, 5);
        var cursor = new CursorHolder();

        inventory.Insert(items[TestItemType.DoubleCell], 1, 1, out _);
        Assert.True(cursor.Click(inventory, 2, 1));
        Assert.Equal(1, cursor.RelativePosX);
        Assert.Equal(0, cursor.RelativePosY);

        Assert.True(cursor.Click(inventory, 4, 3));
        Assert.Same(items[TestItemType.DoubleCell], inventory.ItemMatrix[3][3]);
        Assert.Same(items[TestItemType.DoubleCell], inventory.ItemMatrix[3][4]);
    }

    [Fact]
    public void CursorRotatesHeldItemOffsetWithItemShape()
    {
        var items = createTestItems();
        var inventory = new GridInventory(6, 5);
        var cursor = new CursorHolder();

        inventory.Insert(items[TestItemType.Tetris], 1, 1, out _);
        Assert.True(cursor.Click(inventory, 2, 2));
        Assert.Equal(1, cursor.RelativePosX);
        Assert.Equal(1, cursor.RelativePosY);

        Assert.True(cursor.RotateClockwise());
        Assert.Equal(0, cursor.RelativePosX);
        Assert.Equal(1, cursor.RelativePosY);

        Assert.True(cursor.Click(inventory, 4, 3));
        Assert.Same(items[TestItemType.Tetris], inventory.ItemMatrix[2][4]);
        Assert.Same(items[TestItemType.Tetris], inventory.ItemMatrix[3][4]);
        Assert.Same(items[TestItemType.Tetris], inventory.ItemMatrix[3][5]);
        Assert.Same(items[TestItemType.Tetris], inventory.ItemMatrix[4][4]);
    }

    [Fact]
    public void CursorCorrectPlacementTest()
    {
        var items = createTestItems();
        var inventory = new GridInventory(6, 5);
        var cursor = new CursorHolder();

        inventory.Insert(items[TestItemType.Tetris], 1, 1, out _);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0, 0, 0 },
            new List<int> { 0, 0, 1, 0, 0, 0 },
            new List<int> { 0, 1, 1, 1, 0, 0 },
            new List<int> { 0, 0, 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            {1 , items[TestItemType.Tetris]}
        }));
        cursor.Click(inventory, 2, 1);
        cursor.Click(inventory, 3, 1);
        Assert.True(MatchesLayout(inventory, new List<List<int>> {
            new List<int> { 0, 0, 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 1, 0, 0 },
            new List<int> { 0, 0, 1, 1, 1, 0 },
            new List<int> { 0, 0, 0, 0, 0, 0 },
            new List<int> { 0, 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> {
            {1 , items[TestItemType.Tetris]}
        }));
    }

    [Fact]
    public void CursorCanMoveItemFromStashToCursorAndBack()
    {
        var items = createTestItems();
        var player = new Player();
        var cursor = new CursorHolder();

        player.Stash.Add(items[TestItemType.SingleCell]);

        Assert.True(cursor.Click(player.Stash, items[TestItemType.SingleCell]));
        Assert.True(cursor.HasItem());
        Assert.True(ReferenceEquals(cursor.CurrentItem, items[TestItemType.SingleCell]));

        Assert.True(cursor.Click(player.Stash, items[TestItemType.SingleCell]));
        Assert.False(cursor.HasItem());
        Assert.True(player.Stash.Contains(items[TestItemType.SingleCell]));
    }

    [Fact]
    public void CursorClickWithNullOrMissingStashItemReturnsFalse()
    {
        var player = new Player();
        var cursor = new CursorHolder();

        Assert.False(cursor.Click(player.Stash, null!));
        Assert.False(cursor.Click(player.Stash, createTestItems()[TestItemType.SingleCell]));
    }
}
