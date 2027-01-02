# Godot type system

The kinds of thing the project is made of: what each one is, what it owns, what it must not do, and where it goes. It
sits under [the manifesto](manifesto.md) and beside [the architecture guide](godot-architecture.md).

**Work extends this system. It does not invent beside it.**

- Section 2 decides which type a thing is. Section 11 places the kinds of thing the game has.
- The system is closed at the top: no new shared service of the engine's, no new top-level folder, no new category of
  thing.
- It is open everywhere below that. When something new is not covered by a section, extend the section by the reasoning in
  section 0 and its own note, **Why, and extending it**, and write the addition here in the same change.
- Which type a thing is depends on what it is in the game, never on where the old code filed it.

**What belongs in this document.** What no class can say about itself: which kinds there are, how to choose between
them, who owns what, what each must not do, and the orders in which things happen. How a class works, its settings, its
cues and the oddities it reproduces are in that class's own remarks, beside the code they describe, and are not told
again here. A new class of a kind listed here needs no entry.

## 0. How this system was designed

Every section below was produced by the same few moves. To extend any of them, make the same moves.

**The goal.** The project is a metroidvania engine with Super Metroid as its first game. So every decision is judged
twice: does it make Super Metroid play right, and does it leave the engine something a different game would want.

**The moves.**

1. **Take a thing apart into the independent things it is made of.** A door looked like one thing. It is a solid
   object that takes damage, and a region that leads to another room, and neither needs the other. Whenever one
   thing has two jobs that could exist apart, it is two things. The test: can you imagine either half used alone?
2. **Turn differences into settings, not types.** Blue, red, green, yellow and grey doors are one `Barrier` with
   different numbers. When several things differ only in amounts, in which kinds they accept, or in which of a few
   choices they take, they are one type with settings. A new type is for a new behaviour, never for a new value.
3. **The engine owns the rule; the game owns the names.** The engine knows that a barrier is damaged by listed hit
   kinds. It does not know what a missile is. Anything that is a list of this game's particular things (weapons,
   items, liquids, bosses, events) is a name the game supplies, and the engine's rule refers to names.
4. **The thing whose state changes owns the behaviour.** The room reports heat; the player takes the damage. The
   projectile delivers a hit; the target decides what it does. Nothing reaches into another thing to change it.
5. **Shared logic moves down.** If two things of this game do the same thing, ask first whether it belongs in the
   engine: in their base class if they are the same kind of thing, in a component if they are not.
6. **A state holds its own data.** Anything with modes is a state machine, and data that only means something in
   one state exists only in that state. If a combination of fields can describe something impossible, the design
   is wrong.
7. **Values live in files.** Behaviour and structure are in the project; every number and word is in a data file.
8. **Start from the plain version.** The engine does what a sensible new game would want. Super Metroid's oddities
   are added on top, in the game's code, through a named place the engine offers.

**When something does not fit.** In order: check whether it is really two things (move 1). Check whether it is an
existing type with a setting it lacks (move 2), and add the setting. Check whether an existing type's rule needs
one more choice, and add the choice. Only when it is a new behaviour that no listed type has does it become a new
kind, component or state, added by section 10's recipe, and placed by the question "would a different metroidvania
want this, unchanged?"

## 1. Project structure

| Layer | What it is | Rule |
| --- | --- | --- |
| `Engine/Shared/`, `Shared/` | What the game shares with the asset extractor and the map maker and needs no Godot: exact numbers (`Engine/Shared/Core/Shared/`), the classes of the engine's data files (`Engine/Shared/Core/Values/`, laid out as `engine/` is), how they are read (`Engine/Shared/Core/Json/`), and the classes of this game's own data files (`Shared/Game/Values/`, laid out as `game/` is, a project of their own that the engine does not reference). | References neither Godot nor the game's code. |
| `engine/` (`Engine/Godot`) | A metroidvania engine: the loop, collision, rooms and world logic, every game system and piece of shared logic, and the bases that say what an enemy, a player, a projectile, a pickup, an item and a room object are and do. | Contains nothing a different metroidvania would not also want. It never names Samus, an enemy, an item or a room of this game, and never references `game/`. |
| `game/` (`Game/game`) | Super Metroid, in code: the particular things, each a thin class on an engine base plus its own behaviour. | Holds only what is specific to this game, including `game/compatibility/`. |
| `assets/` | Super Metroid's art, audio, room layouts and every value, made from the player's ROM. | Never committed, never shipped. Plain files in neutral formats. |

The folders are a project's own (`res://`): `engine/` is `Engine/Godot`, and `game/` is `Game/game`.

```text
res://
  engine/
    core/          the session, the loop, the modes, progress, saves, options, renderer, the start of a game,
                   a countdown over play
    shared/        random numbers, hits, statuses, timelines, names
    collision/     CollisionWorld, Collider, Mover
    input/         the devices, the player's buttons, the control schemes, GameInput and GameAction
    audio/         AudioDirector
    content/       ContentLibrary, the assets tree, the mods, the asset formats
    mods/          what joins a mod's code to the game: the marks, the stand-ins, what is offered
    looks/         a mod's presentation: looks shown in rooms, their pens and shaders, and what a look sees
    editor/        rooms opened and saved in Godot's editor, never in an exported game
    actors/        Enemy, Projectile, Pickup, Effect, Remains
      player/      Player, its standard states, Inventory, Weapons
      movement/    the shared ways of moving
      components/  Health, StateMachine, State, TimelinePlayer, ActorVisual, Chain
    world/         Room, Terrain, Liquid, RoomEffect, Backdrop, Camera, RoomExit, RoomObject, RoomSequence, the lights
      effects/           the surroundings' looks a room places: water, fog, haze, heat, rain, drips, spores, steam
      LiquidQuake, LiquidBubbling, ChasingLiquid, TypedWords   conditions of a room that go on
      objects/<name>/    the general-purpose room object kinds
      files/             rooms built from their files
      AreaMaps           the areas' maps put together from a world laid out anew, by the names the game gives
    ui/            what screens are made of, and a map moved about behind a frame
      hud/               what a HUD is made of: its canvas and drawing, how its parts move, energy that rolls, a countdown seen,
                         and the letters and message of a band
    filters/       RetroArch shader packs read into Godot shaders, the tube's filter, and what a device cannot draw
  game/
    SuperMetroid.cs, game_definition.tres    this game's GameDefinition, the one thing the engine is pointed at
    samus/         Samus, her states, weapons, abilities, visuals
    enemies/<name>/  bosses/<name>/  objects/<name>/  rooms/<area>/  effects/
    world/         the project's own data, laid out as the assets are: definitions, equipment, the opening's own rooms
    hud/  pause/  menus/  cinematics/  escape/  settings/  assists/
    ways_to_play/  the ways to play that mods give: the world their code reads and lays out anew, and their screens
    loading/       a game loaded, and play brought up from black after it
    demos/         the title's demos, and the game as the menus play a scene of it
    messages/      the messages of play written out: the items', the stations' and the gunship's
    fonts/  icon/  the licences and archives of the fonts the project ships, and the pictures a program is known by
    data/          the names this game's code refers to
    saves/  sprites/  musicpacks/    what players import
    assets/        the making of the assets from the player's ROM, as the game starts
    compatibility/ this game's oddities that plug into the engine
```

The checks are no part of either: the engine's are in `Engine/Tests/Engine`, using only its own stand-in content, and
the game's in `Tests/Game`, each laid out as what it checks is, and neither is in an exported game.

- A folder for one thing holds that thing's scene, scripts and settings, and nothing else. Something only one thing
  uses lives in that thing's folder: its states, a projectile only it fires. Something several things use lives in
  the shared folder for its type.
- C# files are named for their one class. Scenes and resources use Godot's snake_case. Namespaces follow folders as
  far as reading well allows: the player's files are in `Engine.Actors`, and the game's enemies and bosses are all in
  `Game.Enemies`.
- **This game's names** (equipment, amounts, hit kinds, areas, bosses, story events, music, sounds, actions) are
  lists of constants in `game/data/`, one class per list. Code refers to the constant; data files, scenes and saves
  write the name itself. Every name is lower-case words joined by underscores, because a name is also a file name
  and a key in a text file. A boss's defeat is the fact `<boss>_defeated`. A sound only a data file names is named
  there and not in the list.

**Stripping the game.** Deleting `game/` and `assets/` leaves an engine that still builds and passes its own checks. The
project `Engine/Tests/EngineOnly` shows it: it holds the engine and the engine's checks and nothing of any game, and
`Tests/check.ps1 --engine-only` builds it and runs the checks in it. The game is named by one project setting (its
`GameDefinition`), not by engine code.

**Engine or game.** Is it a system or shared logic, or is it one particular thing?

- An engine base class distils what its kind of thing is and does, completely enough that a new game's version is
  a thin class on top. `Enemy` is what a metroidvania enemy is. The Waver is only what makes a Waver a Waver.
- The engine never contains a list, a count or a name of this game's content.
- The test for a single line of code: would a different metroidvania built on this engine want it, unchanged?

**The compatibility layer.** Some of this game's behaviour is odd in a way no new game would want, yet it touches
something the engine owns: how a collision edge is tested, how a sound request is refused, what number is drawn next.

- The engine does the plain, sensible thing, and where this game needs something else it offers a narrow, named place
  to supply it: an option on a call, or a small interface the `GameDefinition` answers.
- `game/compatibility/` holds this game's answers, each a small class named for what it does in the game, whose remarks
  say what it reproduces: the cartridge's random numbers, how it reads Samus's body and speed, its angles and colours,
  its view for enemies, its scroll cells and explored maps, its way with sound.
- An oddity that belongs to one enemy, item or object of this game is not compatibility; it is ordinary code in
  that thing, which is already in `game/`.
- If removing `game/compatibility/` would leave dead code in the engine, that code was in the wrong layer.

**Why, and extending it.** The layers exist so the game can be thrown away and the engine kept. When unsure which layer
something goes in, imagine the fork: the new game has a different hero, different enemies and different rooms, but it
still has a hero who runs and jumps, enemies with health, rooms joined by exits. If the new game would keep the thing
and change only its numbers and looks, it is engine. A new top-level folder is never the answer; a new subfolder under an
existing one is, when a new kind of thing appears.

## 2. Deciding what type a thing is

Ask these in order and stop at the first yes.

1. Is it the player? **`Player`** for what any player does, **`Samus`** for what only she does.
2. Is it only looked at, with no collision and no effect on play? Short-lived: **`Effect`.** Part of a room's
   background: **`Backdrop`.** Part of an actor: a child of that actor's `ActorVisual`.
3. Was it launched by something to deliver a hit, and does it live on its own afterwards? **`Projectile`.**
4. Is it collected by touching it? Temporary: **`Pickup`.** Permanent: **`Item`.**
5. Does it have health that the player's weapons reduce, and does it act on its own? **`Enemy`.**
6. Is it solid, does damage or a signal open it, and does it otherwise do nothing? **`Barrier`.**
7. Is it part of the tile grid, and is everything it does one of the block rules? **A block**, however many
   tiles it covers.
