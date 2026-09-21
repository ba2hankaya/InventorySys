public class CursorHolder
{
    public ItemInstance? CurrentItem { get; private set; }
    public int RelativePosX { get; private set; }
    public int RelativePosY { get; private set; }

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
            RelativePosX = 0;
            RelativePosY = 0;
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
            if (pos_x < 0 || pos_x >= inventory.SizeX || pos_y < 0 || pos_y >= inventory.SizeY)
            {
                return false;
            }

            ItemInstance itemAtPosition = inventory.ItemMatrix[pos_y][pos_x];
            if (!inventory.TryGetRelativePosition(itemAtPosition, pos_x, pos_y, out GridInventory.Coordinate relativePosition))
            {
                return false;
            }

            CurrentItem = inventory.RemoveItemAt(pos_x, pos_y);
            RelativePosX = relativePosition.x;
            RelativePosY = relativePosition.y;
            return true;
        }
        else
        {
            int result = inventory.Insert(CurrentItem, pos_x, pos_y, out ItemInstance? displacedItem, RelativePosX, RelativePosY);
            if (result != 0 && result != 1)
            {
                return false;
            }

            CurrentItem = displacedItem;
            if (CurrentItem is null)
            {
                RelativePosX = 0;
                RelativePosY = 0;
            }
            else if (displacedItem is not null)
            {
                SetOffsetToFirstOccupiedCellInFirstRow(CurrentItem);
            }
            return true;
        }
    }

    private void SetOffsetToFirstOccupiedCellInFirstRow(ItemInstance item)
    {
        int[,] shape = item.GetShape();
        for (int col = 0; col < shape.GetLength(1); col++)
        {
            if (shape[0, col] != 0)
            {
                RelativePosX = col;
                RelativePosY = 0;
                return;
            }
        }

        RelativePosX = 0;
        RelativePosY = 0;
    }

    public bool RotateClockwise()
    {
        if (CurrentItem is null)
        {
            return false;
        }

        int relativePosX = RelativePosX;
        int relativePosY = RelativePosY;
        CurrentItem.RotateClockwise(ref relativePosX, ref relativePosY);
        RelativePosX = relativePosX;
        RelativePosY = relativePosY;
        return true;
    }

    public bool HasItem() => CurrentItem is not null;
}
