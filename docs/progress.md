# Catppuccino Dungeons: progress notes

Raw notes per phase, to be rewritten into the final progress document (at least 4 paragraphs) in phase 8.

## Phase 1: Skeleton (2026-11-28)

- Set the project up on NeoGameLib 0.4.5: a start screen, one placeholder floor world, and an end screen that covers both game over and win, with Restart and Main Menu. Start and end screens are static classes that own a canvas; each floor is a world built by a `LevelManagerComponent`.
- The player is `PlayerComponent`: it adds its own kitty sprite and steps one 48 px cell per key press, easing toward the target cell so a step reads as a hop.
- Input is one shared `Controls` map. Run-wide state (floor, HP) lives in `RunGameMan` because each floor's world is destroyed when it unloads.
- The view is designed as 960x540 and scaled by whole numbers (camera zoom and pixel-perfect canvases), so world pixels and UI pixels stay the same size on any display.
- Problems hit:
  - Fusion Pixel rendered with all letters touching until `UseKerning` was turned on; with it off MonoGame throws away the font's own letter spacing.
  - The floor tiles were invisible at first. The camera's view matrix scales depth by the zoom, so any sprite whose depth times zoom passes 1 gets clipped with no error. All depths now come from one `Depths` class and stay at or under 0.20.
  - NeoGame calls `OnLoadContent` before `OnInitialize`, so anything that needs a manager has to wait until the first update.

## Phase 2: Grid and floors (2026-11-28)

- Five floors are now NeoMap files in `Data/NeoMaps`, built from one prefab library (`Data/NeoPrefabs/dungeon.neoprefabs.json`). Each floor is drawn as ASCII rows: a checkered floor, walls that show a darker front face when there's floor below them (a cheap top-down 2.5D look), and a `things` layer with the spawn and exit.
- All game rules run on cell coordinates in `GridComponent`, not on colliders. Walls are just cells tagged `solid`, and the edge of the map counts as a wall. `GridBodyComponent` gives an object a cell; the cell changes instantly and the sprite eases after it.
- The exit uses a custom `CellEventSpec` that holds a list of map actions, and a custom `NextFloorAction`. It works like the library's `TriggerSpec`, but fires when the player's move ends on that cell. That keeps exits data-driven without colliders, which would misfire while a sprite slides past.
- Testing: I added `DevScript`, a set of command-line flags that start a floor, feed steps to the player from inside the game, save a screenshot and quit. Before that, I tested by sending fake key presses through Windows, and they went into a different program that had focus. Lesson: never test by injecting OS-level input.
