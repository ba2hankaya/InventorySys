// ItemInstance represents a concrete item placed in the world or inventory, including any temporary modifiers.
public class ItemInstance
{
    // The empty slot is a shared singleton instance so comparisons can be made by reference without allocating many placeholders.
    public static readonly ItemInstance EMPTY_SLOT = new ItemInstance(new ItemDefinition());
    public ItemDefinition ItemDefinition {get;}

    public static Int32 UniqueId {get; private set;} = 0;
    public string Prefix {get; set; } = "";

    // BonusStats are temporary modifiers applied directly to this instance, such as enchantments or affixes.
    public Dictionary<StatType, float> BonusStats {get;set;} = new();
    // Socketed gems contribute their own base stats to the item while they are attached.
    public List<ItemInstance> SocketedGems { get; } = new();
    public string DisplayName => string.IsNullOrEmpty(Prefix) ? ItemDefinition.Name : $"{Prefix} {ItemDefinition.Name}";

    public ItemInstance(ItemDefinition definition)
    {
        // Every item instance inherits the static definition and initializes its own mutable state.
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
        // This is mainly used for UI display and lists the effective stats of the item in a readable form.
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
        // The effective stats include the base definition stats, direct bonuses, and any socketed gems.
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
        // The shape comes from the underlying definition so item placement rules stay centralized.
        return ItemDefinition.Shape;
    }
}