namespace InventorySys.Tests
{
    public class InventoryPlayerStashTests
    {
        private static void AssertPlayerStats(Player player, params (StatType StatType, float ExpectedValue)[] expectedStats)
        {
            foreach (var (statType, expectedValue) in expectedStats)
            {
                Assert.Equal(expectedValue, player.Stats[statType]);
            }
        }

        private enum TestItemType
        {
            SingleCell,
            DoubleCell,
            Tetris,
            WeirdShape,
            CritGem,
            AttackGem,
            HealthGem,
            HealthGem2
        }
        private Dictionary<TestItemType, ItemInstance> createTestItems()
        {
            ItemDefinition singleCellItem = new()
            {
                Id = "singleCell",
                Name = "Single Cell Item",
                Description = "test description",
                ItemType = ItemType.GENERIC,
                Shape = new int[,] { { 1 } },
                MaxGemSocketCount = 0
            };

            ItemDefinition doubleCellItem = new()
            {
                Id = "doubleCell",
                Name = "Double Cell Item",
                Description = "test description double",
                ItemType = ItemType.GENERIC,
                Shape = new int[,] { { 1, 1 } },
                MaxGemSocketCount = 0
            };

            ItemDefinition tetrisItem = new()
            {
                Id = "tetrisItem",
                Name = "Tetris Item",
                Description = "test description tetris",
                ItemType = ItemType.GENERIC,
                Shape = new int[,] 
                { 
                    {0, 1, 0},
                    {1, 1, 1} 
                },
                MaxGemSocketCount = 0
            };

            ItemDefinition weirdShape = new()
            {
                Id = "weirdItem",
                Name = "Weird Item",
                Description = "test description weird",
                ItemType = ItemType.GENERIC,
                Shape = new int[,] 
                { 
                    {0, 1, 0, 1},
                    {1, 1, 1, 0},
                    {1, 0, 0, 1} 
                },
                MaxGemSocketCount = 0
            };
            Dictionary<TestItemType, ItemInstance> ret = new();

            var weirdShapeInstance = new ItemInstance(weirdShape);
            var tetrisInstance = new ItemInstance(tetrisItem);
            var doubleCellInstance = new ItemInstance(doubleCellItem);
            var singleCellInstance = new ItemInstance(singleCellItem);

            ret[TestItemType.SingleCell] = singleCellInstance;
            ret[TestItemType.DoubleCell] = doubleCellInstance;
            ret[TestItemType.Tetris] = tetrisInstance;
            ret[TestItemType.WeirdShape] = weirdShapeInstance;

            return ret;
        }
        private static bool IsGridEmpty(GridInventory inventory)
        {
            foreach (var row in inventory.ItemMatrix)
            {
                foreach (var item in row)
                {
                    if (!ReferenceEquals(item, ItemInstance.EMPTY_SLOT))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        [Fact]
        public void StashInitialization()
        {
            var player = new Player();
            Assert.NotNull(player.Stash);
            Assert.Empty(player.Stash.Items);
        }

        [Fact]
        public void InventoryInitialization()
        {
            var player = new Player();
            Assert.NotNull(player.Inventory);
            Assert.True(IsGridEmpty(player.Inventory));
        }
    }
}
