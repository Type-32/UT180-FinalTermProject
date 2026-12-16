# Catppuccino Dungeons: implementation plan (temporary reference)

Working plan for the UT180 final project. It follows the eight phases in `Dungeon game vision.md`, the rubric in `IPG_-_ACC_-_Final_Project_Sheet_Buffet.md`, and the conventions from `UT180-Assignment4` and `MidTerm`, translated to NeoGameLib 0.4.5. This game is its own design: nothing here recreates another game.

Anything marked **ASSUMED** is a default I picked for an open design question. Change it here before the phase that uses it.

---

## 0. Ground rules

- **Library first.** Use NeoGameLib systems (worlds, components, `NeoInputMap`, `NeoCanvas`, `NeoMap`, `NeoTimer`, `NeoStateMachine`, `Assets`). Use MonoGame directly only where the library has nothing: sound (`SoundEffect`) is the one known case.
- **Library version is 0.4.5.** The GitHub default branch is 0.5.0. Check APIs against `origin/main` or `~/.nuget/packages/neogamelib/0.4.5`.
- **Naming (set by Wilson, 2026-11-28).**
  - Every `NeoComponent` class ends in `Component`: `PlayerComponent`, `HealthComponent`, `GridComponent`.
  - Every custom spec ends in `Spec`: `EnemySpec`, `CellEventSpec`.
  - Every custom map action ends in `Action`: `NextFloorAction`, `RecoverAction`.
- **Code conventions** come from `UT180-Assignment4` and `MidTerm`.
  - Scripts in `Content/Scripts/<Area>/`, file-scoped namespace matching the folder (`FinalTermProject.Content.Scripts.Cards`).
  - `FinalProject : NeoGame<FinalProject>` for the typed singleton. Window, viewport and sampler in `OnInitialize`.
  - A component adds its own renderer and sibling components in `OnAwake`.
  - Each floor is a world registered in `OnLoadContent`, built by a manager component created in the `CreateWorld` builder (`LevelManagerComponent`), which builds in `OnStart`.
  - Global state in `NeoSingleton<T>` managers named `XGameMan`, created in `OnInitialize`.
  - A canvas that belongs to gameplay is owned by a component: built in `OnAwake`, `Subscribe`d, `Unsubscribe`d in `OnDestroy`.
  - Kinds are enums (`EnemyKind`, `PickupKind`).
  - `_camelCase` private fields, PascalCase properties, casual comments that say why.
- **From `UT180-MidTermProject`, only these.** Its game code is a Zelda recreation and is not a model for this game.
  - Its NeoMap and prefab **data files**, as the reference for file shape (next bullet).
  - Static screen classes for UI-only screens (start, end, pause): `Show()`, `Hide()`, `Active`, `Update()`, called from the game's `OnUpdate`.
  - One static `Controls` class with a single `NeoInputMap`, initialised once in `OnLoadContent`.
- **Maps and prefabs, shaped like the MidTerm project's data files.**
  - One library, `Data/NeoPrefabs/dungeon.neoprefabs.json`, grouped with `folder` (`Tiles/Floor`, `Tiles/Walls`, `Tiles/Decor`, `Entities/Enemies`, `Entities/Pickups`, `Markers`).
  - Prefab names are PascalCase (`FullWall`, `Slime`, `Gold`).
  - Maps use `origin` = half a cell, so a cell's center is its position.
  - Placeholder tiles use a white texture (`Sprites/whitecell`) tinted with `SpriteSpec.color`.
  - Entities are prefabs with a small spec record, e.g. `EnemySpec(EnemyKind Kind)`, whose `Apply` adds the matching component.
  - Spawn points and other markers are map objects that only carry a tag.
  - Behaviour that fires when something happens (exit, recovery tile) is an `INeoAction` record in a prefab's action list, changeable per object through `overrides`.
- **0.4.5 differences from the older projects.**
  - UI layout is on `element.ScreenTransform` (`Anchor`, `Pivot`, `Position`, `Size`).
  - Panels wrap their content and are transparent unless `Color` is set.
  - Loading or unloading worlds from any callback is safe, so no deferred level switch.
