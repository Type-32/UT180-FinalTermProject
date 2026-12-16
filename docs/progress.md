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

## Phase 3: Card system (2026-11-29)

- Every action is now a card. The kitty no longer reads the arrow keys; `TurnManagerComponent` is the only thing that reads gameplay input. You pick a card with 1 to 6 or a click, aim it with WASD or by clicking a tile, and Q or right click puts it back.
- Cards are data, not code. `Data/Cards/cards.json` lists each card's name, type, cost, art, description and a list of effects, plus the starter deck. Effects are small C# records (move, damage, block, heal, lose HP) written in the same `{ "type", "properties" }` shape as the map specs, so a new card that combines existing effects needs no code. The file is checked at startup and any mistake stops the game with the card's name and where in the file it is.
- `DeckGameMan` keeps the deck for the whole run and rebuilds the draw, hand and discard piles at the start of each floor. A card that can't happen, like a Step into a wall, is refused with a little shake instead of being wasted.
- The hand is drawn by hand: the library's UI has no inline colours or text wrapping, so `CardElement` draws the template, art, cost, name and type itself and wraps the description word by word, colouring keywords like "10 HP". `HandComponent` fans the cards like the concept, lifts the hovered card and eases every card toward its spot.
- Problems hit:
  - A static class named `Cards` clashed with the `Cards` namespace, so it became `CardLibrary`.
  - The dev driver first ran a frame before the turn manager had started, so it saw an empty hand; it now waits for `OnStart`.
  - JSON errors inside an effect lost the card's path because the inner read starts fresh; the converter rethrows so the message says which card.

## Phase 4: Energy and HP (2026-11-29)

- Cards now cost energy. You start a run with 7, it carries over between floors, and the only way to get it back is a recovery tile (the paw on the floor), which refills it and disappears. Cards you can't afford are greyed out and shake if you try them. Step costs 0, so you can always move.
- Running out of cards to draw reshuffles the discard pile, which costs 1 energy, or 5 HP when you have none. That keeps a broke player moving but makes it hurt, and it can kill you.
- The HUD follows the concept: the paw with your energy in its big pad (red at 0), the HP text and bar, block next to the HP when you have some, and the floor number in the top right. The HP bar is cut rather than squashed, so its pixels stay square.
- The recovery tile needed no new system: it's a prefab whose `CellEventSpec` runs a new `RecoverAction` and then the library's own `DestroyAction`.
- The card descriptions were too small to read at 1 screen pixel per font pixel, so they now draw at the same size as the card names.
- Problem hit: once the player died the floor was gone, and the dev driver waited forever for it to come back instead of taking its screenshot.

## Phase 5: Enemies, and the first playtest (2026-12-03)

- Two enemies, built from data like everything else: a prefab with an `EnemySpec` saying which kind, and the enemy adds its own sprite, health, grid body and brain. The slime runs on a state machine (idle, then chase once you're within 5 walking steps), finds its way around walls with a breadth-first search, and hits when next to you. The spitter never moves and spits down open rows and columns. After you end your turn, each enemy acts in order with a short pause so you can follow what happened.
- Playing it showed the problems a screenshot never would: energy ran out and left you stuck, you couldn't tell who was about to hit you, the spitter's job was a mystery, the tiles blurred together and the whole thing felt flat.
- What changed: +1 energy per turn, and a new energy packet appears when you're low and none are left. Red tiles show exactly where enemies will hit if you end your turn there, a sword over an enemy shows it's about to hit you and for how much, and the HUD shows what the next turn will cost. Arrows at the screen edge point to the exit and the nearest packet. The tiles use the new shaded art.
- Game feel: the engine had no particle system, so I wrote a small one that draws through a render feature hung off an invisible sprite. Hits spark and pop a number, kills splat in the enemy's colour, steps kick up dust, heals and block float icons, the spitter's spit flies across, and the camera shakes when you're hurt. The slime, the spitter and the kitty all squash and stretch in code: they breathe, hop when they move and squish when hit, with no animation frames needed.
- Lesson: testing from a script proves the rules work, not that the game is fun or readable. A real playtest found more in five minutes than every scripted check had.
- Update (2026-12-04): NeoGameLib 0.4.6 added a particle system, so the effects moved onto it. `VfxComponent` kept the same calls (`Burst`, `Text`, `Projectile`...), so nothing that triggers an effect had to change. Each kind of effect now gets one library emitter in world space that is moved to the spot and fired; damage numbers are the library's text particles, and the spit is a single particle aimed so its lifetime ends on the player.
- The last piece of the hand-made system, a render-feature hook that drew the danger tiles and enemy labels with raw sprite batch calls, is gone too. Those are now normal library sprite and text renderers: a pool of tinted 1 px sprites for the tiles, and label objects that follow each enemy. The labels sit on their own objects because the enemy's squash and stretch would squash them otherwise.

## Grid moves into the engine (2026-12-11)

- Grid movement kept showing up in my projects (Assignment 4's tile mapper, Assignment 6's board, this game), so I pulled this game's grid out into NeoGameLib 0.4.7: a cell layout, a grid component with walls and one body per cell, a grid body that slides between cells, path finding and line of sight that work on any board, and spawning prefabs at runtime.
- The game now uses those instead of its own copies, which removed about 350 lines. The only grid code left in the game is the cell events (exit, energy packets), which run off the grid's "someone entered a cell" event.
- Every scripted check passed the same as before the switch: walls, the exit, slime chases, spitter shots, packet respawns, blocked hits and dying.

## Phase 6: Gold (2026-12-13)

- Enemies now drop gold where they die: 6 for a slime, 4 for a spitter. Walk onto the pile to pick it up, and the counter in the top right goes up and flashes. Gold carries over between floors and resets with a new run.
- Pickups are built the same way as enemies: a `Gold` prefab with a sprite and a `PickupSpec` saying what it is and how much. Enemies spawn it through the library's new `grid.Spawn`, and the floor gives it to the player from the same "someone entered a cell" event that runs the exit and the energy packets. If two enemies die on the same cell, the gold joins the existing pile instead of stacking a second one.
- The shop, which is what gold is for, is left for later so the rest of the game can move on first.

## Sound effects, first pass (2026-12-13)

- Thirteen short bit-style sounds, generated by a small script from square waves, triangle waves and noise: card play, refused card, step, end turn, enemy hit, enemy death, spit, getting hurt, block, heal, energy packet, gold and the next-floor jingle. They're placeholders so I can hear whether sound fits the game before making final ones.
- `AudioGameMan` plays them by name. Each play nudges the pitch slightly so repeated steps and hits don't sound identical, and the same sound can't stack within 40 ms, so a Cleave hitting three enemies is one hit, not one very loud one.

## Phase 7: Lock and key, pause menu, sounds kept (2026-12-15)

- Floors 2 and 4 now have a locked door in front of the exit room and a key somewhere else on the floor. Walk over the key to pick it up (it shows in the top right), then walk into the door and it opens and you walk through in one move. Without a key the step is refused and the door says "need a key". An arrow at the edge of the screen points to the key until you're holding one.
- The corridors are two cells wide, so a door is two door cells side by side. Instead of needing two keys, door cells that touch each other count as one door and open together.
- The door reuses what was already there: it's a prefab tagged `solid`, so the grid treats it as a wall until it opens, and the key is just another pickup like gold.
- Escape opens a pause menu over the floor with Resume and Quit to Menu. While it's up, cards, End Turn and the enemy turn all wait.
- I decided to keep the generated chiptune sounds. The script that makes them is now in `tools/sfx_synth.py`, and I added two more sounds with it: the door unlocking and picking up a key.
