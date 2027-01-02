# Engine roadmap

The engine features to build before moving on from the engine, in order. Each one is something a top-down game needs early and that only the engine can provide. It also has to suit a platformer, so none of them assumes a genre. When one is done, delete it here and record it in the engine review's History.

## 1. Resolution scaling

Render at a fixed game resolution, such as 320×180 for pixel art, and scale it to the window, by whole numbers or with letterboxing.

- The camera's visible area and its screen-to-world conversion, and the mouse position, must all go through the same scaling.
- It belongs in the engine because it wraps the draw pass and MonoGame's viewport.

Size: medium.

## 2. Collision overlap depth

Say how far two collision areas overlap, and in which direction, so a game can push a player back out of a wall.

- The engine finds overlaps today but gives nothing to resolve them with.
- It stays genre-neutral: how to respond, whether by sliding or stopping, with gravity or without, stays with the game.

Size: small.

## 3. Pausing

Stop the world's clock while a pause menu keeps running, and pause and resume sounds.

- Updateables and animations read the game clock the engine passes them, so a pause switch, or a time scale, has to live here.
- Sounds: pause and resume one playback, and pause and resume everything when the game pauses.

Size: small to medium.

## 4. Z sorting

Draw objects in the same layer by depth, such as their feet in a top-down game, so something lower on screen draws in front.

- Today a layer draws in the order things were added.
- Decided approach: sorting is opt-in per layer. A layer is marked as sorted, and its drawables report a sort depth through a small interface. A tree reports the y-coordinate of its base, not its top. The layer is re-sorted each frame with a stable insertion sort, which takes about one pass over a nearly sorted list and allocates nothing.
- Ground layers stay unsorted at no cost, and a platformer never turns sorting on.
- Not `SpriteBatch`'s depth sorting: it sorts a whole pass at once, which works against the layers and breaks texture batching.
- It belongs in the engine because `RunTimeCollection` and the draw managers own the draw order.

Size: medium.

## 5. Positional audio

Pan and fade sounds by where they are, relative to the listener.

- Decided: it belongs in the engine. `AudioService` already combines each sound's volume with its track's, and rewrites it when a track changes, so a distance fade added anywhere else would be overwritten. Distance, pan and track volume have to be combined in one place.
- A sound can be played at a position, an `IHavePosition`, so it follows a moving object. The listener is the camera's center by default.
- Pan and volume are recalculated each frame, so `AudioService` becomes an `AudioManager`.
- How fast a sound fades and how far it carries are data on the sound or track models.
- Simple pan and volume from distance, not MonoGame's `Apply3D`, as it is easier to tune for 2D.

Size: medium.

## Only when the game needs them

- **Gamepad buttons and sticks for actions.** Small to medium. Early if controller support matters.
- **A "finished" signal for animations.** Small. Until then, a game can check `TriggeredAnimation.AnimationIsTriggered` each frame.

## Deferred

These wait until a game design or a measurement calls for them.

- **View culling with a spatial index.** The world draw already gives each drawable the camera's visible area, and each drawable skips itself when off screen. An index only pays off with thousands of moving objects that aren't tiles. It would need objects to report when they move, would have to put its results back in draw order, and would cull before Z sorting sorts.
- **Streamed music.** Music plays as a fully loaded sound effect for now.
- **Circles and other collision shapes.** Rectangles are enough for a top-down game to start.
- **Rebinding controls while the game runs.** For an options menu, later.
- **Word wrapping, and line limits by width.** For dialogue boxes, once there are any.