- **The game is grid and turn based, so it needs no colliders.** All rules run on cell coordinates in `GridComponent`. Sprites only display where things are.
  - The library's `TriggerSpec` fires actions from colliders. Here a `CellEventSpec(List<INeoAction> OnEnter)` does the same job: `GridComponent` runs its actions when the player's move ends on that cell.
  - So exits and floor changes stay data-driven with the same `INeoAction` records, without colliders. A sprite easing between cells can't brush past a trigger and fire it by accident.

## 1. Design decisions

| Topic | Decision |
|---|---|
| Window | Designed at 1920x1080 (the concept mockups' size). `SetViewportAspect(16, 9)`, `WorldSamplerState = SamplerState.PointClamp`, `ClearColor` = Frappé crust `#232634` |
| Window | Starts borderless fullscreen; F11 toggles a 960x540 window. Dev flags (`DevScript`): `--floor N`, `--moves UDLR...` (steps fed to the player in-game), `--shot out.png` (save the frame and quit), `--windowed`. **Never test by injecting OS key presses**: they go to whatever window has focus |
| Tiles | 48x48 px cells, so the 36x47 kitty fits one cell. The view is designed as 960x540 (20x11 tiles). Camera zoom = viewport height / 540 rounded down, between 1 and 4, so pixels stay square. UI canvases use the same 960x540 reference with `PixelPerfect` |
| Sprite depth | Higher depth draws further back, and **depth x camera zoom must stay at or under 1** (NeoCamera 0.4.5 scales z by the zoom, so deeper sprites get clipped and vanish). All depths come from `Depths` (0 to 0.20), and `SpriteSpec.depth` in map files must stay in that range |
| Fonts | `.spritefont` `Size` 9 (9pt = 12px) with `UseKerning` true; with kerning off MonoGame drops the font's letter spacing |
| Art | Real sprites where they exist (section 1a). Tiles and enemies with no art yet use one white texture tinted per prefab with `SpriteSpec.color` |
| Palette | Catppuccin **Frappé**, because that's what the sprites use (section 1a). One static `Palette` class with the Frappé colors as `Color` fields; UI and code use only these |
| Hand size | 6, taken from the concept mockups. One constant in `DeckGameMan` |
| Deck flow | Draw pile, hand, discard pile. Ending the turn discards the hand and draws a new one. When the draw pile is short, the discard pile is shuffled back in |
| Energy | Max 7 (the concept HUD shows 7). Cards cost 0 to 3. Carries over between floors. +1 every End Turn, a recovery packet refills it, and a new packet spawns while you're at 3 or less and none are left. Shown as the number inside the paw |
| Reshuffle cost | 1 energy. **ASSUMED** at 0 energy it costs 5 HP instead, so the player is never locked out |
| Always able to move | **ASSUMED** the starter deck has several 0-cost `Step` cards (move 1 tile), so a hand almost always has a move |
| Playing a card | Pick a card (click it, or keys 1 to 6), then aim it (WASD, arrows, or click a tile). Cards with no direction play on Enter or when picked again. Right click or Q cancels the pick. A card whose effects can't happen (Step into a wall) is refused with a shake, not wasted |
| Enemy turn | **ASSUMED** enemies act once every time the player ends a turn (E or the End Turn button), reshuffle or not |
| Player HP | 100 |
| Run state | HP, energy, gold, key, deck and floor number live in `RunGameMan` and survive floor changes. A new run resets them |
| Card definitions | Data-driven: `Data/Cards/cards.json` holds every card (name, type, cost, art, aim, description with `{colour|text}` keywords, list of effects) and the deck lists. Effects are small C# records (`MoveEffect`, `DamageEffect`, `BlockEffect`, `HealEffect`, `LoseHpEffect`) written as `{ "type", "properties" }` like map specs. Loaded once at startup; any mistake throws with the card's id |

Starter deck (**ASSUMED**, 12 cards so two hands fit before a reshuffle): 5x Step, 3x Strike, 1x Dash, 1x Guard, 1x Cleave, 1x Coffee!.

Every card has a type, shown in the dark banner on the card (the concept shows `SKILL`): **MOVE**, **ATTACK** or **SKILL**.

| Card | Type | Cost | Effect |
|---|---|---|---|
| Step | MOVE | 0 | Move 1 tile in a direction |
| Dash | MOVE | 1 | Move up to 3 tiles in a direction, stops at walls and enemies |
| Strike | ATTACK | 1 | 10 damage to the adjacent tile in a direction |
| Cleave | ATTACK | 2 | 16 damage to the adjacent tile in a direction (more than Strike, one more energy) |
| Bolt | ATTACK | 2 | 12 damage to the first enemy in a line, range 4 |
| Guard | SKILL | 1 | Gain 8 block until your next turn |
| Coffee! | SKILL | 1 | Regenerate 10 HP (from the concept card; art exists) |
| Reckless Lunge | ATTACK | 0 | Move 2 and deal 6 damage on arrival, lose 4 HP (the "0 energy at another cost" card) |

Bolt and Reckless Lunge are shop cards, plus extra copies of the others.

Enemies:

| Enemy | HP | Behaviour |
|---|---|---|
| Slime (the Smart Enemy) | 20 | Idle while the player is more than 5 tiles away. Within 5 tiles it chases, 1 step per turn. Adjacent, it hits for 8. Built on `NeoStateMachine` with idle and chase states |
| Spitter | 12 | Never moves. If the player is in its row or column within 4 tiles with no wall between, it shoots for 6 |
| Bat (only if Shop is cut) | 8 | 2 steps per turn in a random direction, hits for 4 on contact |

## 1a. Assets on hand (added 2026-11-28)

### Fonts: Fusion Pixel 12px (OFL)

`Content/Fonts/Monospaced/` and `Content/Fonts/Proportional/`, seven language variants each (~7 MB per file).

- Only the **latin** variants go into `Content.mgcb`: `Fonts/FusionPixelProportional` (card names, descriptions, menus) and `Fonts/FusionPixelMono` (numbers: HP, energy, cost, gold). In the concept, "Coffee!" is proportional and "HP 52/100" is monospaced.
- `.spritefont` files: `Size` 9 (points; 9pt is the font's native 12px, so it stays crisp), `UseKerning` true, character regions 32 to 126 plus `•` (U+2022, used in card descriptions).
- Keep the `OFL.txt` and `LICENSES/` folders with the fonts; the OFL requires it.

### Sprites

All are Catppuccin Frappé except where noted. `.aseprite` sources sit next to each `.png`; only the `.png` goes into `Content.mgcb`.

| Asset | Size | Use |
|---|---|---|
| `Sprites/Characters/player_kitty_base` | 36x47 | Player sprite, one frame for now |
| `Sprites/blank_card_slot_in` | 140x200 | Card template. Neutral greys (not Frappé), so it can be tinted per card type with the image `Color` if wanted |
| `Sprites/Cards/CardGraphics/hp_regen_coffee_graphic` | 126x55 | Art for Coffee!. Every card's art uses this size |
| `Sprites/Hud/manapaw` | 36x33 | Energy display, number drawn inside the big pad |
| `Sprites/Hud/hp_bar_bg`, `hp_bar_fill` | 60x14 | HP bar. The fill is drawn with its width cut to HP / max HP |

Colours that aren't Frappé: the HP bar uses Mocha green `#a6e3a1` (and `#7ea475`, which isn't Catppuccin), and the coffee art's `+` uses Macchiato green `#a6da95`. Frappé green is `#a6d189`. One or the other should change so the greens match.

### Card template layout (card pixels, from `blank_card_slot_in.png`)

| Region | Rectangle (x, y, w, h) | Content |
|---|---|---|
| Cost bubble | (10, 9, 20, 22) | Energy cost, mono font, centered |
| Name pill | (44, 9, 87, 22) | Card name, proportional font, centered |
| Art window (transparent) | (7, 49, 126, 55) | The 126x55 card graphic, drawn behind the template so the frame overlaps it |
| Type banner | (17, 111, 106, 11) | `MOVE` / `ATTACK` / `SKILL`, small, centered |
| Description box | (7, 122, 126, 70) | Bullet lines, left aligned, with coloured keywords ("10 **HP**" in green) |

### What the concept mockups show (`refs/concepts/`)

- **HUD, bottom left:** the mana paw with the energy number inside it (paw drawn about 4.7x), then `HP 52/100` in green above the HP bar (about 2.9x).
- **Hand, bottom right, idle:** six cards fanned diagonally. Each card sits about 85 px right and 27 px up from the one before it (at 1080p), so only the top strip of each card shows: cost bubble and name. The leftmost card is in front.
- **Hand, hovered:** the hovered card rises to full height and shows everything. Cards to its left slide left and down to make room; cards to its right stay stacked. It should animate (ease toward target positions), not snap.
- **Scale:** the cards are drawn at about 1.8x at 1080p. Card name text is on the card's pixel grid (2x), but the description text is about 1x, finer than the card's pixels.
- **Background** is plain black in the mockups; the world isn't designed yet.

### What the level references show (`refs/`)

- **Soul Knight:** rooms joined by short corridors, walls with a visible top face, crates as obstacles inside rooms, HP/shield/energy top left, gold top right, pause button top right.
- **Baba Is You:** very dark flat background, a level framed by a border, a handful of flat colours, small decorative sprites scattered on the floor that don't block anything.
- **For our maps:** Soul Knight's room-and-corridor layout with Baba's flat look. Map layers: `ground` (floor), `walls` (solid, with a top-face variant on the row below a wall), `decor` (non-blocking floor details), `things` (spawn, exit, enemies, items).

## 2. Target layout

```
FinalProject.cs                      game class: window, managers, world registration, EnterFloor, screens
Content/
  Fonts/FusionPixelProportional.spritefont, FusionPixelMono.spritefont   (latin .ttf only)
  Sprites/                           existing art + whitecell.png placeholder
  Audio/                             .wav sound effects
  Scripts/
    Common/        Palette.cs, Controls.cs (static input map), CameraFollowComponent.cs
    GameManagers/  RunGameMan.cs (HP, energy, block, gold, key, floor; OnChanged),
                   DeckGameMan.cs, AudioGameMan.cs
    Levels/        LevelManagerComponent.cs, CellEventSpec.cs, CellEventComponent.cs,
                   NextFloorAction.cs, RecoverAction.cs
    (grid)         NeoGameLib 0.4.7's NeoGridComponent (one per floor, from the map) and NeoGridBody (an object's cell + easing)
    Player/        PlayerComponent.cs
    Cards/         CardType.cs, CardAim.cs, CardDef.cs, CardText.cs (keyword markup), CardLibrary.cs (loads cards.json),
                   TurnManagerComponent.cs
    Cards/Effects/ ICardEffect.cs, CardContext.cs, CardEffectConverter.cs, CardArea.cs, MoveEffect.cs,
                   DamageEffect.cs, BlockEffect.cs, HealEffect.cs, LoseHpEffect.cs
    Combat/        HealthComponent.cs
    Enemies/       EnemyKind.cs, EnemySpec.cs, EnemyComponent.cs, SlimeBrainComponent.cs, SpitterBrainComponent.cs
    Items/         PickupKind.cs, PickupSpec.cs, PickupComponent.cs, LockedDoorSpec.cs,
                   LockedDoorComponent.cs, ShopSpec.cs, ShopComponent.cs
    Screens/       StartScreen.cs, EndScreen.cs, PauseScreen.cs, ShopScreen.cs (static classes)
    UI/            HudComponent.cs, HandComponent.cs (fan layout + hover easing),
                   CardElement.cs (custom NeoUIElement, so no Component suffix)
Data/
  neo.project.json, FinalTermProject.neoschema.json   (generated on build)
  NeoPrefabs/dungeon.neoprefabs.json
  NeoMaps/floor1.neomap.json ... floor5.neomap.json
  Cards/cards.json                   every card and deck list (copied next to the exe by the csproj)
docs/progress.md                     the progress document, added to after every phase
```

Specs and actions must stay in the game project: the library doesn't discover them in other assemblies.

## 3. Phases

Every phase ends the same way: `dotnet build` is clean, the game runs, the phase checklist passes by hand, a paragraph goes into `docs/progress.md`, and the work is committed.

### Phase 1: Skeleton (Scenes 5, Player class 5; total 10) — built 2026-11-28, keyboard flow not yet play-tested

1. Cleanup: set `RootNamespace` to `FinalTermProject`, fix the project path in `.vscode/launch.json`, remove the Escape-to-exit code from `OnUpdate`.
2. Content: the two Fusion Pixel `.spritefont` files (section 1a), `whitecell.png`, and the existing sprite `.png`s added to `Content.mgcb`.
3. `FinalProject : NeoGame<FinalProject>`: window, viewport, sampler and clear color in `OnInitialize`; creates `RunGameMan`.
4. `OnLoadContent`: `Controls.Init()`, then registers a placeholder `floor1` world whose builder instantiates a `LevelManagerComponent("floor1")`. `EnterFloor(int)` on the game unloads everything and loads that floor.
5. `LevelManagerComponent`: in `OnStart` spawns the player object (`PlayerComponent`) and the camera (`CameraFollowComponent`).
6. `StartScreen`: canvas with the title and Play and Quit buttons. Play resets the run and calls `EnterFloor(1)`.
7. `EndScreen.Show(bool won)`: result text, Restart (new run, back to floor 1) and Main Menu buttons.
8. `PlayerComponent`: adds the kitty sprite in `OnAwake`. For now, arrow keys move it one 48 px cell per press with no walls.
9. Temporary debug keys to show the game over and win screens.

Check: start to gameplay to game over to restart works in a loop with no leftover canvases, and the kitty renders crisp at zoom 2.

### Phase 2: Grid and floors (Grid movement 15, Levels 10; total 35) — built 2026-11-28; walls, pillars, floor 1→2 exit and floor 5→win checked with `DevScript`

1. `Data/NeoPrefabs/dungeon.neoprefabs.json`:
   - `Floor` and `FullWall` (tag `solid`) as tinted `whitecell` until tile art exists. **No collider groups:** the grid reads the `solid` tag.
   - `Exit`: sprite + `CellEventSpec` whose `onEnter` is `[ NextFloorAction ]`.
2. `CellEventSpec(List<INeoAction> OnEnter)` adds a `CellEventComponent` holding the actions. `NextFloorAction(string Floor = null)`: null = the next floor in the game's list; after floor 5 it shows the win screen.
3. Five `floorN.neomap.json` files: 48x48 cells, origin (24, 24). Layer `ground` holds `Floor`/`FloorAlt` (checker) and `WallTop`/`WallFace` (a wall with floor below it shows its darker face). Layer `things` holds the `Spawn` and `Exit` markers; enemies and items go there later.
4. All five floors registered as worlds in `OnLoadContent`, each with its own `LevelManagerComponent(floor)`.
5. `LevelManagerComponent.OnStart`: `NeoMap.Load(floor).Build(ParentWorld)`, adds a `GridComponent`, then spawns the player on the object tagged `spawn`, then the camera, then (later) the turn manager, HUD and hand, in that order so nothing lags a frame.
6. `GridComponent`: built from the map's objects (tag `solid` = blocked cell, `CellEventComponent` = cell event). `WorldToCell`, `CellToWorld`, one occupant per cell, `CanEnter`, `Move(body, cell)` (runs the cell's events when the player arrives), `GetOccupant`, line of sight along a row or column.
7. `GridBodyComponent`: the object's cell. Registers with the grid in `OnStart`, unregisters in `OnDestroy`, and eases the sprite toward its cell so movement is visible but the rules are instant.
8. `CameraFollowComponent`: the Assignment 4 lerp camera.

