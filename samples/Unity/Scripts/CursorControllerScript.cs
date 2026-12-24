using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class CursorControllerScript : MonoBehaviour
{
    [SerializeField]
    private GameObject slotPrefab;
    [SerializeField]
    private AudioClip SFX_itemPickUp;
    [SerializeField] 
    private AudioClip SFX_itemDrop;
    // Make the Mono class itself the static instance
    public static CursorControllerScript Instance { get; private set; }

    private CursorHolder cursorInstance;

    private Sprite curSprite;
    private float slotLength;
    float cursorOffsetX = 0f;
    float cursorOffsetY = 0f;
    private AudioSource audioSource;

    public int RelativePosX => cursorInstance?.RelativePosX ?? 0;
    public int RelativePosY => cursorInstance?.RelativePosY ?? 0;

    private void Awake()
    {
        // Enforce the singleton pattern properly in Unity
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        slotLength = slotPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        // Initialize your holder
        cursorInstance = new CursorHolder();
    }

    public void Update()
    {
        
        
        // Safe null-check in case Awake hasn't run yet
        if (cursorInstance?.CurrentItem is ItemInstance heldItem)
        {
            Cursor.visible = false;
            if (GetComponent<SpriteRenderer>().sprite == null || GetComponent<SpriteRenderer>().sprite != curSprite)
            {
                curSprite = Resources.Load<Sprite>(heldItem.ItemDefinition.SpritePath);
                GetComponent<SpriteRenderer>().sprite = curSprite;
            }
            else
            {
                var newSprite = Resources.Load<Sprite>(heldItem.ItemDefinition.SpritePath);
                if (newSprite != curSprite)
                {
                    curSprite = newSprite;
                    GetComponent<SpriteRenderer>().sprite = curSprite;
                }
            }
            var orientation = heldItem.CurrentOrientation;
            switch (orientation)
            {
                case ItemInstance.Orientation.Top:
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                    break;
                case ItemInstance.Orientation.Bottom:
                    transform.rotation = Quaternion.Euler(0, 0, 180);
                    // Render item facing down
                    break;
                case ItemInstance.Orientation.Left:
                    transform.rotation = Quaternion.Euler(0, 0, 90);
                    // Render item facing left
                    break;
                case ItemInstance.Orientation.Right:
                    transform.rotation = Quaternion.Euler(0, 0, 270);
                    // Render item facing right
                    break;
            }
            //UpdateItemOffset(cursorInstance.CurrentItem);
            transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()).x + cursorOffsetX, Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()).y + cursorOffsetY, 0);
        }
        else
        {
            GetComponent<SpriteRenderer>().sprite = null;
            Cursor.visible = true;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (CurrentItemInstance != null)
            {
                cursorInstance.RotateClockwise();
                UpdateItemOffset(CurrentItemInstance);
            }
        }

    }
    private void UpdateItemOffset(ItemInstance item)
    {
        int[,] shape = item.GetShape();
        int itemWidth = shape.GetLength(1);
        int itemHeight = shape.GetLength(0);
        cursorOffsetX = (itemWidth - 1) * 0.5f * slotLength - slotLength * cursorInstance.RelativePosX;
        cursorOffsetY = (itemHeight - 1) * -0.5f * slotLength + slotLength * cursorInstance.RelativePosY;
    }
    public void ClickOnGrid(GridInventory grid, int x, int y)
    {
        if (cursorInstance == null) return;
        if(cursorInstance.Click(grid, x, y))
        {
            if (CurrentItemInstance != null)
            {
                audioSource.PlayOneShot(SFX_itemPickUp);
                UpdateItemOffset(CurrentItemInstance);
            }
            else
            {
                audioSource.PlayOneShot(SFX_itemDrop);
            }
        }
        Debug.Log($"Clicked on grid at ({x}, {y}). Current item: {(CurrentItemInstance?.DisplayName ?? "None")}");
    }

    public void ClickOnStash(Stash stash, ItemInstance item)
    {
        cursorInstance?.Click(stash, item);
    }

    public ItemInstance CurrentItemInstance => cursorInstance?.CurrentItem as ItemInstance;
}
