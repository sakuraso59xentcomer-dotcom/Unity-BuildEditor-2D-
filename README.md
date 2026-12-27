# Unity Build Editor 2D

A building mode with autotiling for 2D games in Unity.

## Contents
- [Requirements](#requirements)
- [Features](#features)
- [Project structure](#project-structure)
- [Installation](#installation)
- [Creating a block](#creating-a-block)
- [Scene requirements](#scene-requirements)
- [Settings](#settings)
- [Build grid (optional)](#build-grid-optional)
- [Demo scene](#demo-scene)

## Requirements
- Unity 6000.7.1f1 (not tested on other versions)
- C#

## Features
- Place, rotate and remove blocks
- Autotiling in 4 directions
- Blocks of different shapes within a 3 by 3 grid
- Forbidden zones and a building distance limit

## Project structure
```text
BuildEditor/     main system: scripts, shader
Preview Scene/   demo project
```

## Installation
1. Copy `BuildEditor/` into the `Assets` folder of your project.
2. Copy `BlocksSO.cs` and `ItemDataSO.cs` from `Preview Scene/Assets/Scripts/SO/`.
3. Move `BlockSOEditor.cs` into an `Editor` folder.
4. In `BuildEditor.cs`, replace the demo inventory, build hotbar and player with your own.

## Creating a block
1. In Assets: **Create → Inventory → Blocks**.
2. Set the icon and the prefab.
3. Mark the cells the block occupies.
4. For walls, enable `useAutoTile` and add 16 sprites. Add `AutoTiling` and a `Collider2D` with **Is Trigger** to the prefab.

### Block prefab
- A `SpriteRenderer` is required (on the object itself or a child): without it the placing animation throws an error.
- For autotiling, add `AutoTiling` and a `Collider2D` with **Is Trigger** to the root, then fill in the `AutoTiling` script settings in the Inspector:
  - `_block`: the asset of this block (a ScriptableObject of type `Blocks`);
  - `_spriteRenderer`: the sprite renderer of the prefab;
  - `blockLayer`: the layer of the prefab;
  - `gridSize`: the `Grid` cell size (1 in the demo).

### Order of the 16 sprites
1. Enable `useAutoTile`: the **AutoTile Sprites (16)** list appears.
2. Expand it and drag the sprites one by one into the fields from `Element 0` to `Element 15`.

The element number is the sum of the sides that have a neighbouring block: **up = 1, right = 2, down = 4, left = 8**. For example, neighbours above and to the left: 1 + 8 = 9.

| Element | Neighbours | Element | Neighbours |
|---|---|---|---|
| 0 | none | 8 | left |
| 1 | up | 9 | up, left |
| 2 | right | 10 | right, left |
| 3 | up, right | 11 | up, right, left |
| 4 | down | 12 | down, left |
| 5 | up, down | 13 | up, down, left |
| 6 | right, down | 14 | right, down, left |
| 7 | up, right, down | 15 | all sides |

## Scene requirements
- A camera tagged `MainCamera`
- An `EventSystem` (required by `BuildEditor`, even without UI)
- A `UI` sorting layer
- The old Input Manager enabled (or **Both** mode)

## Settings
Fields of the `BuildEditor` component:

| Field | Purpose |
|---|---|
| `grid` | `Grid` object, defines the cell size |
| `selectionBox` | Removal frame (`SelectionBox.png` can be used, Pixels Per Unit: 16) |
| `buildColor` | Color when building is allowed |
| `forbittenZoneLayer` | Where building is not allowed |
| `maxBuildDistance` | Building distance |
| `durationAnimBuild` | Animation duration |

## Build grid (optional)
Displays the building grid. Requires Universal Render Pipeline (URP) with Shader Graph.

The shader is in `BuildEditor/Shader/`. Both files are required: `BuildGrid.shadergraph` and `Grid.shadersubgraph`.

1. Right-click `BuildGrid.shadergraph` and choose **Create → Material**.
2. Assign the new material to any `SpriteRenderer`.
3. Set the color (`ColorCell`), cell size (`CellSize`) and line width (`LineThickness`) in the material.
4. Set the size of the grid area with `Scale` in the Transform.

## Demo scene
The following scripts **are not part of the building system** and serve only as an example: `InvController`, `InvSlots`, `ItemContainer_new`, `BuildHotbarController`, `BuildSlot`, `Player`. Use your own in your project.

`ItemDataSO` is also an example, but `Blocks` inherits from it: keep it or replace it with your own base item class.

1. Open `Preview Scene` and add your own sprites.
2. Add a block with a count to the `itemStacks` list of the `ItemContainer_new` component on the inventory object.
3. Run the scene, press **B** and click a block on the hotbar.

| Key | Action |
|---|---|
| B | Build mode |
| Left click | Place a block |
| R | Rotate |
| Right click and drag | Remove an area |
| Tab | Inventory |