Check: the player can't enter walls, all five floors load from their files, each exit advances, and floor 5's exit shows the win screen.

### Phase 3: Card system (no rubric points; total 35) — built 2026-11-29, checked with `DevScript` (plays, refusals, End Turn, reshuffle, Dash through the exit); mouse not hand-tested

1. Cards are data: `Data/Cards/cards.json` (see section 1). `CardLibrary.Load` reads it with the map files' JSON rules plus a converter for effect entries, then checks every card (effects, aim, art, keyword colours) and deck list.
2. Effects implement `ICardEffect` (`NeedsDirection`, `CanPlay`, `Apply`) and get a `CardContext` (player, grid, direction). A card plays only if every effect's `CanPlay` passes. `DamageEffect` finds its targets now; phase 5 makes them take damage.
3. `DeckGameMan`: the run's deck plus draw, hand and discard; `ResetDeck()`, `StartFloor()`, `DrawHand()`, `TakeFromHand()`, `Discard()`, `DiscardHand()`, reshuffle, `OnChanged`. `TurnManagerComponent` does the playing, since effects need the floor.
4. `TurnManagerComponent`, added by the level manager, is the only reader of gameplay input. `EndTurn()` has the slot where enemies act in phase 5. `RunGameMan` got `Block`, `Heal`, `LoseHp`, `AddBlock`, `ClearBlock` for the effects (no HUD yet).
5. `CardElement` draws the card as described; description text is 1 screen pixel per font pixel at 2x and up.
6. `HandComponent` owns the canvas (order 10), the fan, hover easing, the raised and outlined selection, the deny shake, pile counts, End Turn and a controls hint.
7. `DevScript` gained `--plays`, `--hover`, `--seed` and `--window`.

