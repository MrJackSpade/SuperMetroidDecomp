# Godot architecture

This is the design guide for the game. [The manifesto](manifesto.md) says what the project is and the principles of
its design; this document says how it is built. Where they disagree, the manifesto wins.

The game is written new in Godot. The old C# code is reference material for what the game does: what the asset
extractor reads of it is in `Extractor/`, and the rest, deleted with the Classic game, is in the repository's
history. Nothing in its structure is a constraint unless the player could see the difference.

This guide is not complete and is not meant to be. Each section ends with a note, **Why, and extending it**, that
says what the section is protecting and how to decide a case it does not cover. [The type system](godot-types.md)'s
section 0 gives the reasoning behind the whole design. When the work meets something not covered, extend the
section by its note, build it, and write the addition here in the same change.

## Using the old code

Use it to answer questions like:

- How fast does this move, how long does this last, how much damage does this do?
- What does this enemy do, in what situations, with what timing?
- What is in this room, and what happens when you enter or leave it?
- What odd thing does the game do here that a player would notice?

Do not use it to answer:

- What classes, files or folders should exist?
- How many objects is this thing made of?
- What state should an object hold, and in what fields?
- What should things be called?

The disassembly and bank references the [README](../README.md#development) links are there for the same purpose.

## Things that are not carried over

These are the 1994 program's design, or the old code's echo of it. The list is for recognising them, not complete:

- Fixed slot arrays and behaviour that depends on slot position.
- One thing built from several entities because the original needed several slots for it.
- One flat enum of every pose, and lists of pose names standing in for a property.
- A speed size plus a direction flag; a separate direction enum for each kind of movement.
- A mode spread across several booleans and a "none" value.
- One large state object that every routine reads and writes.
- Gameplay changes made inside drawing code.
- Animation "instruction lists" stepped by an interpreter.
- Multi-tile objects made of one real tile plus tiles that point at it.
- Values left over in a reused storage place and read by the next thing to use it.

When one of these produces something the player can observe, keep the observable result, expressed in the new
design, in the one place it belongs (manifesto, section 5). Do not keep the mechanism.

**Why, and extending it.** Every item on this list is a way the 1994 program coped with its machine: fixed memory,
no objects, one routine per frame phase. None is a decision about the game. The list will grow as the old code is
read. The way to recognise a new one: the structure exists to manage storage or to fit the original's routines, and
a person describing the game to someone would never mention it. Add it here when found.

## Project layout

- The game is the Godot project in `Game/`. It has no references to the old code. Its checks are a project of their own
  (`Tests/Windows`, and `Tests/Android` for a device), as the map editor (`MapEditor/`) and the diagnostics
  (`Diagnostic/`) are.
- The engine is in a repository of its own, which this one mounts as a Git submodule in `Engine`: the engine's code
  (`Engine/Godot`, every project's `res://engine`), what it shares with programs that are not Godot projects
  (`Engine/Shared`), its checks (`Engine/Tests`), the scripts that build, import and check a project, and the packages
  of our build of Godot (`Engine/packages`). A clone takes it with `git submodule update --init`.
  [The releases document](releases.md) tells how the private and the public repository each name it.
- What the game shares with the asset extractor and the map maker, and needs no Godot, is in `Engine/Shared`: exact
  numbers, the classes of the engine's data files and how they are read (`Engine.Core`); the classes of this game's own
  data files are in `Shared/Game/Values`. The game links them in. The randomizer is
  no part of it: it is the project's Randomizer mod, written in Luau, which lays a new file's world out (`WorldLayout`).
- It has three layers, named throughout by their folders in the project (`res://`): `engine/` (`Engine/Godot`: a game
  engine with nothing of Super Metroid in it), `game/` (`Game/game`: Super Metroid in code, built on the engine,
  including its compatibility layer) and `assets/` (Super Metroid's art, audio and room layouts as plain, neutral,
  editable files). `engine/` never references `game/`. What is the project's own and yet data,
  what the definitions and equipment say, is in `game/world/`, laid out as the assets are, beneath them (`OwnFiles`). The
  rooms are the cartridge's, and assets: the extractor writes them (#5821). The project's own pictures, sounds and font files, those that are no part of the cartridge's, are kept with the asset
  extractor (`Own/`, and `Shapes/` for the shapes it draws symbols and its own letters and figures from), which writes them into the assets with the rest.
- [The type system](godot-types.md) gives the folder tree, every kind of type the game is made of, what each owns
  and manages, the rules for access and inheritance, and the questions that decide where a thing belongs. Work
  extends that system.
- One folder per thing, one class per file. No folder that collects unrelated things, and no file that collects
  many entities.

## Entities

- **One entity per thing the player sees as one thing.** A boss is one scene with one root script. Its head, arms,
  weak points and projectile spawn points are child nodes of that scene, not separate entities. How many slots or
  objects the original or the old code used for it is not evidence.
- Something is its own entity only when it lives on its own: it can exist, move or die independently of what made
  it (a projectile, a dropped pickup, a spawned minion).
- An entity's node owns its state and its behaviour. No separate state object handed to static routines, and no
  thin entity that forwards to a shared class.
- A thing with modes is a state machine. Data that only means something in one state lives in that state and stops
  existing when the state ends.
- Motion is a signed velocity. A value made of independent parts (facing, aim, what the player is doing) is held as
  those parts.
- Tunable data (speeds, health, damage, timings) is a property of the thing's values class in the shared core,
  read from its data file (type system, "Values from files").
- Live things are the objects that exist now. No fixed tables, slot numbers as identities or "empty" entries.

Every actor scene follows the same skeleton: root node with the actor's script; an `ActorVisual`; collider children
(see Collision); a state machine; any movement components it uses; and the data file its values come from.

**Why, and extending it.** An entity is the unit the player would point at and name, because that is the unit a
person editing a room, a modder changing a file and whoever builds a new game on the engine all think in. Splitting one
thing across several entities is the old code's shape and is always wrong here. When a thing seems to need more
than one entity, ask what the player sees: one boss with arms is one entity with parts; a boss and the rocks it
throws are a boss and projectiles. When an actor needs something the skeleton lacks, it is a new child with one
job, and if a second actor needs the same child it becomes an engine component.

## The game loop

One coordinator owns advancing the game. It runs on Godot's normal `SceneTree`, from `_PhysicsProcess`, sixty
updates per second. The game's own start draws the picture at most as often as it updates (`Engine.MaxFps`): the
picture changes only on an update, so a screen refreshed faster than that would only have the same picture drawn
again (#4883). A game that says it is shown finely (`GameDefinition.ShowsFinely`, plainly not, and Super Metroid is
not) is drawn as often as the screen is refreshed, with what is in its room drawn between its places of the last two
updates: Godot's own interpolation, on for the room's nodes and off for the loop's others, the HUD and the screens
among them. A room set up, or shown outside an update as a passage does, is drawn where it is at once
(`Room.ShowNow`). Play is updated as often, and to the same places, either way.

```mermaid
flowchart TD
    G[Godot host] --> P[Phase dispatcher]
    P --> D[Domain dispatcher]
    D --> E[Entity phase entry point]
    E --> S[Entity behaviour and shared services]
    S --> R[Result]
    R --> P
    P --> O[Published picture and sound]
    O --> G
```

| Owner | Responsibility |
| --- | --- |
| Godot host | Engine integration, input collection, device output, presentation. |
| Phase dispatcher | The order of phases within one update, and branching, repetition, suspension and completion. |
| Domain dispatcher | Which of a domain's entities run, in what order, and when a new one is admitted. |
| Entity | Its own state and behaviour, exposed as one entry point per phase it takes part in. |
| Shared service | An operation or state several unrelated entities really share. |
| Composition root | Builds a game session from the `GameDefinition` and hands each object what it depends on. |

- Entities are stepped by the dispatchers' calls. They do not advance themselves from their own `_Process` or
  `_PhysicsProcess`, and Godot's node order, `_Ready` order and signal order never decide gameplay order.
- When another actor's work falls between two parts of an entity's update, the entity has two phase entry points.
  The dispatcher keeps the interleaving; the entity keeps its own logic.
- Phase entry points are typed interfaces. An entity implements only the phases it takes part in; no empty methods.
- Being registered (it exists), taking part (it implements a phase) and being eligible (it runs this time) are
  three separate things. Eligibility is decided at the point of the call, not from a mask taken at the start of
  the update.
- Behaviour that belongs to one enemy lives in that enemy. The dispatcher knows when the enemy runs, never what it
  does.
- Calls are ordinary synchronous calls with immediate effect. Something is deferred only when it really takes
  effect later, and then the place it is consumed is named. No event bus.
- **Moments** are the one place something that happens is answered by what does not know of it (`Moment`, `MomentRule`,
  #4978): a room entered, an enemy dead, an item taken, the player hurt, a cue reached, a trigger's region come into. Each
  is a direct call where it happens, and the rules of data that answer it act there and then, in their order, before
  anything else is played; after them each mod's own function for the moment is called, by its name, from the mod's
  `code/events.luau` (#5386), every mod's and not only the highest, since each tells by what it is given whether the
  moment is one of its own. There is no queue, nothing subscribes while the game runs, and with no rule and no mod's
  function for it a moment costs one look. The game's own things do not talk to each other by moments: they call each
  other's methods.
- **A mod's step** is a function `step` in the same `code/events.luau`, given the room (#4798): every mod's is called once on
  each update a room is played, in the order a moment's are, for what a mod does all the time and no moment tells of. It is
  called once the player has moved and met the triggers and exits, just before the enemies' shots and the drops take their
  turns, so what it moves of those is met where it now is on the same update. It is not called while those are held still,
  nor in a passage between rooms. It can go through what is in the room (`room:enemies()`, `room:shots()`, `room:objects()`,
  `room:pickups()`), each a list made as it is asked for, and move it.
- Only complete updates run. Gameplay never takes elapsed time, never interpolates its own positions and never
  skips a phase. When the host falls behind it runs whole updates to catch up, up to a cap.
- Do not replace Godot's `MainLoop`, and do not move gameplay to a worker thread, unless a specific need is shown.

Order matters only where it changes a result: each enemy finishes being hit before it acts, enemy by enemy, and part
of the player's update runs before the enemies and part after ([the type system](godot-types.md), section 5, gives
the whole order). Where order changes nothing, it is free.

### Pausing and waiting

A message box, the pause screen, the X-ray scope, a suit pickup and a host suspend each stop different things and
resume differently. Each is its own explicit state with its own resume point. Do not use `await`, a generic wait,
or one global pause flag (including `SceneTree.paused`) for them.

A state that stops all of play (a message, the pause screen, a room transition) is a `GameMode` laid over the
playing mode: it names the mode it keeps, that mode stays on screen and is not stepped, and control returns to it.
One that cuts off every sound as it opens (a message box whose style says so, this game's pause screen) has the
player ask again for the sounds of what it is doing as play resumes (`Player.ResumeSoundsAfterSilence`): play asks
once the last of a run of messages hands back, before the rest of the update they suspended; the pause, as it
restores play.
Where play is to go on beneath such a mode for a while (this game's pause screen darkens the screen over play
that is still running, and brightens it again the same way), the mode laid over steps the playing mode itself for
those updates (`PlayingMode.PlayBeneath`), on terms that say what it holds off meanwhile (`PlayTerms`: the
player's death, a save from it, the pause, a session service's taking over, the count of the play time), and hands over at once to whatever
play names instead; on its own last update it may take that as its game has it (this game's pause, on the last
update of each of its fades, as the cartridge's does).
The game may show a message its own way (`GameDefinition.ShowsMessage`): it gives what shows it, a `ShownMessage`, which
the message's mode opens, steps and closes by the same clock as the cartridge's box, so a message takes the same updates
however it is shown. Where the game gives none the engine's own box shows it.

A station asks the game whether the message that its work is done is shown (`GameDefinition.ShowsDoneMessage`), as the
HUD may tell of it instead. Where it is not, a station that pauses the game afterwards waits a number of updates of its
own first. What shows a station's work looks for the things at work in the room (`IShowsWork`); a station knows nothing
of what shows it.

A station that saves asks the game which of its eases are on (`GameDefinition.SaveEaseOf`, `SaveEase`); the game turns
them off under cartridge play. Fast, it works for `FastSaveUpdates` in place of `WorkUpdates`. Without a prompt, it
skips its question and saves as its work ends; a press of left, right or jump before then lets the player go, and
nothing is saved. Work that ends early cuts its sound short (`StopSound`) and removes its effect. Without a pause, its
done message is a notice (`GameSession.RequestNotice`): the playing mode shows it over play in the message box's look
(`MessageNotice`), opening and closing at the box's pace and staying open for `MessageNotice.OpenUpdates`. It goes
sooner as the room is left, as any other mode takes control from play, or when the station puts its message away (the
player stepped out and back in). A no to the question holds while the player stays in the station, and stepping out
and back in asks again, unless the game has it hold until the room is entered again (`SaveEase.NoHoldsForVisit`), as
the cartridge's does. A station takes one who stands in it on the update they stand plainly in it, or on the update
after where it says so (`Station.TakesOnUpdateAfter`), as the cartridge's save station does.

A state that stops only some things while play goes on is the playing mode's answer to "what is stopped this
update", which the room is given with the update's input.

### Spawning and removing

For each kind of thing, state when it is created, when it first takes part in an update, when removal takes
effect, and when its Godot node is freed. `QueueFree` is deferred; gameplay removal must not depend on when Godot
gets round to it. A pool that has a limit keeps its limit and its behaviour when full.

### Failures

One guarded boundary at the host. A participant does not catch an error and let the rest of the update continue on
half-finished state, and nothing retries a phase automatically. No error is shown in a dialog that takes the screen.

**Why, and extending it.** The loop exists so that the order things happen in is written down in one place and is
the same every time. Godot will happily run every node's own callback in tree order; the moment gameplay depends on
that, the order is hidden in the scene tree and changes when someone rearranges a scene. So the rule for anything
new: if it changes gameplay state, it is called by the loop at a named point, and if two things' order could matter,
their order is stated. Start a new phase or entry point only when something really must happen between two existing
ones; otherwise it joins the phase it belongs to. The old code's phases are no reason for one: a phase is split only
where a result the player can observe requires it.

## Shared state and services

- State that several systems must agree on is one instance handed to each of them (one weapon cooldown shared by
  beams, missiles and bombs). Handing it to more consumers must not make it advance more than once.
- Lifetimes are chosen from what the state is for:

| Situation | Lifetime |
| --- | --- |
| Survives room changes and entity deaths | The game session. |
| Rebuilt for each room or encounter | The room or encounter, with defined setup and teardown. |
| Belongs to one actor | That actor. |
| Shared and never changes | A shared definition resource. |

- No global state of the game's: nothing about its enemies, its bosses, its rooms, the player or the world is a mutable
  static or lies in an autoload. Two sessions (the game and an editor preview) must be able to exist at once.
- What is outside the game is global, and is written so: there is one computer, so the folder the player's files are in, the
  renderer the game started with and the controller pressed last are statics.
- Dependencies are handed over when an object is built. No service locator, and no "world" object that exposes
  everything.
  - A session-long service is handed to whatever says it takes it (`ITakes<T>`), and nothing asks for one by its type:
    the session hands a mode as it takes control and the player as they are made, a room hands each thing that joins it,
    and what is made with a session is handed by it as it is made (`GameSession.Hand`). Only the game's definition, which
    adds the services and is made for no one session, finds one of its own among a session's.
  - What is in a room works with the room's own members (`Room.Sounds`, `Room.Light`, `Room.Camera`, `Room.Progress`,
    `Room.Random` and the rest), each a part the session handed the room, and does not walk through the session to them.
- **Configuration.** All configuration is accessed from an instance of `IConfiguration` handed over by dependency
  injection. Nothing reads configuration any other way. A setting is a partial property of the class that goes by it,
  marked `[Configuration("Category:Setting")]`, and nothing else declares it: the engine's generator (`Shared/Generators/Configuration`)
  writes the property's body, the record the setting is kept in and the list of the settings and their places the menus are
  made from. The property reads
  from the `Configuration` its class has, each time it is asked; one with a setter writes back what it changes, so that a
  setting never set keeps following its default. The path says where the setting is shown and may change freely: the
  category whose page its row stands on, and its name. The attribute's `Order`, `Group` and `Sub` say where on that page,
  and a second attribute with a `Layout` gives its place in a menu laid out another way, as the modern menus are
  (`Layout = "Modern"`). The categories are placed by `[ConfigurationCategory]`: which category's page each is opened
  from, where among its rows, and whether its rows stand there as a group (`Grouped`); and, on its place for every layout
  alone, how its page is dressed: its rows shown in the room (`ShowsInRoom`), the column of the menu's data its settings
  stand at (`Values`), the room's name under its heading (`NamesRoom`), shown alone and never as a tab (`ShownAlone`), and
  the name a mod asks for its tab by (`ModTab`). What a setting's row does beyond its kind is a class that says it makes that
  setting's rows (`[SettingRows("Category:Name")]`, an `ISettingsRows`, most made on `SettingsRows`), which reads what it needs
  through `[Configuration]` properties of its own and may have pages of its own; another may say it makes them in a `Layout`.
  The class names the setting and the setting names nothing of the menus, so what compiles the settings without the menus,
  as the diagnostics do, compiles none of their rows. A row that is no setting is such a class
  placed by `[ConfigurationRow("Category:Name")]`, as a setting is. The generator makes each class with `new`, and lists
  them (`SettingsRowClasses`); the menu gives them its book of pages (`ISettingsMenu`), and is handed nothing else of them.
  A setting no class makes the rows of has the row of its kind, held while play is held to the game's own where it changes play
  (`ChangesPlay`), and shown as what there is where it is kept as what it leaves out (`Inverted`). The menus are made of
  these (`OptionRows.CategoryPages`): no category, setting or placed row is listed or placed by hand, the menu building only
  its own pages of buttons, of a controller's layout and of the folder; and a setting with no row of its own on any page says
  so (`Unlisted`). A setting, a category or a placed row is added, moved or
  taken away by its attributes and its own row class alone. Where the
  player's file keeps it is its `Key`: the class's full name and the property's unless one is given, and a key players'
  files hold never changes. Several properties may read one setting, by its path, one of them giving its key and default;
  two that differ do not build. What is handed a configuration and has none of its own reads through a small struct of such
  properties: the engine's `StandardSettings`, which holds what every game has and applies it (`StandardSettings.Apply`),
  and a game's own. A value is never fetched by its name
  for the game to go by. A value kept by a name it had before is read once at its group's path, the game saying where
  (`GameDefinition.SettingNow`).
- Shared code does not mean shared state. A movement routine can serve every actor while each keeps its own
  position.
- **Random numbers.** Gameplay uses one shared generator and the order of draws matters. Cosmetic effects and
  previews never draw from it.

**Why, and extending it.** Shared state is where the old code's worst habits hide: a value several routines happen
to read, living nowhere in particular. Here a shared thing has exactly one owner and a lifetime, and is handed to
whoever needs it. When something new must be shared, decide three things in order: who owns it, how long it lives
(session, room, one actor), and who is handed it. If it must be shared by unrelated systems for the whole session,
it is one of the listed shared services or part of one; a new shared service is a rule change, not an extension.
Most things that look shared turn out to belong to one owner that others ask.

## Collision

The game has its own small collision system. Godot's physics is floating-point and decides its own ordering, so it
is not used for gameplay: no `CharacterBody2D` movement, no `Area2D` signals, no physics layers deciding outcomes.

Everything the game collides is an integer, axis-aligned rectangle or a tile. There are no circles, polygons or
rotation. That is small enough to own.

**Colliders**

- A collider is a child node of the entity it belongs to: a rectangle relative to the entity's origin, placed and
  sized in the editor and drawn there.
- A collider has a role: *body* (moves against terrain), *hurtbox* (can be hit), *hitbox* (hits), *solid* (blocks
  the player).
- A boss's separate parts are separate hurtbox nodes of the one boss scene. A hurtbox says which part it is; the
  boss decides what a hit on that part does.
- Where hitboxes change with the animation, the animation turns collider nodes on and off or moves them. No code
  tables of rectangles per frame.

**Terrain**

- A room's terrain is its tile grid. Each tile kind has collision data: empty, solid, a slope with a height per
  pixel column, or a block that reacts (spike, breakable, crumbling).
- A door cap, a gate or a breakable wall is a `Barrier`: an object with its own collider and health, not a group of
  tiles. The way out behind it is a separate `RoomExit` region (type system, "Barriers and exits").

**Moving**

- Positions are fixed-point: whole pixels plus a fraction, in one position type. No floats in gameplay movement.
  A thing is shown at the whole pixel its place lies in (`PixelPosition.ToDisplay`), as the cartridge shows it: the
  fraction is for moving, never for where a picture is drawn. That is the plain way. In a game shown finely
  (`GameDefinition.ShowsFinely`) a thing is drawn at its place's part of a pixel too, and the room at the camera's
  (`EntityNode.Show`, `ShownView.DrawnCornerOf`), on a window that shows each pixel of the standard screen as several
  of its own. Tiles keep to whole pixels of the room, and the HUD and the screens to whole pixels of the display.
  Nothing of play reads what is drawn: the view of play and everything placed by the view are in whole pixels.
- One mover moves a body along one axis by a displacement and reports how far it got and what stopped it. The
  player, enemies and projectiles all use it. What flies straight at any angle and meets things a pixel at a time, as a
  shot does, is moved along both axes at once (`Mover.MoveAlong`), and a move may ask its mover at each pixel whether
  it carries on (`MoveOptions.AtEachPixel`): a shot meets what it comes upon so, and what it meets is its own to say.
- Any actor may have a solid collider. A solid blocks the player and can be stood on, and when a solid moves, the
  mover carries what stands on it. Platforms, frozen enemies and anything else stood on work this one way.
  The solid asks whether it is ridden, moves, and gives its rider the whole pixels it went (`Riders`); in a turn taken
  before the player has moved, that is part of the player's own move of the update.
- Differences between movers are options on the call (how slopes are treated, how much of the way is tried), not
  separate movement routines per kind of actor. The plain move tries every pixel of its way; a move may instead be
  tried only where it would end, which is how the cartridge moves Samus (type system, section 7).

**Overlaps**

- A room has one collision world. Colliders register with it; it answers "what does this rectangle overlap" with
  results in a defined, stable order.
- Whether edges that only touch count is an option on the query.
- The collision world finds overlaps. It does not decide what they mean.

**Prototype**

A few collision results in the original come from how it stored things, not from geometry. When a slice meets one,
apply the manifesto's test. If the player can observe it, it is kept: in the one enemy or object it belongs to, or,
if it changes how the engine's collision behaves, as a compatibility answer to a named option on the collision call.
The engine's default is always the plain geometric result.

**Why, and extending it.** The engine owns collision because the game needs exact, repeatable results and Godot's
physics gives neither. It stays small because everything collided is a rectangle or a tile. Two things must stay
true as it grows: there is one mover and one overlap query, and collision only finds things, never decides what a
contact means. A new need is a new option on an existing call with the plain behaviour as its default. A new shape
(a circle, a rotated box) would be a real change to the system and is not an extension. If a case seems to need a
second mover or a special collision routine for one kind of actor, the difference is an option that has not been
named yet.

## Interactions

- An entity affects another through that entity's own methods. Nothing writes another entity's fields.
- A hit is delivered to the target: the attacker's hitbox meets a hurtbox, the target's "take hit" is called with a
  small value describing the hit, and the target decides what happens.
- Nothing tests what kind of enemy or object something is. It asks through an interface for the thing it needs (can
  this be grappled, can this be stood on).
- Signals are for announcing something to whoever is listening (died, room changed), mainly to presentation. They
  do not carry gameplay decisions whose order matters.

**Why, and extending it.** Each thing decides its own fate. That is what lets an enemy, a barrier or the player be
understood, tested and replaced on its own, and it is what lets the fork swap every particular thing out. For a new
interaction, name the two sides and ask which one's state changes: that one gets a method, the other calls it and
passes a small value describing what happened. If both change, there are two methods. If one side needs to know
something about the other first, it asks through an interface named for the question. If you find one thing
switching on what another thing is, an interface is missing.

## Rooms and scenes

- A room is its file (`rooms/<area>/<room>.room` in the assets, which the extractor writes from the cartridge, #4976, #5821): JSON that gives its own settings and, by name, each
  thing that stands in it, by its kind or its definition, its place and its settings. `RoomBuilder` builds the room from it,
  for the game and for Godot's editor alike. The tile layout is an asset the `Terrain` loads, shown in the editor but never
  stored in the room (type system, "Assets").
- Godot is the editor of rooms. The plugin `addons/rooms` has it open a room's file as a scene and save the scene as its
  file (`engine/editor/`: `RoomFormatLoader`, `RoomFormatSaver`, `RoomWriter`), a file saved unchanged coming out byte for
  byte as it was, and what a room's file cannot hold refused by name. It edits a mod's rooms the same way, the mod laid over
  the game's, and saves what differs from them into the mod. No scene of a room is kept.
- Players have an editor of their own, a program beside the Windows game ([the map editor](../MapEditor/README.md)). It changes the same
  files as values, with no scene, shows them with the game's own pictures, and saves a mod's zip. It is a Godot project that compiles the
  engine and the game, and the game holds none of its code.
- Scene node order is for the editor's convenience and never decides gameplay order. Where order matters it is
  stated explicitly in the room's data.
- A room's file is authored content. Runtime changes (a destroyed block, an opened door) live in runtime state and never
  edit it.
- A room change is one explicit operation with defined teardown, setup and activation points, carrying across what
  must carry across. Swapping scenes is not that operation by itself, and loading must not let extra updates run
  while it waits.
- The engine never assumes this game's content: no fixed number of rooms, areas, enemies or items, and no list of
  them, in engine code. A room, enemy or item someone adds or changes works without touching the engine.
- A room that differs by what has happened is still one room: placed things have a "present when" condition and
  the room's settings have versions (type system, section 5).
- A room that changes while it is played switches a layer: the things and the patches of terrain that change together
  (type system, "Layers of a room").
- How the rooms join, what lies where and where each room lies on the maps is the game's `WorldLayout`, of which the
  rooms are the template (type system, "The world's layout"). Play asks the layout where an exit leads, what an item
  is and which map a room is drawn on, never the room's file, so
  that one game's world can be put together otherwise than another's while every room stays one file. Whatever a
  passage needs of the exit it arrives at before that room is made is the exit's own, read from the world's index;
  an exit says nothing of the room on its far side. A game may have the exits made from where its rooms lie instead of
  placed in their files (type system, "The world's layout").

**Why, and extending it.** A room in the editor is where people will spend their time, so
it should read as the room: open it and see what is there. Hence one file per room, real nodes for placed things as it is
opened, and runtime state kept out of it. The file and not the scene is what is kept because a mod is laid over it key by
key, as over any data: it adds a thing, moves one or takes one away, and names nothing of Godot's. Anything new that belongs to a room is a node placed in it or a setting on
it; anything that changes while playing lives in the room's runtime state and is lost when the room is left unless
it is remembered.

## Input

How what the player does becomes what Samus and the menus are told to do, by the control schemes and the intents, is
[a document of its own](input.md).

## Audio

- What the game asks to be played, and when, is decided inside the update. Device latency, mute and device failure
  never change gameplay.
- A buffer the game reuses is copied or handed over before it is queued for playback.
- Gameplay asks `SoundRequests` for a rumble as it asks for a sound, felt in the player's hands as an explosion is heard
  (`Rumble`): felt only, never read by play. `SoundRequests` decides which is felt, and the game loop has the source of the
  player's actions feel each that starts (`IInputSource.Feel`): the player's controller or handheld, and never a recording;
  and none while the game has rumbles off (`GameDefinition.FeelsRumbles`; this game's HAPTICS, on by default).
- Gameplay asks `SoundRequests` by name; the session's `ISoundFlow` decides whether each request is let in and on
  which update it starts; the `AudioDirector`, a child of the game loop that runs after it, takes what started
  each update and plays `<sound folder>/<name>.ogg`, an Ogg Vorbis file, and follows the music playing and the sound
  effects heard in it, a sound played with the music at the sounds' volume, looping or not as the flow says
  (`ISoundFlow.MusicLoops`, `ContentLibrary.LoadMusic`), never as the music's file does (#4781). A name with
  no file is an error, not silence. A sound with layers numbered beside it (`<name>.1.ogg`, `<name>.2.ogg`, ...) is played as all of
  them together, each looping on its own (`ContentLibrary.LoadSound`, an `AudioStreamSynchronized`): a sound of the
  cartridge's that goes on and on is its channels, each with its own loop, never one run through every channel's loop at
  once, which lasts minutes and took the most of making the assets on a handheld. A sound that shares layers with
  another is a list of its layers' files in place of its own file (`<name>.layers.json`), so a layer several sounds
  play is kept once: this game's versions of a sound for a set of music list the layers the set leaves as they were.
- A sound of none of the cartridge's three libraries, which only a mod has, is heard at once on a channel of its own, over
  whatever else is, and falls silent where the enemies' library is stopped (`CartridgeSounds`, `ISoundFlow.TakeSilenced`).
- A sound may be asked for from something in the room (`ISoundSource`: an enemy, a shot, an effect, a pickup, remains,
  a room object, a block breaking), which goes with it to the sound started and is read by nothing of play. Where the
  game hears sounds by place (`GameDefinition.PlacesSounds`; this game's STEREO), the `AudioDirector` pans each channel
  every update toward where its maker stands across the part of the room on the display, its edge all the way to that
  side, following it while it stays in the room the sound was asked for in. Each channel of the players has a bus of its
  own with a panner on it; a recording's mix pans by the same arithmetic (`StereoPan`). A sound of no one place (the
  player's, the menus', the room's own, the music's sound effects) is heard as it is.
- What waits to be heard is game state where the game reads it. This game's flow is the cartridge's
  (`CartridgeSounds`, in the compatibility layer): an update opens with the music's turn, the mode plays it, and it
  closes with the sounds' turns and the sound program's clock. The flow is the game's (`GameDefinition.CreateSoundFlow`); the engine's own is the plain one (`ImmediateSoundFlow`): every sound is let in at once, music asked for plays in turn, and a fanfare gives the music back. A game may give it rules in a data file (`GameDefinition.SoundRulesFile`, `SoundRulesValues`): a sound that holds its channel for a time against lesser ones, and the music of an area whose rooms name none.
  The sound program the flow's libraries wait on is given to the flow (`ISoundProgram`): when it answers is the
  timing of the hardware it ran on. The game's own answers by the program's clock (`SoundProgramClock`); the host
  of a recorded movie gives one that answers when the recording's did (`MovieGame`, with the movie check). The
  time a set of music takes to load is given to the flow the same way (`IMusicLoadTime`) and passes on the
  session's clock with no update played (`GameClock.Pass`): none in the game, the console's in a recorded movie.

## Presentation

- **Position.** Gameplay positions are exact and authoritative. They are projected into Godot coordinates for
  display and nothing reads the displayed position back.
- **What is shown.** The picture shows the state as it stood at the end of an update. Repainting, resizing or
  attaching a view never advances the game.
- **Effects.** Layer priority, colour blending, windows, per-line distortion and the rotating floor are done with
  Godot shaders and layers that implement what the effect needs. Plain sprite stacking is used only where it gives
  the right picture.
- **Pixels.** Textures are sampled unfiltered, with atlas padding where needed. Nothing is scaled down.
- **The look clock.** A look moves by the session's look clock (`GameSession.PlayedUpdates`, #5311), not by Godot's
  own time: it counts the updates of play, holds on an update that holds play (the room kept on
  screen beneath a pause, a message or a door's passage, or played with its surroundings held still), runs on where no
  room is in play, and runs no faster on a faster display. Every shader is given it in seconds as the global uniform
  `game_time`, which each project's settings declare, while a room is in play or the title's haze is drawn
  (`GameSession.GiveLookClock`).
- **Looks.** A look (`engine/looks/`, #5311) is presentation a mod gives as a folder of its own, `looks/<name>/`. Its data
  (`look.json`, `LookData`) says what it is a look of, rooms, the HUD or a message, and the pens and passes it draws with; its shaders
  are the mod's; its code, where it has any, is Luau. [Adding to the game](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Adding-to-the-game#looks-graphics-of-your-own)
  says how one is made.
  - **When it runs.** A room's looks (`LookHost`) are made as the room is set up, before what stands in it, begin once all of
    it is in it, and go with it. Each whose conditions of the display hold (`GameDefinition.DisplayShows`) steps once for each
    update of the look clock, after the update has been played and never within one (`GameSession.Step`), and draws once for
    each frame shown, after the frame's updates (`GameSession.DrawLooks`); where nothing is drawn, none draws. Of its
    functions only `load_<name>` is called within an update: as the thing it takes the place of would be made.
  - **It sees and cannot touch.** Its code is run in a state of its own (`ModCodeFor.Looks`), requires nothing outside
    `looks/`, and is offered only the kinds marked as a look's (`ModKindAttribute.ForLooks`), the build failing on a member
    that would hand one side a thing of the other's. Its chance is its own (`LookChance`), begun from the room's name and the
    look's. What it sees of a thing (`IViewOf`) is gone with the thing: asking anything of it then stops the mod, but
    whether it is gone (`IViewOf.Gone`), which is offered once for every kind (`ModApi`, `ModThings.Gone`). So everything in
    `looks/` is only look, and stays laid under TAS SYNC.
  - **Nothing in play keeps anything for a look.** A thing is asked for what it is now, and only as a look asks. Whether a boss
    is in its fight is read from the fight and from the boss, which says whether it has risen to it (`Enemy.HasRisenToFight`);
    how long it has been seen a look counts itself.
  - **Its cost.** The host's work each frame makes nothing new. A look that joins or leaves is taken into what the host goes
    through, or out of it, and the rest stays as it is; what a mod's look is given is worked out only as one asks for it
    (`LookFrame`); and a look writes what it shows of itself, or a thing's own picture, only once the frame has settled what
    that is (`IDrawnLook.SettleLook`, `IDrawnByLook.ShowOwn`), and only where it changed.
  - Extending it: what a look may see is a member of a kind marked for looks, never a thing of play; what its shaders are
    given each frame is a uniform the host sets on every pen (`LookPen.Inputs`); a part every look's shader may take in is
    one of `LookPieces`, or one the game offers by name through its definition (`GameDefinition.LookPieces`), put together with
    the engine's once (`GameDefinition.AllLookPieces`), where a name the engine has already is refused; what only a pen or pass that asks for it is given is made only in a room where a look asks, once for
    all of them, as `LookSolid` and `LookTiles` are.
- **A look's pens** (`LookPen`) each draw at one of the room's depths (`LookDepths`), beginning again each frame, lit by the
  kinds of the game's light the data names (`LookLightKinds`: the room's own alone where it names none).
  - Of one depth, what came into the room later is drawn over what came before it, as Godot draws it. So a pen lies in front of
    what stood at its depth as the looks began, and behind a thing of that depth that comes in play, as a shot. A pen at
    `in_front_of_room` lies at a depth of its own, over a drop left in play too.
  - What one drawing carries to the shader alone is an instance uniform of a part of the pen, a canvas item beside it with the
    same shader. The drawings are shared out among the parts, in the order they were asked for, once the frame has settled
    and the functions a look gives in the game's place have drawn too. The parts are kept and used again, and none is made for
    a pen none of whose drawings carries a value.
  - What code works out once on the computer for a shader is a picture of the look's own (`LookPicture`), written once and gone
    with the look, which pens draw and their shaders read a texel a pixel.
  - Words are written in the game's letterings (`pen:words`), and a character at a time in a font file of the mod's (`pen:glyph`,
    `ContentLibrary.LoadFont`, #5471), so that some of a line can be in each, laid by how wide the font has each (`pen:glyph_width`). The font is kept until the mods are laid again. The game's own menus ask for theirs the same way, and say how each is drawn (`FontDrawing`): hard, smoothed, or as the pictures a font of emoji holds.
  - Where the room is solid (`reads_solid`, `LookSolid`) is a texel a tile, solid as a look's code is told at any of the tile's
    pixels. The room's tiles as they are drawn (`reads_tiles`, `LookTiles`), for a pass, are the pages the terrain draws its
    tiles' pictures from, with where on them each tile's picture lies and its part in front, and the picture behind the
    room that scrolls with it. Each is made the first frame a shown look is handed it and written again only once the room's
    tiles have changed it; nothing is drawn again for either, or read back from the graphics card.
- **Reading the picture beneath.** Godot keeps one copied picture a render target, which every shader that reads the screen
  reads as whatever copied it last left it. So the picture beneath is copied only for a pen whose data says it reads it.
  - A pen reads it at its own depth (`reads_beneath`), or as it was at a depth drawn before its own (`reads_beneath_at`), a copy
    the pens of the look that read that depth share. At `behind_tiles_in_front` that is the room without its tiles in front, as
    what is in sand the cartridge draws over. A pen whose shader reads it without its data saying so reads it as last copied.
  - A named depth's copy is kept by a name of its look's (`BackBufferCopy.kept_name`, which our Godot adds, #5976), and each pen
    that reads it puts it back just before it is drawn (the copy mode `Kept`). So whatever copies the picture between, another
    look's pen, or the game's own things that copy it or draw into its copy (a `CanvasGroup`, or a node that clips what is in
    it), does not change what the pen reads. Stock Godot's one copy could not be kept: the host once stopped the mod where two
    looks, of two mods that know nothing of each other, copied it so, which the player could do nothing about but turn one off.
    Each kept copy is as large as the display, and lives as long as the look.
- **A look's passes** (`LookPass`) are how it works out what changes over time, a trail or a surface's waves, in place of a loop
  in code: each a picture of its own that its shader draws anew from what it drew before, once a frame in which the look clock
  has moved. Two pictures are taken in turn, and nothing is read back from the graphics card.
  - One whose data gives it rounds is drawn that many times for each update the frame played, each round from the picture the
    round before drew, as a simulation that settles a field takes several steps. Nothing draws one picture twice in a frame, and
    Godot draws a frame's pictures in the order they came into the tree. So the pass holds a picture for each round of a
    frame and one more, made as a frame first needs them and kept; and when it makes more, its look's passes come into the
    tree again in the data's order.
  - One may read the other passes of its look that its data names. They are drawn in the order the data gives them, so one before
    it is read as drawn this frame and one after as drawn the frame before.
  - One whose data names rooms is made in those alone, and costs nothing in the rest of the look's rooms. One that reads a pass
    not made in the room is refused there, naming both.
  - Code may hand its shader a picture the look made (`LookPass.SetPicture`), as what a simulation starts with; each picture of
    the pass is given it, those made after among them.
- **A look's bits** (`LookBits`) are the engine's: each kind is a data file (`BitKindData`), thrown by the look's code, moved once
  for each update of the look clock, and meeting the room's terrain in the engine. There is no code for a bit, in Luau or in the
  kind.
  - A bit rests where it falls onto the terrain, is gone or passes through, as its kind says, or is gone below a line. It is drawn
    lit by the room or out of its darkness, as a square, a round puff as it swells, a streak, or with a tail of whole pixels.
  - A throw may give a bit colours, a size, a life, a wait and a sway of its own (`BitThrow`), so that one kind serves every colour
    of what bits come off.
  - A throw may give a tag of the look's choosing, by which the look takes back every bit of it thrown and not gone, handed where
    each lies and its colour as it has cooled (`BitTaken`): so a death's bits become the drop it leaves.
- **A look's lights** (`LookLights`) are asked for each frame they are to shine, as a rectangle is drawn, through a pen
  (`pen:light`) or by a look of the game's own.
  - A light has a place, a colour, a strength and a reach, is round or a flat oval (`LightPictures.Flat`), and may have the room
    cast shadows in it and show in the air (`LightOptions`), each as the game's own lamps have it.
  - The nodes are the engine's: made as a frame first asks for so many, used again, written only where a value changed, switched
    off where a frame asks for fewer, and gone with the pen.
  - They are lights of the room by the one route every light takes: the world's light shows them while LIGHTING is on, each at
    the share every light is given, and the light's fields add them for the rock and the air. A pen's depth is nothing to them.
  - A look stands its lights clear of the rock, as the game's own lamps stand, by asking where light meets rock
    (`Terrain.StopsLightAtPixel`), which is not always where the terrain is solid.
  - SOFT FLASHES steadies them without the look asking: each keeps its place by the order it is asked for in a frame, and moves
    by `SteadyLight`, its peak the strongest it has been asked at. One no longer asked for fades out so, or goes out at once with
    SOFT FLASHES off. They are settled once the functions a look gives in the game's place have been called too.
- **What play tells looks.** What only play knows is told by a signal (`LookSignals`), raised where it happens with its facts as
  plain values fixed then, a record of each signal's own; or by a cue of any name (`Room.Shows`), from the game's code or a
  mod's code that plays, which the game may show of a thing, told with that thing's body and colours fixed then (`ThingFacts`).
  - Each is kept as it happens and told after the update, so nothing of play follows it. Where it is raised, the room is first
    asked whether any look of it shown now answers a signal or a cue (`Room.TellsLooks`); with none, as with no mod on, nothing is
    worked out.
  - Of a block that broke, each tile is told with the picture it was last drawn with and the kinds of the hit, known where it
    breaks (`BreakFacts`).
  - An enemy's death is told with the handle the looks know it by while it lives (`LookHost.SeenOf`), so that a look matches it
    with what it kept of it, whether it was frozen, the hit that emptied its health (`KillingHit`), and each picture it showed
    (`SeenPicture`).
  - A drop left is told with the handle it lies by and the enemy it came from, where one did, whether it left the drop as it died
    or its remains left it after. The looks keep which remains came from which enemy until they leave their drop, and only where
    they are told what happens (`LookHost.KeepRemainsOf`, `DropFacts`).
  - A record that holds such a handle is only given to a look's code, never taken from it.
- **A picture's colours, for a look,** are worked out on the computer from the picture's file as the mods laid have it, the first
  time a signal or a view asks, and kept: the most used first (`ContentLibrary.Palette`), on average, each pixel counted by how much of it
  is drawn (`ContentLibrary.AverageColour`), or pixel by pixel as the game showed it, its colours changed and mirrored as they
  were (`ContentLibrary.Shown`, for a `SeenPicture`). Nothing is read back from the graphics card.
- **One look system, two kinds of look.** The host drives a look only through its contract (`ILook`, and what else it takes part
  in: `ISteppedLook`, `IDrawnLook`, `IToldLook`), so a look whose behaviour is a mod's Luau (`LiveLook`) and one of the game's own,
  written in C# (the engine's `RealWater`), are one to it.
  - The game's own looks stay native for speed: their drawing, shaders and simulations are their own. Joining the system gives
    them who drives them (the host, on the look clock and once a frame shown), what switches them (the display's conditions,
    `IsShown`) and how they are taken over.
  - The game's weather, its rain and lightning, fog, steam and dripping water, moves once for each update of the clock and is drawn
    once a frame, as a mod's look is, on whole pixels of the game, by a chance of its own (`LookChance`). The spores, which move many
    pieces, only count the clock's updates as they step, and move once for each frame drawn by the time counted, so that each piece
    is moved once a frame however many updates it played.
  - The room's water, lava and acid throw up their own splashes where Samus and the enemies go through them, in place of the
    cartridge's splash and spray (`LiquidStir`): it watches them once for each update of the clock, and hands the liquid's shader where each
    splash began, when, how high and how fast it went along, and the shader works the rest out from the clock. A splash of
    Samus's feet is thrown as the game says they crossed the surface, and the game's own look draws it as it is asked to draw the game's
    splash (`draw_diving_splash`, `draw_lava_spray`), so that a mod's look that takes that has none beside it. Their surfaces lie flat; that they move is a mod's (`pixel_effects`).
    The water's shader is given her way under it so too (`SwimTrail`), by which it swirls behind her and lets bubbles rise.
    All this is worked out once, whoever draws the liquid, and a mod's look that draws it is told of it (`SeenLiquid`, by what the
    game gives it as an `ILiquidStirred`): the splashes and her way as the shader parts take them, where what a splash threw up lands,
    and where each body lies in the liquid now and lay as the frame before was drawn. What it is told is put together only as it asks.
    The bubbles of her breath (`BreathBubbles`) stand beside the water, over whatever draws it, so that a mod's look of the liquid
    has them too (`draw_bubbles`). The code their shaders are made of is offered to looks' shaders as parts (`LiquidParts`), so that a look that
    draws a liquid of its own, as the mod's whose surface moves, draws the rest by the one source.
  - One joins the room's looks as it comes into the room and leaves them as it goes, telling the room once each way
    (`Room.JoinLook`), whether it is a thing the room holds, a part of one, as a vent's steam or the shots in depth the player
    carries from room to room, or made in play. A room has a host even while it has no look, so that a look that comes in as the
    room itself comes onto the stage joins with nothing added to the room.
  - What a pen, a pass, a bit, a light and a view are is written once, in C#, and Luau is a thin layer over the same objects.
- **Taking the game's place.** A look takes the place of something the game draws by a function it gives, by name
  (`ILook.Gives`), never by a list in data.
  - Which looks give a function is found once, ranked, the game's own last (`LookChain`); which is called is settled each frame
    by which are shown. A mod's empty function switches the game's own look off as it switches a thing's own picture off.
  - Within it, `LookCall.Base` (`self:draw_base()`) has the next one down do its part: a lower mod's look, then the game's own, and
    under them the thing's own picture, or the game's own thing made at its place.
  - Within a `draw_` function, `LookCall.BaseDraws` (`self:base_draws()`) asks whether a look shown beneath would draw the thing in
    the game's place rather than leave it to its own picture, and draws nothing. Each is asked in turn (`LookFunction.Draws`): a
    mod's look of the function counts as drawing, and one of the game's own answers by the very condition its drawing goes by,
    written once for both (`LookFunction.Of`).
  - Extending it: a thing a look may take the place of says so by an interface named for the function (`IOnlyLook`,
    `IDrawnByLook`); a look of the game's own implements the contract and gives its functions, each with the condition of what it
    draws, and is never a setting of the host's.
- **`load_<name>`: a thing only looked at** (`IOnlyLook`) exists exactly while no look shown gives that function.
  - One the room's file places is not made with the room, which is given its place (`RoomBuilder`, `Room.OnlyLookPlace`). It enters
    in its turn among the room's things where no look of a mod's gives the function at all, and is made as the looks begin where one
    that does is not shown.
  - The look that takes it is handed what it sees of the thing that would be made there, where the thing gives that
    (`ISeenInItsPlace`: `SeenRain`, `SeenFog`, `SeenDrips`), and otherwise the place's name. The thing is made as the room's file
    says, asked and let go of, only the first time a look asks (`OnlyLookPlace.Seen`); the HUD asks the rain's place so too, for a
    look of its own.
  - One the game makes in play, as a burst of bubbles at Samus's step, is made through the same chain (`Room.LoadLook`): the function
    is handed what it is the look of, and at the bottom the game's maker runs. With no look giving the name that costs one lookup, and
    what a look would see is not made.
  - It is asked for where the game's own code makes the thing, as a shot is launched (`Projectile.OnLaunched`), and never from a call
    of Godot's (`_Ready`), which no failure passes out of: so a look's failure stops play at the failure screen.
  - The maker may make a part of what it makes through the chain again, by a name of the part's own, so that a look may take the
    part and keep the rest: the dust of each picture of a crumbling to dust (`load_crumble_dust`), or the lamps of the game's lava or
    acid, the first frame they would shine and only where the liquid is there (`load_liquid_lamps`).
  - A part kept as long as its maker stands, as the lamps are, is held (`Room.HoldLook`): settled again each frame as a room's places
    are, the game's made should the look that took it stop being shown, and let go of again, the look's function called anew, as
    it is shown again. With no look giving the name only the game's own is made, and nothing is kept.
- **`draw_<name>`: a thing play needs** (`IDrawnByLook`) is always there, and is drawn by the highest look shown that gives the
  function. One made in play joins as it comes into the room (`Room.JoinDrawn`), the name found once for each data file, or for the
  name a kind shares, and with no look giving it that costs one lookup.
  - The room's liquid, by `draw_liquid`.
  - A hazard or an object by the name of its definition's file: a steam vent, handed whether it jets and which way
    (`SteamVent`, `SeenSteamVent`), and Maridia's glass tube, handed the pictures its shards show (`SeenGlassTube`), no longer
    drawn once the room takes it out (`LookHost.LeavePlaced`).
  - An effect by the name of the data file of its timeline (`FrameTimeline.File`), handed the picture it shows (`SeenEffect`).
  - A projectile by the name of the data file of the kind of shot it was launched from (`ShotType.File`), or of its own where its
    kind gives one (`Projectile.LookFile`), as an eye door's spit does, handed which of its timelines it plays and the picture it
    shows (`SeenShot`).
  - A power bomb's blast's oval, apart from the bomb's own picture (`draw_power_bomb_blast`), handed the bomb, its fuse and each step
    of its blast (`SeenPowerBomb`): a part of the bomb made as it is launched, only where a look gives the function, and gone as the
    bomb leaves (`Room.LeaveDrawn`).
  - Samus's shinespark, apart from her own picture (`draw_shinespark`), handed the way it flies and the picture she shows
    (`SeenShinespark`): a part of hers in each room she enters, only where a look gives the function. While a look draws it her suit
    keeps its colours, her echoes are hidden, and `PlayerDoings.ShowingShinespark` is not so, so other looks give off nothing of theirs.
  - A drop by the one name all drops share (`draw_pickup`), handed what it shows and how long it has left (`SeenPickup`).
  - An enemy's remains by the name of the data file of the death they play, handed where they lie and whether the game shows the
    death crumbling to dust in their place (`SeenRemains`). Whether their pictures show is theirs alone to write: they are clear
    while a look draws them or the crumbling shows the death (`Remains.CrumbleHides`), settled within the update the enemy died in,
    before any look draws.
  - The picture of an effect, a shot or a drop a look draws is made clear (`ShowsOwnPicture`), and the game's own looks in depth pass
    over it, so that nothing of the game's is drawn under or over the look's.
- **The HUD's styles.** CLASSIC is the cartridge's strip, as the cartridge draws it. FLOATING has no strip and draws the HUD
  over the room, from copies of the strip's pictures made for that, so that what changes CLASSIC's pictures changes CLASSIC
  alone. Its figures and words, and the weapon readout's, are text (`HudDrawing.Words`), a figure rolling as text too
  (`HudDrawing.TurningWords`): each over its dark edge, which is a lettering of its own, and with its glow map, a picture, for a style
  whose HUD brings its own glow. CLASSIC's letterings are FLOATING's too, so a mod that replaces one changes both. In
  a mod's style they are written so too, and no figure is a picture. Every other style is a mod's, the VISOR HUD among them (`Mods/visor`). The messages' band (`VisorBand`) is MODERN
  BANNERS', apart from the style: on by default whatever the HUD, flat and with the display's corners dark, but as a mod's style has it (#5306, #5466). With
  REDUCED MOTION on nothing of it moves or flickers. An item's words on it are first in the Chozo's script and decode into the player's
  letters (`ChozoScript`, #5402): a caret reads the name and how it is used, a wave the description, by the band's own updates. The script is
  laid as its font lays it, so a line may be longer than its words, and the band shows it so far (`VisorBand.Revealed`). With REDUCED MOTION
  the words turn all at once, and a message that can be dismissed before all would be read is in the player's letters from the first.
  While play is held to the cartridge's (`CartridgePlay.Holds`) every style takes the same updates. What a style draws, and where, is in `hud/styles.json`, not in code.
  - Every style but CLASSIC answers play, by one working-out (`HudAnswers`, made as the style is chosen and let go of as another is). Her
    energy's figures and tanks roll to a new value (`EnergyRoll`), each new second of an escape's countdown flashes it bright. How far the
    HUD's parts move with her (`HudMotion`), her energy furthest and the map least, is worked out for a mod's style alone: FLOATING's keep still.
    It counts updates of its own, reads play and changes nothing of it, and holds still while play is held; her energy rolls on
    to nought as she dies, by her death's own updates. With REDUCED MOTION her energy shows at once, a name is whole at once, and nothing moves.
  - Where the HUD draws itself, in FLOATING, it draws what that says. Where a mod's look draws the HUD, the HUD draws her energy as it rolls,
    each turning figure with its glow, and its picture is at rest otherwise: the look is told it all (`HudFacts`: the value her energy shows,
    how bright the countdown is, how far each part has moved, the name), draws the rest, and sounds a name itself. So a look holds none of
    the working-out.
  - It names where she comes to (`HudNames`, drawn in FLOATING by `HudName`): an area as she enters it, a station as she enters its room, the
    area's name small under it, and a boss once it has shown itself. A name stands in the top strip between her energy and the map, its
    rules shortening, then on two lines, and under the strip where it still does not fit. It is hidden while a countdown has the
    top or a pause is up, and gone as she leaves the room. Its words are text resources; its lettering, sounds, places and which areas and
    bosses are named are the `names` of `hud/styles.json`.
- **A mod's style of the HUD.** The styles are an open list (`HudStyles`): the game's own by name, and each look of the HUD a mod
  gives (`LookOf.Hud`) by its file. A choice whose mod is not on is kept and FLOATING shown, as a mod's control scheme is kept and
  the game's own played by.
  - The HUD draws itself for it as for FLOATING, laid out as the look's data says, and makes the look a stage (`HudStage`) as the
    style is chosen. Its pens draw at the HUD's depths (`HudDepths`): under the HUD, over the game's covers, on the HUD and over it.
    Where a pen reads the HUD, the HUD is drawn in a picture for it in place of the display.
  - Where a pen under the HUD reads the room beneath it, all the look draws at that depth is drawn in the game's picture and not in
    the HUD's own, since Godot keeps one copy of the screen for each picture drawn into and the HUD's holds nothing of the room. So
    it goes through the player's filter and under the pause screen, as the room does.
  - The look joins the looks of whichever room is in play, so it steps and draws as theirs do, and is one look from room to room.
  - What it sees is what the HUD last showed (`HudFacts`), kept only while such a style is shown. What goes on while the HUD is not
    brought up to date, as the player's death and a pause, or belongs to the room, as its stations and its rain, is as
    it is when the look asks. The area's map is a view (`SeenMap`), which reads the game's own map and the player's
    progress as each of its functions is called, so that it follows a world laid out anew and costs nothing until then.
  - It takes the place of a part of the HUD by a function, as of a room's things: an escape's countdown (`draw_countdown`), and the
    energy's tanks (`draw_energy`), whose figures stay the HUD's.
  - Extending it: a new fact is a field of `HudFacts` the HUD fills in; a part of the HUD a look may draw itself is an `IDrawnByLook`
    of the HUD's.
- **A look's sounds** (`self:play_sound`) are heard as the sounds the game makes itself are (`SoundRequests.PlayMade`), each look on a
  channel of its own. They enter no flow of play's, so nothing of play waits on one, and TAS SYNC leaves them on.
- **A look of the screen** (`LookOf.Screen`, #5930) is shown with whatever HUD is shown, in whatever room play is in, and is no
  style of it: the HUD makes a stage for each the mods give (`HudStage`), as it does for its style's look, and lets them go as the
  mods are laid again. It draws at the HUD's depths, so what a mod's online code receives, a chat among it, lies over everything.
- **A look of the pause screen's map page** (`LookOf.PauseMap`, #5932) is drawn over the map while the page shows, on a stage in no
  room (`HudStage.ForPauseMap`), which the session draws each frame as it draws a page of words. Its code is asked to `draw_map`,
  given where the map lies (`SeenPauseMap`): the area shown, the size of a cell and where on the page the corner of any area's cell
  lies now, so a mark follows the map as it scrolls.
- **A picture's key** (`seen_picture:key`, #5929) is what a picture is and how it was shown, as text: its file, its changed colours,
  its mirroring and turn and the limb of it bent, and not its pixels. A look draws it again from the key where it is told
  (`look:picture_of`), read through its own game's assets, so a picture another player's game showed is drawn from this game's. A
  key is read once a look and kept by its text, so a limb's shape is one array each time it is drawn.
- **A look of a message** (`LookOf.Message`, #5468) is shown with each message on the band of MODERN BANNERS, whatever the HUD.
  - A room's looks find those the mods give as they are made (`LookHost.OfMessages`), and the band makes them as it is made
    (`MessageLooks`), in the picture its words are drawn in, and has them go with it. Where no mod gives one, or the message is in the
    cartridge's box, nothing is made, kept or asked.
  - The band's words are drawn by the same chain as a thing play needs (`draw_message_words`, `LookChain`), its own words, an item's
    in the Chozo's script among them, under the looks'.
    What is drawn among the words, the rule and the item's picture stay the band's, and its shader lights and types what the look drew
    as it does its own.
  - What they see (`SeenMessage`) is read from the message's band as they ask: its lines and letters as the band laid them, how far it has
    typed them, and its clock. The mode tells what shows a message how long it is held (`ShownMessage.Holds`), as it is first shown.
  - They step once for each update of the message, by the band's own clock (`ShownMessage.Step`), within the update of the mode that shows
    it: a message holds play, so the look clock stands, and what moves by that goes on standing still. So what they do is the same at
    any speed of the display.
  - They draw as the band's words are drawn, once and again only where the words change or a look asks in its step (`self:redraw()`), and
    not each frame shown.
  - The band's shader shows each line no further across than the line's own end. A look that draws a longer one says how far it reaches as
    it draws it (`self:reaches`, `MessageLooks.ReachOf`), and the band shows that line and darkens the glass so far (`VisorBand.Revealed`,
    `VisorBand.DarkUnder`) until the words are drawn again. The lines' own widths go on timing how they are typed.
  - The message sees to its own opening, hold and closing as with no look (`MessageBoxMode`): it asks the looks nothing.
- **A page of words in the HUD's style** (`HudPages`: the game over page, the warning at Ceres, the map of a saved game) is laid on a stage of its own where the
  look of the style chosen draws pages (`HudStage.ForPage`; `HudStage.DrawsPages` says whether it does, of its data and code, with nothing made), which the session has draw each frame shown. The page keeps its own
  clock and tells the look how it stands (`HudPage`). A new such page is a name of `HudPages`, and what shows it says so.
  - The map of a saved game (`VisorSaveMapMode`) is shown in place of the cartridge's (`SaveMapMode`) where the look draws pages,
    but not while play is held to the cartridge's, nor for an area with no place among the `save_map` of `hud/styles.json`. What it
    shows is one layer (`VisorSaveMap`), handed from that mode to the load and on to the arrival (`SaveMapArrival`), which holds no
    black for it and closes it onto the HUD's own map. Each of the three has a stage of its own made for it.
  - A page's lines power off together, so what goes while the rest stays, as the map's words do, the game fades itself.
- **The menus' modern look** (`game/menus/`, #5786) is shown wherever play is not held to the cartridge's (`MainMenu.Drawn`): in a movie, a
  demo and under TAS SYNC the cartridge's screens are.
  - A screen the cartridge has is two modes, the cartridge's own and the menus', which takes its place: the choice of saved game
    (`FileSelectMode`, `SavedGamesMode`) and the game over (`GameOverMode`, `ModernGameOverMode`, made on it, as it keeps its
    time). Whatever leads to one asks which it is (`MainMenu.SavesOf`, `GameOverMode.Of`). A cartridge's screen has nothing in it of the other's look.
  - Each stands on a `ModernScreen`: its scene, its page (`ModernPage`, shown a `ModernSheet`), and the buttons in the display's corner (`CornerButtons`).
    The scene and the list of the menus along the top stay from one menu to the next.
  - Over a paused game the settings are a sheet dropped over the page shown, which a button held lifts to show the room.
  - The player's filter is not drawn over any of it, nor over the start screen and its demos (`IShownUnfiltered`): it is for the game, the pause screen's own pages among it.
    The Filter page shows the one the cursor rests on: in the scene beside the rows, at the size of the game's own pixels (`ModernLiveRoom.Filter`), and
    over the whole room while the settings are lifted off it (`IShownUnfiltered.FilterTried`).
- **A game shown within a menu** (`ModernLiveRoom`, #5786) is a second session, played beside the game's own: what a setting or a mod
  does, and the room a saved game is in.
  - Its page steps it, within the update of the mode in control, and its looks are drawn with the game's own, while it is seen
    (`GameSession.Within`). So what goes wrong in it goes the way anything of the game's does: a mod's failure is told in the
    scene's place, with its mod, file and line (`SceneFailed`), and any other ends the program.
  - It has no input, is not heard and saves nothing. The player's mods are laid for it over a library of its own where any are on (`SceneLibrary`).
  - A mod gives the scene it is shown by as `preview.json`, at the top of its folder (`ModPreviewData`): a room, where the player starts, what they have and what is
    pressed, as one of the title's demos is written. It is played with that mod on, and what it needs, and no other. A mod not
    installed is shown by its clip (`ModClip`, `OfferedClips`), that scene and the files of the mod it needs in one small file,
    fetched without the mod and laid for that game alone; [Clips](../Mods/clips/README.md) says what one is. One with none is shown by its pictures.
- **Shaders before play.** Godot compiles a shader, in each of the ways it is drawn, the first time it is drawn,
  and a frame that compiled one was held up. So the game draws every shader it uses once, out of sight, before play
  (`ShaderSetup`, #4951), showing how far it has come as a bar, once the renderer is settled and before the session
  begins, outside its updates. Godot and the driver keep what they compile, so it is done again only when what was
  compiled is not what is used: when the shaders' version, Godot's version, the renderer, the graphics card or its
  driver has changed. The build works out what the shaders are: the source generator `Engine/Shared/Generators/Shaders`
  writes into `ShaderSetup` every shader the game's code holds (a string constant whose text begins `shader_type`,
  however it is put together from other constants; a static read-only interpolated string of constants; a constant
  `KeptShaders` is asked for), every 3D material its code makes with an initializer, and a hash of them all
  and of `ShaderSetup`'s own source as their version. Extending it: a shader the game uses is written from
  constants, so the build sees it; a shader put together as the game runs is one the build cannot see, and is
  written as one constant for each of its forms instead (`Recolouring`, `FieldBeam`). Only a whole shader begins
  `shader_type`: a part of one that others are put together from begins after that line, or the build takes the part
  for a shader of its own. A 3D material's settings that
  decide its shader are constants in its initializer; the build fails on one that is not. Godot's 2D material
  (`CanvasItemMaterial`) is drawn in every blend and way of lighting, so it needs nothing. A shader of a new kind
  (not 2D or 3D), or a new way of drawing (a new environment for the 3D scenes, say), is added to `ShaderSetup`'s
  scenes, which changes its version and has every player's game draw them again. A graphics driver that crashes
  drawing one takes the program with it, so before each is drawn what is known of it is kept on disk (`ShaderCrash`,
  #4970), and the next start shows it, for the player to send, and writes it to the log with what the system says of the
  end (`ShaderCrashScreen`, `LastExit`, which every start on Android logs: #4898); CONTINUE takes it away and draws the shaders again, never skips them, so that a
  report left behind can never keep a player out. What is known of a mod's shader is kept apart from the game's own, with
  the mod's folder (`ShaderCrash.OfLooks`, #5733): the screen is shown once the mods are known, whether or not the game's own
  are to be drawn again, and has a button that goes on with that mod off, as MODS cannot be reached while the mod ends every
  start. The shaders of the looks of the mods switched on (`LookShaders`) are
  made through `KeptShaders` too, read once the mods are laid, where one that does not compile is its mod's failure,
  naming the file and the line; the game's start draws them before play once the mods are known (`ShaderSetup.ForLooks`),
  again whenever they, Godot, the renderer, the card or its driver have changed.
- **A shader is made once.** Godot keeps what a card compiles of a shader with the `Shader` object, and lets go of it with
  that object: a shader made again from the same text is compiled again. So every shader of the game's is asked of
  `KeptShaders` by its text, which makes one object of each and keeps it while the program runs, and `ShaderSetup` draws
  those same objects, in scenes smoothed as the game's are. Godot's own materials have one shader for all of a kind, kept
  only while there is one of it, so `ShaderSetup` keeps one of each kind (`KeepMaterials`). A shader made anew for each
  room is compiled as the room is entered, on each visit, whatever was drawn before play, and a driver whose
  compiler cannot be called on several threads at once crashes there (#4898). Extending it: no class makes a `Shader` of
  its own; a filter's, read from a player's file, is the one exception, and goes with its filter.
- **Light in 3D.** 3D things work their own light out (`WorkedOutLight`) on every card: Godot's lit shader is never
  drawn, as the drivers of several cards crash compiling it (#4960, #5886). Extending it: a 3D look is `unshaded`, and
  shows light by working it out as `WorkedOutLight` does.
- **The light's fields.** The light on a room's rock and in its open air is not worked out by Godot's lights
  (`LightFields`, #4737, #4892): Godot works a light out again for every lit item at every pixel of the display,
  and the rock's layers and the air, each lit whole by every light, were the dearest things a room drew. The room's
  things, the rim of what is drawn in front and the air over the tiles in front are still lit by Godot. The fields
  are the same for every room and name no room, liquid or kind of light:
  - Once a frame, after everything else of the frame has run, every light is drawn as rectangles added on
    (`FieldLight`, `FieldBeam`) into pictures a quarter of the display's size each way, sized from the display and
    never from the game's own pixel, that hold more than 8 bits a colour: the light as it is for the air, and for
    the rock how much of it stands over each pixel and which way it comes from. The rock (`TerrainLight`) and the
    air (`AirLight`) read them where they are drawn, between their pixels, and work out no light of their own.
  - A light is in a field by its own bits (`RangeItemCullMask`), as Godot would have handed it to what reads the
    field, with no count capped. A light the fields cannot draw throws where it is found.
  - A field that holds no light is drawn once more, empty, and then not at all; with ENABLE LIGHTS off none holds any.
  - A light's shadows are Godot's own, read from the light (`ShadowEnabled`, `ShadowItemCullMask`, `ShadowColor`,
    `ShadowFilter`, `ShadowFilterSmooth`) and made from the same outlines Godot casts from: whatever makes an
    occluder tells its outline as numbers (`ShadowOutlines`; the terrain's `TerrainShadows`, a thing's
    `BlocksLight`), and an occluder made any other way throws as it joins the game. A light's row of shadow
    distances is made on the CPU as Godot makes its own on the GPU (`ShadowRow`), once for all its rectangles, and
    again only when the light or what casts within its reach stands elsewhere or has changed.
  - Nothing is read back from the GPU. A light adds smoothly from pixel to pixel, so the picture is close to
    Godot's and not the same: a shadow's edge is softer by the fields' pixel, and where more than 15 lights reach
    one view, Godot's picture leaves lights out and the fields do not.
- **SOFT FLASHES.** A setting of the game's, on the lighting's page and off by default (`StandardSettings.SoftFlashes`),
  which the world's light holds (`WorldLight.SoftensFlashes`): every light of the game that flashes, flickers or pulses
  moves by a fifth of its peak an update at most, and every colour by a fifth of a full channel, each channel apart
  (`SoftFlashes`), so nothing flashes from dark to full at once. A light asked each frame drawn moves once for each update
  of the look clock (`SteadyLight`), so a faster display steadies it no faster and a held game holds it: a glow that
  follows its picture's colours (`SurfaceEmission`), Kraid's eyes, Samus's body glow, the Wrecked Ship's sparks, the power
  bomb's light, a hyper shot's rainbow, the lights of what enemies spit, of the blasts, of the charge flare and of the
  pirates' eye beams, and the title's screens. A room's colour effect, the lightning's among them, nears each step's colours
  once an update as it steps (`ColourSteps.Steadies`), in place of showing them at once; its steps, their timing and their
  sounds are as they were, and nothing of play reads what it shows. With it off each light shows what it wants at once, as
  it did before the setting was, and does no more work than asking whether it is on. A look asks it as a condition of the
  display (`soft_flashes`, `DisplayConditions.SoftFlashes`), in its data or its code, as it asks REDUCED MOTION. Extending
  it: a new light that flashes is given its strength and colour through a `SteadyLight`; a new recolouring over time is a
  `ColourSteps`.

### The display

- The display is the standard screen and whatever more the window shows beside it (Project settings). Every
  screen is laid out on the standard screen: screens are drawn on `ScreenLayer`s, which follow the host's
  placing of the standard screen in the display's middle, and a backdrop that is to fill the display is a
  `ScreenCover`. A fade of the whole screen is a plain layer that covers the window.
- The camera is play's: what wakes, what leaves the view and how the view scrolls are decided by it, at the
  standard screen's size. What the display shows of the room is the `ShownView`'s, which follows the camera and
  never moves it. It shows the room about the camera's view, kept to the room and to the screens open to the
  view, aligned to their edges where it cannot be centred, and no further across than the camera could ever show
  from where the player can now get (`ViewReach`), so a wall not yet broken hides what lies behind it as it does on
  the cartridge. Nothing of a room is drawn past its edges: tiles and
  what stands in a room never lie there, and what lies behind it (`Backdrop`) and what is laid over it
  (`OverlayEffect`, as the Ceres escape's red haze) are each cut at the edges of the room's area where they are
  drawn. A room's liquid, and the look drawn in its place, is the one exception: its level fills all the display
  shows (`Room.LiquidArea`), past the room's edges too, so that lava does not stop short of a wide view (#4505). The room's area is its terrain and whatever its turning floors cover as they are turned: the Ceres shaft is
  a plane far wider than its terrain, and its haze covers all of it. Where nothing is drawn the display is black,
  the project's clear colour. Nothing is laid over the display to hide part of it:
  where something would be seen that the cartridge never showed, the fix is made where that thing is (the gunship
  of the descent to Zebes is hidden until it flies). Where the room is shown placed against the screen, it is
  placed from the `ShownView`'s corner
  (`CornerOf`), never from the camera's. What scrolls more slowly than the room (backdrops, overlays) scrolls by
  that corner too, so that where the display stands still nothing of the room moves.
- What lies beyond the camera's view is shown as it is: an enemy there that the camera has not woken takes no turn,
  as on the cartridge, but plays the timeline it shows for the look alone (`Enemy.AnimateOutOfTurn`), so it is not
  seen pinned in one picture; its own timeline stands, and nothing of play changes.

**Why, and extending it.** Play has to be the same in every window, so the window can never decide what play
sees; the display is a second view laid over the first, and only ever shows more. For anything new that is drawn
against the screen, ask which view it belongs to: if play reads it, it is the camera's; if it is only seen, it is
placed from the `ShownView` and fills the display, not the standard screen.

### Animation

- An animation whose timing matters to play is a `FrameTimeline`, stepped by its owner through a `TimelinePlayer`
  once per update. Each step names the picture to show by its path in the assets tree; `ActorVisual` shows it.
  One drawing is one picture however it is shown: a thing that faces several ways shows the one drawing turned
  (`ActorVisual.Turned`, or a timeline's `turn`), and sprites that move apart are shown together as a step's
  `pieces`, each moved by the step. The library lays the picture so shown (`ContentLibrary.Laid`) and gives it a
  name, so it is lit, glows, changes colour and is seen by a look as any picture is. A thing that turns about as it
  plays is mirrored (`ActorVisual.Mirror`), which reads no other picture.
- A step may name its `form`: what whatever draws the thing otherwise than by its picture draws for that step. The engine
  carries the name (`TimelineStep.Form`, `ActorVisual.Form`) and reads nothing of it. The game's effects in depth go by it
  (`effects/in_depth.json`, `forms`): nothing is known by a piece of its picture's or its timeline's name, so a step that
  names no form is shown as its picture, whatever the picture is called.
- Godot's `AnimationPlayer` and `SpriteFrames` are used only for motion that is purely for show, and never hold a
  direct reference to an asset file (type system, "Assets").
- Every frame of an actor shares one origin. Frames are not centred independently.
- Gameplay timing never lives in Godot's animation. Damage, spawning, sounds and death completion are not driven by
  animation-finished signals or method tracks. Gameplay picks the frame to show.
- Where colours change independently of shape (suit changes, flashes, glows), use a shader over the artwork, not a
  baked copy per colour, unless the copies cover every case.
- A meaningful blank frame keeps its identity and duration. Missing artwork is an error, never a silent blank.
- No node per tile, and no baking of every possible combination of parts.
- The engine reads every asset through what the game's definition gives (`IAssetResolver`, `GameDefinition.Assets`),
  by the asset's path, and through `ContentLibrary` only: nothing of the engine opens an asset's file itself. Plainly
  a game's assets are built into it, the files of the project's `res://assets` held in memory (`MemoryAssets`). Super
  Metroid's never ship with the exported project: they are files on the disk, which the game gives a resolver of its
  own for (`Game.DiskAssets`), in a folder named `assets` beside the exported game's executable, or on Android in the
  game's own folder of the device's storage (`DiskAssets.InstalledFolder`). A mod's files are in its folder on the
  disk wherever the game's assets are, and are laid over them by their paths. The engine
  reads a game's assets, and knows nothing of their being made. A game that has something of its own to do before it is
  prepared to be played gives a node that does it (`GameDefinition.SetupBeforePlay`), plainly none: the loop adds it, and
  goes on when it says it is done.
- Super Metroid's assets are made from a file the player supplies, and what makes them is the game's (`game/assets/`).
  Exported, and finding none installed, it has them made first, by the maker its build gives (`SuperMetroid.AssetsMaker`):
  `Game.AssetsSetup` opens a file chooser at once (`FileChooser`: the system's, or Godot's own where the system refuses) for the file they are made from, keeps it, has the maker
  make them, showing how far it has come, and then lets the game begin. It does the same, without asking, when the
  assets there were made by another version of the maker, so a new version of the game never plays on an old one's
  assets. What the setup says, on its screen and in the launcher's setup step, is the maker's words
  (`AssetsMaker.Words`, under the names `Game.SetupWords` gives, #4834): the setup shows them before there
  are any assets to read words from, so the maker gives them, in the language the player has chosen, or before they
  have, in the one whose `locale` is nearest the device's. This game's makers share those words, which the extractor
  gives in every language it makes (`--setup-words`), and how the extractor's counts are shown
  (`Game.ExtractorAssets`): its Android build makes them on the device from the ROM the player chooses
  (`Game.RomAssets`); its Windows and Linux builds have the extractor's program shipped beside them make them
  (`Game.ExtractorProgramAssets`), and carry nothing of the extractor itself. Every exported game is compiled ahead of
  time to native code (`Engine.csproj`), Android's as Godot's linux-bionic export, so the making there runs as fast as the
  device allows, and is built without the checks and tools, which run in the editor's builds alone (#4778, #4865). A picture is stored once, with every
  flip and rotation of it, in a file named by an id of what it shows, whatever names show it; the names, each with its
  file's id and the turn that makes what it shows from the file, are one file at the root (`pictures.json`), which the
  game reads whole as its first library is made and asks every picture through, reading the file turned as the name
  shows it (`Engine.Content.PictureNames`, `Engine.Content.PictureTurn`, #4749). Where the extractor is worked on (`Game/assets.ps1`), a picture drawn again
  by a name already drawn fails the making with an error naming every one (#1635, #4749): whatever shows a picture
  again names it; the games make theirs without that check, which is spared them for speed. What both ways of making them
  share, the file kept to make them from, the version made and the making, is `Game.InstalledAssets`. A game
  may have a step of its own done in place of play (`GameDefinition.StepInPlaceOfPlay`): Super Metroid, started
  with `--prepare` (and the file in `--source=`), as RecompLauncher's setup step runs it, makes its
  assets without a window, printing the launcher's lines, and ends (`Game.AssetsPreparation`, #4672); a
  maker given a file it cannot make them from says so (`Game.WrongSourceException`), and the file is not
  kept. Started with `--assets=<folder>` (after `--` from the editor or Godot's command line), the game, the editor
  build and the capture scenes read their assets from that folder in place of the project's or the installed one
  (`DiskAssets.FolderArgument`, `DiskAssets.ProjectFolder`), so assets made from another ROM, or edited, are
  tried without being copied over those; an exported game makes nothing into a folder named so, and a folder that is
  not there fails the start. Started with `--mod=<folder>` in the same way, the game is played with the mod in that folder
  for that run alone, read where it lies and never installed (`InstalledMods.PlayWith`, #5073).
- Mods (#4860) are archives of files laid out as the assets are, with a manifest (`mod.json`), installed into the
  game's own folder (`mods`, beside `assets`, `Engine.Content.InstalledMods`, `PlayerFiles.PathOfPlay`), never into
  the assets, which updates make again, each copy of the game with its own; they are
  found, installed, switched, ordered, updated and uninstalled only through the menus' Mods page
  (`Game.Menus.ModsMode`), but that an option of a mod's, of look or sound alone, is switched on a tab of the settings too where
  its manifest asks for one (`settings`): from a file, or from a GitHub repository's `Mods` folder, the project's own always among them
  and the player's added (the engine's `ModRepository` and `GitHub`, asked as the game names itself and its own
  repository in its `GameDefinition`); a mod has no versions: a repository's list of its mods names each, its files are in its `Release` folder,
  and it is offered as they are, an update where its revision in the list, which a workflow raises whenever a file of
  it changes, is later than the one installed. One
  installed whose folder or manifest is missing or wrong is kept in the list unread, with why (`InstalledMod.Unread`,
  #5113): the game starts without it and tells of it on the screen of a mod's failure, as of one that lacks what it
  needs. The
  folders of the mods switched on are laid over the assets, the first over the rest (`ContentLibrary.LayOver`): a file
  is read from the first that holds it; a data file key by key, the first to give a key giving its value, a key none
  gives the assets', and a key given as `null` null (`Engine.Json.JsonLayers`: a missing key cascades, and an
  explicit null is null). Every reader gets this through the library, with nothing of its
  own. The tree, with the folders laid over it, is flattened whole as the library is made and again as other folders
  are laid (`Engine.Content.AssetTree`, #4883): the one file every path reads, and every data file's values laid key by
  key, are worked out then and held, and nothing is looked for on the disk to know what a path reads while the game
  runs; a library reads the tree as it was when made. A data file's values are read once, into the class they are
  written as, as they are first asked for, and that one is given every reader after (`ContentLibrary.Data`); a room's
  file is read once into what makes the room, as Godot packs a scene, and every room built of it is made from that
  (`RoomBuilder`). A tree laid over anew reads them again. The session lays them before anything is read (`GameSession.LayMods`), and again whenever the mods or TAS SYNC
  change; while play is held to the game's own, what changes play is not laid: a mod's
  own files, and each of its options, are judged apart, and a part with any file the game does not name as look or sound
  alone (`GameDefinition.IsLookOrSound`) is left out. A check, a recording played and a capture play
  with no mods (`InstalledMods.None`). Music packs (`music/<piece>.pcm`, `.wav`), RetroArch shader packs
  (`filters/`), Samus's sprite sets and languages are mods, each reached that way and no other: a SpriteSomething
  sheet imported on the MODS page is made into a sprite set's mod (`SamusSpriteImport`), and a RetroArch shader
  pack's zip as it is downloaded, with no manifest, or a single shader file, into a mod of its own (`ShaderImport`,
  #4884, #4885), and an MSU-1 music pack, as a zip or a folder of numbered tracks, into one whose tracks lie under the
  pieces' names (`MusicPackImport`, #4873). A mod the
  game makes is named for what it was made of (`InstalledMods.MadeManifest`).
- A failure of a mod, as the mods are laid or in play, is a `ModFailure`: the mod, the file, the line and what is wrong. It
  is caught in `GameSession.Step`, and as the looks draw for a frame (`GameSession.DrawLooks`), which hand play to the
  game's screen for it (`ModFailureMode`, or `ModernModFailureMode` in the menus' modern look) and go on
  with nothing of the game it stopped. Every other exception still ends the program.
- A saved game holds nothing of mods. Every game is played with them as the MODS page has them, on or off, with their options
  as they are there, at the version installed; TAS SYNC sets aside what changes play in every game. A recording names the
  mods it was made with (`RecordedMod`), and is played with those alone.
- A mod's code is Luau, run by `Engine/Shared/Scripting` and linked into the game ahead of time. Only numbers, true and
  false, text and handles cross between the two, so that another language could stand behind the same boundary, and no
  exception crosses either way. Each folder laid has its own instance (`ModCode`), with no files, network, clock or
  chance but the game's. What the game offers code and asks of it is marked on the game's own classes (`ModOverridable`, `ModKind`, and the
  obsolete `ForMods` and `AsksMods`, #5944), and `Engine/Shared/Generators/Mods` writes the bindings, the stand-ins' forwarding and the documents from the
  marks. Every build writes the documents (`docs/mod-api`, #5074), of the data a mod gives as of its code, and fails on anything a
  mod reaches that has no comment, and on a data class or a list of names that is neither told of nor says why not (`[NotForMods]`). Nothing stops code that goes on without end but the player, who is told of it
  (`HungScript`).
- **A mod may reach one host, and keep a store** (#5921-#5928). Its manifest names the host, an exact hostname, with the caps
  of what it may send and be sent there (`ModCapsData`), and the bytes its store may hold (`storage`). The player is asked
  whether to allow them the first time the mod is played with and again whenever its manifest changes, as the title is first
  shown or the MODS page is left (`ModApprovalMode`), and the answer is kept on the device alone (`ModApprovals`); until it is
  allowed, its connection and its store fail as its code uses them. The game holds the connection (`ModConnection`): `wss`
  and `https` to that host on port 443 alone, its certificates checked, no redirect followed, and nothing reached until the
  host's addresses are found to be none of the device's, its network's or its link's; a message over a cap, or more in a second
  than a cap, is the mod's failure. The store (`ModStore`) is text by key, kept with the player's files and never in a save,
  and its code knows no file.
- **A mod's online code** (`Online`, `code/online/<id>.luau`) is stepped once each update after the mode has played it, in
  every mode, menus and pause among them, so that its connection lives through them (`ModsOnline`, `GameSession.Online`), but
  not while its mod waits for the player's answer to what it asks for (`ModApprovals.Waits`, #5941). It
  is told what came over its connection as it is stepped (`on_opened`, `on_message`, `on_reply`, `on_closed`), and takes the
  place of any member it has a function for, as code of a class mods override does. It and the mod's looks share text by key
  (`share`, `shared`), so a look sends what it sees through it, and draws what it received. For play together it is told what
  play did since it was last stepped, never within an update (`on_fact_recorded`, `on_enemy_hurt`), and may change play as
  another game did (#5938): the room in play (`room_in_play`), facts, equipment given, an enemy hurt, a thing told a word, a block
  broken, each named by its id, and the player moved at once to a room, at an entry point or a place (`move_player`, #5939),
  as the update ends, at rest and in the pose at rest, refused only where the room or the place is not there. A game so played
  is not one a recording plays again. Where play is held to the game's own the
  mod's code is not laid, and none of it runs; nor does any while a recording is played.
- **Every thing of the world has an id** (`WorldIds`, #5936, #5937), the same in every game played with the same mods, so that one
  game can name a thing to another: 32 bits, the low 16 the placed thing, numbered across every room in the order of the rooms'
  files' paths and in each in its file's order, parts after their thing (`RoomOutline.ThingNames`); the high 16 the instance, 0 for
  the placed thing and counted from 1 for each thing made in play from it or from what it made, rolling over, never counted
  afresh as a room is entered again. A room gives each thing its id as it joins (`Room.Join`, `Room.IdOf`, `Room.WithId`): what
  spawns it names its maker (`Room.Spawn`'s `from`), a shot is made by what launched it, a thing in another's place by that one,
  and what nothing placed made counts from the room's terrain. A block's id is its room's terrain's with its tile's place as the
  high 16 (`Room.BlockIdAt`).
- What a player would take with the game is kept with it: the saves, the mods and the options (`saves`, `mods`,
  `options.json`) lie in the game's own folder, beside `assets` (`ContentLibrary.GameFolder`), each copy of the game with
  its own, so that the folder moved or copied takes them along (#4860, #4791). Where earlier versions kept them on the
  device the game takes them in as it starts (`PlayerFiles.TakeIntoGame`): the saves and the mods in place of any there,
  the options where it has none. A value the options hold that its setting cannot be is taken away as it is read, the setting
  having its default, and the player is told before the title (`ConfigurationRoot.PassedOver`, `SettingsPassedOverMode` or `ModernSettingsPassedOverMode`, #5803). On Android, which deletes that folder as the game is uninstalled, the player may choose
  another, of their own, for all three (#5091, `ChosenFolder`, `PlayerFiles.PathOfPlay`): the game asks before
  anything of them is opened (`ChosenFolderScreen`), just before the title, once the assets are made and the shaders drawn
  (#5169), the first time it starts, when the player asks from the options, and
  when the folder chosen cannot be reached, and moves what it has into the folder picked. Where that holds the game's
  saves, mods or options already, the player says which to go on with, and the others are kept there under another name; a
  folder with another program's `saves`, `mods` or `options.json` in it is left alone and not taken. The choice is recorded in the game's own
  folder, so that a game installed again asks again and finds what is in the folder. The game uses it by its path, which
  needs Android's permission to access all files (`SharedStorage`). What is the device's alone (recordings, the tester's assists, the filters the device
  cannot draw, Godot's logs and compiled shaders) stays in Godot's user folder. Both are named in one place
  (`Engine.Core.PlayerFiles`): a new kind of the player's file is put with the saves, the mods and the options through
  `PathOfPlay` or on the device through `PathOf`, never by `user://`. Where something outside the game names a folder for all of it, the game's
  definition says so as the game starts (`GameDefinition.PlayerFilesFolder`) and all of it is kept there and nothing beside
  itself (#4971): Super Metroid answers with the data folder RecompLauncher names in `RECOMPLAUNCHER_DATA`, which the
  launcher moves, backs up and uninstalls with the game (#4669). The renderer's file is not the player's but Godot's, made from the player's RENDERER,
  which is kept with the options: Godot reads its renderer as it starts, before the game runs, from the settings beside
  the program (`override.cfg`), where the game writes the ones that choose it and leaves any others as they are
  (`Renderer.StartWith`). An Android app can write nothing beside its program: there Godot reads them from the file the
  project setting `application/config/project_settings_override.android` names, in the app's own storage.
  What the launcher needs from a release is in `Game/recomplauncher.json`, which the release puts at the top of
  the Windows zip, the Linux archives and the AppImages: how it starts the game, the ROM it asks the player for and the setup step it runs with it, and
  the settings of the options file it shows on the game's page (#4672). A setting there writes its key in the options
  file's `Settings` as text, quoted, as the game keeps every setting.

**Why, and extending it.** Presentation follows the game and never leads it: the game must play identically with
the screen off. So everything shown is derived from gameplay state at the end of an update, and nothing shown is
read back. For any new visual, ask whether removing it would change what happens. If it would, part of it is
gameplay and that part belongs in the update, with only the look left here. Use Godot's own rendering features
freely for the look; they are only off limits as a clock or as a source of gameplay facts.

## Project settings

- The game is laid out on a standard screen of 256 by 224, the project's viewport size, and is scaled up to the
  window by whole multiples only. Nothing is scaled down. The window may be any shape: it is scaled by the
  largest whole multiple at which the standard screen fits whole, so the window's short side always shows all of
  it, and each side shows as much more as the window has room for at that scale (`GameLoop.ScreenFor`): the long
  side a good deal more, the short side the few rows or columns a whole multiple leaves over. Filling the screen at the
  game's asking, it shows what a window of the size the game asks for would, at the largest whole scale the window
  filling the screen holds, the rest padded (`GameLoop.FilledFor`). A game that asks for the whole screen is fitted to
  that window, not the screen: macOS keeps the strip beside a camera notch from it, and a picture laid out for the
  screen would drop a whole scale. The window can be sized on macOS and Linux alone
  (`window/size/resizable.macos`, `.linuxbsd`), since those fill the screen by a button or key of their own only with such a
  window; FULL SCREEN then follows the window, once it has been as the game asked for half a second
  (`GameLoop.FollowWindow`).
  The standard screen
  stands in the display's middle; this game's HUD keeps to the display's top. The camera sees the standard screen's size whatever the display's, so play is the same in
  every window; the room in play shows more of itself about the camera's view (Presentation, "The display").
- Textures are unfiltered.
- Godot's physics rate is sixty per second; that tick is the game's update.
- Godot's generated `.godot/` and `android/` folders, the engine fetched for exports (`.export-engine/`), `assets/`, and
  what the game writes beside itself when run (saves, mods, options, diagnostics) are git-ignored. Everything else in
  a project's folder is committed.
- The project was created on Godot 4.7.2 (.NET build) and targets .NET 10, the newest of each when it was made. It
  uses Godot's Compatibility renderer, which is all a pixel game of flat images needs. The game may be
  drawn with another (`Engine.Core.Renderer`): the player's RENDERER chooses OpenGL, Direct3D 11 through ANGLE, Vulkan
  or Direct3D 12 on Windows, OpenGL or Vulkan on Linux, OpenGL, Vulkan Mobile or Vulkan on Android, where a graphics
  driver may draw one of them wrong (#4898), or AUTO, the machine's own, which is Vulkan on Windows with an
  AMD graphics card, whose OpenGL driver stalls as it compiles, and Godot's choice elsewhere. Vulkan and Direct3D 12 run
  Godot's Forward+ renderer, and Vulkan Mobile its Mobile one; what the game draws looks the same on each, and a look made for one is made for all: a
  colour given to a 3D material by its vertices is given as sRGB (`VertexColorIsSrgb`), as the Compatibility renderer
  takes it, where Forward+ would take it as linear and draw it paler. Godot picks its renderer as it starts, before any
  of the game runs, so the choice is written in a file of Godot's settings that it reads then, and the game started
  with another than one newly chosen starts again at once with it. One chosen in the menu, on the settings'
  Display page, is used from the next start: the page says so, and its RESTART starts the game again at once.
- The project, the C# assembly Godot loads and its root namespace are all named `Engine`. Inside that namespace Godot's own
  `Engine` and `Input` classes are written `Godot.Engine` and `Godot.Input`.
- The game to run is named by the project setting `engine/game_definition`. With none set, the program prints the
  error and exits with a failing code.

## Building and checking

- The Godot projects are built and run from the command line without opening the editor.
  `Tools/build-godot.ps1 -Project <folder>` builds one (`Game`, `Tests/Windows`, `Diagnostic/Desktop`, `MapEditor`), and
  `Tests/check.ps1` builds the checks' project, has Godot import what it holds when that has changed
  (`Tools/import-godot.ps1`), and runs its checks; they are the only way they are built or checked.
  The glitch checks' fixtures come through Git LFS, which a clone skips; the README says how to fetch them.
  `build-godot.ps1` builds nothing when the project file and every source of the Godot code and the shared code are as
  they were when the last build began: a check or a movie on unchanged code starts at once.
- Each project holds the folders it shares with the others at the top of its `res://`, by its setting
  `filesystem/resource_folders` (`"engine": "../Engine"`), which our build of Godot's editor reads (Docs/releases.md).
- The build also fails on what compiles and still cannot load in the editor (`Engine/Tools/check-editor-types.ps1`, run by
  `build-godot.ps1`): a class made in the editor (`[Tool]`) whose exported property is of a script type that is not made
  there. The editor hands such a property a placeholder it cannot take and reports an invalid cast. Such errors are for the
  build to catch, never the editor.
  A script type held by a `[Tool]` class is marked `[Tool]` as well.
- The scripts run the Godot editor that `Engine/Tools/godot-editor.ps1` finds: the installed one of the version
  `GodotSdkVersion` names in the engine's `GodotProject.props`, which is the one place it is set. Where that editor is
  not installed they stop and say so. It is the main executable, not the console launcher, which fails when its path
  contains a space.
- Checks run with `--headless`: no window opens and nothing is drawn, so running them does not use the graphics
  card.
- No code uses reflection: not to find what a type holds, to make or call by a name, to read an attribute as the game
  runs, nor through what the libraries mark as needing it, `dynamic` among them. Every project of the engine and the game,
  the file-based tools too, is built with an analyzer that fails the build where code does (`Engine.Reflection.Analyzer`,
  RRF0001); only a compiler extension, a generator or an analyzer, may. What reflection was for is written as the project is
  compiled: the list of checks (above), what a group of settings is made of (`ISettingsGroup`, which the configuration
  generator writes), and the files a program carries in itself, written into its code as it is built
  (`Shared/CarriedFiles.targets`) and not embedded and read back through its assembly.
- A check is a public, parameterless method marked `[Check]`, on a class under `Engine/Tests/Engine/` or `Tests/Game/` in the
  folder mirroring what it checks, or, for a check of one of the project's mods, under `Mods/<id>/Tests/Game/`. The
  checks generator lists every such method as the project is compiled (`FoundChecks`, `Engine.Checks.Generator`), and a
  `[Check]` that could not be called so is a compile error; the one test-runner scene runs each on a fresh instance, prints
  every failure in full and exits with a failing code if any failed. `check.ps1` followed by names runs only the checks whose class or method name
  contains one of them, and `--mod=Mods/<id>` those the mod keeps with it, which `Mods/<id>/Tests/check.ps1` asks for.
  No third-party test framework.
- `check.ps1` shares a run of every check among eight runner processes (`--shard=index/count`, `CheckShard`), one after
  another, or side by side on a machine spared the one-instance rule, and merges what they report. Each begins with nothing
  the others left, and one that is ended takes only its own checks with it.
- A check takes 10 seconds at the most (`CheckTime`), a check process holds 1 GB at the most, and a run takes 30 minutes at
  the most, its build among them; what goes past any of them is ended, and fails. A check that needs longer is testing too
  much at once: it is made several, or plays fewer cases.
- A capture of the original CPU is a sweep of every value of several parameters by every other. A check plays those of its
  cases that stand for the rest (`ChosenCases`), the same ones every time: each value of each parameter at least once, as far
  as a few seconds of play go. A case the choice passes over that turns out to matter is given a check of its own.
- What checks share is read once for a process: the assets (`ProjectContent`), and the scripts of the nodes they make
  (`KeptScripts`). A check opens a library of its own beside them, and the files it makes up are added in memory. The runner
  frees the nodes a check leaves.
- Engine checks use only the engine's own stand-in content, so they pass with `game/` and `assets/` deleted:
  `Tests/check.ps1 --engine-only` runs them in `Engine/Tests/EngineOnly`, a project that compiles the engine and its checks alone
  and references none of the game's code or value classes, so engine code that names anything of the game does not build.
  The stand-ins are with the engine's checks (`Engine/Tests/Engine/`): `StandInRoom` (terrain, collision and a mover), `StandInWorld` (a session,
  a player and one room, stepped directly), `StandInGame` (two rooms played through the loop and the engine's
  modes), and `TempAssets` (a throwaway assets folder the check writes its own files into).
- The checks' objects are not in the scene tree. The few things that work only inside it, such as playing sound,
  are put under `TestRunner.Stage` for the length of the check.
- What needs a window is not checked this way: drawing, the device input source, and the editor opening the project. How
  something is drawn is looked at in pictures the capture scene takes of the game (`Tests/Game/fx_shots.tscn`).
- A check builds the smallest scene that shows the behaviour and asserts what the player would observe. It does not
  assert internal fields, and nothing is made public for it.
- A failure anywhere prints the full error and ends the process with a failing exit code. No dialogs, in the game
  or in the checks.

**Why, and extending it.** Checks exist to confirm the thing just built does what it should, as a player would see
it, and to keep the engine provably free of the game. They are not a way to hunt for problems and not a measure of
internal shape. A new check asks one question about observable behaviour with the least content that can show it.
An engine check that needs something from `game/` to pass means either the check or the engine has a piece of
Super Metroid in it.

## Engine first

An engine part is built first, checked with stand-in content, and only then used by the game part.
If building a thing of this game shows the engine is missing something any game would want, the engine gets it
first.

Each asset format is defined, and documented beside `ContentLibrary`, with the first thing that needs it, and the
asset extractor is changed to write it in the same change. That is the one place work on the game touches the old
code: the extractor's output, and whatever small change lets the extractor read a value it needs.
The extractor reads the old code's definitions, and of the old code only what it reaches is kept; the rest is in
the repository's history. A value typed where it could have been read from the old code is
not a defect, so long as it is right. The rooms are the cartridge's, written by the extractor (#5821); what the movie
checks and the map maker need of the old room definitions is kept in
`Tests/Tools/MovieTrace/legacy-definitions.json`, as `cartridge-tables.json` beside it keeps the cartridge's tables. Of the old
code, the text checks in `Tests/Tools/GodotRooms` read the names of its sounds, music and messages, and its constants
(`check-value-kinds`).

**Why, and extending it.** Every piece of Super Metroid lands on an engine part that already works with stand-in
content, so the engine never gets shaped around one enemy's needs. Order
work by dependency, and do the general thing before the particular. If something new shows an engine part was wrong, fix
the engine part; do not work around it in the game.

## Working a slice

1. **Learn it.** From the old code and the references, write down what the slice does as the player experiences
   it: behaviours, numbers, timings, quirks.
2. **Design it.** Describe the scenes, nodes, states, colliders and resources. Check it against the manifesto's
   test and this document. If it mirrors the old code's class list or object count, redesign.
3. **Build it** from that design, not from the old code's files.
4. **Confirm it** with a focused check of what the slice does, and, where it touches play, with the recorded movies
   that reach it (Checking parity).
5. **Report** what the slice does, how it is built, each original structure that was not carried over, and each
   quirk kept and where it lives. Anything the slice still does differently from the old game is not part of a
   finished slice: each such difference gets its own ticket.

## Checking parity

The recorded movies are played through the game from their inputs (`Tests/movie.ps1`) and compared with the cartridge on
observable results, update by update ([SMV gameplay parity](smv-gameplay-parity.md)). What plays or renders one begins the
game as a movie (`SuperMetroid.PlaysMovie`), held to the cartridge's play by that and not by the player's TAS SYNC. Each must agree
to its end: they are what parity is judged by. A mismatch is investigated from the observable that differs; the fix is
in the new design, not a step back toward the original's structure.