8. Is it a region with no body? Leads to another room: **`RoomExit`.** Does one thing on entry, or each time the player
   standing in it presses the action it names (a thing used by a press; a character talked to, where what it starts is a
   conversation): **`Trigger`.** A body of
   liquid: **`Liquid`.** A room-wide condition: **`RoomEffect`.** A screen whose scrolling something changes:
   **`CameraZone`.** A height the view is kept above: **`ViewFloor`.**
9. Is it a scripted sequence that belongs to one room? **`RoomSequence`.**
10. Is it a scripted sequence with no gameplay? **`Cinematic`.**
    Either may be written as a `Sequence`: steps in order (`Steps`: wait, wait until, fade, move, play a timeline to a
    cue, tell a word, sound, music, several side by side), through `ScriptedRoomSequence` or `ScriptedCinematic`. What
    a cinematic shows may be a `Stage` of named actors. A sequence that must be exact to an update of the cartridge
    keeps its own count. Two the engine has ready for any room's file: `RoomWatch` (once a condition holds, record
    facts) and `SetupPatch` (a patch of the terrain applied as the room is set up, where a condition holds).
11. Otherwise it is a placed fixture: **`RoomObject`**, of a kind section 5 gives, or a new kind named for what it
    is.

Before accepting an answer, apply move 1 of section 0: is this one thing, or two?

Deciding who owns a behaviour:

- The thing whose state changes owns the behaviour.
- If two things change, each owns its own half and one calls the other's method.
- If a thing is part of something else and cannot exist without it, it is a child node of that thing. If it can
  outlive what made it, it is its own entity.
- If the same behaviour is needed by different types, it is a component. If it is needed by variants of one type,
  it is in that type's base. If it is needed once, it is where it is used.

**Why, and extending it.** The questions are ordered from the most specific kind of thing to the most general, so
that nothing lands in the catch-all (`RoomObject`) when it is really something narrower. If a new kind of thing
keeps landing on question 11 and none of section 5's kinds fits, that is the signal for a new room object kind.

## 3. Rules for every class

**Access**

- Members are private unless another type has to call them.
- State is changed only through its owner's methods. No public setters on gameplay state, no public fields.
- Nothing is made public only so a test can read it.

**Inheritance**

- The engine's bases (`Player`, `Enemy`, `Projectile`, `RoomObject`, `Pickup`, `Effect`, `State`, `GameMode`,
  `RoomSequence`, `RoomEffect` and the few narrower ones sections 4 to 8 name) each hold everything their kind of thing
  shares.
- The game may have a shared base class of its own, where several of its things are one kind of thing and only this game
  has that kind: its Space Pirates share one. Each such base is first considered for the engine: if a different
  metroidvania would want it, it goes there.
- No base class that only shares helpers. Behaviour shared by different kinds of thing is a component.
- A variant that differs only in values is the same scene with a different data file, not a subclass and not a
  second scene.
- Taking part in a phase of the game loop is an interface, never an empty virtual method.
- A capability one thing asks of another (can be latched onto, can be stood on, can be frozen) is an interface.

**Size**

- One entity per thing the player sees as one thing. Parts are child nodes.
- A class does the job this document gives its type. A second job belongs to another listed type.

**How the engine's code spells these rules**

- **Exact places beside Godot's.** Everything placed in a room has `new PixelPosition Position`, hiding `Node2D`'s
  floating-point one. Gameplay reads and writes the exact one only; `EntityNode.Show` copies it to the node once per
  update for drawing, whole pixels plainly and with its part of a pixel in a game shown finely
  (`EntityNode.ShownFinely`, from `GameDefinition.ShowsFinely`), and `EntityNode.StartingPlace` reads where a scene
  placed the node, once, as it enters its room. Nothing else reads a node's own position.
- **Distances in files** are plain numbers of pixels, turned into `Pixels` as they are read. No arithmetic is done on
  the number.
- **What every placed thing shares** is in `EntityNode`, a set of functions the bases call, not a base class.
- **Small interfaces name capabilities:** `IRoomEntity` (enters a room and has a place), `IPlaced` (present only
  when a condition holds), `IHittable` (takes hits), `ITriggerTarget` (can be told a word), `IMoves` (a movement
  component).

**Why, and extending it.** Shallow inheritance keeps each base class an honest statement of what a kind of thing is. The
pull, when several things share behaviour, is to make a family base class; the answer is usually a component, or more in
the kind's own base if all of that kind have it. Access is tight so that the only way to change a thing is to ask it,
which is what keeps move 4 true.

## 4. Values, resources and core

### Values

| Type | What it is |
| --- | --- |
| `Pixels`; `PixelPosition`, `PixelOffset`, `PixelVelocity`; `PixelRect` | An exact distance along one axis, whole pixels and a fraction, never a float; a place, a distance and direction, a signed speed; a whole-pixel rectangle. |
| `Heading`; `Compass` | A direction in whole numbers, 65536 steps to a turn, clockwise from rightward: taken from one place toward another, turned toward another by so much, and giving the speed along it and the place on a circle or an oval. The eight ways, and the nearest of them or of four to a heading. Exact, with nothing cut short: a game matching an older machine's sines keeps those itself. |
| `Facing`, `Aim` | Left or right; where a weapon points. Used by every actor. |
| `Countdown` | A timer in updates. |
| `GameRandom` | The gameplay random generator, one per session. Cosmetics never use it. Its sequence is the game's (`IRandomSequence`). |
| `GameAction`, `GameInput`, `Pointer`, `Touch`, `Rumble` | Something the player can want, by name: an intent; what they want in one update; the pointer and the fingers in it; a rumble the player feels, which nothing in play reads. |
| `GameClock` | The count of updates played. |
| `Hit`, `HitKind`, `HitKnockback` | One hit being delivered; a named kind of damage; how a hit pushes back the enemy it hurts, which is moved by its own body for those updates. A blow may also stop play for a few updates from the next (`Room.StopBriefly`): what acts is held and goes on from where it was. No hit of Super Metroid's pushes or stops. |
| `Condition` | A yes-or-no question about the game's state, held as data. |
| `RoomEntry` | How the player arrives in a room. |

**Hits carry several kinds.** A hit carries every kind that is true of it, general and particular together: a charged
beam that is ice, wave and plasma carries beam, plasma, ice, wave and charged. What is hit holds a list of reactions, each
for a set of kinds. The reaction that applies is the one whose kinds the hit all carries and that names the most of them.

**Conditions are data.** Nothing writes its own check of the game's state. Whether a barrier is sealed, whether a
placed thing is present, which settings a room uses, whether a trigger fires: each holds a `Condition`.

### Resources

Definitions, which hold values and never change while the game is played: `EnemyValues` and the other values classes,
`DropTable`, `WeaponStats`, `ProjectileTrail`, `ItemType`, `PickupType`, `BlockType`, `LiquidType`, `Area`, `FrameTimeline`, `DemoRecording`,
`LetterFont`, `GameText`, and the `GameDefinition`, the one thing the engine is pointed at.

**Drops follow need.** A `DropTable` is rolled with `GameRandom`. A pickup the player has no use for is not offered, and
its chance goes to the others as the table states; a table may favour a pickup while an amount is low. Both are rules of
the engine's drop table, with their numbers in the game's data.

### Core

| Type | Owns | Does not |
| --- | --- | --- |
| `GameSession` | `Progress`, `GameRandom`, `GameClock`, `SoundRequests`, the current `Room`, the player, `Camera`, `ShownView`, the world's index and layout, and the game's session services. Builds everything a play session needs and hands each object what it depends on. | Hold gameplay rules, or name anything of a particular game. |
| `GameLoop` | The fixed order of phases, and which of them run this update. | Know what any participant does inside its call. |
| `GamePicture`, `PictureFilter` (base) | The picture a session is drawn into, and what the window shows of it: through its filter, with a picture the filter leaves alone shown over that. | Know what a filter draws. |
| `Renderer` | The rendering method and driver a game runs on. | Know which renderer a game chooses, or why. |
| `GameMode` (base) | One top-level state of the game, and its screen. | Reach into another mode's state. |
| `Progress` | Every remembered fact, by name, the map explored, and play time. | Decide consequences. |
| `SaveFile` | The save slots. | Exist as live state during play. |
| `Options` | The bindings, and the player's configuration as it is kept, one shared by every saved game. | Change during an update. Know any setting's meaning. |
| `IConfiguration`, `ConfigurationRoot`, `ConfigurationBinder`, `ISettingsGroup` | The player's configuration: values by their keys, and the groups of them the settings' generated code reads and writes, each of which says what it is made of. | Know any setting's meaning, or hold a value read by name for the game to go by. |
| `SoundRequests`, `ISoundFlow` | Where gameplay asks to hear something; the game's way of deciding what is let in and when it starts. | Play anything, or depend on a sound device. |
| `ISessionService` | What a session-long service of a game's is: begun again with the session, stepped once for each update of play, and able to ask to take play over. | Belong to a room. |
| `ITakes<T>` | What depends on a session's service says so by, once for each service, and is handed it as it is made (`GameSession.Hand`, `SessionServices`). | Ask the session for a service. |
| `IRoomPlay`, `PlayTerms` | What plays a room and has a part in its update; what may follow from one update of play. | Step the room's own things. |

