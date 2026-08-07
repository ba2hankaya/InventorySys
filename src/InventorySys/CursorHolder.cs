public class CursorHolder
{
    public ItemInstance? CurrentItem { get; private set; }

    public bool Click(Stash stash, ItemInstance item)
    {
        if (stash is null || item is null) 
        {
            return false;
        }

        if(CurrentItem is not null)
        {
            stash.Add(CurrentItem);
            CurrentItem = null;
            return true;
        }
        else
        {
            if (!stash.Remove(item))
            {
                return false;
            }
            CurrentItem = item;
            return true;
        }
    }

    public bool Click(GridInventory inventory, int pos_x, int pos_y)
    {
        if (inventory is null)
        {
            return false;
        }

        if (CurrentItem is null)
        {
            CurrentItem = inventory.RemoveItemAt(pos_x, pos_y);
            return true;
        }
        else
        {
            int result = inventory.Insert(CurrentItem, pos_x, pos_y, out ItemInstance? displacedItem);
            if (result != 0 && result != 1)
            {
                return false;
            }

            CurrentItem = displacedItem;
            return true;
        }
    }

    public bool HasItem() => CurrentItem is not null;
}
