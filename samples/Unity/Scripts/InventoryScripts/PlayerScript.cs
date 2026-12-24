using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { private set; get; }
    private Player player;
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        player = new Player(3 , 3);
        GridInventoryController gridInventoryController = gameObject.GetComponentInChildren<GridInventoryController>();
        gridInventoryController.Initialize(player.Inventory);
    }
}
