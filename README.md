# InventorySys

A C# grid inventory library for games. Pick up an item by any occupied cell, rotate it, and the same cell stays under the cursor. Items can have irregular shapes, so another item can fit inside a gap.

![Unity demo showing a T-shaped item rotating around the grabbed cell and moving between two inventory grids](docs/inventory-demo.gif)

[Unity scripts](samples/Unity/Scripts) · [Scene setup](samples/Unity/README.md)

## Player stats, gems, and stash

- **[Player stats](src/InventorySys/Player.cs)** update when you equip or remove an item. A sword that occupies three cells contributes its attack bonus once.
- **[Gem application](src/InventorySys/GemApplyTable.cs)** uses separate slots for an item and a gem. Call `ApplyGem()` to socket the gem if the item has room. Adding or removing a gem on equipped gear updates the player's stats immediately.
- **[Stash](src/InventorySys/Stash.cs)** stores unequipped items and loose gems. Stashing a sword removes its bonuses from the player but keeps its gems attached. Equip it again to restore those bonuses.

## Quick start

The library targets .NET Standard 2.1 and runs independently of Unity. Reference [InventorySys.csproj](src/InventorySys/InventorySys.csproj) from a C# project. This example runs in a console app with `System` imported.

```csharp
var grid = new GridInventory(5, 5);
var item = new ItemInstance(new ItemDefinition
{
    Id = "tee",
    Name = "T piece",
    ItemType = ItemType.GENERIC,
    Shape = new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }
});

var cursor = new CursorHolder();
if (grid.Insert(item, 0, 0, out _) != 0)
    throw new InvalidOperationException("The item did not fit.");

cursor.Click(grid, 1, 0);   // Grab the top cell of the T.
cursor.RotateClockwise();
cursor.Click(grid, 3, 2);   // Drop that same cell at (3, 2).

Console.WriteLine(ReferenceEquals(grid.ItemMatrix[2][3], item)); // True
```

Coordinates start at the top left. Methods take `(x, y)`, while `ItemMatrix` uses `[y][x]`. A zero in the shape leaves the cell free.

## Placement rules

| Proposed placement | What happens on click |
| --- | --- |
| Empty cells | The item lands in the grid. |
| One other item | The two items swap. The displaced item moves to the cursor. |
| Overlaps multiple items or extends outside the grid | The grid stays unchanged and the cursor keeps the item. |

Use [GridInventory](src/InventorySys/GridInventory.cs) for a standalone grid or `player.Inventory` for equipped gear. [ItemDatabase](src/InventorySys/ItemDatabase.cs) loads item definitions from JSON.

## Build and test

Run these commands from the repository root with the .NET 10 SDK. The [xUnit tests](tests/InventorySys.Tests) cover rotation, placement, stash transfers, gem bonuses, and JSON loading.

```sh
dotnet build src/InventorySys/InventorySys.csproj -c Release
dotnet test tests/InventorySys.Tests/InventorySys.Tests.csproj
```