Check: moving only works through cards, the hand discards and redraws on End Turn, the piles reshuffle when the draw pile runs out, the counts match, and the hand looks like the two concept mockups.

### Phase 4: Energy and HP (Player stats in UI 5; total 40) — built 2026-11-29, checked with `DevScript` (spending, dimming, refusal at 0 energy, recovery tile, reshuffle charge, death by reshuffle)

1. `RunGameMan` has HP, max HP, energy (starts at max 7), block, `CanAfford`, `SpendEnergy`, `RecoverEnergy`, `PayForReshuffle`, raising `OnChanged`. Energy carries over between floors.
2. Picking or playing a card you can't afford is refused with the shake, and those cards are dimmed. `DeckGameMan`'s reshuffle charges 1 energy, or 5 HP at 0 energy.
3. `Recovery` prefab (folder `Items`, `manapaw` sprite): `CellEventSpec` with `[ RecoverAction, DestroyAction ]`, so it refills energy once and disappears. One on floor 1, two on each of floors 2 to 5.
4. `HudComponent` (bottom left, like the concept): `manapaw` at 2x with the energy number in the big pad (red at 0), `HP x/100` in mono green above `hp_bar_bg` + `hp_bar_fill` cut (not squashed) to HP / max HP, `+N block` beside the HP text. Floor number at the top right.
5. HP at 0 after a card or an End Turn shows the game over screen.
6. `DevScript` gained `--hp N` and `--energy N`.

