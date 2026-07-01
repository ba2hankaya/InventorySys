public class GemApplyTable
{
    public GemApplyTableItemSlot ItemSlot { get; }
    public GemApplyTableGemSlot GemSlot { get; }
    private Player? _player;

    public GemApplyTable(int itemSizeX, int itemSizeY, int gemSizeX, int gemSizeY)
    {
        ItemSlot = new GemApplyTableItemSlot(itemSizeX, itemSizeY);
        GemSlot = new GemApplyTableGemSlot(gemSizeX, gemSizeY);
    }

    public void AttachPlayer(Player player)
    {
        _player = player;
    }
    public bool ApplyGem()
    {
        List<ItemInstance> placedItems = ItemSlot._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        if(placedItems.Count > 1)
        {
            throw new Exception("Only one item should be present in item slot.");
        }else if(placedItems.Count < 1)
        {
            return false;
        }

        List<ItemInstance> placedGems = GemSlot._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        if(placedGems.Count > 1)
        {
            throw new Exception("Only one gem should be present in item slot.");
        }else if(placedGems.Count < 1)
        {
            return false;
        }

        ItemInstance item = placedItems.First();
        ItemInstance gem = placedGems.First();
        if (item.SocketedGems.Count >= item.ItemDefinition.MaxGemSocketCount)
        {
            return false;
        }
        item.SocketedGems.Add(gem);
        placedGems.Remove(gem);
        GemSlot.RemoveItem(gem);

        return true;
    }

    public void Close()
    {
        // Collect placed items and gems
        List<ItemInstance> placedItems = ItemSlot._inventory
            .SelectMany(row => row)
            .Where(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
            .Distinct()
            .ToList();

        List<ItemInstance> placedGems = GemSlot._inventory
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
        }

        foreach (var gem in placedGems)
        {
            if (_player is not null)
            {
                _player.Stash.Add(gem);
            }
        }

        // Clear inventories
        foreach (var item in placedItems)
        {
            ItemSlot.RemoveItem(item);
        }

        foreach (var gem in placedGems)
        {
            GemSlot.RemoveItem(gem);
        }
    }
}
