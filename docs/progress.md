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
