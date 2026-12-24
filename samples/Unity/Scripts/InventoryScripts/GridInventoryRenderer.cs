using System;
using System.Collections.Generic;
using UnityEngine;

public class GridInventoryRenderer : MonoBehaviour
{
    [SerializeField]
    private GameObject inventorySlotPrefab;
    [SerializeField]
    private Transform T_InventoryBackground;
    [SerializeField]
    private float paddingEachSide;
    [SerializeField]
    private float paddingTop;
    [SerializeField]
    private float paddingBottom;
    [SerializeField]
    private GameObject itemRenderPrefab;
    [SerializeField]
    private Color itemPlacementShadowColor = Color.green;
    [SerializeField]
    private Color itemPlacementInvalidColor = Color.red;
    [SerializeField]
    private Color itemDisplacementColor = Color.yellow;

    public Action<int, int> OnSlotClicked;
    public Action<ItemInstance, int, int> OnSlotEntered;
    public Action OnSlotExited;

    private readonly List<List<GameObject>> slots = new();
    private readonly List<GameObject> renderedItems = new();
    private GridInventory gridInventory;

    public void Initialize(GridInventory inventory)
    {
        gridInventory = inventory;
        ResizeMenu();
        CreateMissingSlots();
        RepositionSlots();
        RenderItems();
    }

    public void Refresh(GridInventory inventory)
    {
        gridInventory = inventory;
        ResizeMenu();
        CreateMissingSlots();
        RepositionSlots();
        RenderItems();
    }

    public void ResetSlotColors()
    {
        foreach (List<GameObject> row in slots)
        {
            foreach (GameObject slot in row)
            {
                if (slot != null)
                {
                    slot.GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
        }
    }

    public void ShowPlacementPreview(GridInventory inventory, ItemInstance itemInstance, int x, int y)
    {
        gridInventory = inventory;
        ResetSlotColors();
        List<GridInventory.Coordinate> coordinates = gridInventory.GetOverlappingCoordinates(itemInstance, x, y);
        bool outOfBounds = !GridInventory.IsItemInBounds(itemInstance, x, y, gridInventory.SizeX, gridInventory.SizeY);
        List<IItem> coincidingItems = outOfBounds ? new List<IItem>() : gridInventory.GetCoincidingItems(itemInstance, x, y);

        foreach (GridInventory.Coordinate coordinate in coordinates)
        {
            if (!IsInBounds(coordinate.x, coordinate.y))
            {
                continue;
            }

            Color color = itemPlacementShadowColor;
            if (outOfBounds || coincidingItems.Count > 1)
            {
                color = itemPlacementInvalidColor;
            }
            else if (coincidingItems.Count == 1 && coincidingItems[0] != itemInstance)
            {
                color = gridInventory.ItemMatrix[coordinate.y][coordinate.x] == coincidingItems[0]
                    ? itemDisplacementColor
                    : itemPlacementShadowColor;
            }

            slots[coordinate.y][coordinate.x].GetComponent<SpriteRenderer>().color = color;
        }
    }

    public void RenderItems()
    {
        foreach (GameObject item in renderedItems)
        {
            Destroy(item);
        }
        renderedItems.Clear();

        HashSet<ItemInstance> renderedItemsSet = new();
        foreach (var row in gridInventory.ItemMatrix)
        {
            foreach (var item in row)
            {
                if (item is not ItemInstance itemInstance || itemInstance == ItemInstance.EMPTY_SLOT || !renderedItemsSet.Add(itemInstance))
                {
                    continue;
                }

                renderedItems.Add(RenderItem(itemInstance));
            }
        }
    }

    private void ResizeMenu()
    {
        float slotWidth = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float slotHeight = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.y;
        float width = paddingEachSide * 2 + gridInventory.SizeX * slotWidth;
        float height = paddingTop + paddingBottom + gridInventory.SizeY * slotHeight;
        T_InventoryBackground.GetComponent<SpriteRenderer>().size = new Vector2(width, height);
    }

    private void CreateMissingSlots()
    {
        while (slots.Count < gridInventory.SizeY)
        {
            slots.Add(new List<GameObject>());
        }

        for (int y = 0; y < gridInventory.SizeY; y++)
        {
            while (slots[y].Count < gridInventory.SizeX)
            {
                slots[y].Add(null);
            }

            for (int x = 0; x < gridInventory.SizeX; x++)
            {
                if (slots[y][x] == null)
                {
                    GameObject slot = Instantiate(inventorySlotPrefab, Vector3.zero, Quaternion.identity, transform);
                    InventorySlotBackgroundScript slotScript = slot.GetComponent<InventorySlotBackgroundScript>();
                    slotScript.Initialize(x, y);
                    slotScript.OnSlotClicked += OnSlotClickedHandler;
                    slotScript.OnSlotEntered += OnSlotEnteredHandler;
                    slotScript.OnSlotExited += OnSlotExitedHandler;
                    slots[y][x] = slot;
                }
            }
        }
    }

    private void OnSlotClickedHandler(int a, int b)
    {
        OnSlotClicked.Invoke(a, b);
    }

    private void OnSlotEnteredHandler(ItemInstance instance, int a, int b)
    {
        OnSlotEntered.Invoke(instance, a, b);
    }

    private void OnSlotExitedHandler()
    {
        OnSlotExited.Invoke();
    }

    private void RepositionSlots()
    {
        float worldWidth = T_InventoryBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        float worldHeight = T_InventoryBackground.GetComponent<SpriteRenderer>().bounds.size.y;
        float slotWidth = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float slotHeight = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.y;
        float initialPosX = T_InventoryBackground.position.x - worldWidth / 2 + paddingEachSide + slotWidth / 2;
        float initialPosY = T_InventoryBackground.position.y + worldHeight / 2 - paddingTop - slotHeight / 2;

        for (int y = 0; y < gridInventory.SizeY; y++)
        {
            for (int x = 0; x < gridInventory.SizeX; x++)
            {
                slots[y][x].transform.position = new Vector3(initialPosX + x * slotWidth, initialPosY - y * slotHeight, 0);
            }
        }
    }

    private bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < gridInventory.SizeX && y >= 0 && y < gridInventory.SizeY;
    }

    private GameObject RenderItem(ItemInstance itemInstance)
    {
        float worldWidth = T_InventoryBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        float worldHeight = T_InventoryBackground.GetComponent<SpriteRenderer>().bounds.size.y;
        float slotWidth = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float slotHeight = inventorySlotPrefab.GetComponent<SpriteRenderer>().bounds.size.y;
        float initialPosX = T_InventoryBackground.position.x - worldWidth / 2 + paddingEachSide + slotWidth / 2;
        float initialPosY = T_InventoryBackground.position.y + worldHeight / 2 - paddingTop - slotHeight / 2;
        float worldX = initialPosX + itemInstance.CurrentPosX * slotWidth;
        float worldY = initialPosY - itemInstance.CurrentPosY * slotHeight;

        GameObject itemObject = Instantiate(itemRenderPrefab, new Vector3(worldX, worldY, 0), Quaternion.identity, transform);
        itemObject.GetComponent<SpriteRenderer>().sprite = itemInstance.ItemDefinition.SpritePath == null
            ? null
            : Resources.Load<Sprite>(itemInstance.ItemDefinition.SpritePath);
        itemObject.transform.rotation = Quaternion.Euler(0, 0, itemInstance.CurrentOrientation switch
        {
            ItemInstance.Orientation.Bottom => 180,
            ItemInstance.Orientation.Left => 90,
            ItemInstance.Orientation.Right => 270,
            _ => 0
        });
        return itemObject;
    }
}