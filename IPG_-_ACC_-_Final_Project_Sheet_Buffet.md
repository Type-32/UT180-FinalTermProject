**Intro to Programming \- Final Project**  
**Create a Small Game**

**Description**  
“Design” and build your own game. Instead of the usual tiers, you’ll choose features from the lists below from a budget of 100 points.

**PROJECT REQUIREMENTS**  
**Required**  
These are required for everyone.

- [ ] 5 \- Scenes: a start screen, at least one gameplay scene, and a game over/win screen. Players can restart from the game over screen.

- [ ] 5 \- A player class that has a visual avatar and is controlled through input.

- [ ] 5 \- A progress document that is at least 4 paragraphs detailing the development of your game.

**Player Movement**  
How does your player move? Choose just one

- [ ] 10 \- Top-down: Player moves freely up/down and right/left. No gravity. Can be controlled either though WASD/Arrow keys or potentially with the mouse.

- [ ] 15 \- Platformer: Player moves right/left and jumps. Has gravity.

- [ ] 15 \- Grid : Player is constrained to moving on a grid. Can also be turn based (other things only move after you move), but doesn’t have to be.

**Environment**  
How is your world defined? Choose just one

- [ ] 10 \- Levels: At least 5 gameplay levels, each loaded from an external file. The player has to physically reach an exit object to go to the next.

- [ ] 10 \- Waves: A single level where enemies arrive in sets defined in an external file once all have been dealt with. There should be at least 5 rounds.

- [ ] 15 \- Connected Levels: At least 5 levels defined in external files that the player can walk between by walking off screen.

- [ ] 15 \- One Big Level: At least 1 level that is bigger than the screen defined in a single file, requiring a camera. The level needs to be at least as wide/tall as 5 times the screen size.

**Core Verb**  
What is the main thing the player does? Pick one or write your own based on the existing ones. If your game is a mixture of two, write your own that states that.

- [ ] 10 \- Action: The Player fights at least two enemy type with unique behavior that can mutually hurt each other. Player wins by defeating enemies and/or getting past them.

- [ ] 10 \- Race: The Player is trying to achieve a goal, collect items, reach checkpoints, etc. before time runs out. The player’s best time should be tracked.

- [ ] 15 \- Puzzle: The Player can interact with at least 3 different “puzzle objects” (i.e. pushable blocks, switches, doors) that work together to allow them to exit the level/win.

- [ ] 15 \- Dialogue: The Player can talk with at least 5 NPCs with unique dialogue to push a story forward to exit the level/win.

- [ ] 15 \- Survival: The Player needs to satisfy needs (i.e. hunger, thirst) and has to collect items around the map before they die from these needs. These are shown in UI and the player’s goal is to survive as long as possible. (Best time should be tracked)

- [ ] 20 \- Farming: The Player plants at least 3 different types of crops that take real time to grow. The Player can harvest fully grown crops to sell to buy seeds to plant new crops. Watering/tilling/other core farming mechanics are not necessary

- [ ]     \- 

**Open Features**  
Choose as many of the following features as you want. They are vaguely sorted into lists. Make sure they fit the game you’re making. You can pitch your own, but ultimately Rowan will decide how many points they’re worth.  
**Player**

- [ ] 5 \- Player stats shown in UI (think health, currency, etc.)

- [ ] 5 \- Lives: rather than dying immediately, the player has a set number of lives.

- [ ] 5 \- Invincibility frames : After taking damage, the player can’t take damage for an amount of time. They should visibly show when this is the case.

- [ ] 5 \- Action with Cooldown: There is an action (think dashing) that the player can only do when available, then has a visible cooldown.

- [ ] 10 \- Player Progression: The player has stats that can be increased during gameplay through some means (their max health/damage/etc. can increase)

- [ ] 10 \- Character selection: Before playing, the player can choose from at least two different characters with different stats. Or they can change the stats of their character.

**Enemies**

- [ ] 5 \- Smart Enemy: At least one type of your enemies chases the player when the player is near, but stops when the player is too far away.

- [ ] 5 \- Health: Enemies have health instead of dying in one hit.

- [ ] 5 \- Loot: Enemies drop loot (health pickup, coins, etc.)

- [ ] 5 \- Enemy Spawner: An entity in the world that spawns new enemies. The player can destroy this entity.

- [ ] 10 \- More Enemy Types: Make at least 3 unique enemies with unique behavior.

- [ ] 15 \- Boss Fight: At the end of the game there is a large enemy with a visible health bar and at least two stages of attack patterns.

**Items**

- [ ] 5 \- Collectibles with a counter in the UI

- [ ] 5 \- Lock & Key: there’s a locked door that you can open by picking up a key.

- [ ] 5 \- Inventory: Players can pick up lots of items and there is a visible inventory in the UI

- [ ] 10 \- Power Ups: Players can pick up power ups during gameplay that change how they play (i.e. double speed, fireball)

- [ ] 10 \- Shop : Players can interact with an object in the world that lets them spend currency to buy items.

**Story**

- [ ] 5 \- NPC: If you’re not doing the Dialogue Verb,you can have at least two NPCs who say something unique based on state.

- [ ] 10 \- Dialogue choices: Player can actually respond to NPC rather than them just talking to you.

- [ ] 5 \- Cutscene: Player control is taken away at one point and entities move on their own. Can be at the start, middle, or end of the game.

**Polish**

- [ ] 5 \- Pause Menu: Player can press Escape and game pauses with an option to quit.

- [ ] 5 \- High Scores : The game keeps track of the players top 5 scores and they can be seen on their own screen or the start/end screens.

- [ ] 5 \- Multiple Animations: At least 3 different entities have their own animations.

- [ ] 5 \- Multiple Sound Effects: At least 5 different sound effects

- [ ] 10 \- Save/Load: The player can save their progress and load it from the start screen.

- [ ] 10 \- Complex Player Animation: The player is animated with unique animations for at least 3 states (think idle, moving, attacking, etc.).