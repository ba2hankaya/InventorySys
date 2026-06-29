namespace InventorySys.Tests;

public class UnitTest1
{
    // This helper writes a temporary JSON dataset to disk so the tests can exercise the database loading flow end to end.
    private static string CreateJsonFile()
    {
        const string json = """
[
  {
    "Id": "crossblade",
    "Name": "Crossblade",
    "Description": "A wide weapon with a cross-shaped blade.",
    "ItemType": "WEAPON",
    "BaseStats": {
      "ATK_FLAT": 18.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 0.0,
      "HP_PERCENT": 0.0,
      "CRIT_CHANCE_FLAT": 1.5,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 4.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [0, 1, 0, 0],
      [1, 1, 1, 0],
      [0, 1, 0, 1]
    ]
  },
  {
    "Id": "studded_helmet",
    "Name": "Studded Helmet",
    "Description": "A heavy helmet with an asymmetric studded layout.",
    "ItemType": "HELMET",
    "BaseStats": {
      "ATK_FLAT": 0.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 22.0,
      "HP_PERCENT": 0.0,
      "CRIT_CHANCE_FLAT": 0.0,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 0.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [1, 1, 0],
      [1, 1, 1],
      [0, 1, 1]
    ]
  },
  {
    "Id": "tower_shield",
    "Name": "Tower Shield",
    "Description": "A stout shield with a broad central panel.",
    "ItemType": "ARMOR",
    "BaseStats": {
      "ATK_FLAT": 0.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 16.0,
      "HP_PERCENT": 0.05,
      "CRIT_CHANCE_FLAT": 0.0,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 0.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [1, 1, 1],
      [0, 1, 0]
    ]
  },
  {
    "Id": "broad_sword",
    "Name": "Broad Sword",
    "Description": "A simple sword with a wide blade.",
    "ItemType": "WEAPON",
    "BaseStats": {
      "ATK_FLAT": 9.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 0.0,
      "HP_PERCENT": 0.0,
      "CRIT_CHANCE_FLAT": 0.5,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 2.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [1, 1],
      [1, 1],
      [1, 0]
    ]
  },
  {
    "Id": "single_tile",
    "Name": "Single Tile",
    "Description": "A tiny item occupying one slot.",
    "ItemType": "RING",
    "BaseStats": {
      "ATK_FLAT": 1.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 1.0,
      "HP_PERCENT": 0.0,
      "CRIT_CHANCE_FLAT": 0.0,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 0.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [1]
    ]
  },
  {
    "Id": "double_tile",
    "Name": "Double Tile",
    "Description": "A small item occupying two adjacent slots.",
    "ItemType": "RING",
    "BaseStats": {
      "ATK_FLAT": 2.0,
      "ATK_PERCENT": 0.0,
      "HP_FLAT": 2.0,
      "HP_PERCENT": 0.0,
      "CRIT_CHANCE_FLAT": 0.0,
      "CRIT_CHANCE_PERCENT": 0.0,
      "CRIT_DAMAGE_FLAT": 0.0,
      "CRIT_DAMAGE_PERCENT": 0.0
    },
    "Shape": [
      [1, 1]
    ]
  }
]
""";

        string filePath = Path.Combine("C://Users//baa2h//Documents//_MYDOCS//InventorySys", $"inventory_test_{Guid.NewGuid():N}.json");
        File.WriteAllText(filePath, json);
        return filePath;
    }

    // Helper used by the tests to assert a subset of the player's aggregate stats without repeating the same assertion pattern.
    private static void AssertPlayerStats(Player player, params (StatType StatType, float ExpectedValue)[] expectedStats)
    {
        foreach (var (statType, expectedValue) in expectedStats)
        {
            Assert.Equal(expectedValue, player.Stats[statType]);
        }
    }

    [Fact]
    public void ItemDatabase_LoadsJsonAndCreatesInstance()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Load the JSON data so the database has item definitions to work with.
            ItemDatabase.instance.Initialize(filePath);
            // Create an item instance from the database entry for the crossblade item.
            ItemInstance instance = ItemDatabase.instance.CreateInstance("crossblade");