This game's session services are listed in `SuperMetroid.AddServices`, `Escape` (the countdown) and `ElevatorJourney`
(a ride that outlasts its room) among them. One is a service only because what it holds outlasts a room. The achievements
RecompLauncher keeps (`AchievementTracker`, #5971) are one of what is shown around play (`AddServicesAroundPlay`): they read
the game after each update and change nothing of it, hear what Samus does as one who follows her (`ISamusFollower`), and ask
an enemy what it keeps of itself through an interface named for it.

**The world's layout.** How the world of one game is put together is one value, `WorldLayout`: where each exit leads, what
item lies at each place, and where each room lies on the maps. It is a fixed fact of a game, kept with its save, and never
changes while it is played. The rooms are its template: `WorldIndex` reads them once and gives the authored world,
or makes any other, refusing one that leaves out or adds an exit, a place or a room. Play asks the layout, never the
scene. A way to play of a mod's may lay a new file's world out, once, as the file is begun (`ModeLayout`): the project's
Randomizer mod does. All play needs of a world laid out anew is
in its layout: what stands at its exits (`ExitHead`), where a player arriving through one is held across their screen
(`ArrivalClamp`), its game's objectives (`LayoutObjective`), and what the game adds of its own by name (`WorldLayout.Added`,
as Super Metroid adds a relaid world's escape, `LaidEscape`), which the engine keeps and saves and never reads; play never
asks what made it.

A game may have its rooms joined by where they lie (`GameDefinition.JoinsRoomsByPlace`, `WorldEdges`): the index makes an
exit along each stretch of a room's edge that another room of its area lies against on the maps' cells (`JoinedEdge`), so
that no room's file names a neighbour, and whoever passes through one arrives at the same place along the edge
(`RoomEntry.Through`). They are exits like any other, and play still asks the layout where each leads. Super Metroid's
rooms are joined by the exits their files place.

**The modes.** The engine has `PlayingMode` (owns the room being played and steps it), `MessageBoxMode`, `ConversationMode`
(what a character says, laid over play: asked for of the session as a message is, and given control once the update that
asked has been played; where a part ends in answers the player chooses one, and a part may tell the game a word, to which
the game may answer with the mode that follows the conversation, as its shop's screen, `GameDefinition.ConversationTold`) and `Cinematic` (base), and the plain mode for each thing play hands over to: `RoomPassageMode` (a cut to the room an exit leads to; a game may make a `FadePassageMode` or a `ScrollPassageMode` in its place),
`PausedMode` (play held until the pause is pressed again) and `LoadingMode` (play taken up from what is saved, the plain
death). Every other mode is the game's. What play hands over to is the mode the `GameDefinition` makes: for a passage
between rooms, a pause, a death; the plain one, unless the game makes its own.

- **Laid over, or replacing.** A mode says which mode it is laid over (`Keeps`). That mode stays on screen, is not
  stepped, and is told when control comes back (`Resume`). Any other hand-over ends the mode that finished, and
  everything it was laid over. The player lasts the session.
- **Play beneath another mode.** A mode laid over play that lets play go on beneath it plays it by
  `PlayingMode.PlayBeneath`, one whole update at a time, on the terms it gives (`PlayTerms`).
- **One thing follows from an update.** Where more than one thing would take play elsewhere on the same update, the
  order is: a save from having no energy; a session service's mode; a message; an exit entered; the pause. A player with
  no energy does not begin to die on an update that is going elsewhere: they are asked again on a later one, and the
  update that withheld it does not count toward the play time.
- **Asking, not reaching.** A room object does not start a mode. It asks the session: `RequestMessage`,
  `RequestQuestion`, `RequestSave`, `RequestPause`. The mode in control takes the request and acts on it. A notice
  (`RequestNotice`, `DismissNotice`) is no mode: play shows it over itself and goes on, and takes it away as anything
  else takes control.
- **Energy gone.** A hit that takes the last of the player's energy is a hit like any other. What follows from having
  none is settled once in each update, by the room, when its sequences have played: the player is saved if what they are
  saves them, and otherwise begins to die.
- **A message stops the update.** One asked for by the time the room's objects have played is shown there, and the rest
  of that update is played, with the input it began with, once the message hands back.
- **Where a game plugs in** is always the `GameDefinition`. A game must say only where it starts (its first mode, and
  the mode a new game begins in). Every other question has the engine's plain answer behind it, the one a new game would
  want (move 8), which lies in the engine beside the interface it answers (`ImmediateSoundFlow`, `RoomScrollCells`,
  `PlainRandomSequence`, `PlainSpeedReadings`, `PlainBodyReadings`); a game overrides the ones its own answer differs
  from, as Super Metroid overrides every one with the cartridge's.

**What is remembered.** A room forgets everything when it is left: enemies return, blocks regrow, barriers close. The only
things that survive are facts in `Progress`.

- Anything that must survive has a setting, "remembered as", holding a name, given where the thing is placed. It is
  unique across the whole game, and the game does not start if a name is shared or a thing that must be remembered has
  none.
- A thing asks `Progress` about its own name when its room is set up and sets itself up accordingly. Nothing else
  restores it.

**Why, and extending it.** These are the things with no body. `HitKind`, `Condition` and "remembered as" exist for the same
reason: each replaces a pile of special-case code with one piece of data that many types read. A hit that needs a new
consequence is a new reaction. A new question about the game's state is a new `Condition` choice. If you find yourself
writing `if` over the game's state inside a barrier, a room or a trigger, the condition is missing a choice; add it there,
not in the caller.

## 5. World

### Room

One per room of the game, built from its file by `RoomBuilder`.

- **Owns:** its `Terrain`, its placed enemies and room objects, its exits, zones and triggers, its `Liquid`,
  `RoomEffect`s, `Backdrop` and `RoomSequence` if any, its music, its place on the map, its `CollisionWorld`, and the
  lists of live enemies, projectiles, pickups and effects.
- **Manages:** setting itself up when entered, placing the player from the `RoomEntry`, admitting and removing live
  things, deciding which enemies take a turn, marking the map, starting an earthquake when asked, and tearing itself down
  when left.
- **Steps, in this order** (`Room.Step`, `Room.Finish`):
  1. The opening: the liquid moves; sequences and projectiles with a part in it (`IOpeningStep`); the session services
     that open an update (`IUpdateOpener`).
  2. The room's effects that step as the update opens (`IStepsAsUpdateOpens`), and the liquid's pictures.
  3. The first part of the player's update: the input is read and weapons fire.
  4. The player's own shots.
  5. The enemies, and as their pass ends the effects left to be seen.
  6. The rest of the player's update: they move, and the change of state takes effect.
  7. Triggers and exits.
  8. Every other projectile, pickups and remains.
  9. Room objects, the terrain and the backdrops. A message asked for by now is shown here, and the rest waits for it.
  10. The enemies' shots tried against the player, then the player's shots against the enemies'.
  11. What a projectile and then an enemy has left for the end (`IClosingStep`).
  12. The sequences that play before the view (`IPlaysBeforeView`); the view follows the player; the session's services; the other sequences.
  13. The settling of a player with no energy, the effects that step as the update ends (`IStepsAsUpdateEnds`), the shaking among them, and what leaves and arrives.
- **Draws at set depths** (`RoomDepth`). A thing has the depth of the room's things unless it takes another of those
  listed there; no thing picks a depth of its own outside them.
- **Does not:** contain any enemy's or object's behaviour, or carry state to the next room.

**What is held still** while the rest runs is said in groups (`Stopped`): the player, the enemies, the player's shots, what
the enemies launch and leave, and the room's objects, animations, colours and surroundings. The player's state and the
room's sequences say what they hold; something told a word that can act only in a held group's turn waits for it.

**One room, several versions.** A room can differ by what has happened. It is still one room, with one file.

- Anything placed in a room may have a "present when" `Condition`. When the room is set up, a thing whose condition
  is false is not there.
- The room's own settings are an ordered list of versions (`RoomVersion`), each with a `Condition`; the first whose
  condition is true is used, and the last has none.

**Layers of a room.** What changes together while the room is played is a layer (`RoomLayer`): things placed with its
name, and patches of the terrain, switched as one. A layer begins on where its condition holds as the room is set up, is
switched by a word told to the room, and may be asked of by a `Condition`. Its things are those that live in a room, an
enemy, a room object or a pickup, and they join after everything else in it. A version differs by what has happened
before the room is entered; a layer differs while it is played.

**Dark and light.** A room is dark to play where its version or a layer that is on says so (`Room.IsDark`). What gives
light says the box it lights (`IGivesLight`): the player, a projectile and a room object do by their values. Play asks
the room whether a place is lit (`Room.IsLit`), as an enemy that does not see in the dark asks of the player
(`Enemy.SeesPlayer`); what is drawn of the dark (`DarkCover`) reads the same dark and the same lights, and nothing of
play reads it back.

**A room's place on the map.** The room turns the player's position into a cell; `Progress` records it; `MapView` draws
it. Markers the player places on a map are facts of `Progress` too, one to a cell, kept with the saved game. This game reads every map through `AreaMaps`, which draws a world laid out anew from the pieces of its rooms.

### Terrain and blocks

- `Terrain` is the room's tile grid. It owns every tile's collision kind, the live state of every block, and the
  drawing of its tiles. Nothing else holds tile data. The layout is an asset; a room scene never stores its tiles.
- A plain tile is data: empty, solid, or a slope with a height per pixel column.
- A **block** is a reactive piece of terrain, placed as one unit with a `BlockType`. It is not a node.
- A `BlockType` is a combination of these rules and nothing else. The rules are the engine's; the hit kinds, powers
  and abilities a block type names are the game's: solid or passable; what breaks it; what follows breaking (gone, or
  regrows); what is remembered; what it is hidden until; how it looks and is heard; what it does on contact (hurts,
  carries, pulls, slows); and what may latch onto it.
- `Terrain` does not know the player, enemies or weapons by name. It is told "this rectangle touched you" or "this
  `Hit` landed here" and answers from the block's rules.

**Terrain that changes.** A layout holds named patches: a rectangle of tiles to put in place of what is there. Anything
may tell `Terrain` to apply one or take it back by name. Nothing edits tiles one at a time. A change that plays out over
some updates is a `PatchSequence`, handed to the room to play, so it outlasts what set it off.

### RoomObject (base)

A placed, interactive fixture of a room that is not an enemy. One folder per kind: `engine/world/objects/<name>/` for a
kind any game would use, `game/objects/<name>/` for one only this game has.

- **Owns:** its position, its colliders, its own state machine, its visuals, its settings. The look its visuals show
  is played by the base (`ShowLook`, `StepShownLook`), and the kind acts on the cues it reaches.
- **Does not:** act on its own as an enemy does, or change another object's or the room's state except through
  their methods.
- **Its turn:** with the room's objects, after the player and the projectiles, unless its kind or its placing says it acts
  with the enemies. What the player does to it is found before its turn, held still or not (`MeetPlayer`); what follows
  waits for the turn.

| Kind | Manages |
| --- | --- |
| `Barrier` | A solid object with health that only certain damage wears down, or that opens when told to. |
| `Item` | Granting its `ItemType` when the player touches it. |
| `Station` | Holding the player while it works, then granting or recording the result. Tells how far along it is (`IShowsWork`, which anything that works for the player a while may be). |
| `Spawner` | Producing enemies by a rule: one every so often, up to so many alive. It makes them at its own place or at one of several it chooses among (in turn, by chance, by the view), which spawners that name the same set never hold at once, and takes back one of its own that comes home. What it keeps of those it made is a `Brood`, which an enemy that lets others out holds as a part. |
| `Carrier` | Carrying the player: it takes them when stood on or asked, holds them at a place on itself, moves along a line, and lets them go or hands them to a way out. A ride that outlasts the room is kept by the session (`CarriedRide`) and finished by the carrier of its name in the room reached. |
| `Platform` | A solid that moves along a line and takes whoever stands on it along (`Riders`): set off at once, by time, by the player coming near, by being stood on or by being told; it rests at each end or stays. It has no health, and one that is hit, frozen or destroyed is an enemy, which carries the same way (`Enemy.MoveWithRider`). |
| `Hazard` | Hitting the player on contact, without being killable. |
| `Fixture` | Standing in the room and being seen: a statue, a frame, a column, one thing with a picture of its own where the cartridge drew it out of the room's tiles. It shows a timeline of its data file, shakes with the rock, and may be there only while a change to the layout is applied or until one is. Nothing of play reads it; what is solid where it stands is the layout's. |
| `BossEncounter` | Starting the boss and recording the defeat. |
| `Relay` | Turning a word it is told into what the room does about it: a patch of the terrain at once or at the terrain's own turn, the liquid sent somewhere or stilled, facts recorded, where the player is kept in the view, the room recoloured, the view's edge moved, things beside it shown, hidden or told a word if they are in the room (`RelayRule`). |
| `Creature` (base) | A harmless animal that moves by its own behaviour and cannot be hurt. |

**Barriers and exits.** What a door is made of is two separate things, and neither knows about the other. A room's file says a
door as one entry (`RoomDoor`, in `Game/game/rooms/doors`), which does nothing of itself, lays both in the room and ties them
together: the `StandardDoor`, with its caps as its parts, and the `CeresDoor`.

- A `RoomExit` is a region at the edge of a room. Play asks the session's layout where it leads, and the game for the mode
  that takes the player through. Every way out of a room is one, whether or not anything stands in front of it. This
  game's are `Door`s, with a passage of their own (`DoorTransitionMode`). One with `entered_by` is taken only at a press
  of that action by a player standing in it, as a doorway behind the room.
- A `Barrier` stands wherever something must be got through. Its settings say its health, what each kind of hit takes off,
  what condition holds it shut or open, what opens it, whether it comes back, what it is remembered as, what it tells as
  it opens, and how it looks and sounds.

**Things built from these, not types of their own.** Apply move 1 before adding a kind.

- An item held in a shell is an `Item` with a `Barrier` around it. An item hidden in the wall is an `Item` behind a block.
- A boss room's locked doors are `Barrier`s held shut by "this boss is not defeated".
- A switch is a `Barrier` with one health whose opening tells another barrier something.
- A wall that falls is a patch of the terrain.

An elevator and a door's passage are each a kind of this game's own: full parity needs them update for update, which the
general kinds cannot say.

### RoomSequence (base)

A scripted sequence belonging to one room, placed in its file. It calls the methods of the room's objects, terrain,
effects and camera at the right moments, and records a story event when it finishes. It does not hold behaviour that
belongs to an object in the room, or exist outside its room.

### Other room parts

| Type | Owns and manages | Does not |
| --- | --- | --- |
| `Liquid` | A body of liquid, of a `LiquidType`: its level, its rise and fall, and whether a point is submerged. | Apply physics or damage. |
| `RoomEffect` (base), `OverlayEffect` | A room-wide condition: its look, that it is active, and any ongoing damage it does. | Reach into the player or enemies. |
| `Backdrop`, `BandedBackdrop`, `TurningFloor` | What is drawn behind the room. | Affect play. |
| `Camera`, `IScrollCells` | The view play scrolls by, within the room and the screens closed to it; how each screen lets it in. A screen's size is the game's (`GameDefinition.ScreenSize`). The screen that decides the view's way is the one under the middle of the view's edge, unless the game's play rules say otherwise. A game whose rooms are of any size keeps the view in each room's own rectangle instead (`GameDefinition.ViewKeptInRoomsOwnEdges`). | Know why a screen changes. |
| `ShownView` | The part of the room on the display, which may be larger than the camera's view. Which enemies take turns and how far shots go are decided by it only where play is not held to the cartridge's (`GameSession.PlayView`). Whether a place or a rectangle is in view is asked of the room (`Room.IsInView`), which goes by the view the game's definition gives for it (`GameDefinition.ThingsView`), plainly the view of play. | Move the camera. |
| `ViewReach`, `HiddenArea` | What a display larger than the camera's view may show of a room: no further than the camera could show from where the player can get, and not an area the player has not reached. | Affect play. |
| `IShownRules` | What a game says of how one room is shown on a display larger than the camera's view, asked by `ShownView` as it places the display; the definition gives a room its rules (`GameDefinition.ShownRulesOf`), plainly none. Super Metroid's rooms were drawn for a smaller screen, and say theirs in `Game/game/rooms/display` (`WideDisplay`, the screens marked `ScreenClosedToDisplay`, `ScreenShownToDisplay` and `ScreenShownFromTop`, and `TilesBeside`). | Affect play, or hold a particular room's fix. |
| `CameraZone`, `ViewFloor` | One screen, told how to let the view in; a height the view is kept above. | Hold the screen's state, which is the room's. |
| `Trigger` | A region that tells something a word when the player enters or touches it, or tells nothing and is only the moment of their coming into it. One with `used_by` does so at each press of that action by a player standing in it instead, and one with `says` starts a conversation. One used by a press may name the words of a prompt shown beside it while the player is in reach (`prompt`, `Room.PromptedBy`). | Hold logic. |
| `ConditionRegion` | A region that gives the player a condition while they are in it. | Say what the condition does: the player's values do. |
| `SpokenLine`, `LineChoice` | Words a thing of the room says over play, shown above it for a time while play goes on (`Room.Say`); a choice among lines that never gives one twice running, by a chance of its own. | Take control, as a conversation does, or draw on `GameRandom`. |
| `RoomLayer` | What of a room is switched together while it is played: the condition it begins on by, its patches of the terrain, the words that switch it, and whether it darkens the room. | Hold the things placed in it, which are the room's. |
| `IGivesLight`, `DarkCover` | What lights a box of a dark room about itself; what is drawn of the dark, over all of the room on the display but what its lights reach. | Affect play: the room answers what is lit. |
| `ConversationPart`, `TaggedWords` | What a character may say, as data: lines, who says each of them, a portrait, the condition it is said under, the facts it records, the answers it ends in, the part that follows it, the item effect it does and the word it tells the game; and the tags written among words, done as the typing comes to them. | Show anything: `ConversationMode` and `TypedText` do. |
| `SpeakerSeats` | Those who speak in a conversation, pictured at places of their own by its style: each comes in from a side as they first speak, and those listening are dimmed. | Know what is said: `ConversationMode` tells it who speaks each line. |
| `CountedItem`, `ItemEffect`, `Shop` | An item held by count and used up; what an item does when used or bought, named in data (amounts expanded and added to, equipment granted, facts recorded); a shop's wares and prices, and the buying, all of the price or nothing. A currency is an amount of the inventory like any other. Super Metroid has none of the three. | Show anything, or be entered: a shop's screen and how it is come to are the game's. |
| `ICarriesGround` | A thing whose body is the room's terrain, laid where it rests, though the thing comes and goes, as this game's gunship: which terrain it is, and how far the thing is from there. Rain meets it where the thing is seen. | Move the terrain, or change where play meets it. |
| `Standing` | Where something stands among the room's things, against the player. | Say where a picture lies against the tiles. |

**Why, and extending it.** A room is a container that forgets. That one decision is why "remembered as" and "present when"
exist: one rule for surviving and one rule for being there. The room object kinds are deliberately few and general,
because most fixtures turned out to be a `Barrier`, a `Station` or a combination. A fixture needs its own kind only when it
has behaviour none of them has. When a block needs a new rule, the question is whether it is still "a tile with a rule" or
has become an object; if it needs its own state machine, it is an object.

## 6. Actors

### Player (base)

The engine's player controller: what a metroidvania's player character is, in `engine/actors/player/`. It is abstract
where a game must give its own answer.

- **Owns:** position and velocity, facing and aim, the state machine that says what the player is doing, the
  `Inventory`, the `Weapons`, health, hurt and invincibility, ongoing damage, colliders, and the `ActorVisual`.
- **Provides the standard states:** standing, running, crouching, crawling, changing posture, turning, jumping, falling,
  turning in the air, wall jumping, knocked back, held, using a station, dying. A game adds its own.
- **Standard mechanics are properties,** switched and tuned by the game, and each may name the equipment it needs. A
  game ties an item to a mechanic by naming it there, with no code.
- **What a platformer's player is given by their values,** each off where its value is not given, and all off for
  Samus: a jump's height by how long it is held (`jump_cut_speed`, which she does use), grace after walking off a floor
  (`ledge_grace_updates`), a jump pressed in the air kept for the landing (`jump_press_buffer_updates`, beside
  `jump_buffer_updates`, which keeps one still held), a dash lost as its action is let go (`dash_ends_when_let_go`), a
  dodge during which no hit lands (`DodgingState`, by `dodge_action`), and a swing (`SwingingState`, by `swing`): a blow
  through poses, each with the box it strikes in ahead of the player, striking a thing once. The plain choice of state
  asks for the swing and the dodge, so a game that chooses its player's states itself, as Super Metroid does, has
  neither unless it asks.
  A swing is asked for by a press, a tap or a hold of its action (`swings`, `SwingAsk`), may be made in the air and
  may bounce the player off what it strikes; a dodge may have a wait before the next (`dodge_wait_updates`) and a hit of
  its own on what it passes (`dodge_hit`).
- **Conditions** are what is done to the player for a while, by name (`conditions`, `PlayerConditions`): one takes
  control from them, swaps or steers their input, slows them, and names what is shown of it. A hit of a kind gives one
  for a count of updates (`hit_conditions`), and what keeps one, as a `ConditionRegion`, gives it while it lasts.
- **Amounts that drain and fill** as play goes on are rules of the player's values (`amount_rules`, `AmountRule`): by
  where the player is, what they stand in and what they can do, each with numbers equipment changes, and a hit or a
  condition when one runs out.
- **Moves that stand with equipment** are a second set of a medium's move values, used while the player has the
  ability named (`moves_with`); a move may gain and lose speed on slopes (`slope_acceleration`, `slope_top_speed`).
- **A loadout** is slots beside the inventory's switches (`loadout_slots`): equipment marked `for_slots` grants what
  it grants only while it is in a slot, and what is slotted is kept in a saved game.
- **Being moved.** Anything that moves the player against their will asks for the matching state and passes its data.
  Nothing sets flags or velocities on the player. Several things may hold the player at once (`Hold`), and what ties
  them to a place (`Tether`) stops their moves at its reach and is no state of theirs.
  - What holds, carries or pushes them asks by the player's own methods: where they are put (`BeMovedTo`, `BeMovedBy`, and
    `BeMovedAcrossUnfollowed` and `BeMovedDownUnfollowed` where the view is not to follow it), their speed taken or cut
    (`BeStopped`, `BeStoppedUpOrDown`, `BeTurnedBackUpOrDown`, `BeSlowedUpOrDownTo`, `BeSlowed`), the way they face and aim
    (`BeTurnedToFace`, `LetAimGo`), and what is taken from them or given back (`Sap`, `Drain`, `Restore`, `RestoreAll`).
  - The setters of `Position`, `Velocity` and `Facing` are public because the parts that move an entity write them
    through `ICollisionOwner` and `IMoves`, and the player's states are classes of their own. They are for the entity's
    own states and parts; another entity uses the methods.
