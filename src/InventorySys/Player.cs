// Player owns the active stat sheet and the stash of unequipped items.
public class Player
{
    const int DEFAULT_INVENTORY_SIZE_X = 5;
    const int DEFAULT_INVENTORY_SIZE_Y = 5;
    // Stats are accumulated from the currently equipped inventory items and any socketed gems.
    private Dictionary<StatType, float> _stats = new();
    public IReadOnlyDictionary<StatType, float> Stats => _stats;
    // The stash holds items that are owned but not currently equipped in the inventory grid.
    public Stash Stash { get; private set;} = new();
    public Inventory Inventory {get; private set;} 

    public Player(int InventorySizeX = DEFAULT_INVENTORY_SIZE_X, int InventorySizeY = DEFAULT_INVENTORY_SIZE_Y)
    {
        // Start with a neutral stat sheet so all values are explicitly initialized.
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _stats[stat] = 0f;
        }
        Inventory = new Inventory(InventorySizeX, InventorySizeY, this);
    }

    public void ChangeStatTo(StatType stat, float value)
    {
        _stats[stat] = value;
    }

    public void ChangeStatBy(StatType stat, float delta)
    {
        _stats[stat] += delta;
    }

    public void ResetStats()
    {
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _stats[stat] = 0f;
        }
    }
}
