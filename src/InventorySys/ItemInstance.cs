// ItemInstance represents a concrete item placed in the world or inventory, including any temporary modifiers.
public class ItemInstance
{
    // The empty slot is a shared singleton instance so comparisons can be made by reference without allocating many placeholders.
    public static readonly ItemInstance EMPTY_SLOT = new ItemInstance(new ItemDefinition());
    public ItemDefinition ItemDefinition {get;}

    public static Int32 UniqueId {get; private set;} = 0;
    public string Prefix {get; private set; } = "";

    // BonusStats are temporary modifiers applied directly to this instance, such as enchantments or affixes.
    private Dictionary<StatType, float> _bonusStats = new();
    public IReadOnlyDictionary<StatType, float> BonusStats => _bonusStats; 
    // Socketed gems contribute their own base stats to the item while they are attached.
    private List<ItemInstance> _socketedGems { get; } = new();
    public IReadOnlyList<ItemInstance> SocketedGems => _socketedGems;
    public string DisplayName => string.IsNullOrEmpty(Prefix) ? ItemDefinition.Name : $"{Prefix} {ItemDefinition.Name}";

    private int[,] _instanceShape;

    public float CurrentPosX {get; private set;} = -1;
    public float CurrentPosY {get; private set;} = -1;

    public Orientation CurrentOrientation {get; private set;} = Orientation.Top;

    public enum Orientation
    {
        Left,
        Top, //default
        Right,
        Bottom
    }
    public Action? OnStatsChanged {get; set;}

    public ItemInstance(ItemDefinition definition)
    {
        // Every item instance inherits the static definition and initializes its own mutable state.
        ItemDefinition = definition;
        
        // Guarantee EVERY bonus stat starts at 0
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _bonusStats[stat] = 0;
        }
        _instanceShape = ItemDefinition.Shape;
        UniqueId++;
    }

    public List<string> GetDisplayStats()
    {
        // This is mainly used for UI display and lists the effective stats of the item in a readable form.
        var displayLines = new List<string>();

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            float baseValue = ItemDefinition.BaseStats[stat];
            float bonusValue = _bonusStats[stat];
            float totalValue = baseValue + bonusValue;

            if(totalValue == 0){continue;}

            string line = $"{stat}: {totalValue}";

            displayLines.Add(line);
        }

        return displayLines;
    }

    public Dictionary<StatType, float> GetStats()
    {
        // The effective stats include the base definition stats, direct bonuses, and any socketed gems.
        var stats = new Dictionary<StatType, float>();
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            float baseValue = ItemDefinition.BaseStats[stat];
            float bonusValue = _bonusStats[stat];
            float totalValue = baseValue + bonusValue;

            stats[stat] = totalValue;
        }

        return stats;
    }

    public int[,] GetShape()
    {
        // The shape comes from the underlying definition so item placement rules stay centralized.
        return _instanceShape;
    }

    public void SocketGem(ItemInstance gem)
    {
        // Only allow gems to be socketed if the item has available sockets.
        if (SocketedGems.Count < ItemDefinition.MaxGemSocketCount)
        {
            _socketedGems.Add(gem);
            foreach (StatType stat in Enum.GetValues(typeof(StatType)))
            {
                _bonusStats[stat] += gem.ItemDefinition.BaseStats[stat];
            }
            OnStatsChanged?.Invoke();
        }
    }

    public void RemoveSocketedGem(ItemInstance gem)
    {
        _socketedGems.Remove(gem);
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _bonusStats[stat] -= gem.ItemDefinition.BaseStats[stat];
        }
        OnStatsChanged?.Invoke();
    }   

    private T[,] RotateClockwise<T>(T[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        // Swap dimensions: new rows = old columns, new columns = old rows
        T[,] rotated = new T[cols, rows];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Map the old elements to their new rotated coordinates
                rotated[c, rows - 1 - r] = matrix[r, c];
            }
        }

        return rotated;
    }

    public void RotateClockwise()
    {
        _instanceShape = RotateClockwise(_instanceShape);
        CurrentOrientation = (Orientation)(((int)CurrentOrientation + 1) % 4);
    }

    public void RotateClockwise(ref int relativePosX, ref int relativePosY)
    {
        int rowCount = _instanceShape.GetLength(0);
        int previousPosX = relativePosX;
        relativePosX = rowCount - 1 - relativePosY;
        relativePosY = previousPosX;
        RotateClockwise();
    }

    internal void UpdatePosition(int posX, int posY)
    {
        int sizeX = _instanceShape.GetLength(1);
        int sizeY = _instanceShape.GetLength(0);
        CurrentPosX = (posX + sizeX - 1 + posX) / 2.0f;
        CurrentPosY = (posY + sizeY - 1 + posY) / 2.0f;
    }
}