- **Does not:** know any enemy, boss, room object or item by type, or contain anything only Samus does.

**The order of an update.** It has two parts, with the enemies between them. In the first weapons fire, from the state, the
place and the aim the last update left, and then the state is asked what the input wants of it. In the second the player
moves, as the state they are still in, and settles where that leaves them; only then does a change of state take effect,
by this rank: the state's own end; something that interrupts the player, as a knockback; what the movement itself met; what
the input asked for; what the state does unasked. The state entered first moves on the next update. `ChangeState` is for
whatever takes the player over at once.

**The body as a weapon.** A body power, while active, makes the player's own body deliver a `Hit` of a named kind to what
it touches.

**Ongoing damage** (heat, a damaging liquid) is gathered over the update and taken once, by the player, who decides what
cancels it.

**Input actions.** The engine names the actions its standard states need, and the menus' own; a game adds its own. States
read actions, never buttons.

### Samus

What only she does: her states, her weapons and equipment, her body powers, her looks, her colours, and how the cartridge
moves her, in `game/samus/`. The morph ball is the engine's crawl, shown as a ball. Equipment changes what a state does; it
does not add states. Her own children are `SamusGrapple`, `SamusXray`, `SamusVisual` (the engine's `PlayerVisual`, with her looks' names, her colours, her arm cannon's cover and her echoes; where her shots, her grapple and her flare leave her are the engine's tables of places by stance, facing and aim, `AimedPlaces`; what she is armed with is not hers but the control schemes' (`Armament` in `game/schemes/`, on the engine's `ItemInHand`: chosen round a ring, by itself or while its use is held); her suit is her armour, her warning of low energy the engine's noting of it, and the states no hit lands on her in are the engine's `IUntouchable`; the engine's plain jump off a wall and jump again in the air are a player's by their values, and she finds her walls and jumps in space her own way; the grip she struggles out of is the engine's `Grip`, counted on the game's own count, and her power bomb's blast and her bombs' throw stay hers beside the engine's `GrowingBlast` and plain throw by one's own blast, as her grapple beam, her shinespark and her X-ray scope stay hers beside its `LatchLine` and `LineSwing`, its stored dash and `LaunchedState`, and its `SightCone`), `SamusFlare` and `SamusSuitLight`. A
movement rule the cartridge has not, which a mod may switch on, is a `Decision`. What other things ask of her and could ask
of no other player goes by an interface named for the question (`IGrapples`, `ICanBeSeized`, `IDrained`), never by her
class.

