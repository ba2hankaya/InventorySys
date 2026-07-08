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
            return -1;
        }

        if(instance.ItemDefinition.ItemType == ItemType.GEM)
        {
            displacedItem = null;
            return -1;
        }

        bool isEmpty = true;

        foreach (var row in _itemMatrix)
        {
            if (row.Any(item => !ReferenceEquals(item, ItemInstance.EMPTY_SLOT)))
            {
                isEmpty = false;
            }
        }

        List<ItemInstance> coincidingItems = GetCoincidingItems(instance, pos_x, pos_y);
        int count = coincidingItems.Count;

        //if there is a gem, displace it, if there is no gem, insert it; otherwise fail (there is a gem but another gem is being inserted alongside it)
        if ((!isEmpty && count == 1) || (isEmpty && count == 0))
        {
            return base.Insert(instance, pos_x, pos_y, out displacedItem);
        }
        else
        {
            displacedItem = null;
            return -1;
        }
    }
}
