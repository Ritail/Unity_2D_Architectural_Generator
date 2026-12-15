# Procedural Dungeon Generator

*[Version française](README.md)*

Procedural 2D dungeon generation on Tilemaps.
Pipeline: **BSP → room removal → Delaunay → Kruskal → corridors/doors → walls**.

The result only depends on the **seed**: same seed = same dungeon.

---

## Installation

Three ways to import the component into another Unity project (6000.0 or newer):

1. **Copy the folder** `ProceduralDungeonGenerator` into the target project's `Assets` folder.
2. **Unity Package**: right-click the folder → *Export Package...* → import the `.unitypackage` into the other project.
3. **Package Manager (Git)**: *Window → Package Manager → + → Add package from git URL*:
   ```
   https://github.com/Ritail/Unity_2D_Architectural_Generator.git?path=Assets/ProceduralDungeonGenerator
   ```

The package only depends on the built-in **Tilemap** module (`com.unity.modules.tilemap`).

---

## Scene setup

1. Create **two Grids**, each with a **Tilemap**:
   - one for **rooms and corridors** (Cell Size = 1, 1);
   - one for **walls** (its Cell Size is automatically set to `1 / Wall Scale`).
   To block the player, add a `TilemapCollider2D` to the wall Tilemap.
2. Create an empty GameObject and add the component
   **Architectural Generator → Dungeon Generator (GameManager)**.
3. Assign both Tilemaps and both tiles in the **2. RENDERING (TILEMAPS)** category.
4. Set the **Starting Area** (for example Position 0,0 / Size 60,60) and the **Split Depth**.
5. Enter Play Mode, or right-click the component → **Generate** (and **Clear** to erase).

---

## Settings (Inspector)

| Category | Setting | Effect |
|---|---|---|
| **1. Generation** | Seed | Random seed. |
| | Initial Room | Rectangle split into rooms (in cells). |
| | Split Depth | Number of splits: higher = more, smaller rooms. |
| | Split Percentage | Cut position in % (min, max). |
| | Remove Room Percentage | % of rooms removed (min, max). |
| **2. Rendering** | Tilemaps / Tiles | Where and with what to draw. |
| | Wall Scale | Wall thinness (1 room cell = N×N wall cells). |
| **3. Display** | Show Corridors / Walls, colors | Display only, does not regenerate the dungeon. |
| **4. Debug** | Gizmos | Triangulation, spanning tree, room centers (Scene view). |

---

## Contents

| Script | Role |
|---|---|
| `GameManager` | Component to put in the scene: drives generation and display. |
| `RoomGenerator` | BSP splitting and random room removal. |
| `DelaunayTriangulation` | Graph of neighboring rooms (Bowyer-Watson). |
| `Kruskal` | Minimum spanning tree: keeps the shortest links. |
| `CorridorGenerator` | Door if two rooms touch, otherwise an L-shaped corridor. |
| `WallGenerator` | Scaled-up grid containing the walls. |
| `Room`, `Edge`, `Triangle`, `CellType` | Data types. |

All scripts are in the `Unity2DArchitecturalGenerator` namespace and the
`Unity2DArchitecturalGenerator.DungeonGenerator` assembly.