**The Spacetime Beam** is this game's own design, not the cartridge's memory corruption: it works in any room.

### Enemy (base)

One scene per kind of enemy in `game/enemies/<name>/`, per boss in `game/bosses/<name>/`, and a definition for each enemy
made from it.

- **The base owns** health, reacting to a `Hit` by its `Reactions`, being hurt and flashing, statuses such as frozen,
  dying, dropping from its `DropTable`, contact damage, and being stepped by the room.
- **The concrete enemy owns** its behaviour, its position and velocity, its colliders and its visuals.
- **Does not:** read or write another enemy's state, depend on its place in any list, or reach into the player. If
  two enemies must cooperate, one owns the other as a child, or they share a link set when the room places them.
- **Which enemies take a turn** is settled once, as the update opens and before the player's input.
- **A boss is an `Enemy`.** One scene. Its parts are child nodes with their own hurtboxes. What it does to the room (the
  camera's limits, doors, lights, the alarm) is not in it: it tells the things listed on it a word, and a room object or
  the room's sequence acts on it.
  What every fight is made of is the engine's, so that a boss holds only what is its own: `Boss` (an `Enemy` with the
  fight's music and the music of its being won, asked for at the boss's own moments), its stages as states with a
  `Pause` between two, its looks as it is worn down a `HealthBands`, its parts the enemy's named parts, a tail or a body
  of segments a `Chain`, and what its death scatters `Enemy.DropScattered` over a `Scatter`. A boss says when its
  fight begins and ends (`BeginFight`, `EndFight`), and the room which boss is fought (`Room.BossFought`), for a bar of
  its health to show.
- **Colour and strength variants** are one scene with different data files.

**Solid actors.** Any actor may have a solid collider, switched on or off, which blocks the player and can be stood on. A
frozen enemy is one.

**Enemies that belong together.** Enemies of one room that are parts of one thing share a group: a name the room's
placements give them (`Enemy.Group`), or that an enemy gives what it makes. A member finds the others alive through it,
and says itself what it shares with them: its end when another is destroyed, a status given to one, one pool of
health, being ready together. A boss finds its minions by its group, not by looking through the room for their type.

**Shared movement.** Ways of moving that more than one enemy uses are components in `engine/actors/movement/`, each
moving an `IMoves` one update at a time and reporting what it met (`MoveReport`): `SurfaceCrawl` (round the outside
of what it holds to), `Hop` (arcs off a surface and back), `Patrol` (back and forth, turning at walls, ledges or
bounds), `Wave` (along, rising and falling), `Swoop` (a dive from a perch and the climb back), `Spring` (wait, spring
out, come home), `Homing` (after a place, with a top speed and a stronger brake), `Bounce`, `PathFollow` (a path set
down beforehand) and `Sortie` (out of its home, off, and home again once out of view). Their numbers are settings.
Their moves are tried the way the game gives its enemies unless one is given options of its own. An enemy whose
updates one of them gives exactly is built of it; one that differs in a stage keeps its own.

### Projectile (base)

- **Owns:** its position and velocity, its side, the `Hit` it delivers, its settings (how it meets terrain and targets,
  how it moves, when it ends and what it leaves) and its visuals.
- **Does not:** decide what its target does about the hit, or know its target's type.
- **When it hits.** The player's shot delivers its hit as it moves, but to enemies in the enemies' own turns. An enemy's
  shot is tried against the player once, when everything has moved.
- What the cartridge makes one of an enemy's shots, and that shots and the player meet as one, is a projectile here too,
  even where it looks like part of the enemy.
- **How it flies** is its settings' motion (straight, gaining speed, falling, homing, still), or a course the settings
  carry (`ProjectileCourse`): eased to a speed (`EasedCourse`), out and back (`ReturningCourse`), round a centre or its
  launcher (`OrbitingCourse`), lobbed along a curve of speeds (`LobbedCourse`). A course keeps nothing of one projectile,
  so one serves every projectile of its settings; a game writes its own by deriving. A class is for a shot that does
  more than fly.
- **Volleys.** An enemy launches a shot at a place (`Enemy.FireAt`), or several from one call: along a list of headings
  (`FireVolley`), in a fan (`FireFan`), or in a ring (`FireRing`).

### Pickup (base), Effect (base) and Remains

- A `Pickup` gives its `PickupType`'s amount when touched, and does not last.
- An `Effect` plays its timeline and is gone. It does not collide, deal damage, change anything in play, or draw on
  `GameRandom`; if it did any of those it would be a projectile or an enemy.
  What is blown apart is a set of effects thrown (`Effect.Thrown`, `Effect.ThrowAll`), each flying as a `Flight`
  says: pulled down, slowed across, spinning, and gone when its flight or its timeline is over.
- `Remains` play out an enemy's death, then leave its drop.
- **Counts.** A room may keep a count of what its enemies launch and leave (`LaunchedThings`; plainly `PlainLaunched`, a
  most the definition gives and turns in the order of making), another for its objects (`RoomObjectPlaces`), and a
  player's weapons one for each pool they share (`ShotPools`); with none free the thing is not made. An enemy may say
  its shots count for none (`Enemy.ShotsTakePlaces`), as a mod's enemies do. The engine keeps counts and nothing more:
  numbered places, what one thing leaves in a place for the next, and counts that stand apart from what is out are the
  cartridge's storage, and Super Metroid keeps them in its own keepings, which it gives the engine in place of the
  plain ones (`Game.Compatibility.CartridgeEnemySlots` through `GameDefinition.LaunchedIn`, `CartridgeShotPlaces`
  through `Player.MakeShotPools`). What reads a thing by its place asks those, never the engine.
- **A tile that continues another.** An open tile may say it continues a tile beside it (`TileDefinition.Continues`):
  what a trigger or anything else lying on the tile it continues reaches is reached from it too. It is kept because
  rooms are laid out with it: the cartridge's rooms extend a block over open cells so, and a scroll trigger standing
  in open air is reached across them.

### Components

| Component | Job |
| --- | --- |
| `Collider` | A rectangle with a role: body, hurtbox, hitbox or solid. Holds no behaviour. |
| `Mover` | Moving a body through terrain and solids, one axis at a time, or along both for what flies straight at an angle, and reporting what stopped it. |
| `Health` | Current and maximum health, and reporting when it runs out. |
| `StateMachine`, `State` (base), `Pause` | One current state; each holds its own data and names what it changes to, and is called by its class's name for a check or a mod to read. It serves an enemy, a boss or a room object as it does the player: each stage is a small class nested in the thing, its data the parameters it is made with, and a wait between two stages is a `Pause`. A stage kept as a value of an enumeration, with every stage's data as fields of the whole thing, is the older way, replaced as each thing is next worked on. |
| `TimelinePlayer` | Stepping a `FrameTimeline` once per update, and reporting the step and any cue reached. The owner acts on the cue. An enemy with parts that each move by themselves, a head, an arm and a tail, has the engine keep a player for each by the part's name (`Enemy.PlayPart`, `StepParts`, `OnPartCue`), and keeps none of its own. |
| `Cue` | A cue read once into its name and its parts (`"move:3:4"` is `move` with 3 and 4), each asked for as what it must be: a word, a whole number, a side, a distance. A cue that nothing acts on is an error wherever it is reached; only a mod's own kinds, whose cues are for code the engine cannot read, take any. |
| `VisualFade` | How solid something is on each step of a fade its owner counts, shown with `ActorVisual.ShowSolid` or `VisualGroup.ShowSolid`. |
| `Flicker` | Something flickering into being: steps of so many updates, some of which show it. Its owner steps it and shows its visual when told to. |
| `Afterimages` | The trail of its own pictures something fast leaves behind it: left at an interval, each lasting a time, by turns or growing fainter. |
| `Chain`, `ChainLink`, `IChainRule` | Links that follow or hang from one another: each link a place, the way it points, and the visual and collider of its owner's that are put there. A rule places them each update: `ChainTrail` behind a leader along the way it came, `ChainSwing` hanging and swinging from a root, `ChainSpan` between two ends, `ChainArc` along an arc. A link is a part of its owner; one that must also be something else in the room, a shot say, is the game's to keep beside it. |
| `Hold` | A hold something has on the player: taking them (at rest, or as they are), keeping them at a place on the holder, counting a struggle that breaks it, draining them at an interval, and letting go. An enemy's hold (`Enemy.NewHold`) is let go by the engine as the enemy dies, is frozen or leaves its room. Each hold says the actions that struggle against it, and the player struggles against one at a time. Being held is the player's `HeldState`; the hold is the holder's side of it. |
| `Tether` | What ties the player to an anchor: the box about it they may move in, the hit kinds that cut it, and its ending. An enemy's or a room object's (`NewTether`) ends with its owner. The mover stops the player's moves at its edge (`MoveOptions.KeptWithin`); it draws nobody back. |
| `LatchLine`, `LineSwing`, `LineRide`, `IPullable` | A line that takes hold of what may be latched; hanging and swinging from it, reeled in and paid out within limits; riding a line between two places; what a line pulls toward the player says so itself. The states that hang, reel and ride are the game's. |
| `ActorVisual` | Showing the frame gameplay selects, hurt flashes, glows and colour changes. Never advances gameplay. |
| `ColliderPoses` | Where a thing's colliders are in each of its named poses, and how each part answers a hit and a touch in it. |
| `HitAnswers` | The named answers an enemy's parts may give a hit in place of its reactions (a shell, an armoured side): rules of hit kinds, each saying the hit passes, is swallowed, is turned back or does nothing. A pose gives one to a part, a state to the whole enemy. |

