public class Inventory
{
    // Coordinates are stored as simple x/y pairs because the inventory is a grid of slots.
    private struct Coordinate
    {
        public int x;
        public int y;
    }

    // The backing grid stores the placed items by row and column.
    public List<List<ItemInstance>> _inventory {get; private set;}

    // When present, the player receives stat updates from the items currently placed in the inventory.
    private Player? _player;

    public Inventory(int size_x, int size_y)
    {
        _inventory = new List<List<ItemInstance>>(size_y);
        for(int i = 0; i < size_y; i++)
        {
            _inventory.Add([.. Enumerable.Repeat(ItemInstance.EMPTY_SLOT, size_x)]);
        }
    }

    public void AttachPlayer(Player player)
    {
        // Linking a player to the inventory allows stats to be recomputed whenever the equipped set changes.
        _player = player;
        RecalculatePlayerStats();
    }

    public int Insert(ItemInstance instance, int pos_x, int pos_y, out ItemInstance? displacedItem)
    {
        displacedItem = null;
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        if(shapeRowCount + pos_y > _inventory.Count || shapeColCount + pos_x > _inventory[0].Count)
        {
            return -1;
        }

        List<ItemInstance> coinciding = GetCoincidingItems(instance, pos_x, pos_y, out var count);
        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        switch (count)
        {
            case 0:
                foreach(var coordinate in coordinates)
                {
                    _inventory[coordinate.y][coordinate.x] = instance;
                }
                RecalculatePlayerStats();
                return 0;

            case 1:
                foreach(var coordinate in coordinates)
                {
                    _inventory[coordinate.y][coordinate.x] = instance;
                    displacedItem = coinciding.FirstOrDefault();
                }
                RecalculatePlayerStats();
                return 1;

            default:
                return 2;
        }
    }

    public bool RemoveItem(ItemInstance instance, out ItemInstance? removedItem)
    {
        // Removing an item clears every matching slot and then updates the player's stat sheet.
        removedItem = null;

        for (int row = 0; row < _inventory.Count; row++)
        {
            for (int col = 0; col < _inventory[row].Count; col++)
            {
                if (ReferenceEquals(_inventory[row][col], instance))
                {
                    _inventory[row][col] = ItemInstance.EMPTY_SLOT;
                    removedItem = instance;
                }
            }
        }

        if (removedItem is not null)
        {
            RecalculatePlayerStats();
            return true;
        }

        return false;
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

    public bool ApplyGemToItem(ItemInstance item, ItemInstance gem)
    {
        // Gems only work when attached to an item that is currently equipped and still has open socket space.
        if (item is null || gem is null || gem.ItemDefinition.ItemType != ItemType.GEM)
        {
            return false;
        }

        if (!IsItemPlaced(item) || item.SocketedGems.Count >= item.ItemDefinition.MaxGemSocketCount)
        {
            return false;
        }

        if (item.SocketedGems.Contains(gem))
        {
            return false;
        }

        item.SocketedGems.Add(gem);
        RecalculatePlayerStats();
        return true;
    }

    public bool RemoveGemFromItem(ItemInstance item, ItemInstance gem)
    {
        // Gem removal should immediately remove the stat bonus from the item and the player.
        if (item is null || gem is null)
        {
            return false;
        }

        bool removed = item.SocketedGems.Remove(gem);
        if (removed)
        {
            RecalculatePlayerStats();
        }

        return removed;
    }

    public bool MatchesLayout(IReadOnlyList<IReadOnlyList<int>> expectedLayout, IReadOnlyDictionary<int, ItemInstance> expectedItems)
    {
        // This method is used by tests to verify that a placement created the exact grid layout that was intended.
        if (expectedLayout.Count != _inventory.Count)
        {
            return false;
        }

        for (int row = 0; row < expectedLayout.Count; row++)
        {
            if (expectedLayout[row].Count != _inventory[row].Count)
            {
                return false;
            }

            for (int col = 0; col < expectedLayout[row].Count; col++)
            {
                int expectedToken = expectedLayout[row][col];
                ItemInstance actualItem = _inventory[row][col];

                if (expectedToken == 0)
                {
                    if (!ReferenceEquals(actualItem, ItemInstance.EMPTY_SLOT))
                    {
                        return false;
                    }

                    continue;
                }

                if (!expectedItems.TryGetValue(expectedToken, out ItemInstance? expectedItem))
                {
                    return false;
                }

                if (!ReferenceEquals(actualItem, expectedItem))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool IsItemPlaced(ItemInstance item)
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

    private void RecalculatePlayerStats()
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

    private List<ItemInstance> GetCoincidingItems(ItemInstance instance, int pos_x, int pos_y, out int count)
    {
        // When placing an item, the system detects which existing items would be overlapped so it can report conflicts clearly.
        HashSet<ItemInstance> set = new();
        List<Coordinate> coordinates = GetOverlappingCoordinates(instance, pos_x, pos_y);

        foreach(Coordinate coordinate in coordinates)
        {

            ItemInstance instance_at_cur_pos = _inventory[coordinate.y][coordinate.x];
            if (instance_at_cur_pos != ItemInstance.EMPTY_SLOT)
            {
                if(!set.Contains(instance_at_cur_pos))
                {
                    set.Add(instance_at_cur_pos);
                }
            }
        }

        count = set.Count;
        return set.ToList();
    }

    private List<Coordinate> GetOverlappingCoordinates(ItemInstance instance, int pos_x, int pos_y)
    {
        // The shape of an item determines which cells it occupies, so the overlap logic is derived from that shape.
        List<Coordinate> toReturn = new();
        int[,] shape = instance.GetShape();
        int shapeRowCount = shape.GetLength(0);
        int shapeColCount = shape.GetLength(1);

        for(int row = 0; row < shapeRowCount; row++)
        {
            for(int col = 0; col < shapeColCount; col++)
            {
                if (shape[row, col] == 0)
                {
                    continue;
                }
                else
                {
                    toReturn.Add(new Coordinate{x=pos_x + col , y=pos_y + row});
                }
            }
        }

        return toReturn;
    }

}