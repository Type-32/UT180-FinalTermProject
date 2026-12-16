# Progress Document

## Grid Event Priorities

One thing that I've encountered, not only in this project but also in other previous grid-based game projects, are how events in the grid system are queued. This is most prevalent in this project because there's lots of events in this project.

I copied and pasted grids code from Assignment 7 (or was it Assignment 8? Anyways its the assignment with grid game requirement), initially. Those systems worked well -- until they didn't. It's similar to the sort of issue I've met in the MidTerm Project on the `PassSnapshot` thing where objects are iterated on a dynamic list, where each iteration can potentially modify the list and cause misses or dupes or just catastrophic runtime failures. That was solved with `PassSnapshot` which is basically taking a snapshot and having a record keeping track of what's supposed to exist and what's not.

For the grids' case it's slightly worse because it's NOT a loop like `PassSnapshot` is. When my cat moves on the grid, the `NeoGridComponent.TryMove()` mover updates the cell that it's currently at, does other things like the slide animation, fires the `OnMoved` and `OnEntered` Event Callbacks, before `TryMove()` finishes and returns the results. Usually, that's perfectly fine -- until that cell is the exit. The exit's handler, when activated, unloads the level within that event, which `TryMove()` returns into `Step()`, which returns into the card's effect, which returns into the card-playing code -- all of them does not know yet the level has been unloaded, destroyed, obliterated. They still run as if it still exists, i.e. the `Dash` card continues to run it's second step, other card effects returns into next effects, sound events, etc. It's gone man, it's gone. The war's over, Rambo.

To fix this -- I DIDN'T make a queue for grid events, because if they are queued, abilities like the two-step `Dash` preforementioned towards the exit will take the second step BEFORE the exit fires the unload event, skipping it entirely. However I can still borrow the principle that's prevalent in `PassSnapshot` (thanks past me) -- after any event that might change the level grid, check for level existence. The order of execution matters as well, i.e. a gold on an exit cell -- you should get the gold first before exiting the level. I could've (and almost) just made checks as a workaround to prevent that from happening but future me will invent time travel to kill past me so in order to prevent paradoxical singularity collapse, I defer the level change itself to the head/start of the next update frame. Like `NeoStateMachine` did.

## Leftovers from NeoGameLib 0.4.5 (thanks, past me)

This is a funny bug and not-so-funny tech debt that caused the grid level from not rendering, which you can actually see me trying to bypass that in the FinalExam without that Camera fix I have in this project. (crudely, by just drawing `NeoSpriteRenderers` on top of each other because why bloody not)

In 0.4.5, NeoCamera's `GetViewMatrix()` function has:
```csharp
Matrix.CreateScale(_zoom) // scales x y z
```

I believe you've now spotted the problem. In case if you don't let me point it out: why scale `z`? It's 2D!

Stupidly, I spent some hours on this debugging. Very. Funny. And I enjoyed myself. Oh yes I did. Ah fu-

Anyways, `CreateScale()` is the function that scales all three axes which meant that zooming the camera also scaled the sprites' depth. MonoGame's SpriteBatch only draws depths between 0 and 1 and just straight up not rendering or warning anything that's out of range. Wow! What a fantastic API Design! In NeoCamera on Zoom level 3, a tile at depth 0.4 becomes 1.2, so naturally SpriteBatch yeets it to oblivion. The bigger the zoom, the more the world vanishes, and it's not even in a metaphorical sense like you zoom further in a blotch of colors you get one color -- no, at least you still get one color in the end, whereas I, have NOTHING. FU-

So the fix is to write `CreateScale(_zoom, _zoom, 1f)`, which means that the zoom now only zooms `x` and `y` axes. And as a more lightweight workaround for in-case I forgot about this, I capped the zoom limit at 4, and have a dedicated `Depths` class to describe the depths of each level layer, which means the worst case is `0.2 x 4 = 0.8 < 1`.

## Visual Effects

This originated from about a week earlier where I was playtesting my game and I felt bad. Ew.

The game feel is practically non-existent. I can't tell who I just attacked, and I also can't tell who just attacked me. UI would solve this but it would suck GREATLY because it's more informational rather than playful. I needed sparks, number pops, splats, dust, dashing, more!

*Sigh**Sigh**Sigh**Sigh**Sigh**Sigh*

NeoGameLib 0.4.5 has no particle system, neither did the currently-still-WIP NeoGameLib 0.5.0 branch that was more about having UI creation easier and less about QoL. There also wasn't an easy way to draw loose shapes and text into the world-space, so at best, modifying and appending directly on the `Render()` function lifecycle would be the only choice -- or is it? (Vsauce music plays, "Hey Vsauce, Michael here")

I looked at how Noita did their stuff because McQueen told me about it in the Game Design 150 class (thanks McQueen). Mainly this talk https://www.youtube.com/watch?v=prXuyMCgbTc. Unfortunately Barotrauma my beloved didn't help either because most of what I could find of its technical stuff are just physics stuff. So I had to dig -- painfully.

The render bus of NeoGameLib only drew sprite renderers. There's not a hook that allows you to draw whatever you'd like. That being said, sprite renderers can carry render features, which is something I made in the midterm that is used to emulate Link status effects via shaders. They tap into the Camera pass, and what they really are is a trick, the `OverlayFeature`: The sprite itself is transparent, its depth decides where it, the overlay, sits in the world, and whenever the bus draws it, the `OnDrawFont` gives the active SpriteBatch that's already in the camera transform. 

And from there everything can be draw in pixels.

Particles: particles are structs, in three lists of three different categories -- Particle, Floating Text, and Shot (for the hostile)
The simulation of the particles are handled in `OnUpdate`. Lists are iterated backwards which is similar to `PassSnapshot` but cheaper and it didn't really matter if one of them were missing. Plus particles can't modify the list mid-pass.

Square particles are really just 1-pixel white textures stretched to the set `Size`. Icons use the icon texture. Fading is one line, using this equation: `fade = min(1, life / (maxLife · 0.5))`, where the effect stays at full color during its first half-life (Half Life 3 reference!!!) and then fade linearly. Text is just drawn as MonoGame text. And everything is rounded to whole pixels because the Camera zooms by whole numbers and that'd result in stuff like half pixels if pixels aren't rounded to whole.