public class Player
{
    public Dictionary<StatType, float> Stats { get; } = new();
    public Stash Stash { get; } = new();

    public Player()
    {
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            Stats[stat] = 0f;
        }
    }
}
