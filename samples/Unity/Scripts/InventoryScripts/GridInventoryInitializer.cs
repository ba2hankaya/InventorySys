using UnityEngine;

public class GridInventoryInitializer : MonoBehaviour
{
    [SerializeField]
    private int initialGridSize = 5;
    void Start()
    {
        GridInventoryController gridInventoryController = gameObject.GetComponent<GridInventoryController>();
        GridInventory gridInventory = new GridInventory(initialGridSize, initialGridSize);
        gridInventoryController.Initialize(gridInventory);
    }
}