### Phase 5: Enemies and combat (Action 10, Enemy Health 5, Smart Enemy 5; total 60) — built 2026-12-03, checked with `DevScript`; then reworked after the first playtest (see 5b)

1. `HealthComponent` (hp, `Damage`, `OnDamaged`, `OnDeath`, red flash). Its number is drawn by the threat overlay, under the enemy's feet.
2. `EnemySpec(EnemyKind Kind)` adds an `EnemyComponent`, which adds its sprite (placeholder art), `HealthComponent`, `GridBodyComponent`, `SquashAnimComponent` and brain. Prefabs `Slime` and `Spitter` (folder `Entities/Enemies`) are placed with `l` and `p` in each floor's `things` layer.
3. `SlimeBrainComponent`: a `NeoStateMachine` with idle and chase, ticked once per enemy turn. It notices you within 5 walking steps (breadth-first path, walls count), chases around corners, hits for 8 when next to you, and gives up past 8 steps. `SpitterBrainComponent`: never moves, spits 6 along open rows and columns within 4.
4. `TurnManagerComponent.EndTurn` runs every enemy in order, with a 0.25 s `NeoTimer` pause after each one that does something. Input is locked meanwhile, and the hint says "Enemies are moving...".
5. Attack cards damage enemies; enemy hits go through block first (`RunGameMan.TakeHit`).

