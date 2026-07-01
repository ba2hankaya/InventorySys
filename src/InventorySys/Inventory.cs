public class Inventory : GridInventory
{
    // When present, the player receives stat updates from the items currently placed in the inventory.
    protected Player? _player;

    public Inventory(int size_x, int size_y) : base(size_x, size_y)
    {
    }

    public void AttachPlayer(Player player)
    {
        // Linking a player to the inventory allows stats to be recomputed whenever the equipped set changes.
        _player = player;
        RecalculatePlayerStats();
    }

    public override int Insert(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        if (instance is null || instance.ItemDefinition.ItemType == ItemType.GEM)
        {
            displacedItem = null;
            return -2;
        }

        int result = base.Insert(instance, pos_x, pos_y, out displacedItem);
        if (result >= 0)
        {
            RecalculatePlayerStats();
        }

        return result;
    }

    public new bool RemoveItem(ItemInstance instance, out ItemInstance? removedItem)
    {
        bool removed = base.RemoveItem(instance, out removedItem);
        if (removed)
        {
            RecalculatePlayerStats();
        }

        return removed;
    }

    public bool MoveItemToStash(ItemInstance instance, Stash stash)
    {
        // Moving an item to the stash removes it from the active equipment layout and stores it away safely.
        if (stash is null || instance is null)
        {
            return false;
        }

        bool removed = RemoveItem(instance, out _);
        if (!removed)
        {
            return false;
        }

        stash.Add(instance);
        RecalculatePlayerStats();
        return true;
    }

    protected bool IsItemPlaced(ItemInstance item)
    {
        // A gemstone can only be attached to an item that is currently present in the active inventory grid.
        foreach (var row in _inventory)
        {
            if (row.Contains(item))
            {
                return true;
            }
        }

        return false;
    }

    protected virtual void RecalculatePlayerStats()
    {
        // The player's stat sheet is rebuilt from the currently equipped items and any socketed gems.
        if (_player is null)
        {
            return;
        }

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _player.Stats[stat] = 0f;
        }

        HashSet<ItemInstance> processedItems = new();

        foreach (var row in _inventory)
        {
            foreach (var item in row)
            {
                if (ReferenceEquals(item, ItemInstance.EMPTY_SLOT) || !processedItems.Add(item))
                {
                    continue;
                }

                foreach (var stat in item.GetStats())
                {
                    _player.Stats[stat.Key] += stat.Value;
                }
            }
        }
    }

}