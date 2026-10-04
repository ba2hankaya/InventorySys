// Stash stores items that belong to the player but are not currently equipped in the inventory.
public class Stash
{
    private readonly List<IItem> _items = new();

    public IReadOnlyList<IItem> Items => _items;

    internal Stash()
    {
    }

    public void Add(IItem item)
    {
        // Avoid storing the same instance twice and ignore null references.
        if (item is null || _items.Contains(item))
        {
            return;
        }

        _items.Add(item);
    }

    public bool Remove(IItem item)
    {
        // Removing returns true only when the item was actually present in the stash.
        return _items.Remove(item);
    }

    public bool Contains(IItem item)
    {
        return _items.Contains(item);
    }

    public bool SendItemToInventory(IItem item, Inventory inventory)
    {
        if (item is null || !Contains(item))
        {
            return false;
        }

        bool inserted = inventory.InsertAtFirstAvailablePosition(item);

        if (inserted)
        {
            Remove(item);
            return true;
        }

        return false;
    }
}