**Why, and extending it.** The base classes are the engine's answer to "what is one of these?", written so a new game gets a
working player, enemy and projectile by supplying only what is its own. So the pressure is always downward: when Samus or an
enemy needs something, first ask whether any game's player or enemy would, and if so build it in the base, switched on by
the game. Game-layer states are the exception, kept for things with no general version. What must never happen is the old
shape: one actor made of several entities, state held in flags beside the state machine, or one actor reaching into
another.

## 7. Collision

- `CollisionWorld`, one per room, knows every registered `Collider` and the `Terrain`, and answers overlap questions in a
  stable order. It does not decide what an overlap means.
- `Mover` is the one way anything moves through the room. How a move is tried is an option on the call (`MoveOptions`),
  and what it met is in its result (`MoveResult`).
- **How much of its way a move tries** (`WayTried`). The plain move tries every pixel of the way and stops flush against
  the first thing it comes to. A move tried only where it ends passes what lies on the way: it is how the cartridge moves
  Samus and its enemies. Solids are tried first, then the terrain the body's leading edge would end in.
- Every move of the player's body goes through the player, who keeps what the update's moves reached, so that what is taken
  by a touch can ask (`Player.Reaches`).
- A move may be kept within a box (`MoveOptions.KeptWithin`), and says when that stopped it (`MoveResult.StoppedByTether`):
  it is how a `Tether` limits the player, by the one mover and not by a second way of moving.

**Why, and extending it.** Collision finds; owners decide. That is why there is one mover and one overlap query for
everything, with differences as options on the call. A new need is a new option whose default is the plain behaviour. The
architecture guide has the rest.

## 8. Presentation, audio, input and content

Nothing in this section affects play. A look reads gameplay state and is never read back.

**Screens** (`engine/ui/`, the particular ones in `game/`)

| Type | Job |
| --- | --- |
| `ScreenLayer`, `ScreenCover`, `ScreenFrame` | What is laid out on the standard screen wherever the display places it; a colour over the whole display; black about the standard screen. |
| `ScreenFade`, `ScreenDarkness` | Fading the whole screen; how dark the screen beneath play is. |
| `LetterFont`, `PixelText`, `TypedText` | A lettering: a font file's letters, at a size and in the colours they are shown in; words in one, drawn by text nodes; typed a character at a time. |
| `GameSession.Within` | The games shown within one's picture, each played by the screen that shows it, whose looks are drawn with that one's. |
| `ShownMessage` (base), `BoxedMessage`, `MessageBox` | What shows a message while its mode runs; the engine's own, in a box; the box. |
| `MessageNotice` | A message shown over play as a notice, in the message box's look, while play goes on. Is no mode, and takes no input. |
| `MessageLettering`, `WrittenMessage` | How a message is laid out, what its words name in braces and the glyph of the button an input is on; the words the game writes. |
| `MapView` | Drawing an `Area`'s map from what `Progress` says, the markers the player has placed among it. |
| `BossBar`, `UsePrompt` | A bar of the health of the boss being fought, its stages marked; the words and the button's picture shown beside a thing to use. A game's own `GameHud` holds and places them. |
| `GameHud` (base), `ScreenControl` | What is shown over play; a control on the screen that holds actions while touched. |
| `TouchControl` (base), `TouchButton`, `TouchPad`, `TouchStick`, `TouchLook` (base) | The controls laid over play on a touch screen: each says what its inputs are doing by the fingers on it, and keeps the finger that came onto it. The lettering of their words is the game's. |
| `TouchLayout`, `TouchOverlay`, `TouchLayoutScreen` (base) | Where the chosen touch scheme's controls stand, as the scheme lays them and the player moved them; the controls over play, read into the scheme each update; the screen they are moved and resized on. |
| `ChoiceList` | A list of lines with one marked. Does not act on a choice. |
| `MenuRows`, `RowsLook`, `CursorRows` | A page's rows, with what each is set to, more than fit scrolled through; the lettering and layout the game gives them; rows laid by where their cursors stand. They act on nothing. |
| `OptionsRow`, `OptionsPage`, `IOptionsLook`, `OptionsBook` | A row of a page of settings and what it does: steps, opens a page, takes a button, acts, reports; a page of them; the look a game draws a page in; the pages together and how the player works the one shown. The book is no screen: the screen that holds it leaves, binds and fades. |
| `OptionRows` | Makes the page of every category of settings as the attributes place the settings, the placed rows and the categories, dressed as each category says, and the row of any setting a `[Configuration]` property reads by what it is. It names no setting: every word is the game's text's, by the names it gives. |
| `ISettingsRows`, `SettingsRows`, `SettingsRowsContext`, `ISettingsMenu`, `SettingsRowClasses` | The rows of a setting that does more than its kind, or of a row that is no setting, made by the class its attribute names; what they are made with, and the menu whose book of pages they work; and the list of those classes the generator makes them by. |
| `ConfigurationAttribute`, `SettingRowsAttribute`, `ConfigurationCategoryAttribute`, `ConfigurationRowAttribute`, `ConfiguredSettings` | A setting, declared and placed by the partial property that reads it; the class that makes a setting's rows, which names the setting; the place and the dress of a category of settings; the place of a row that is no setting; and the list of them, with their places, the menus are made from. |
| `StandardSettings` | The settings every game has, as a configuration has them, and what the engine does with them. |
| `RowsCursor`, `RowsScreen` (base) | The cursor on a page's rows and how the player works it by buttons, pointer and touch; a screen that is nothing but such a page, which fades and hands over. A screen says what its rows are and what taking each does. |
| `CinematicSprite`, `WidePicture`, `GradedView` | What cinematics are made of. |

A new screen is the game's; a new part two screens share is the engine's. A screen of the cartridge's that the menus' modern look shows otherwise is two
modes, one for each, and never one that asks throughout which it is. This game's menus are in `game/menus/`, its pause
in `game/pause/`, its HUD in `game/hud/`, and what each setting is in `game/settings/`.

**Colours and light** (`engine/ui/`, `engine/world/`, `engine/actors/components/`)

- **Colours that change are changed by a shader.** A glow, a flicker, a flash or a fade is a list of colours each shown as
  another (`ColourSwap`), handed to what draws the picture (`IRecoloured`), or such steps over time (`ColourSteps`): read
  from data, or levels that go round (`ColourSteps.Round`), counted by itself or by a count of its owner's (`GoTo`). What
  shows several at once names them in a file (`Colourings`) and lays them in layers, the upper seen where two change one colour
  (`ColourLayers`); a glow is a list of those names shown in turn (`ColouringSteps`, played by `ColouringStepsPlay`). Where
  one colour of a picture has to become two, the picture has a map of regions beside it. No picture is kept again in other
  colours.
- How lit the world is, is `WorldLight`'s; what a room's light falls on and what stops it are the terrain's
  (`TerrainLight`, `TerrainShadows`, `LightFields`, `AirLight`), and a look asks the terrain too where light meets rock.
  Nothing that blocks Samus lets light out the other side, but for glass. What gives off light by its surface is a
  `SurfaceEmission`, and the light it throws a `GlowLight`.
- The lighting is the engine's, and how it suits a game's art is the game's to say, in its definition: how dark the
  world and a lit room are (`WorldDark`, `LitRoomDark`), how strongly each kind of thing glows faintly all over so it
  can be made out in the dark, or not at all (`EnemyGlow`, `LaunchedGlow`, `CreatureGlow`, `ItemGlow`), and how a
  room's rock is told (`RockToldBy`): plainly by each tile's kind, or from how the room shows its tile pictures
  (`RockByPictures`), for tiles drawn without regard to what they are, as the cartridge's are. A room's terrain may
  say outright which pictures are rock and which are not (`Rock`, `NotRock`), whatever is told of them. The engine's
  own values are none of it: no dark, no faint glow, rock by kind.
- The lighting and the effects in depth can each be switched off on their own (`Look`), and the game is whole without them.
- **A light that flashes is steadied with SOFT FLASHES.** Its strength and colour go through a `SteadyLight`, and a colour
  that changes over time through `ColourSteps`: with the setting on
  (`WorldLight.SoftensFlashes`) each moves by a fifth of its peak an update at most (`SoftFlashes`), and with it off each is
  what it wants.
