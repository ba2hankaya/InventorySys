public class Cursor
{
    public ItemInstance? CurrentItem { get; private set; }

    public bool Click(Stash stash, ItemInstance item)
    {
        if (stash is null || item is null || CurrentItem is not null)
        {
            return false;
        }

        if (!stash.Remove(item))
        {
            return false;
        }

        CurrentItem = item;
        return true;
    }

    public bool Click(GridInventory inventory, int pos_x, int pos_y)
    {
        if (inventory is null || CurrentItem is null)
        {
            return false;
        }

        int result = inventory.Insert(CurrentItem, pos_x, pos_y, out ItemInstance? displacedItem);
        if (result != 0 && result != 1)
        {
            return false;
        }

        CurrentItem = displacedItem;
        return true;
    }

    public bool HasItem() => CurrentItem is not null;
}
