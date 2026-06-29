public class ItemInstance
{
    public static readonly ItemInstance EMPTY_SLOT = new ItemInstance(new ItemDefinition());
    public ItemDefinition ItemDefinition {get;}

    public static Int32 UniqueId {get; private set;} = 0;
    public string Prefix {get; set; } = "";

    public Dictionary<StatType, float> BonusStats {get;set;} = new();
    public List<ItemInstance> SocketedGems { get; } = new();
    public string DisplayName => string.IsNullOrEmpty(Prefix) ? ItemDefinition.Name : $"{Prefix} {ItemDefinition.Name}";

    public ItemInstance(ItemDefinition definition)
    {
        ItemDefinition = definition;
        
        // Guarantee EVERY bonus stat starts at 0
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            BonusStats[stat] = 0;
        }

        UniqueId++;
    }

    public List<string> GetDisplayStats()
    {
        var displayLines = new List<string>();

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            float baseValue = ItemDefinition.BaseStats[stat];
            float bonusValue = BonusStats[stat];
            float totalValue = baseValue + bonusValue;

            if(totalValue == 0){continue;}

            string line = $"{stat}: {totalValue}";

            displayLines.Add(line);
        }

        return displayLines;
    }

    public Dictionary<StatType, float> GetStats()
    {
        var stats = new Dictionary<StatType, float>();
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            float baseValue = ItemDefinition.BaseStats[stat];
            float bonusValue = BonusStats[stat];
            float totalValue = baseValue + bonusValue;

            foreach (var gem in SocketedGems)
            {
                totalValue += gem.ItemDefinition.BaseStats[stat];
            }

            stats[stat] = totalValue;
        }

        return stats;
    }

    public int[,] GetShape()
    {
        return ItemDefinition.Shape;
    }
}