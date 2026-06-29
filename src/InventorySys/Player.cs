// Player owns the active stat sheet and the stash of unequipped items.
public class Player
{
    // Stats are accumulated from the currently equipped inventory items and any socketed gems.
    public Dictionary<StatType, float> Stats { get; } = new();
    // The stash holds items that are owned but not currently equipped in the inventory grid.
    public Stash Stash { get; } = new();

    public Player()
    {
        // Start with a neutral stat sheet so all values are explicitly initialized.
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            Stats[stat] = 0f;
        }
    }
}