### Phase 5b: Playtest fixes and game feel (2026-12-03)

From the first playtest: energy ran dry too easily, it wasn't clear who would hit you or when, the spitter's job was unclear, the tiles were hard to read, and the game felt plain.
1. Energy: +1 every End Turn (`RunGameMan.EnergyPerTurn`). `RecoverySpawnerComponent` drops a new recovery packet on a reachable cell 4 to 14 steps away whenever you're at 3 energy or less and none is left. Spawning goes through `PrefabSpawner`, which builds a one-object map, because 0.4.5 has no public prefab spawn.
2. `ThreatOverlayComponent`: every cell an enemy would hit if you ended your turn there is tinted red (spitter lanes, slime neighbours), with a pulsing red under you. Each enemy shows its hp, plus a sword and damage when it would hit you now. A flag bobs over the exit. The HUD shows "-N next turn" after block, and pulses the slice of the HP bar you'd lose.
3. `IndicatorComponent`: off-screen chevrons with flag and paw icons pointing at the exit and the nearest packet.
4. Tiles use the user's shaded ground and wall art, tinted from the palette.
5. `SquashAnimComponent`: procedural squash and stretch with a breathing wobble, a hop while stepping, and squishes when hit, attacking or landing, with feet kept planted by moving the sprite anchor. Used by slimes, spitters and the kitty.
6. `VfxComponent`: bursts, dust, rising icons, cell marks, floating text and projectiles. It runs on NeoGameLib 0.4.6's `NeoParticleEmitter`: one world-space emitter per kind of effect and colour, moved to the spot and fired. Floating numbers are text particles. The danger tiles, enemy labels and exit flag are ordinary sprite and text renderers that `ThreatOverlayComponent` owns and moves every frame; `OutlinedTextComponent` gives world text a 1 px dark outline. The first hand-written particle system and its draw hook (`OverlayFeature`) were deleted. Hooked to hits, kills, steps, heals, block, self-damage, energy, packets and spits, plus a camera shake when you're hurt.
7. `DevScript` gained `Z` (empty energy), `--at X,Y` and `--settle N`.

