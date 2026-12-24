# Unity inventory example

[View the demo](../../docs/inventory-demo.gif) · [Browse the scripts](Scripts) · [C# quick start](../../README.md#quick-start)

These six scripts connect InventorySys to a 2D Unity scene. The demo uses Unity 6000.5.3f1, the Input System, and uGUI's EventSystem. Supply your own scene, prefabs, sprites, and sound clips. The library DLL is built from source.

## Set up one grid

1. Run the [build command](../../README.md#build-and-test). Copy `src/InventorySys/bin/Release/netstandard2.1/InventorySys.dll` into your project's `Assets/Plugins/` and copy [Scripts](Scripts) into `Assets/`.
2. Use an orthographic camera tagged `MainCamera` with a `Physics2DRaycaster`. Add an EventSystem with an `InputSystemUIInputModule`. The slot sprites receive pointer events through their 2D colliders.
3. Create a square slot prefab with a `SpriteRenderer`, a `BoxCollider2D`, and [InventorySlotBackgroundScript](Scripts/InventoryScripts/InventorySlotBackgroundScript.cs). Create a separate item prefab with a `SpriteRenderer`. Set the item sprite to draw above the slots.
4. Add [GridInventoryController](Scripts/InventoryScripts/GridInventoryController.cs), [GridInventoryRenderer](Scripts/InventoryScripts/GridInventoryRenderer.cs), and [GridInventoryInitializer](Scripts/InventoryScripts/GridInventoryInitializer.cs) to one GameObject. Assign the two prefabs and a background transform with a resizable `SpriteRenderer` to the renderer. The initializer creates a 5×5 grid by default.
5. Add [CursorControllerScript](Scripts/CursorControllerScript.cs), a `SpriteRenderer`, and an `AudioSource` to a separate GameObject. Assign the slot prefab and pickup and drop clips. Set the cursor sprite to draw above the items.
6. Place sprites named `blue_gem`, `glock`, and `enchanted_charm` in `Assets/Resources/Sprites/Items/`, or change the three `SpritePath` values in `GridInventoryController.createTestItems()` to match your sprites.

For the second grid in the video, add a separate player object with [PlayerScript](Scripts/InventoryScripts/PlayerScript.cs). Give it a child grid with the same controller and renderer setup. Leave the initializer off that grid because the player supplies its own 3×3 inventory.

## Try it in Play Mode

| Input | Action |
| --- | --- |
| **T** | Add the example items to each grid with room. |
| **Click a cell** | Pick up, place, or swap an item. |
| **R** | Rotate the held item clockwise around the grabbed cell. |
| **A** / **S** | Add a row / column to each active grid. |

Grab the tip of the T-shaped item and press **R**. The tip stays under the pointer. Green marks available cells, yellow marks an item that would be displaced, and red marks an invalid placement.
