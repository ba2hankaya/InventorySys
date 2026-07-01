public class GemApplyTable
{
    public GemApplyTableItemSlot ItemInventory { get; }
    public GemApplyTableGemSlot GemInventory { get; }

    private readonly List<ItemInstance> _returnedItems = new();
    private readonly HashSet<ItemInstance> _appliedGems = new();
    private Player? _player;

    public GemApplyTable(int itemSizeX, int itemSizeY, int gemSizeX, int gemSizeY)
    {
        ItemInventory = new GemApplyTableItemSlot(itemSizeX, itemSizeY);
        GemInventory = new GemApplyTableGemSlot(gemSizeX, gemSizeY);
    }

    public void AttachPlayer(Player player)
    {
        _player = player;
    }

    public bool PlaceItem(ItemInstance item, int posX, int posY)
    {
        if (item is null)
        {
            return false;
        }

        ItemInventory.RemoveItem(item, out _);
        int result = ItemInventory.Insert(item, posX, posY, out _);
        return result >= 0;
    }

    public bool PlaceGem(ItemInstance gem, int posX, int posY)
    {
        if (gem is null || gem.ItemDefinition.ItemType != ItemType.GEM)
        {
            return false;
        }

        GemInventory.RemoveItem(gem, out _);
        int result = GemInventory.Insert(gem, posX, posY, out _);
        return result >= 0;
    }

    public bool ApplyPendingGems()
    {
        List<ItemInstance> placedItems = ItemInventory._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        List<ItemInstance> placedGems = GemInventory._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        foreach (var item in placedItems)
        {
            foreach (var gem in placedGems)
            {
                if (item.SocketedGems.Contains(gem))
                {
                    continue;
                }

                if (item.SocketedGems.Count >= item.ItemDefinition.MaxGemSocketCount)
                {
                    continue;
                }

                item.SocketedGems.Add(gem);
                _appliedGems.Add(gem);
            }
        }

        return true;
    }

    public List<ItemInstance> Close()
    {
        _returnedItems.Clear();

        // Collect placed items and gems
        List<ItemInstance> placedItems = ItemInventory._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        List<ItemInstance> placedGems = GemInventory._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        // Return every placed item and gem to the player's stash when attached.
        foreach (var item in placedItems)
        {
            if (_player is not null)
            {
                _player.Stash.Add(item);
            }
            else
            {
                _returnedItems.Add(item);
            }
        }

        foreach (var gem in placedGems)
        {
            if (_player is not null)
            {
                _player.Stash.Add(gem);
            }
            else
            {
                _returnedItems.Add(gem);
            }
        }

        // Clear inventories
        foreach (var item in placedItems)
        {
            ItemInventory.RemoveItem(item, out _);
        }

        foreach (var gem in placedGems)
        {
            GemInventory.RemoveItem(gem, out _);
        }

        _appliedGems.Clear();

        return _returnedItems.Distinct().ToList();
    }
}
