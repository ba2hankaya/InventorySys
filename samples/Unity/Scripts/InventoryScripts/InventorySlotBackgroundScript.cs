using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InventorySlotBackgroundScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private Color hoverColor = Color.white;
    private Color originalColor;

    public int XValue { get; private set; }
    public int YValue { get; private set; }

    public Action<int, int> OnSlotClicked;

    public Action<ItemInstance, int, int> OnSlotEntered;

    public Action OnSlotExited;

    private bool isHovered = false;

    public void Initialize(int x, int y)
    {
        XValue = x;
        YValue = y;
    }
    public void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    public void Update()
    {
        if(Keyboard.current.rKey.wasPressedThisFrame && isHovered)
        {
            if (CursorControllerScript.Instance.CurrentItemInstance != null)
            {
                OnSlotEntered?.Invoke(CursorControllerScript.Instance.CurrentItemInstance, XValue - CursorControllerScript.Instance.RelativePosX, YValue - CursorControllerScript.Instance.RelativePosY);
            }
            else
            {
                spriteRenderer.color = hoverColor;
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        if(CursorControllerScript.Instance.CurrentItemInstance != null)
        {
            OnSlotEntered?.Invoke(CursorControllerScript.Instance.CurrentItemInstance, XValue - CursorControllerScript.Instance.RelativePosX, YValue - CursorControllerScript.Instance.RelativePosY);
        }
        else
        {
            spriteRenderer.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        OnSlotExited?.Invoke();
        spriteRenderer.color = originalColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnSlotClicked?.Invoke(XValue, YValue);
        Debug.Log("Slot Received click and invoked.");
        OnPointerEnter(eventData);
    }
}