            // Verify the item definition preserved the expected name and type after loading.
            Assert.Equal("Crossblade", instance.ItemDefinition.Name);
            Assert.Equal(ItemType.WEAPON, instance.ItemDefinition.ItemType);

            // Check that the item shape was deserialized correctly for placement logic.
            int[,] shape = instance.GetShape();
            Assert.Equal(3, shape.GetLength(0));
            Assert.Equal(4, shape.GetLength(1));
            Assert.Equal(1, shape[1, 0]);
            Assert.Equal(1, shape[1, 1]);
            Assert.Equal(1, shape[2, 3]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ItemDatabase_CreateInstanceWithUnknownId_ThrowsArgumentException()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Initialize the database from the test JSON file.
            ItemDatabase.instance.Initialize(filePath);
            // Ensure the system rejects requests for item ids that are not present in the database.
            Assert.Throws<ArgumentException>(() => ItemDatabase.instance.CreateInstance("unknown_item"));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_ReturnsMinusOneWhenOutOfRange()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Attempt to place an item outside the inventory bounds.
            ItemDatabase.instance.Initialize(filePath);
            // Create the helmet item from the database so it can be inserted.
            ItemInstance instance = ItemDatabase.instance.CreateInstance("studded_helmet");
            Inventory inventory = new(4, 4);
            Player player = new();
            inventory.AttachPlayer(player);

            // Insert the item at an out-of-range position.
            int result = inventory.Insert(instance, 2, 2, out ItemInstance? displaced);

            // The player should have no stat gain because the insert should fail.
            AssertPlayerStats(player, (StatType.HP_FLAT, 0f));

            // The insertion should return -1 and leave no displaced item.
            Assert.Equal(-1, result);
            Assert.Null(displaced);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_ReturnsZeroForValidPlacement()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Place the helmet inside the inventory bounds.
            ItemDatabase.instance.Initialize(filePath);
            // Create the helmet item from the database.
            ItemInstance instance = ItemDatabase.instance.CreateInstance("studded_helmet");
            Inventory inventory = new(5, 5);
            Player player = new();
            inventory.AttachPlayer(player);

            // Insert the item at a valid location.
            int result = inventory.Insert(instance, 1, 1, out ItemInstance? displaced);

            // The player should receive the helmet's health stat.
            AssertPlayerStats(player, (StatType.HP_FLAT, 22f));

            // The insertion should succeed and not displace any item.
            Assert.Equal(0, result);
            Assert.Null(displaced);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_MatchesExpectedLayoutForCrossShape()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Insert the cross-shaped weapon at a specific coordinate.
            ItemDatabase.instance.Initialize(filePath);
            // Create the crossblade item from the database.
            ItemInstance item = ItemDatabase.instance.CreateInstance("crossblade");
            Inventory inventory = new(6, 6);
            Player player = new();
            inventory.AttachPlayer(player);

            // Insert the item and capture any displaced item.
            int result = inventory.Insert(item, 2, 1, out ItemInstance? displaced);

            // The player should gain the weapon's attack and crit stats.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 18f), (StatType.CRIT_CHANCE_FLAT, 1.5f));
            IReadOnlyList<IReadOnlyList<int>> expectedLayout = new List<IReadOnlyList<int>>
            {
                new List<int> { 0, 0, 0, 0, 0, 0 },
                new List<int> { 0, 0, 0, 1, 0, 0 },
                new List<int> { 0, 0, 1, 1, 1, 0 },
                new List<int> { 0, 0, 0, 1, 0, 1 },
                new List<int> { 0, 0, 0, 0, 0, 0 },
                new List<int> { 0, 0, 0, 0, 0, 0 }
            };

            Assert.Equal(0, result);
            Assert.Null(displaced);
            Assert.True(inventory.MatchesLayout(expectedLayout, new Dictionary<int, ItemInstance> { { 1, item } }));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_MatchesExpectedLayoutForMultipleItems()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Insert three items into the same inventory grid.
            ItemDatabase.instance.Initialize(filePath);
            // Create the single-tile and double-tile items.
            ItemInstance first = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance second = ItemDatabase.instance.CreateInstance("double_tile");
            ItemInstance third = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(4, 4);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place each item at a different coordinate.
            inventory.Insert(first, 0, 0, out _);
            inventory.Insert(second, 2, 0, out _);
            inventory.Insert(third, 1, 2, out _);

            // The player should receive the combined attack and health bonuses from all placed items.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 4f), (StatType.HP_FLAT, 4f));

            IReadOnlyList<IReadOnlyList<int>> expectedLayout = new List<IReadOnlyList<int>>
            {
                new List<int> { 1, 0, 2, 2 },
                new List<int> { 0, 0, 0, 0 },
                new List<int> { 0, 3, 0, 0 },
                new List<int> { 0, 0, 0, 0 }
            };

            Assert.True(inventory.MatchesLayout(expectedLayout, new Dictionary<int, ItemInstance>
            {
                { 1, first },
                { 2, second },
                { 3, third }
            }));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_DisplacesSingleOverlappingItem()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Replace one item with another in the same inventory slot.
            ItemDatabase.instance.Initialize(filePath);
            // Create two identical single-tile items.
            ItemInstance existing = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance incoming = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(3, 3);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place the original item first, then insert the replacement in the same spot.
            inventory.Insert(existing, 1, 0, out _);
            int result = inventory.Insert(incoming, 1, 0, out ItemInstance? displaced);

            // The player should only reflect the current item in the slot, so the stat stays at the single-tile value.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 1f), (StatType.HP_FLAT, 1f));
            // The operation should report that one item was displaced.
            Assert.Equal(1, result);
            Assert.Same(existing, displaced);
            Assert.Same(incoming, inventory._inventory[0][1]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_ReturnsTwoWhenMultipleItemsOverlap()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Try to place a double-tile item onto two occupied cells.
            ItemDatabase.instance.Initialize(filePath);
            // Create two single-tile items and one double-tile item.
            ItemInstance first = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance second = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance incoming = ItemDatabase.instance.CreateInstance("double_tile");
            Inventory inventory = new(4, 4);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place the two single-tile items first.
            inventory.Insert(first, 1, 0, out _);
            inventory.Insert(second, 2, 0, out _);
            // Attempt the conflicting placement.
            int result = inventory.Insert(incoming, 1, 0, out ItemInstance? displaced);

            // The player should keep the stats from the existing items only.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 2f), (StatType.HP_FLAT, 2f));
            // The operation should report a conflict because multiple items overlap.
            Assert.Equal(2, result);
            Assert.Null(displaced);
            Assert.Same(first, inventory._inventory[0][1]);
            Assert.Same(second, inventory._inventory[0][2]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_AllowsMultipleValidPlacementsInSameInventory()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Insert two non-overlapping items into the same inventory.
            ItemDatabase.instance.Initialize(filePath);
            // Create two single-tile items.
            ItemInstance first = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance second = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(4, 4);
            Player player = new();
            inventory.AttachPlayer(player);

            // Insert both items at different coordinates.
            int firstResult = inventory.Insert(first, 0, 0, out ItemInstance? firstDisplaced);
            int secondResult = inventory.Insert(second, 2, 0, out ItemInstance? secondDisplaced);

            // Both insertions should succeed without displacement.
            Assert.Equal(0, firstResult);
            Assert.Null(firstDisplaced);
            Assert.Equal(0, secondResult);
            // The player should gain the combined stats from both items.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 2f), (StatType.HP_FLAT, 2f));
            Assert.Null(secondDisplaced);
            Assert.Same(first, inventory._inventory[0][0]);
            Assert.Same(second, inventory._inventory[0][2]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_AllowsThreeValidPlacementsSequentially()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Insert three items in sequence at different positions.
            ItemDatabase.instance.Initialize(filePath);
            // Create the items that will be placed.
            ItemInstance first = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance second = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance third = ItemDatabase.instance.CreateInstance("double_tile");
            Inventory inventory = new(5, 5);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place each item one after another.
            int firstResult = inventory.Insert(first, 0, 0, out _);
            int secondResult = inventory.Insert(second, 2, 0, out _);
            int thirdResult = inventory.Insert(third, 0, 2, out ItemInstance? displaced);

            // All insertions should succeed and keep the items in place.
            Assert.Equal(0, firstResult);
            Assert.Equal(0, secondResult);
            Assert.Equal(0, thirdResult);
            // The player should reflect the stats from all three items.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 4f), (StatType.HP_FLAT, 4f));
            Assert.Null(displaced);
            Assert.Same(first, inventory._inventory[0][0]);
            Assert.Same(second, inventory._inventory[0][2]);
            Assert.Same(third, inventory._inventory[2][0]);
            Assert.Same(third, inventory._inventory[2][1]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_DisplacedItemCanBePlacedInNewValidLocation()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Replace an existing item and then move the displaced item to a new valid slot.
            ItemDatabase.instance.Initialize(filePath);
            // Create the original and incoming single-tile items.
            ItemInstance original = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance incoming = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(4, 4);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place the original item, then replace it and relocate the displaced item.
            inventory.Insert(original, 0, 0, out _);
            int replaceResult = inventory.Insert(incoming, 0, 0, out ItemInstance? displaced);
            int relocateResult = inventory.Insert(displaced!, 3, 0, out ItemInstance? secondDisplaced);

            // The replacement should report one displaced item and the relocation should succeed.
            Assert.Equal(1, replaceResult);
            Assert.Same(original, displaced);
            Assert.Equal(0, relocateResult);
            // The player should still reflect the active single-tile item stats.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 2f), (StatType.HP_FLAT, 2f));
            Assert.Null(secondDisplaced);
            Assert.Same(original, inventory._inventory[0][3]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_DisplacedItemCanBeReplacedAfterAnotherInsertion()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Replace an item again and move the displaced item to another slot.
            ItemDatabase.instance.Initialize(filePath);
            // Create three single-tile items for the sequence.
            ItemInstance first = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance second = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance third = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(5, 5);
            Player player = new();
            inventory.AttachPlayer(player);

            // Insert the first two items, then replace the first one and relocate it.
            inventory.Insert(first, 0, 0, out _);
            inventory.Insert(second, 1, 0, out _);
            int replaceResult = inventory.Insert(third, 0, 0, out ItemInstance? displaced);
            int relocateResult = inventory.Insert(displaced!, 2, 0, out ItemInstance? secondDisplaced);

            // The replacement should again report one displaced item and the relocation should succeed.
            Assert.Equal(1, replaceResult);
            Assert.Same(first, displaced);
            Assert.Equal(0, relocateResult);
            // The player should reflect the three active single-tile items in the inventory.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 3f), (StatType.HP_FLAT, 3f));
            Assert.Null(secondDisplaced);
            Assert.Same(first, inventory._inventory[0][2]);
            Assert.Same(second, inventory._inventory[0][1]);
            Assert.Same(third, inventory._inventory[0][0]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Inventory_Insert_RefusesPlacementWhenDisplacedItemCannotFitElsewhere()
    {
        string filePath = CreateJsonFile();

        try
        {
            // Try to relocate a displaced item to a position outside the available inventory space.
            ItemDatabase.instance.Initialize(filePath);
            // Create the items involved in the replacement.
            ItemInstance existing = ItemDatabase.instance.CreateInstance("single_tile");
            ItemInstance incoming = ItemDatabase.instance.CreateInstance("single_tile");
            Inventory inventory = new(2, 2);
            Player player = new();
            inventory.AttachPlayer(player);

            // Place the original item, then replace it and attempt to move the displaced one out of range.
            inventory.Insert(existing, 0, 0, out _);
            int replaceResult = inventory.Insert(incoming, 0, 0, out ItemInstance? displaced);
            int relocateResult = inventory.Insert(displaced!, 2, 0, out ItemInstance? secondDisplaced);

            // The replacement should report one displaced item and the relocation should fail.
            Assert.Equal(1, replaceResult);
            Assert.Same(existing, displaced);
            Assert.Equal(-1, relocateResult);
            // The player should still only reflect the one active single-tile item.
            AssertPlayerStats(player, (StatType.ATK_FLAT, 1f), (StatType.HP_FLAT, 1f));
            Assert.Null(secondDisplaced);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Stash_ItemsCanBeMovedToInventoryAndBackWithoutAffectingStatsUntilEquipped()
    {
        ItemDefinition weaponDefinition = new()
        {
            Id = "test_weapon",
            Name = "Test Weapon",
            Description = "A test weapon",
            ItemType = ItemType.WEAPON,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 1
        };
        weaponDefinition.BaseStats[StatType.ATK_FLAT] = 10f;

        ItemInstance weapon = new(weaponDefinition);
        Inventory inventory = new(3, 3);
        Player player = new();
        inventory.AttachPlayer(player);

        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));

        player.Stash.Add(weapon);
        Assert.True(player.Stash.Contains(weapon));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));

        bool movedToInventory = player.Stash.MoveToInventory(weapon, inventory, 0, 0, out ItemInstance? displaced);

        Assert.True(movedToInventory);
        Assert.Null(displaced);
        Assert.False(player.Stash.Contains(weapon));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));

        bool movedToStash = inventory.MoveItemToStash(weapon, player.Stash);

        Assert.True(movedToStash);
        Assert.True(player.Stash.Contains(weapon));
        AssertPlayerStats(player, (StatType.ATK_FLAT, 0f));
    }

    [Fact]
    public void Inventory_GemsCanBeAppliedToItemsAndIncreaseTheirStats()
    {
        ItemDefinition weaponDefinition = new()
        {
            Id = "test_weapon",
            Name = "Test Weapon",
            Description = "A test weapon",
            ItemType = ItemType.WEAPON,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 2
        };
        weaponDefinition.BaseStats[StatType.ATK_FLAT] = 10f;

        ItemDefinition gemDefinition = new()
        {
            Id = "test_gem",
            Name = "Test Gem",
            Description = "A test gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } }
        };
        gemDefinition.BaseStats[StatType.ATK_FLAT] = 3f;
        gemDefinition.BaseStats[StatType.HP_FLAT] = 2f;

        ItemInstance weapon = new(weaponDefinition);
        ItemInstance gem = new(gemDefinition);
        Inventory inventory = new(3, 3);
        Player player = new();
        inventory.AttachPlayer(player);

        inventory.Insert(weapon, 0, 0, out _);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f));

        bool applied = inventory.ApplyGemToItem(weapon, gem);

        Assert.True(applied);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 13f), (StatType.HP_FLAT, 2f));

