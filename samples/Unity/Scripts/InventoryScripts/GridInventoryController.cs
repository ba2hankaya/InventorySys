using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(GridInventoryRenderer))]
public class GridInventoryController : MonoBehaviour
{
    [NonSerialized]
    public GridInventory GridInventory;
    private GridInventoryRenderer gridInventoryRenderer;

    /* TEST */
    public static Dictionary<TestItemType, ItemInstance> createTestItems()
    {
        ItemDefinition singleCellItem = new()
        {
            Id = "singleCell",
            Name = "Single Cell Item",
            Description = "test description",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0,
            SpritePath = "Sprites/Items/blue_gem"
        };
        singleCellItem.BaseStats[StatType.ATK_FLAT] = 10f;

        ItemDefinition doubleCellItem = new()
        {
            Id = "doubleCell",
            Name = "Double Cell Item",
            Description = "test description double",
            ItemType = ItemType.GENERIC,
            Shape = new int[,] { { 1, 1 } },
            MaxGemSocketCount = 1,
            SpritePath = "Sprites/Items/glock"
        };
        doubleCellItem.BaseStats[StatType.ATK_FLAT] = 15f;
        doubleCellItem.BaseStats[StatType.CRIT_CHANCE_FLAT] = 1.5f;
        doubleCellItem.BaseStats[StatType.HP_FLAT] = 20f;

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
            MaxGemSocketCount = 5,
            SpritePath = "Sprites/Items/enchanted_charm"
        };
        tetrisItem.BaseStats[StatType.ATK_FLAT] = 30f;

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
            MaxGemSocketCount = 3
        };
        weirdShape.BaseStats[StatType.HP_FLAT] = 50f;

        ItemDefinition critGem = new()
        {
            Id = "critGem",
            Name = "Critical Gem",
            Description = "test description crit gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        critGem.BaseStats[StatType.CRIT_CHANCE_FLAT] = 5f;

        ItemDefinition attackGem = new()
        {
            Id = "attackGem",
            Name = "Attack Gem",
            Description = "test description attack gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        attackGem.BaseStats[StatType.ATK_FLAT] = 5;

        ItemDefinition healthGem = new()
        {
            Id = "healthGem",
            Name = "Health Gem",
            Description = "test description health gem",
            ItemType = ItemType.GEM,
            Shape = new int[,] { { 1 } },
            MaxGemSocketCount = 0
        };
        healthGem.BaseStats[StatType.HP_FLAT] = 5;

        Dictionary<TestItemType, ItemInstance> ret = new();

        var weirdShapeInstance = new ItemInstance(weirdShape);
        var weirdShapeInstance2 = new ItemInstance(weirdShape);
        var tetrisInstance = new ItemInstance(tetrisItem);
        var doubleCellInstance = new ItemInstance(doubleCellItem);
        var singleCellInstance = new ItemInstance(singleCellItem);
        var critGemInstance = new ItemInstance(critGem);
        var attackGemInstance = new ItemInstance(attackGem);
        var healthGemInstance = new ItemInstance(healthGem);
        var healthGemInstance2 = new ItemInstance(healthGem);

        ret[TestItemType.SingleCell] = singleCellInstance;
        ret[TestItemType.DoubleCell] = doubleCellInstance;
        ret[TestItemType.Tetris] = tetrisInstance;
        ret[TestItemType.WeirdShape] = weirdShapeInstance;
        ret[TestItemType.CritGem] = critGemInstance;
        ret[TestItemType.AttackGem] = attackGemInstance;
        ret[TestItemType.HealthGem] = healthGemInstance;
        ret[TestItemType.HealthGem2] = healthGemInstance2;
        ret[TestItemType.WeirdShape2] = weirdShapeInstance2;
        return ret;
    }
    public enum TestItemType
    {
        SingleCell,
        DoubleCell,
        Tetris,
        WeirdShape,
        WeirdShape2,
        CritGem,
        AttackGem,
        HealthGem,
        HealthGem2
    } 
    /* TEST END */
    public void Initialize(GridInventory gridInventory)
    {
        GridInventory = gridInventory;
        gridInventoryRenderer = GetComponent<GridInventoryRenderer>();
        gridInventoryRenderer.Initialize(gridInventory);
        gridInventoryRenderer.OnSlotClicked += OnSlotClickedHandler;
        gridInventoryRenderer.OnSlotEntered += OnSlotEnteredHandler;
        gridInventoryRenderer.OnSlotExited += OnSlotExitedHandler;
    }

    private void AddTestItems()
    {
        /* TEST */
        var items = createTestItems();
        GridInventory.InsertAtFirstAvailablePosition(items[TestItemType.SingleCell]);
        GridInventory.InsertAtFirstAvailablePosition(items[TestItemType.DoubleCell]);
        GridInventory.InsertAtFirstAvailablePosition(items[TestItemType.Tetris]);
        /* TEST END */
        gridInventoryRenderer.RenderItems();
    }

    private void OnSlotClickedHandler(int x, int y)
    {
        gridInventoryRenderer.ResetSlotColors();
        CursorControllerScript.Instance.ClickOnGrid(GridInventory, x, y);
        gridInventoryRenderer.RenderItems();
        Debug.Log("Inventory received click at position: (" + x + ", " + y + ")");
        DebugCurrentInventoryMatrix();
    }

    private void DebugCurrentInventoryMatrix()
    {
        string matrixString = "Current Inventory Matrix:\n";
        for (int y = 0; y < GridInventory.SizeY; y++)
        {
            for (int x = 0; x < GridInventory.SizeX; x++)
            {
                var itemInstance = GridInventory.ItemMatrix[y][x];
                if (itemInstance == null)
                {
                    matrixString += "[ ] ";
                }
                else
                {
                    matrixString += "[" + itemInstance.ItemDefinition.MaxGemSocketCount + "] ";
                }
            }
            matrixString += "\n";
        }
        Debug.Log(matrixString);
    }

    private void OnSlotEnteredHandler(ItemInstance itemInstance, int x, int y)
    {
        gridInventoryRenderer.ShowPlacementPreview(GridInventory, itemInstance, x, y);
    }

    private void OnSlotExitedHandler()
    {
        gridInventoryRenderer.ResetSlotColors();
    }

    public void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            AddRow();
        }
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            AddColumn();
        }
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            AddTestItems();
        }
    }

    private void AddRow()
    {
        GridInventory.AddRow();
        gridInventoryRenderer.Refresh(GridInventory);
    }

    private void AddColumn()
    {
        GridInventory.AddColumn();
        gridInventoryRenderer.Refresh(GridInventory);
    }
}