- **An effect drawn in three dimensions** (`game/effects/`, in `ShotsInDepth`'s scenes) is designed from what its pictures
  mean, not from their pixels: a reimagining of the sprite, not a copy of it. Which effect a thing is given is said by the
  form the step of the timeline it shows names (`ActorVisual.Form`), and what each form is drawn as by data
  (`InDepthData.Forms`, `effects/in_depth.json`): a mod's own shot or effect is given one by naming a form on its steps.

**Audio and input**

| Type | Job | Does not |
| --- | --- | --- |
| `AudioDirector` | Playing the music and the sounds the session's `ISoundFlow` has started. | Affect gameplay by its timing. |
| `InputSampler`, `IInputSource` | Producing one `InputSample` per update, of what the player does and which controllers they have (`DevicesUsed`), from their devices or a recording. | Let anything else read devices, or say what is meant. |
| `InputMapping` | The player's buttons for each input of a control scheme: read, bound and put back. A scheme on the buttons the options have always kept says what name each input's are under. | Know what an input is for. |
| `ButtonMapping`, `ControllerSetup` | What a page of buttons works by: the button pressed, which input takes it and which give it up, the buttons no row is given, a button's name in the game's words; and the making of a layout for a controller that reports its controls wrongly. A game one of whose schemes is bound another way says how. | Draw anything, or know what an input is for. |
| `TouchScheme` (base), `ScriptedScheme`, `ScriptedTouchScheme`, `SchemeCode` (base), `InstalledSchemes` (base) | A scheme with controls of its own laid over play; a mod's scheme, its data and its code; the schemes there are to choose from, the game's own and the mods', and the one in use. | Say which schemes are a game's own, or what code is told of its player: the game's classes made from them do. |
| `SchemeRules`, `HeldAway` | Rules of control a scheme may use as it settles: standing still to aim, keeping to an aim's diagonal, and the way away from a wall held after a launch from it. | Know a game's own intents or states: the scheme that uses one names them. |
| `DeclaredIntents`, `ControlRules`, `ControlRuleCode` (base) | The intents the mods declare; the mods' rules of the controls, laid over whichever scheme is in use, and the code of one, which adds intents to what the player asks for. | Take away what is asked for, or act on the player. |
| `ControlScheme` (base), `ControlSchemes` | Settling what the player intends from a scheme's inputs, Samus's state and the player's configuration, into the commands of one `GameInput`; reading the schemes in use beside each other. | Act on Samus or the game itself: it gives commands, and they are carried out. |

**Content** (`engine/content/`)

| Type | Job | Does not |
| --- | --- | --- |
| `ContentLibrary`, `AssetTree`, `PictureNames` | Turning a path into a texture, a sound, a font, a layout or values, through the mods laid over the assets. | Know how the assets are made, read the ROM or reference the extractor. |
| `IAssetResolver`, `MemoryAssets` | Where a game's assets are: every asset's path, and what each holds. Held in memory, a folder of the project's read whole, unless the game gives its own. | Know what an asset is, or of mods, whose folders are laid over what it gives. |
| `InstalledMods` | The mods installed, their order and their options. | Lay its folders itself. |
| `DataForm`, `ModFailure` | What the files at a path are written as, for the reference of what mods reach; what went wrong in a mod, and where. | Look for what is wrong: a file is read as it is needed. |
| `OwnFiles` | The project's own data, beneath the assets. | Hold anything of the cartridge's. |
| `PlayerFiles` | Where the player's own files are kept: with the game, or on the device. | Hold the game's assets. |
| `ChosenFolder`, `ChosenFolderScreen`, `SharedStorage` | On Android, the folder of the player's own that the saves, the mods and the options are kept in, so that uninstalling the game leaves them. | Hold the assets, which stay with the game. |
| `FileChooser` | Choosing a file or a folder of the player's: the system's chooser, and Godot's own wherever the system refuses to show it (#5228). | Read what is chosen: whoever asked does. |

**Looks** (`engine/looks/`)

| Type | Job | Does not |
| --- | --- | --- |
| `LookHost`, `LiveLook`, `LookPen` | The looks of a room; one mod's look, with its code; what a look draws with at one depth. | Change anything of play, draw from play's chance, or run within an update but to load in the place of a thing being made in it. |
| `SeenRoom`, `SeenPlayer`, `SeenEnemy`, `SeenLiquid`, `SeenObject`, `SeenEffect`, `SeenShot`, `SeenPickup`, `SeenRemains`, `SeenPosition`, `SeenPicture`, `SeenMap`, `SeenRain`, `SeenFog`, `SeenDrips`, `SeenSteamVent`, `SeenCountdown`; the game's `SeenCrumbleDust`, `SeenPowerBomb`, `SeenShinespark`, `SeenGlassTube`, `SeenEnergy` | One thing of the game as a look sees it. A view is the engine's where the thing is, and else beside the thing in `game/`. | Offer anything that changes the thing, keep anything of it in play, or read a picture back from the graphics card. |
| `ILiquidStirred`, `LiquidStir`, `SwimTrail` | What goes through a room's liquid, worked out once an update: the splashes, what they throw up, the bodies at it and the player's way, for the game's own look of the liquid and for a mod's, which is told it through `SeenLiquid`. | Follow which of them draws the liquid, or change anything of play. |
| `LookLightKinds` | The kinds of the game's light that fall on what a pen or a kind of bit draws, by the names its data gives. | Light anything itself, or name one thing's light. |
| `LookShaders`, `LookPieces` | A look's shaders, made through `KeptShaders`, and the parts each may take in: the engine's, its liquids' among them (`LiquidParts`), and those a game offers through its definition (`GameDefinition.LookPieces`). | Compile anything in play that the start could draw before it. |
| `LookPicture` | A picture a look made of its own from colours its code worked out. | Be written again once made. |
| `LookSolid`, `LookTiles` | Where the room is solid, and its tiles and the picture behind it as they are drawn, for the shaders of the looks that ask, one for all of them. | Exist where no look asks, or be written but when the room's tiles change. |
| `LookPass`, `LookBits` | A picture a look's shader draws anew from its last; the bits of one kind a look has thrown. | Be read back from the graphics card; be moved by a look's code. |
| `LookLights`, `LightOptions` | The lights a look makes each frame, a mod's or the game's own; what a light has beyond its place, reach, strength and colour. | Light by a route of their own, or have a depth among the room's pictures. |
| `HudStage`, `HudFacts`, `HudPage`, `HudDepths` | Where a look of the HUD, or a page of words in its style, is shown; what the HUD shows, a record of the game's own that the engine hands the look untyped, and how such a page stands, as the look sees them; the depths its pens draw at. | Exist with one of the game's own styles, or draw the HUD: the game's HUD does. |
| `MessageLooks`, `SeenMessage`, `MessageDepths`; the game's `SeenBandMessage` | The looks of one message on a band, and how far each line they draw reaches; the message as they see it; the depth their pens draw at. | Exist where no mod gives such a look or the message is in the cartridge's box, or open, hold or close the message. |
| `LookSignals`, `LookSignal` | What play tells looks has happened, by name, told after the update. | Carry anything play follows. |
| `IOnlyLook`, `ISeenInItsPlace`, `IDrawnByLook` | A thing only looked at that a look's `load_` takes the place of, and one that hands that look what it sees of it; a thing play needs that a look's `draw_` draws. | Name what takes them over in data. |
| `ILook`, `ISteppedLook`, `IDrawnLook`, `IToldLook` | What a look is to the look system, a mod's or the game's own, and the parts of the look clock, the frame and the signals it takes part in. | Tell the host what it is written in. |
| `LookFunction`, `LookCall`, `LookChain` | A function a look gives in the place of the next one down; one call of it, with the way to the next; the givers of one function, ranked, the game's own last. | Be found more than once while a room's looks stay as they are; draw anything in being asked whether it draws. |

**Assets.** Everything of this game that can live in an external file does. They come from the player's ROM, are never
committed and never shipped. Producing them is the asset extractor's job and no part of the Godot project: a computer's
game runs the extractor's program shipped beside it, and the Android game, which alone carries the extractor, calls it in
one place (`RomAssets`). Having them made as the game starts, when they are missing or another version's, is the game's
(`game/assets/`): `AssetsMaker` is the base of what makes them, `InstalledAssets` the assets installed and the version they
are of, `AssetsSetup` the screen that asks for the ROM, and `DiskAssets` the folder they are read from, which is what
the game gives the engine to read them through (`GameDefinition.Assets`). The engine is told only that the game has something to do first
(`GameDefinition.SetupBeforePlay`).

- The line: **behaviour and structure are in the project; values are in files.** If a thing could be either, it is a value
  in a file.
- Every asset is a plain file in a common format: text, PNG, Ogg Vorbis, TrueType. No binary blobs, no engine-specific formats, no
  packed archives. Text files use names, not numbers standing for names, and are laid out to be edited by hand.
- The engine defines each format and documents it beside `ContentLibrary` (`asset-formats.md`).
- A scene or resource never holds a direct Godot reference to a file under `assets/`. It holds the file's path
  within the assets tree, on the component that shows or plays it.
- A missing, misspelt or wrong asset or value is an error naming the file and what is wrong, in the editor and in
  the game. Never a blank or a default.

**Values from files, one class for writer and reader.** A thing's values are a class of their own in the shared core. The
extractor writes the thing's data file from that class; the thing is given it by the library and holds it (`Values`). A data
file's JSON is read once, into its class, as it is first asked for, and every reader after is given that one, which none
changes (`ContentLibrary.Data`): JSON is the files' form, and nothing of the game holds it or reads it again.

- A node that holds values has one setting: the data file its values come from (`DataFile`). The values are not
  properties of the node and are not exported, so nothing from the ROM is saved into a scene.
- Every file the game reads or writes is such a class, marked `[JsonSerializable]` and `partial`, whose reading and writing
  the generator `Engine/Shared/Generators/Json` writes. No type reads its own file its own way, and no file's JSON is built by
  hand.
- Names are in snake case. Reading, a missing value is an error unless its type is nullable, and a name the class does not
  have is an error unless the class is `[JsonTolerant]`. Comments are allowed.
- A value type that is not a primitive names its own converter, as `Pixels` does. A property of any other kind of type is
  discussed before it is added.

**Why, and extending it.** The community gets Super Metroid as files they can open and change, which is why formats are
plain and named. The extractor and the game are compiled against one class for each file, so a difference between them is an
error when they are built, not when a room loads. So when adding anything with numbers or words in it, make them properties
of its values class; never add a second way of loading data, and never put a value in code.

## 9. What mods are joined by

The game's own things go through each of these, and a mod's the same way. What only a mod uses is questioned far harder than
what the game does, and has a check that plays it, as the game being played does not.

**Definition.** A data file that says what a thing is: its values, and the `scene` of the kind it is made from. A room
places it, and code makes it, by the file's path and never by a scene, so a new file is a new thing. It may be `made_from`
another, with only what differs written. The values an enemy, an item, a block or a weapon names its parts by are objects by
name, not lists, so that a mod changes or adds one.

**Placement.** What stands where in a room, each thing by name in the room's file. A thing is of a `PlacedKind` (what a room
itself is made of) or is made from a definition; everything else given is a setting of its class.

**Ability.** What a piece of equipment lets the player do, by name (`EquipmentAbilities`, `game/data/Abilities.cs`). What is
each one's is data (`equipment.json`). Code and data ask for the ability (`Inventory.Can`), never for the equipment. The one
question still asked of the equipment itself is whether it is owned or taken: what is shown on the pause screen, and what a
story waits for.

**Play rules.** The small rules of the engine's own play that a game may have another way are one record its definition
gives (`PlayRules`, `GameDefinition.PlayRules`): whether an enemy answers one shot a turn, whether a barrier takes only the
last hit, how a liquid waits and where its surface begins, how far in the view asks after a screen, and its numbers: how long a hurt enemy flashes, the clock's periods, how far the view drifts past a closed screen. Each is the plain way unless the game says otherwise, and no
mod answers them: they are the game's, where a decision is a rule a mod may change.

