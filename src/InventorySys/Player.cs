// Player owns the active stat sheet and the stash of unequipped items.
public class Player
{
    // Stats are accumulated from the currently equipped inventory items and any socketed gems.
    private Dictionary<StatType, float> _stats = new();
    public IReadOnlyDictionary<StatType, float> Stats => _stats;
    // The stash holds items that are owned but not currently equipped in the inventory grid.
    public Stash Stash { get; } = new();

    public Player()
    {
        // Start with a neutral stat sheet so all values are explicitly initialized.
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _stats[stat] = 0f;
        }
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
