public class GridInventory
{
    public struct Coordinate
    {
        public int x;
        public int y;
    }

    protected List<List<IItem>> _itemMatrix;
    public IReadOnlyList<IReadOnlyList<IItem>> ItemMatrix => _itemMatrix;

    public int SizeX { get; private set; }
    public int SizeY {get; private set;} 

    public GridInventory(int size_x, int size_y)
    {
        _itemMatrix = new List<List<IItem>>(size_y);
        for (int i = 0; i < size_y; i++)
        {
            _itemMatrix.Add([.. Enumerable.Repeat(ItemInstance.EMPTY_SLOT, size_x)]);
        }
        SizeX = size_x;
        SizeY = size_y;
    }

    public void AddRow()
    {
        _itemMatrix.Add([.. Enumerable.Repeat(ItemInstance.EMPTY_SLOT, SizeX)]);
        SizeY++;
    }

    public void AddColumn()
    {
        foreach (var row in _itemMatrix)
        {
            row.Add(ItemInstance.EMPTY_SLOT);
        }
        SizeX++;
    }

    public virtual int Insert(IItem instance, int pos_x, int pos_y, out IItem? displacedItem)
    {
        displacedItem = null;

        if (instance is null)
        {
            return -1;
        }

        return InsertCore(instance, pos_x, pos_y, out displacedItem);
    }

    public int Insert(IItem instance, int pos_x, int pos_y, out IItem? displacedItem, int relative_pos_x, int relative_pos_y)
    {
        return Insert(instance, pos_x - relative_pos_x, pos_y - relative_pos_y, out displacedItem);
    }

    public bool TryGetRelativePosition(IItem instance, int pos_x, int pos_y, out Coordinate relativePosition)
    {
        relativePosition = default;

        if (instance is null || ReferenceEquals(instance, ItemInstance.EMPTY_SLOT) || pos_x < 0 || pos_x >= SizeX || pos_y < 0 || pos_y >= SizeY ||
            !ReferenceEquals(_itemMatrix[pos_y][pos_x], instance))
        {
            return false;
        }

        int left = SizeX;
        int top = SizeY;
        for (int row = 0; row < SizeY; row++)
        {
            for (int col = 0; col < SizeX; col++)
            {
                if (ReferenceEquals(_itemMatrix[row][col], instance))
                {
                    left = Math.Min(left, col);
                    top = Math.Min(top, row);
                }
            }
        }

        relativePosition = new Coordinate { x = pos_x - left, y = pos_y - top };
        return true;
    }

    public virtual IItem? RemoveItem(IItem instance)
    {
        IItem? removedItem = null;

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

    public virtual IItem? RemoveItemAt(int pos_x, int pos_y)
    {
        if (pos_x < 0 || pos_x >= SizeX || pos_y < 0 || pos_y >= SizeY)
        {
            return null;
        }

        IItem itemAtPosition = _itemMatrix[pos_y][pos_x];
        if (ReferenceEquals(itemAtPosition, ItemInstance.EMPTY_SLOT))
        {
            return null;
        }

        IItem? removedItem = RemoveItem(itemAtPosition);
        return removedItem;
    }

    protected int InsertCore(IItem instance, int pos_x, int pos_y, out IItem? displacedItem)
    {
        displacedItem = null;
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        if (pos_x < 0 || pos_y < 0 || shapeRowCount + pos_y > _itemMatrix.Count || shapeColCount + pos_x > _itemMatrix[0].Count)
        {
            return -1;
        }

        if(!IsItemInBounds(instance, pos_x, pos_y, SizeX, SizeY))
        {
            return -1;
        }

        List<IItem> coinciding = GetCoincidingItems(instance, pos_x, pos_y);
        int count = coinciding.Count;

        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        switch (count)
        {
            case 0:
                foreach (var coordinate in coordinates)
                {
                    _itemMatrix[coordinate.y][coordinate.x] = instance;
                }
                instance.UpdatePosition(pos_x, pos_y);
                return 0;

            case 1:
                foreach (var coordinate in coordinates)
                {
                    _itemMatrix[coordinate.y][coordinate.x] = instance;
                }
                instance.UpdatePosition(pos_x, pos_y);
                displacedItem = coinciding.First();
                RemoveItem(displacedItem);
                return 0;

            default:
                return -1;
        }
    }

    public static bool IsItemInBounds(IItem instance, int pos_x, int pos_y, int gridSizeX, int gridSizeY)
    {
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        return pos_x >= 0 && pos_y >= 0 && (shapeRowCount + pos_y <= gridSizeY) && (shapeColCount + pos_x <= gridSizeX);
    }

    public List<IItem> GetCoincidingItems(IItem instance, int pos_x, int pos_y)
    {
        HashSet<IItem> set = new();
        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        foreach (Coordinate coordinate in coordinates)
        {
            IItem instanceAtCurrentPos = _itemMatrix[coordinate.y][coordinate.x];
            if (instanceAtCurrentPos != ItemInstance.EMPTY_SLOT)
            {
                if (!set.Contains(instanceAtCurrentPos))
                {
                    set.Add(instanceAtCurrentPos);
                }
            }
        }

        return set.ToList();
    }

    public List<Coordinate> GetOverlappingCoordinates(IItem instance, int pos_x, int pos_y)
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

    public bool InsertAtFirstAvailablePosition(IItem instance)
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
        return false;
    }
}
