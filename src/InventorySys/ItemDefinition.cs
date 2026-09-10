using System.Text.Json;
using System.Text.Json.Serialization;

// ItemType categorizes items so the system can treat equipment, gems, and other objects differently.
public enum ItemType
{
    ARMOR,
    WEAPON,
    HELMET,
    RING,
    GEM,
    GENERIC
}

// StatType enumerates the different numeric attributes that items and gems can contribute to a player.
public enum StatType
{
    ATK_FLAT,
    ATK_PERCENT,
    HP_FLAT,
    HP_PERCENT,
    CRIT_CHANCE_FLAT,
    CRIT_CHANCE_PERCENT,
    CRIT_DAMAGE_FLAT,
    CRIT_DAMAGE_PERCENT 
}

// JSON serialization needs a custom converter because a two-dimensional array is not handled as a primitive type by System.Text.Json.
public class TwoDimensionalIntArrayConverter : JsonConverter<int[,]>
{
    public override int[,] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Expected a JSON array for a 2D integer array.");
        }

        var rows = document.RootElement.EnumerateArray().ToList();
        if (rows.Count == 0)
        {
            return new int[0, 0];
        }

        int columnCount = rows[0].ValueKind == JsonValueKind.Array ? rows[0].GetArrayLength() : 0;
        var result = new int[rows.Count(), columnCount];

        for (int rowIndex = 0; rowIndex < rows.Count(); rowIndex++)
        {
            var row = rows.ElementAt(rowIndex);
            if (row.ValueKind != JsonValueKind.Array)
            {
                throw new JsonException("Expected each row to be a JSON array.");
            }

            if (row.GetArrayLength() != columnCount)
            {
                throw new JsonException("All rows in the 2D array must have the same length.");
            }

            for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
            {
                result[rowIndex, columnIndex] = row[columnIndex].GetInt32();
            }
        }

        return result;
    }

    public override void Write(Utf8JsonWriter writer, int[,] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        for (int rowIndex = 0; rowIndex < value.GetLength(0); rowIndex++)
        {
            writer.WriteStartArray();
            for (int columnIndex = 0; columnIndex < value.GetLength(1); columnIndex++)
            {
                writer.WriteNumberValue(value[rowIndex, columnIndex]);
            }
            writer.WriteEndArray();
        }
        writer.WriteEndArray();
    }
}

// ItemDefinition holds the static data for an item type, including its base stats, shape, and socket rules.
public class ItemDefinition
{
    public string Id {get; set;}
    public string Name {get; set;}
    public string Description {get; set;}
    public Dictionary<StatType, float> BaseStats {get; set;} = new();
    public ItemType ItemType {get; set;}
    // Some items can accept gemstones, and this value controls how many can be attached at once.
    public int MaxGemSocketCount { get; set; }
    [JsonConverter(typeof(TwoDimensionalIntArrayConverter))]
    public int[,] Shape {get; set;}

    public string SpritePath {get; set;}
    public ItemDefinition()
    {
        // Every stat starts at zero so new definitions are safe to build before values are assigned.
        foreach(StatType stat in Enum.GetValues(typeof(StatType)))
        {
            BaseStats[stat] = 0;
        }
    }
}