**Decision.** A rule of play that could go another way: a question by name, answered the plain way (`Decision.Plainly`) unless the game
answers it itself (`GameDefinition.OwnAnswers`) or data or a mod's code answers it (`Decision`, `DecisionAnswers`). What a
player does only because the cartridge's did is a decision the game answers the cartridge's way. The engine's are `PlayerDecisions`, the game's `game/data/Decisions.cs`. What asks knows
both answers. A new rule a mod switches on is a decision asked where the rule is, and never a setting passed about or a test of which mod is
on; but what the player, a state of theirs, one enemy, shot, pickup or thing of a room does another way is that thing's code to change (overridden class), and no
decision.
A rule that goes thing by thing, as what the grapple beam takes hold of, is a decision asked about each thing, with the plain answer for that
thing; a mod's code is given the thing and that answer.

**Difficulty.** A fact a file records as it begins, and what is scaled while it holds: the damage the player takes, the
damage their hits do, what a drop gives (`Difficulty`, from the game's `difficulties.json`). What a game's difficulty
does beyond scaling is the game's (`game/settings/HardModeRules.cs`).

**Moment.** A named point of the update at which something has happened (`Moment`), answered by rules of data (`MomentRule`),
a room's own or the game's, and then by each mod's own function of its name. The engine's are `RoomMoments`, the game's
`game/data/StoryMoments.cs`. What a mod does on every update is no moment: it is the function `step` of the same file of its
code, `code/events.luau`, which is given the room.

**Figure.** A number of the game so far that the words of a screen may write, by its name in braces. The common ones are
the engine's (`Figures`: the share of items found, the time played); a game adds its own (`GameDefinition.AddFigures`). A screen gives them to the words it lays (`PlacedWords.Lay`, `GameText.Fill`).

**Look.** How something is drawn, apart from what it is (#5311). A mod's is a folder of its own (`looks/<name>/`, `LookData`):
data that says what it is a look of, rooms, the HUD or a message, and the pens it draws with, shaders of the mod's, and code where it
needs any (`LiveLook`, a stand-in). The game's own effects in depth are looks of the same system, written in C#. A look is
no part of play and joins none of the parts above: it is shown after each update, sees the game through kinds that are a
look's alone (`[ModKind(ForLooks = true)]`, as `SeenRoom`), and has a chance of its own. A kind is a look's or play's, never
both, and no member of one gives or takes a thing of the other.

**Overridden class.** The player, and every enemy, boss, pickup, shot, room object and creature, is marked `[ModOverridable]`, and a mod's code
may take the place of any member of it, for each thing whose data names `code` or that is given its own where it is placed.
The build writes a class deriving from it (`Modded` and its name) that asks the code for each member and does as the class
does where the code has none, and such a thing is made as that (`ModClass`); every other is made as the class itself. So
everything the class declares is virtual but its fields, which code reads and sets, and its constructors; it has a comment, and
its types cross to code; and the build fails on what does not. A state machine among its fields is read by code as the name of
the state it is in, and is not set: what code is to read or set of a stage is a field of the thing, and what code is to do in a stage's
place is a member of the thing that the state calls. A helper that several classes share is in a class of its own,
not a static member of one of them. Of the mods that name code for one thing, the one laid over the rest gives all of it.
The player's code is named in their data file; as they are made once for a session, they are always made as the generated class,
which has nothing to ask while no code is named. A mod whose options each change them has one file of code that asks which are on (`option`).
Their states are such classes too, each with code of its own, named by the state in the same file (`"states"`): so the game makes a
state by the `Of` the build writes for its class, given the player, and never by `new`.
`ScriptedEnemy` and `ScriptedObject` are such classes with nothing of their own, for what is wholly a mod's. So are `ScriptedSequence`,
whose code its room's file names (`code_file`), `ScriptedState`, made by its `Of` for the file of code other code names
(`enter_state`), and in the game `ScriptedPage`, made by `ScriptedPageScreen.Of` with the code its data names (#5944). What such
a class keeps that code is not to read or set, and what it does that code is not to take the place of, is in a plain class it
derives from (`OnlineLink`, `ScriptedPageScreen`, `ModeJobWork`). What a way to play's code is handed that has no code of its
own, its chance, its jobs and their worker (`ModeRandom`, `ModeJob`, `ModeWorker`), is made of such classes too. A setting such a
class reads is a virtual `[Configuration]` property of its own, read through its own virtual `Configuration`.

**Code.** A class of any other kind that stands in for what a mod's code is (`[ModStandIn]`): in the game, whose menus it is part
of, `ScriptedMode`, whose `run_job` takes every value given after the function, which no member of an overridden class can take. A control scheme's code and that of a rule of the controls (`SchemeCode`, `ControlRuleCode`, and the game's class of each, which is the kind and says what code is told of the player) is given and gives tables, which it calls through code of its own. Each is a thin class on its kind's base, and holds nothing of any one mod. Code plugs into the parts above
and nowhere else: a definition names it, a room places it, a decision or a moment is answered by it.

- **What code is offered** is a member of the thing's own class marked `[ForMods]`, or, where what there is does not cross as
  it stands, a small private member beside it in `<Class>.ForMods.cs`. What it is asked for is a virtual member of the base
  marked `[AsksMods]`. An overridden class needs neither mark: `[ModName]` gives a member another name to code where its own is
  taken. The two marks and `[ModStandIn]` are obsolete (#5944), and each use of them warns (RMOD0001): what still has them is
  what an overridden class cannot be made of yet, the kinds of a look's (`ForLooks`), the room, and `ScriptedMode`. The comments of each, its summary and what it says of each thing
  given and given back, are what the makers of mods read, and the build fails where one is missing.
- Only numbers, true and false, text, places and things cross. A type that does not is not made to: the member is given
  another shape.
- `ModThings.Api` is one more with every change that code written before would not bear.

**Why, and extending it.** Each part was first a thing the game did in its own way in many places: a switch over equipment, a
list of scenes, a flag for a mod's rule. Named once and gone through by the game itself, it is kept working by the game being
played. So a want of a mod's is met first by finding which of these the game should have gone through, and having it go
through there, not by a hook beside them.

## 10. Adding something

Each recipe is everything that changes. If a recipe seems to need more, the thing is in the wrong type; go back to
section 2.

- **An enemy:** a folder under `game/enemies/`; a scene; a class deriving `Enemy`; its values class in the core; its data
  file, written by the extractor, and its definition in `game/world/enemies/`, which names the scene. One that differs from
  another only in values is a definition alone.
- **A boss:** the same under `game/bosses/`, and a `BossEncounter` placed in its room.
- **A projectile, pickup or effect:** settings on the base where they suffice; otherwise a scene and a class deriving the
  base. A shot one enemy fires is in that enemy's folder; one several fire is in `game/enemies/` itself.
- **A weapon, item, liquid, pickup or hit kind:** a data file or a name, listed in the `GameDefinition`.
- **A block:** a `BlockType` made from the block rules.
- **A fixture:** existing room object kinds placed together, with settings. A new kind only by section 5's note.
- **A room:** a file under the assets' `rooms/<area>/`, which the extractor writes from the cartridge, and a `RoomSequence` in `game/rooms/<area>/` if
  it has one of its own, listed in `RoomKinds`.
- **A piece of equipment:** its abilities in `game/world/equipment.json`; a new ability is a constant in `Abilities` and is
  asked for where it acts.
- **A rule that may go another way:** a `Decision`, asked where the rule is.
- **A data file of a new kind:** its class in the core, and a line in `DataForms` naming the class, or `[NotForMods]` with the reason.
- **A way to play with the controls:** a class deriving `ControlScheme` in `game/schemes/`, or a mod's `controls/<name>.json` and
  its code. What the player can newly ask for is an intent in `game/data/Actions.cs`, and what only the settling says a command in
  `game/data/Commands.cs`; how a scheme's inputs are read is a rule (`SchemeRule`), and neither. The scheme
  settles and Samus carries out.
- **A Samus state:** a class deriving `PlayerState` in `game/samus/`.
- **A mechanic any game would want:** in the engine first, as a property, state, setting or component of the type
  it belongs to, switched on by the game.
- **A capability one thing asks of another:** an interface beside the type that asks.
- **A compatibility answer:** a small class in `game/compatibility/`, supplying a place the engine offers. If the engine
  offers no such place, add the narrowest one first.
- **A kind of thing this document does not list:** the above, and its entry here, in the same change.

## 11. Where things go that are easy to misplace

Most things are what they look like: a Waver is an `Enemy`, a save station a `Station`. These are the ones that are not, or
that could have gone two ways.

| Thing | What it is | Why |
| --- | --- | --- |
| The husks of Tourian (`Corpse`, `DeadSidehopper`, `DeadTorizo`) | Enemies | Shots and bombs set them crumbling. |
| The face blocks; the Chozo statues that come to life; the Tripper and the suspensor platform; the shutters | Enemies | Each is hit, frozen or acts on its own, so none of them is the engine's `Platform`, which nothing hits: this game has no platform that is not an enemy. |
| Mother Brain's glass and turrets; Draygon's wall cannons; the eye of an eye door | Enemies | Shots are counted against them. The eye door's cap is a `Barrier` held shut until the eye is gone. |
| Botwoon's segments; a Nuclear Waffle's links; a Kago's bugs; the tubes of Mother Brain's room | Projectiles of their owner's | The cartridge meets them as an enemy's shots. |
| A Squeept's flame | A `RoomObject` that acts with the enemies | It takes its own turn, and is never frozen. |
| The pipe bugs | Enemies that go back into their pipes | Only Rinkas come from a `Spawner`. |
| The plants that seize Samus (`SamusEaters`) | Blocks, played by a room sequence | They are tiles with one shared behaviour. |
| The Etecoons and the Dachora | `Creature`s | They cannot be hurt. |
| Maridia's glass tube (`GlassTube`) | A room object of its own | A power bomb only arms it; it bursts when Samus next acts. |
| Maridia's transport tube; the rising of acid; the escape's shaking | Room sequences and triggers | They move what other things own. |
| The Tourian entrance statue | Pictures its hall's sequence moves | It does nothing of itself. |
| The light of Samus's visor, rain, fog, a glow | Presentation | Nothing in play reads it. |
| The departure from Ceres, time running out, a death | `GameMode`s laid over play | Play goes on beneath them for a while. |
| The intro's Mother Brain and egg | An enemy and a room object, in `game/cinematics/` | They exist only for the intro, whose flashbacks are rooms Samus plays from recorded input. |

**Not carried over.** Things in the old code that are not things in the game: "held place" objects and slot hand-overs;
scroll "extension" objects; block "extension" tiles; item containers as types of their own; room "states" as separate rooms.

**Why, and extending it.** When a thing lands somewhere surprising, run section 2 on it, apply move 1, place it, and add its
row here if the next person would misplace it too. If a thing listed here turns out to be two things, or an existing type
with a setting, the list is wrong, not the rule.