### Phase 6: Gold economy (Loot 5, Collectibles counter 5, Shop 10; total 80) — steps 1 and 2 built 2026-12-13, checked with `DevScript` (spitter drops 4 gold, stepping on it counts it); shop deferred

1. `PickupKind` (`Gold`, `Key`), `PickupComponent`, and `PickupSpec(PickupKind Kind, int Amount = 1)`. Enemies spawn a gold pickup on their cell when they die. The grid gives the pickup to the player when they step on it.
2. Gold counter in the HUD. Built as: a `Gold` prefab (`SpriteSpec` + `PickupSpec`) spawned through `Prefabs.Dungeon`; drops land on an existing pile if the cell has one; slimes drop 6, spitters 4 (`EnemyComponent.Stats.Gold`). The floor's `OnEntered` runs `PickupComponent.Collect` before the cell events. Counter top right under the floor number. `Key` is a kind already but has no prefab or door until Phase 7.
3. `ShopSpec` adds a `ShopComponent` to a shop tile. Standing next to it shows a prompt; F opens `ShopScreen`, listing three cards (shown as `CardElement`s) and a heal, each with a price. Buying adds the card to the deck.
4. Decision point: if the shop isn't working by the end of this phase, cut it and add the Bat enemy for More Enemy Types (10) instead.

Check: gold drops and is counted, the shop takes gold, and a bought card shows up in later hands.

### Phase 7: Extras (Lock and Key 5, Pause Menu 5, Sound Effects 5; total 95) — built 2026-12-15, checked with `DevScript` (door refuses without a key, opens with one, key pickup, pause blocks plays and End Turn); chiptune SFX kept

1. `Key` pickup, `LockedDoorSpec` and `LockedDoorComponent`: a blocked cell until the player has the key, then it opens and uses the key up. Key icon in the HUD. Use it on at least two floors. Built as: `Key` and `LockedDoor` prefabs (door tagged `solid` so the grid blocks it); walking into a door with a key opens it and walks through (`PlayerComponent.Step` → `LockedDoorComponent.TryUnlock`), and touching door cells open together for one key since corridors are two wide. Without a key the Step is refused and the door says "need a key". Doors guard the exit room on floors 2 (14-15,11; key at 23,15) and 4 (23-24,13; key at 7,16). An edge arrow points to the key until you hold one.
2. `PauseScreen`: Escape toggles a canvas with Resume and Quit to Menu. While paused, `TurnManagerComponent` ignores input and its timers are paused. Built as planned; `TryPlay` and `EndTurn` also refuse while paused so the End Turn button can't slip through.
3. `AudioGameMan`: loads `SoundEffect`s through `Assets` and exposes `Play(name)`. At least six sounds: card play, step, hit, enemy death, gold pickup, door unlock, purchase. Built early (2026-12-13) with 13 generated chiptune sounds in `Content/Audio/*.wav` (kept as final 2026-12-15) (card play, refuse, step, end turn, enemy hit/death, spit, player hurt, block, heal, energy, gold, next floor); door unlock and key pickup added in Phase 7, purchase still to add with the shop. The generator is `tools/sfx_synth.py` (deterministic, `python tools/sfx_synth.py Content/Audio <name>` regenerates one sound).

