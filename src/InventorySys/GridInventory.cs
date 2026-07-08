public class GridInventory
{
    private struct Coordinate
    {
        public int x;
        public int y;
    }

    protected List<List<ItemInstance>> _itemMatrix;
    public IReadOnlyList<IReadOnlyList<ItemInstance>> ItemMatrix => _itemMatrix;

    public GridInventory(int size_x, int size_y)
    {
        _itemMatrix = new List<List<ItemInstance>>(size_y);
        for (int i = 0; i < size_y; i++)
        {
            _itemMatrix.Add([.. Enumerable.Repeat(ItemInstance.EMPTY_SLOT, size_x)]);
        }
    }

    public virtual int Insert(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        displacedItem = null;

        if (instance is null)
        {
            return -1;
        }

        return InsertCore(instance, pos_x, pos_y, out displacedItem);
    }

    public virtual ItemInstance? RemoveItem(ItemInstance instance)
    {
        ItemInstance? removedItem = null;

        for (int row = 0; row < _itemMatrix.Count; row++)
        {
            for (int col = 0; col < _itemMatrix[row].Count; col++)
            {
                if (ReferenceEquals(_itemMatrix[row][col], instance))
                {
                    _itemMatrix[row][col] = ItemInstance.EMPTY_SLOT;
                    removedItem = instance;
                }
            }
        }

        return removedItem;
    }

    protected int InsertCore(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        displacedItem = null;
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        if (shapeRowCount + pos_y > _itemMatrix.Count || shapeColCount + pos_x > _itemMatrix[0].Count)
        {
            return -1;
        }

        List<ItemInstance> coinciding = GetCoincidingItems(instance, pos_x, pos_y, out var count);
        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        switch (count)
        {
            case 0:
                foreach (var coordinate in coordinates)
                {
                    _itemMatrix[coordinate.y][coordinate.x] = instance;
                }
                return 0;

            case 1:
                foreach (var coordinate in coordinates)
                {
                    _itemMatrix[coordinate.y][coordinate.x] = instance;
                }
                displacedItem = coinciding.First();
                RemoveItem(displacedItem);
                return 0;

            default:
                return -1;
        }
    }

    protected List<ItemInstance> GetCoincidingItems(ItemInstance instance, int pos_x, int pos_y, out int count)
    {
        HashSet<ItemInstance> set = new();
        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        foreach (Coordinate coordinate in coordinates)
        {
            ItemInstance instanceAtCurrentPos = _itemMatrix[coordinate.y][coordinate.x];
            if (instanceAtCurrentPos != ItemInstance.EMPTY_SLOT)
            {
                if (!set.Contains(instanceAtCurrentPos))
                {
                    set.Add(instanceAtCurrentPos);
                }
            }
        }

        count = set.Count;
        return set.ToList();
    }

    private List<Coordinate> GetOverlappingCoordinates(ItemInstance instance, int pos_x, int pos_y)
    {
        List<Coordinate> toReturn = new();
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        for (int row = 0; row < shapeRowCount; row++)
        {
            for (int col = 0; col < shapeColCount; col++)
            {
                if (shape[row, col] != 0)
                {
                    toReturn.Add(new Coordinate { x = pos_x + col, y = pos_y + row });
                }
            }
        }

        return toReturn;
    }
}
