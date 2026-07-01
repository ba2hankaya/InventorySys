public class GemApplyTableItemSlot : GridInventory
{
    public GemApplyTableItemSlot(int size_x, int size_y) : base(size_x, size_y)
    {
    }

    public override int Insert(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        if (instance is null)
        {
            displacedItem = null;
            return -2;
        }

        if(instance.ItemDefinition.ItemType == ItemType.GEM)
        {
            displacedItem = null;
            return -2;
        }

        foreach (var row in _inventory)
        {
            if (row.Any(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT)))
            {
                displacedItem = null;
                return -2;
            }
        }

        return base.Insert(instance, pos_x, pos_y, out displacedItem);
    }
}
