public class Inventory : GridInventory
{
    // When present, the player receives stat updates from the items currently placed in the inventory.
    protected Player? _player;

    internal Inventory(int size_x, int size_y, Player? player) : base(size_x, size_y)
    {
        _player = player;
    }

    public override int Insert(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        if (instance is null || instance.ItemDefinition.ItemType == ItemType.GEM)
        {
            displacedItem = null;
            return -1;
        }

        int result = base.Insert(instance, pos_x, pos_y, out displacedItem);
        if (result >= 0)
        {
            RecalculatePlayerStats();
        }

        SubscribeToItemStatsChanged(instance);

        return result;
    }

    private void SubscribeToItemStatsChanged(ItemInstance instance)
    {
        if (instance is null)
        {
            return;
        }

        instance.OnStatsChanged += RecalculatePlayerStats;
    }

    private void UnsubscribeFromItemStatsChanged(ItemInstance instance)
    {
        if (instance is null)
        {
            return;
        }

        instance.OnStatsChanged -= RecalculatePlayerStats;
    }

    public override ItemInstance? RemoveItem(ItemInstance instance)
    {
        ItemInstance? removed = base.RemoveItem(instance);
        if (removed is not null)
        {
            UnsubscribeFromItemStatsChanged(instance);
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

        ItemInstance? removed = RemoveItem(instance);
        if (removed is null)
        {
            return false;
        }

        stash.Add(instance);
        RecalculatePlayerStats();
        return true;
    }

    protected void RecalculatePlayerStats()
    {
        // The player's stat sheet is rebuilt from the currently equipped items and any socketed gems.
        if (_player is null)
        {
            return;
        }

        _player.ResetStats();

        HashSet<ItemInstance> processedItems = new();

        foreach (var row in _itemMatrix)
        {
            foreach (var item in row)
            {
                if (ReferenceEquals(item, ItemInstance.EMPTY_SLOT) || !processedItems.Add(item))
                {
                    continue;
                }

                foreach (var stat in item.GetStats())
                {
                    _player.ChangeStatBy(stat.Key, stat.Value);
                }
            }
        }
    }

    public bool InsertAtFirstAvailablePosition(ItemInstance instance)
    {
        for (int y = 0; y < SizeY; y++)
        {
            for (int x = 0; x < SizeX; x++)
            {
                if(_itemMatrix[y][x] == ItemInstance.EMPTY_SLOT)
                {
                    if(!IsItemInBounds(instance, x, y, SizeX, SizeY))
                    {
                        continue;
                    }
                    var coincidingItems = GetCoincidingItems(instance, x, y);
                    int count = coincidingItems.Count;
                    if (count == 0)
                    {
                        Insert(instance, x, y, out _);
                        return true;
                    }
                }
            }
        }

        //TODO: When items become rotatable, check for available space in rotated orientation as well.

        return false;
    }

}