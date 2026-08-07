using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InventorySys.Tests;
using static TestsHelper;

public class CursorIntegrationJsonTests
{
    private sealed class TemporaryJsonDatabase : IDisposable
    {
        public string FilePath { get; }
        public ItemDatabase Database { get; }
        public Player Player { get; }
        public Dictionary<string, ItemInstance> Items { get; }

        public TemporaryJsonDatabase(params ItemDefinition[] definitions)
        {
            FilePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"inventorysys-{Guid.NewGuid():N}.json");
            var serializerOptions = new JsonSerializerOptions { WriteIndented = true };
            serializerOptions.Converters.Add(new JsonStringEnumConverter());
            File.WriteAllText(FilePath, JsonSerializer.Serialize(definitions.ToList(), serializerOptions));

            Database = ItemDatabase.instance;
            Database.Initialize(FilePath);
            Player = new Player();
            Items = definitions.ToDictionary(definition => definition.Id, definition => Database.CreateInstance(definition.Id));
        }

        public void Dispose()
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }
    }

    private static ItemDefinition CreateDefinition(string id, ItemType itemType, int[,] shape, int maxSockets, params (StatType StatType, float Value)[] stats)
    {
        var definition = new ItemDefinition
        {
            Id = id,
            Name = id,
            Description = $"{id} from json",
            ItemType = itemType,
            MaxGemSocketCount = maxSockets,
            Shape = shape
        };

        foreach (var (statType, value) in stats)
        {
            definition.BaseStats[statType] = value;
        }

        return definition;
    }

    [Fact]
    public void JsonFileCanBeWrittenAndLoadedForAGenericItem()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];

        Assert.Equal("single", item.ItemDefinition.Id);
        Assert.Equal(10f, item.ItemDefinition.BaseStats[StatType.ATK_FLAT]);
        Assert.Equal(1, item.GetShape().GetLength(0));
        Assert.Equal(1, item.GetShape().GetLength(1));
    }

    [Fact]
    public void JsonFileCanBeWrittenAndLoadedForAGemItem()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var gem = db.Items["critGem"];

        Assert.Equal(ItemType.GEM, gem.ItemDefinition.ItemType);
        Assert.Equal(5f, gem.ItemDefinition.BaseStats[StatType.CRIT_CHANCE_FLAT]);
        Assert.Equal(1, gem.GetShape().GetLength(0));
        Assert.Equal(1, gem.GetShape().GetLength(1));
    }

    [Fact]
    public void JsonFileRoundTripsMultipleDefinitionsWithStatsAndShapes()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)),
            CreateDefinition("tetris", ItemType.GENERIC, new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, 5, (StatType.ATK_FLAT, 30f)),
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        Assert.True(db.Database.CreateInstance("single") is not null);
        Assert.True(db.Database.CreateInstance("tetris") is not null);
        Assert.True(db.Database.CreateInstance("critGem") is not null);

        var tetris = db.Items["tetris"];
        Assert.Equal(2, tetris.GetShape().GetLength(0));
        Assert.Equal(3, tetris.GetShape().GetLength(1));
        Assert.Equal(30f, tetris.ItemDefinition.BaseStats[StatType.ATK_FLAT]);
    }

    [Fact]
    public void JsonFileCanBeReloadedAndReplaceExistingDefinitions()
    {
        using var first = new TemporaryJsonDatabase(CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));
        Assert.Equal(10f, first.Items["single"].ItemDefinition.BaseStats[StatType.ATK_FLAT]);

        using var second = new TemporaryJsonDatabase(CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1, 1 } }, 0, (StatType.ATK_FLAT, 20f)));
        var reloaded = second.Items["single"];

        Assert.Equal(20f, reloaded.ItemDefinition.BaseStats[StatType.ATK_FLAT]);
        Assert.Equal(2, reloaded.GetShape().GetLength(1));
    }

    [Fact]
    public void JsonFileCanBeWritenAndReadFromDiskWithMultipleStats()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("weird", ItemType.GENERIC, new int[,] { { 0, 1, 0, 1 }, { 1, 1, 1, 0 }, { 1, 0, 0, 1 } }, 3, (StatType.HP_FLAT, 50f), (StatType.CRIT_CHANCE_FLAT, 1.5f)));

        var item = db.Items["weird"];
        var stats = item.GetStats();

        Assert.Equal(50f, stats[StatType.HP_FLAT]);
        Assert.Equal(1.5f, stats[StatType.CRIT_CHANCE_FLAT]);
    }

    [Fact]
    public void CursorCanMoveAStashItemIntoInventoryAndUpdateLayout()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(db.Player.Inventory, 0, 0));

        Assert.True(IsItemInGrid(db.Player.Inventory, item));
        Assert.True(MatchesLayout(db.Player.Inventory, new List<List<int>> {
            new() { 1, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> { { 1, item } }));
        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 10f));
    }

    [Fact]
    public void CursorCanMoveStashItemIntoInventoryAtSpecificCoordinates()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("double", ItemType.GENERIC, new int[,] { { 1, 1 } }, 0, (StatType.HP_FLAT, 20f)));

        var item = db.Items["double"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(db.Player.Inventory, 1, 1));

        Assert.True(IsItemInGrid(db.Player.Inventory, item));
        Assert.True(MatchesLayout(db.Player.Inventory, new List<List<int>> {
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 1, 1, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> { { 1, item } }));
        AssertPlayerStats(db.Player, (StatType.HP_FLAT, 20f));
    }

    [Fact]
    public void CursorCannotPlaceAnItemOutOfBoundsAndKeepsLayoutEmpty()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.False(cursor.Click(db.Player.Inventory, 10, 10));

        Assert.False(IsItemInGrid(db.Player.Inventory, item));
        Assert.True(IsGridEmpty(db.Player.Inventory));
        Assert.True(cursor.HasItem());
    }

    [Fact]
    public void CursorCanDisplaceAnExistingInventoryItemWhenOverlapping()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)),
            CreateDefinition("double", ItemType.GENERIC, new int[,] { { 1, 1 } }, 0, (StatType.HP_FLAT, 20f)));

        var single = db.Items["single"];
        var doubleItem = db.Items["double"];

        db.Player.Stash.Add(single);
        db.Player.Stash.Add(doubleItem);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, single));
        Assert.True(cursor.Click(db.Player.Inventory, 0, 0));

        Assert.True(cursor.Click(db.Player.Stash, doubleItem));
        Assert.True(cursor.Click(db.Player.Inventory, 0, 0));

        Assert.True(IsItemInGrid(db.Player.Inventory, doubleItem));
        Assert.False(IsItemInGrid(db.Player.Inventory, single));
        AssertPlayerStats(db.Player, (StatType.HP_FLAT, 20f));
    }

    [Fact]
    public void CursorCanMoveAStashItemIntoGemApplyTableItemSlot()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        var gemTable = new GemApplyTable(db.Player, 3, 3, 2, 2);
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(gemTable.ItemSlot, 0, 0));

        Assert.True(IsItemInGrid(gemTable.ItemSlot, item));
        Assert.True(MatchesLayout(gemTable.ItemSlot, new List<List<int>> {
            new() { 1, 0, 0 },
            new() { 0, 0, 0 },
            new() { 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> { { 1, item } }));
    }

    [Fact]
    public void CursorCanMoveAGemIntoGemApplyTableGemSlot()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var gem = db.Items["critGem"];
        var gemTable = new GemApplyTable(db.Player, 3, 3, 2, 2);
        db.Player.Stash.Add(gem);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, gem));
        Assert.True(cursor.Click(gemTable.GemSlot, 0, 0));

        Assert.True(IsItemInGrid(gemTable.GemSlot, gem));
    }

    [Fact]
    public void CursorCanApplyAGemFromStashToAnItemInTheGemTable()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("tetris", ItemType.GENERIC, new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, 5, (StatType.ATK_FLAT, 30f)),
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var item = db.Items["tetris"];
        var gem = db.Items["critGem"];
        var gemTable = new GemApplyTable(db.Player, 3, 3, 2, 2);
        db.Player.Stash.Add(item);
        db.Player.Stash.Add(gem);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(gemTable.ItemSlot, 0, 0));
        Assert.True(cursor.Click(db.Player.Stash, gem));
        Assert.True(cursor.Click(gemTable.GemSlot, 0, 0));
        Assert.True(gemTable.ApplyGem());

        Assert.Contains(item.SocketedGems, socketedGem => ReferenceEquals(socketedGem, gem));
        Assert.Equal(5f, item.GetStats()[StatType.CRIT_CHANCE_FLAT]);
        Assert.True(IsGridEmpty(gemTable.GemSlot));
    }

    [Fact]
    public void StashToInventoryRoundTripPreservesStatsAndLayout()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(db.Player.Inventory, 0, 0));
        Assert.True(db.Player.Inventory.MoveItemToStash(item, db.Player.Stash));

        Assert.False(IsItemInGrid(db.Player.Inventory, item));
        Assert.True(db.Player.Stash.Contains(item));
        Assert.True(IsGridEmpty(db.Player.Inventory));
        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void InventoryItemWithSocketedGemAffectsPlayerStats()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("tetris", ItemType.GENERIC, new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, 5, (StatType.ATK_FLAT, 30f)),
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var item = db.Items["tetris"];
        var gem = db.Items["critGem"];
        item.SocketGem(gem);

        db.Player.Inventory.Insert(item, 0, 0, out _);

        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 30f), (StatType.CRIT_CHANCE_FLAT, 5f));
        Assert.True(MatchesLayout(db.Player.Inventory, new List<List<int>> {
            new() { 0, 1, 0, 0, 0 },
            new() { 1, 1, 1, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> { { 1, item } }));
    }

    [Fact]
    public void GemTableCloseReturnsUnappliedItemAndGemToStash()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)),
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var item = db.Items["single"];
        var gem = db.Items["critGem"];
        var gemTable = new GemApplyTable(db.Player, 3, 3, 2, 2);

        gemTable.ItemSlot.Insert(item, 0, 0, out _);
        gemTable.GemSlot.Insert(gem, 0, 0, out _);
        gemTable.Close();

        Assert.True(db.Player.Stash.Contains(item));
        Assert.True(db.Player.Stash.Contains(gem));
        Assert.True(IsGridEmpty(gemTable.ItemSlot));
        Assert.True(IsGridEmpty(gemTable.GemSlot));
    }

    [Fact]
    public void GemTableCloseAfterApplicationReturnsOnlyItemToStash()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("tetris", ItemType.GENERIC, new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, 5, (StatType.ATK_FLAT, 30f)),
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var item = db.Items["tetris"];
        var gem = db.Items["critGem"];
        var gemTable = new GemApplyTable(db.Player, 3, 3, 2, 2);

        gemTable.ItemSlot.Insert(item, 0, 0, out _);
        gemTable.GemSlot.Insert(gem, 0, 0, out _);
        Assert.True(gemTable.ApplyGem());
        gemTable.Close();

        Assert.True(db.Player.Stash.Contains(item));
        Assert.False(db.Player.Stash.Contains(gem));
        Assert.Contains(item.SocketedGems, socketedGem => ReferenceEquals(socketedGem, gem));
        Assert.Equal(5f, item.GetStats()[StatType.CRIT_CHANCE_FLAT]);
    }

    [Fact]
    public void CursorCanMoveAnItemFromInventoryToStashAndKeepPlayerStatsInSync()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        db.Player.Inventory.Insert(item, 0, 0, out _);

        Assert.True(db.Player.Inventory.MoveItemToStash(item, db.Player.Stash));
        Assert.False(IsItemInGrid(db.Player.Inventory, item));
        Assert.True(db.Player.Stash.Contains(item));
        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void CursorCanMoveAnItemToInventoryAfterItWasStashedAndKeepStats()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("single", ItemType.GENERIC, new int[,] { { 1 } }, 0, (StatType.ATK_FLAT, 10f)));

        var item = db.Items["single"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(db.Player.Inventory, 0, 0));

        Assert.True(IsItemInGrid(db.Player.Inventory, item));
        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 10f));
    }

    [Fact]
    public void CursorCanPlaceAGemIntoInventoryOnlyThroughTheStashFlow()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("critGem", ItemType.GEM, new int[,] { { 1 } }, 0, (StatType.CRIT_CHANCE_FLAT, 5f)));

        var gem = db.Items["critGem"];
        db.Player.Stash.Add(gem);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, gem));
        Assert.False(cursor.Click(db.Player.Inventory, 0, 0));

        Assert.False(IsItemInGrid(db.Player.Inventory, gem));
        Assert.False(db.Player.Stash.Contains(gem));
        Assert.True(cursor.HasItem());
    }

    [Fact]
    public void CursorCanMoveALargerItemToInventoryWithoutBreakingLayout()
    {
        using var db = new TemporaryJsonDatabase(
            CreateDefinition("tetris", ItemType.GENERIC, new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, 5, (StatType.ATK_FLAT, 30f)));

        var item = db.Items["tetris"];
        db.Player.Stash.Add(item);
        var cursor = new CursorHolder();

        Assert.True(cursor.Click(db.Player.Stash, item));
        Assert.True(cursor.Click(db.Player.Inventory, 1, 1));

        Assert.True(MatchesLayout(db.Player.Inventory, new List<List<int>> {
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 1, 0, 0 },
            new() { 0, 1, 1, 1, 0 },
            new() { 0, 0, 0, 0, 0 },
            new() { 0, 0, 0, 0, 0 }
        }, new Dictionary<int, ItemInstance> { { 1, item } }));
        AssertPlayerStats(db.Player, (StatType.ATK_FLAT, 30f));
    }
}