        bool removed = inventory.RemoveGemFromItem(weapon, gem);

        Assert.True(removed);
        AssertPlayerStats(player, (StatType.ATK_FLAT, 10f), (StatType.HP_FLAT, 0f));
    }

    [Fact]
    public void Inventory_PlayerStatsUpdateWhenItemsAreAddedAndRemoved()
    {
        string filePath = CreateJsonFile();

        try
        {
            ItemDatabase.instance.Initialize(filePath);
            ItemInstance weapon = ItemDatabase.instance.CreateInstance("crossblade");
            ItemInstance helmet = ItemDatabase.instance.CreateInstance("studded_helmet");
            Inventory inventory = new(6, 6);
            Player player = new();

            inventory.AttachPlayer(player);

            // Adding the weapon should raise attack and crit chance.
            inventory.Insert(weapon, 0, 0, out _);
            AssertPlayerStats(player, (StatType.ATK_FLAT, 18f), (StatType.CRIT_CHANCE_FLAT, 1.5f));

            // Adding the helmet should add health while keeping the weapon buffs active.
            inventory.Insert(helmet, 2, 0, out _);
            AssertPlayerStats(player, (StatType.ATK_FLAT, 18f), (StatType.CRIT_CHANCE_FLAT, 1.5f), (StatType.HP_FLAT, 22f));

            // Removing the weapon should remove its attack and crit buffs.
            inventory.RemoveItem(weapon, out _);
            AssertPlayerStats(player, (StatType.HP_FLAT, 22f));

            // Removing the helmet should leave the player with no active item buffs.
            inventory.RemoveItem(helmet, out _);
            AssertPlayerStats(player, (StatType.ATK_FLAT, 0f), (StatType.CRIT_CHANCE_FLAT, 0f), (StatType.HP_FLAT, 0f));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
