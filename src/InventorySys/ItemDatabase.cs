using System.Text.Json;
using System.Text.Json.Serialization;

public class ItemDatabase
{
    private static readonly Lazy<ItemDatabase> _instance = new(() => new ItemDatabase());
    public static ItemDatabase instance => _instance.Value;
    private readonly Dictionary<string, ItemDefinition> _definitions = new();

    private ItemDatabase() {}

    public void Initialize(string filePath)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException($"Database missing: {filePath}");

        _definitions.Clear();
        string jsonText = File.ReadAllText(filePath);
        var serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        serializerOptions.Converters.Add(new JsonStringEnumConverter());

        var loadedDefs = JsonSerializer.Deserialize<List<ItemDefinition>>(jsonText, serializerOptions);

        if (loadedDefs != null)
        {
            foreach (var def in loadedDefs) _definitions[def.Id] = def;
        }
    }
    public ItemInstance CreateInstance(string id)
    {
        if(!_definitions.TryGetValue(id, out var definition))
        {
            throw new ArgumentException($"Item id '{id}' not present in database.");
        }

        return new ItemInstance(definition);
    }
}