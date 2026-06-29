public class Stash
{
    private readonly List<ItemInstance> _items = new();

    public IReadOnlyList<ItemInstance> Items => _items;

    public void Add(ItemInstance item)
    {
        if (item is null || _items.Contains(item))
        {
            return;
        }

        _items.Add(item);
    }

    public bool Remove(ItemInstance item)
    {
        return _items.Remove(item);
    }

    public bool Contains(ItemInstance item)
    {
        return _items.Contains(item);
    }

    public bool MoveToInventory(ItemInstance item, Inventory inventory, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        displacedItem = null;

        if (item is null || !Contains(item))
        {
            return false;
        }

        if (!Remove(item))
        {
            return false;
        }

        int result = inventory.Insert(item, pos_x, pos_y, out displacedItem);
        if (result < 0)
        {
            Add(item);
            displacedItem = null;
            return false;
        }

        return true;
    }
}
