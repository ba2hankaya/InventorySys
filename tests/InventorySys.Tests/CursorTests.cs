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