Check: the locked door only opens with the key, Escape pauses and Quit returns to the menu, each sound plays at its event.

### Phase 8: Tuning and write-up (Progress document 5; total 100)

1. Replace the remaining tinted `whitecell` tiles and enemies with pixel art, keeping the Frappé palette, and give every card its 126x55 art.
2. Balance pass on card costs, enemy numbers, gold prices and the five floor layouts. Play a full run start to finish at least twice.
3. Remove the debug keys.
4. Finish `docs/progress.md`: at least four paragraphs on how the game was built.
5. Walk the rubric line by line against the running game.

## 4. Rubric map

| Item | Points | Where |
|---|---|---|
| Scenes | 5 | `StartScreen`, five floor worlds, `EndScreen` with Restart |
| Player class | 5 | `PlayerComponent` |
| Progress document | 5 | `docs/progress.md` |
| Grid movement | 15 | NeoGameLib's `NeoGridComponent` and `NeoGridBody`, turn order in `TurnManagerComponent` |
| Levels | 10 | five `.neomap.json` files, `NextFloorAction` on the exit |
| Action | 10 | Slime and Spitter, damage both ways |
| Player stats in UI | 5 | `HudComponent` |
| Enemy Health | 5 | `HealthComponent` |
| Smart Enemy | 5 | `SlimeBrainComponent` |
| Loot | 5 | gold dropped by enemies on death |
| Collectibles counter | 5 | gold counter in the HUD |
| Shop | 10 | `ShopComponent`, `ShopScreen` (fallback: Bat for More Enemy Types) |
| Lock and Key | 5 | `Key` pickup, `LockedDoorComponent` (floors 2 and 4) |
| Pause Menu | 5 | `PauseScreen` |
| Sound Effects | 5 | `AudioGameMan` |
| **Total** | **100** | |

## 5. Risks

- **Card UI.** The concept's fanned, animated hand and coloured keywords are all custom drawing; the library's UI has no clipping, wrapping or inline colours. Keys 1 to 6 are built first and stay as the guaranteed way to play.
- **Mixed pixel scales.** Cards are 2x but their descriptions are 1x, and the HUD paw and HP bar are drawn at different sizes in the concept. A `PixelPerfect` canvas only scales by whole numbers, so the final sizes may differ a little from the mockups.
- **Font file size.** Each Fusion Pixel `.ttf` is about 7 MB and there are 14 of them, about 100 MB. Only the two latin files are used. The other twelve should be deleted or git-ignored before committing.
- **Spec and file drift.** Renaming a spec or action parameter breaks every map that uses it, and unknown keys throw on load. Settle parameters in phases 2 and 5 and avoid renames after.
- **Assets still needed.** Tile, enemy, pickup and door sprites, art for the other cards, and sound effects. Tinted placeholders keep every phase playable until they exist.
- **Softlocks.** The 0-cost Step cards and the HP reshuffle are what keep a 0-energy player moving. If either assumption changes, replace it with something else that guarantees a move.

### Library grid (2026-12-11)

The grid moved into NeoGameLib 0.4.7 (`NeoGameLib.NeoGrid`), built from this game's grid code. The game's `GridComponent`, `GridBodyComponent` and `PrefabSpawner` are gone:
- `LevelManagerComponent` makes the floor with `NeoGridComponent.FromMap` (walls = objects tagged `solid`).
- The player and enemies stand on `NeoGridBody`.
- Slime paths, packet spawn spots, spitter sight and attack cells use the library's `FindPath`, `Reachable`, `LineOfSight`, `NeoGridMath.Around` and `Line`.
- New recovery packets come from `grid.Spawn(library, "Recovery", cell)`.
- The library has no cell triggers, so `CellEventComponent` stays in the game: the floor listens to `grid.OnEntered` and runs the actions of the cell events on the player's new cell.
