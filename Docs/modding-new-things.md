# Adding to the game

**English** · [Español](modding-new-things.es.md)

[How mods are made](making-mods.md) is where to begin. [Making mods](modding.md) says what a mod is, how its files are laid over the game's and how it is published. This guide is
for what a mod adds: enemies, items, rooms, rules and code. It needs game version 2.1.0 or later.

The project's **Example** mod ([`Tests/TestFixtures/example-mod/example/Release`](../Tests/TestFixtures/example-mod/example/Release)), kept with the game's checks and offered to no one,
does each thing this guide tells of, with comments. Its folder is the best place to start from.

Most of it is data, with no code. Try data first: it is shorter, and it cannot hang or fail while the game is played.

## Definitions: what a thing is

A definition is a data file that says what a thing is. The file's path is the thing's name: whatever places it, drops it or
fires it names that path. A new file is a new thing.

A definition names the `scene` of the kind it is made from, and gives that kind's values. The shortest way to a new one is to
make it from another, and write only what differs:

```json
// enemies/tough_multiviola.json
{
  "made_from": "enemies/multiviola.json",
  "health": 200,
  "contact_damage": 10
}
```

- What is `made_from` another file has all it has, with its own values over them, as deep as they go.
- A value given as `null` is taken away: the new file is without it.
- Any data file can be made from another: a room, a shot, a block.

The game's definitions are in its assets (`enemies/`, `bosses/`, `items/`, `objects/`, `blocks/`, ...) and in the project's
[`godot/game/world`](../godot/game/world), which lie beneath them.

## Items and abilities

An item (`items/<name>.json`) gives Samus a piece of equipment by name. What that equipment lets her do is in
`equipment.json`, as **abilities**:

```json
// items/my_boots.json
{ "made_from": "items/hi_jump_boots.json", "name": "my_boots", "grants_equipment": "my_boots", "message": "my_boots" }

// equipment.json
{ "equipment": { "my_boots": { "grants": { "high_jump": true, "screw_attack": true } } } }
```

The message's words are `my_boots_title` and `my_boots_description`, in `languages/`. A word a mod adds is given in every
language the game has; the game says so if one is missing.

[Every ability](mod-api/names.md#abilities), with what it does, is in the reference.

## Rooms

A room is the file `rooms/<area>/<room>.room`. It is JSON: the room's own settings, and `things`, everything that stands in
it, each by a name of its own.

```json
{
  "area": "crateria",
  "map_cell": [46, 1],
  "map_cells": [[0, 0]],
  "versions": { "otherwise": { "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "screens": [2] } },
  "things": {
    "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "lit_through": ["tiles/clear.png"] },
    "TunnelLength": { "definition": "objects/crateria_tunnel_length.json", "at": [0, 96] },
    "TunnelLength2": { "definition": "objects/crateria_tunnel_length.json", "at": [128, 96] },
    "Guard": { "definition": "enemies/tough_multiviola.json", "at": [176, 120] }
  }
}
```

- A room's layout is its tiles: what is solid, and the picture of each. A thing that stands in a room and is only seen, as the
  two lengths of tunnel here, a statue or a lamp, is placed beside it, and the tiles where it stands show the clear picture,
  `tiles/clear.png`. `lit_through` has light fall on those tiles as on a thing and not as on rock. The tiles of a thing of glass,
  as Maridia's tube, show `tiles/clear_glass.png`, as clear, which the room names in `light_passes`: light goes on through them. A
  room of a mod's that uses the layout of one of the game's places those things too, as that room's file does.
- The tube a door's cap sits in is such a thing, one picture turned the way it faces: `objects/doorway_left.json`,
  `doorway_right.json`, `doorway_up.json` and `doorway_down.json`, with `tunnel_doorway_left.json` and
  `tunnel_doorway_right.json` for the ends of Maridia's tunnels. It is placed before the cap, so that the cap is drawn over it.
  `at` is its top left corner facing left or up, its top right one facing right and its bottom left one facing down. With
  `doorway_of`, the name of a door, it goes when a world laid out anew leads that door nowhere and walls it up. Its picture is
  named for its colouring, as a cap's is (below): `objects/doorway/{colouring:doorway}/doorway.png`, `plain` in every set but
  `crocomire`. A mod's room of a set that none of the game's rooms has a doorway in gives that set its colouring of `doorway`.
  So with the Chozo that sits with an item in its hand, `objects/seated_chozo.json` and `seated_chozo_mirrored.json`, whose
  colouring is of `seated_chozo`: `brinstar` in both sets of Brinstar.
- The machine an elevator's pad comes to rest in is such a thing too, `objects/elevator_frame.json`, whose zaps and lamps light the
  room. `at` is its top left corner, 32 pixels left of the elevator's middle and level with the top of the blocks it `rests_on`.
  Its colouring is of `elevator_frame`: `brinstar_and_tourian` in both sets of Brinstar and in `tourian`, and in
  `heated_norfair`, `unheated_norfair` and `sandless_maridia` the set's own name.
- A thing is made from its `definition`, or is of a `kind` a room is made of: `terrain`, `standard_door`, `entry_point`, `trigger`,
  `backdrop`, `liquid`, `camera_zone`, `scripted_sequence` and the rest. Look in the game's rooms for each in use.
- `at` is its place, in pixels from the room's top left corner. Everything else is a setting of it.
- `present_when` is a [condition](#conditions): the thing is there only when it holds.
- Some things lay others beside themselves, which the room's file does not place. A save station (`objects/save_station.json`)
  lays the `entry_point` a game saved at it resumes at, by the name its `resumes_at` gives. An elevator
  (`objects/elevator.json`) lays the `door` of its shaft, by the name `way_out` gives, leading to the elevator `leads_to_exit`
  names in `leads_to_room`, and the `entry_point` play begins at on it, by the name `begins_at` gives; it goes up, or down with
  `goes_down`, from the blocks it `rests_on`, and `arrives_at_y` is where rides into the room begin. The door lies 24 pixels
  above that height for one that goes up, and 80 above it for one that goes down. An item with `"in_ball": true` lays the Chozo
  ball it lies in, which is there with it until it is taken, or only while `ball_when`, a condition, holds as well as that.
  A gate (`objects/gate.json`) lays the switch that opens and shuts it, there while the gate is: `switch_colour` says its colour,
  `"blue"` where none is given, `"red"`, `"green"` or `"yellow"`, and `switch_side` the side of the gate it is on, `"left"` where
  none is given, or `"right"`. Every switch is `objects/gate_switch.json`, whose `colours` say for each colour the hits that set
  it off (`damaged_by`, and `damaged_by_on_right` where the right side's differ) and the sound of one it turns away (`refused_sound`).
  A `room_heat` lays all of a hot room's heat: what burns Samus, the pulse of the rock's colours and its glow, and the shimmer
  of the air (`heat_shimmer`), each there while the heat's own `present_when` holds. A `room_liquid` is a `liquid` that lays
  what it is asked for: `water_look`, the game's own look of water (`real_water`); `boiling_look`, that of lava and acid
  (`boiling_liquid`); `waves_backdrop`, the waving of what lies behind the room; `quakes`, the shaking as lava or acid moves,
  `"rumbling"` or `"silent"`; and `bubbles`, the bubbling of lava. Each is there while the liquid is. One that needs a condition
  of its own is placed itself, by its kind.
- A `standard_door` is a whole door, one entry: its way out and the cap that shuts it. `at` is its doorway's top left corner, at the
  room's edge; `facing` is the way it faces, into the room (`"right"` where none is given, `"left"`, `"up"` or `"down"`); `way_out`
  names its way out, which another door leads to; and it leads to the way out `leads_to_exit` names in `leads_to_room`. Its caps
  are its `parts`, each a `door_cap` by its name, with its `colour` (`"blue"` where none is given, `"red"`, `"green"`, `"yellow"`,
  `"grey"` or `"eye"`), the condition a grey one is `held_shut_by` until it holds, and what it is `remembered_as` once opened. A
  door with several has each there under its own `present_when`. One with none says `"no_cap": true`. Each cap closes behind Samus
  as she comes in by the door, but for one with `"closes_behind": false`. It stands
  one tile before the doorway in a side wall and two in a floor or a ceiling, or as many pixels as its `distance` says, and comes
  straight after its door among the room's things, or after the one its `after` names. With `"way_out_beside": true` the door's way
  out comes straight after the door, and not among the room's ways out by its name:

  ```json
  "DoorToMyHall": {
    "kind": "standard_door", "at": [240, 96], "facing": "left", "way_out": "ToMyHall",
    "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall",
    "parts": { "RedCap": { "kind": "door_cap", "colour": "red", "remembered_as": "my_red_door" } }
  }
  ```

  The doors of the Ceres station are the `ceres_door`, whose `sliding_door` names what shuts it. A way out with no door, as a
  fall through sand is, is a `door`: a region of a `size`, passed the way `travel` says.
- A door's cap, a gate, an item and the ball an item lies in are drawn in the room's set of graphics (its
  layout's `graphics`), and have pictures only in the sets the game's own rooms show them in: a cap where a room of the set has
  one, a grey one where a room of the set has a grey one; every item in each set that a room with any item has. A cap is
  drawn once, facing left, and its timelines show it turned (`turn`) for the other ways. A gate's switch is one picture
  for each colour (`objects/gate/brinstar/switch_blue.png`), drawn as it stands on the gate's left, and turned over on its right.
  A gate is its housing (`housing.png`, and `housing_lit.png` while it moves) and its column (`objects/gate/column.png`, the
  same in every set), which slides behind it. The housing reaches out to the switch, on the side `switch_side` says.
  `pictures.json` in the assets lists the names there are, as `objects/door_cap/plain/red_closed.png`. Placed
  in a room of any other set, one is an error that names the picture missing, unless the mod gives those names
  [pictures](modding.md#pictures). So is an item's message shown there with MODERN BANNERS on, which shows the item with it.
  Several sets draw a cap, a gate's housing or its switch in the same colours, so their
  pictures are in a folder named for the colouring and not for the set. Each set says which it shows in
  `tiles/<set>/colourings.json`, as `{ "colourings": { "red_cap": "plain" } }`, and a definition names that folder by the
  thing: `objects/door_cap/{colouring:red_cap}/red_closed.png`. The things are `blue_cap`, `red_cap`, `green_cap`,
  `yellow_cap`, `grey_cap`, `open_cap` (the doorway of any cap that stands open), `gate_housing`, `blue_gate_switch`,
  `red_gate_switch`, `green_gate_switch` and `yellow_gate_switch`. A mod whose room of another set has one gives that file
  for the set, with a colouring for each thing shown there: a cap also shows `blue_cap` and `open_cap`.
- Several sets draw an item or a ball in the same colours, and show one picture of it, in a folder named for the
  colouring: `items/old_crateria/bombs_primary.png`. A path names it with the thing in place of the folder,
  `items/{colouring:item}/bombs_primary.png`, and each set says in `tiles/<set>/colourings.json` which colouring it shows of
  `item` and `item_shell`, and of `plasma_beam`, `wave_beam`, `ice_beam_primary`,
  `ice_beam_alternate`, `xray_scope_primary` and `xray_scope_alternate`, which some sets draw otherwise than the other items. A
  mod that places one in a room of another set gives that set its colouring there. What every set draws alike has no such
  folder and shows in any set: the Hi-Jump Boots, the Morph Ball, a ball's burst, and a station.

**To change a room,** give the same file with only what changes. A new name adds a thing, a setting changes it, and `null`
takes it away:

```json
// rooms/crateria/landing_site.room
{ "things": {
  "DoorToCrateriaTube": { "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall" },
  "Guard": { "definition": "enemies/tough_multiviola.json", "at": [1400, 1100] }
} }
```

**Enemies no room places.** A Stoke, a miniature Crocomire the cartridge has and never uses, is in the game for mods to place
and stands in none of its rooms. It is placed as any other enemy is, by its definition, `enemies/stoke.json`:

```json
"Stoke": { "definition": "enemies/stoke.json", "at": [400, 216], "starts_facing": "right", "speed": 0.5 }
```

- It walks at its `speed`, in pixels an update, and turns at walls and where the floor ends. Now and then, by chance, it stops and
  spits a fireball the way it faces, which passes through walls.
- It does not fall: place it standing on whole blocks, its middle 8 pixels above them. Sloped ground is no floor to it, and it turns
  there as at an edge.
- What it does is the cartridge's, faults and all: where it turns and spits on the same update, it spits first and goes on the way it
  was going, against the wall or past the edge, before it turns.

A Bang is another: a floating orb that grows with each shot that hits it, five sizes in all, and then bursts. Its definition is
`enemies/bang.json`:

```json
"Bang": { "definition": "enemies/bang.json", "at": [400, 120], "maximum_speed": 3.99609375, "acceleration_interval": 5 }
```

- It drifts toward where Samus was, through walls, and aims again once she is well off its line. `maximum_speed` is where it stops
  gathering speed, in pixels an update, of which it goes nearly half; the cartridge's eight are a 256th of a pixel short of 3, 4, 5
  and so on to 10. It gains speed every `acceleration_interval` updates, from 4 to 16 on the cartridge.
- With `"chases": false` it stays where it is placed, and shots do not knock it away.
- No shot hurts it, and every one is spent on it. A shot that hits it while it still grows sends it straight to the next size. Power
  Bombs and Samus's own body do nothing to it.
- As it bursts it fires one charged shot of the beams Samus has on, toward her, with all the damage the shots that made
  it grow did. The shot is hers: it takes one of her shots' places, and it hurts her. With all her shots' places taken it
  fires none.

A Reflec is a mirror that hangs where it is placed and turns Samus's shots another way. Its definition is `enemies/reflec.json`:

```json
"Reflec": { "definition": "enemies/reflec.json", "at": [400, 120], "faces": "up_left" }
```

- `faces` is one of `left`, `up_left`, `up`, `up_right`, `right`, `down_right`, `down` and `down_left`. A beam, a Missile or a Super
  Missile goes on as a mirror along its face sends it, from whichever side it comes: one that faces `up_left` sends a level shot from
  its left straight up.
- A shot that flies along its face is a dud. Nothing hurts it, and Samus passes through it unhurt.
- The burst of a bomb is sent to the right by one that faces `up_left` or `down_right`, and down by one that faces `up` or `down`.
  It flies for 18 updates, hurts enemies as the bomb does and never hurts Samus. On one that faces any other way it is a dud.
- After each shot that meets it the next ten updates' shots fly past it.
- A shot it has turned hurts Samus too, whether or not a hit has just made her safe, and not for a moment after she
  fires.

A mouth creature is a floating ball that is mostly mouth. The cartridge has its pictures, among Mother Brain's, and nothing of
what it does, so all of that is made up here. Its definition is `enemies/mouth_creature.json`:

```json
"Mouth": { "definition": "enemies/mouth_creature.json", "at": [400, 120] }
```

- It drifts toward where Samus was as a Bang does, through walls, and aims again once she is well off its line.
- Its mouth is part open within 96 pixels of her and wide open within 48. Touching her with its mouth wide it bites her, for 40
  damage, and draws back a little way before it comes on again.
- It has 200 health, and shots hurt it as they do an ordinary enemy.
- How it moves and when its mouth opens are values of its data file, such as `maximum_speed`, `acceleration_interval`,
  `part_open_within`, `wide_open_within`, `draw_back_speed` and `draw_back_updates`: change them there, or in a definition of your own.

Shaktool, which one room of the game has, holds an attack it never makes, as the cartridge's does. A room may have it made, with
`"attacks": true`:

```json
"Shaktool": { "definition": "enemies/shaktool.json", "at": [400, 120], "attacks": true }
```

- On one update in 32 as its chain curls, by chance, it stops for 576 updates, recoils, and fires three orbs the way its head
  points. The first hurts Samus and is gone at the first wall it meets; the two behind it hurt nobody and go with it.
- To have the game's own make it, [change its room](#rooms) and give it that setting.

**Names are the world's.** An entry point's name, and what a thing is `remembered_as` (an item taken, a door opened), belong
to one thing in the whole world. An exit leads to an exit that exists.

### Editing rooms in Godot

Rooms open in Godot's editor as scenes, where you see and move what stands in them.

You need:

1. This repository, set up as [its guide](../godot/README.md) says: Godot 4.7.2, the .NET version, the .NET SDK, and the assets
   made from your own ROM.
2. The project opened in Godot, and built once. The plugin **Rooms** is on already.

Then, in the menu **Project > Tools**:

- **Rooms: edit a mod's...** asks for your mod's folder, or an option's folder in it. From then on rooms open with your mod
  laid over them, and saving one writes only what differs into that folder. A room only your mod has is saved whole.
- **Rooms: open by name...** opens a room by its path, as `rooms/crateria/landing_site.room`. A new room begins as a file you
  write by hand: a few lines are enough to open it.
- **Rooms: edit the game's** goes back to the game's own rooms.

What a room's file cannot hold, such as one of Godot's own lights, is refused as you save, and named.

## Conditions

Conditions say when something holds: when a thing is there, when a rule acts, when a decision is answered.

```json
{ "fact_recorded": "zebes_awake" }
{ "all": [ { "player_collected": "bombs" }, { "none": [ { "room_has_no_enemies": true } ] } ] }
```

[Every condition](mod-api/names.md#conditions), with when it holds, is in the reference. One about nothing named is given `true`, and `all`, `any` and
`none` a list of conditions.

## Decisions: rules of play

The game asks some questions of its rules by name, and answers no unless a mod answers. `decisions.json` answers them:

```json
{
  "quick_morph": true,
  "landing_holds_still": { "when": { "player_collected": "gravity_suit" }, "answer": true },
  "backflip": { "code": "code/backflip.luau" }
}
```

[Every decision](mod-api/names.md#decisions), with what yes means, is in the reference.

## Moments: what follows something

A rule says what follows when something happens. `rules.json` holds rules for every room, each by a name of its own; a room's
file holds rules of that room, under `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

A rule gives what it answers, `on`: [a moment](mod-api/names.md#moments); who it is to be `by` and `when`, if it matters; and what
follows. [Everything a rule may give](mod-api/rooms.md#momentrule) is in the reference.

A rule does each thing it gives, in this order, at once.

Code can answer the moments of every room with no rule: [Code that answers moments](#code-that-answers-moments).

## Where a new game begins

`menus/new_game.json` says where a new game begins: the `room` and its `entry_point`; whether the `opening` is played first;
and whether it is `saved_first`, the map of where it was saved shown before anything is played, for an entry point the save
map marks. A mod with a world of its own begins in it:

```json
{ "opening": false, "room": "rooms/crateria/my_hall.room", "entry_point": "InMyHall" }
```

## Figures, and panels of your own on the equipment page

The words of the pause screen may write [the figures](mod-api/names.md#figures) of the game so far, each by its name in
braces: `"my_time": "{play_hours}:{play_minutes}"`, in `languages/`. So may the ending's clear time, whose words
`cinematics/ending.json` names.

A panel is a picture, if you want one, and words, laid on the equipment page by a name of your own. Other mods' panels stand
beside it:

```json
// pause/pause.json
{ "equipment": { "panels": { "my_time": {
  "x": 160, "y": 47, "picture": "pause/my_box.png",
  "words": [{ "x": 16, "y": 8, "words": "my_time", "lettering": "pause/equipment_figures.json", "centred": false }]
} } } }
```

`lettering` is the data file of the letters the words are written in. `pause/equipment_figures.json` has the figures and `.`, `:` and
`%`, and no letters; the page's headings are in `lettering/cut_13.json`. For letters of your own, give a font file and a data file that
names it:

```json
// pause/my_letters.json
{ "font": "pause/my_letters.ttf", "size": 8, "colours": ["ffffff"], "cell": { "width": 8, "height": 8 } }
```

[Making mods](modding.md#fonts) says what each value is, and how a mod replaces the game's own fonts.

The page's `controls` are each by the equipment they switch, so a mod moves one by its name.

## Code

What data cannot say, code can. Code is [Luau](https://luau.org/getstarted), in files ending `.luau`. A mod that has any says
which version of what the game offers it is written for, in its manifest: `"api": 1`.

A file of code returns a table of functions. The game calls each by its name, and one you leave out does as the game does:

```lua
--!strict
local Boss = {}

function Boss.on_enter_room(self)
	self.rest = 0
	self:play("flying")
end

function Boss.behave(self)
	if self:move_across(if self:facing() == "left" then -1.5 else 1.5) then
		self:turn_round()
	end
	self.rest += 1
	if self.rest == 90 then
		self.rest = 0
		local x, y = self:position()
		self:fire("flame", x, y, 0, 2)
	end
end

return Boss
```

- `self` is the thing. What the game offers of it is called with a colon, `self:position()`. You keep what is your own in
  its fields, `self.rest`.
- A thing in the game, such as the room (`self:room()`) or Samus (`self:room():player()`), is always the same one when you ask
  again. One that is gone, as an enemy killed, is an error to use.
- An enemy's touch does the `contact_damage` of its data, unless its code gives `on_touching_player`: then it does what that
  says, as `self:strike_player(20)` only while it leaps.
- `poses` in a definition are shapes by name, each the `colliders` of that shape. `self:take_pose("curled")` takes one.
- A hit says where it came from: `on_hurt(self, damage, kinds, from_x, from_y, part)`. Both are nil for one that came from nowhere.
- What your enemy fires is never refused. The game's own enemies share 18 places in a room for what they launch; yours take none.
- Distances are in pixels and times in updates, sixty a second. Right and down are more.

**[The reference](mod-api/README.md)** has every function the game offers and asks for, every file and value, and every name. For an editor that checks Luau,
its types are in [`mod-api/mods.d.luau`](mod-api/mods.d.luau).

### Where code goes

| To make | Give |
| --- | --- |
| an enemy, a boss | a definition with `"scene": "res://engine/mods/scripted_enemy.tscn"` and `"code"`; its health, reactions, drops, timelines, colliders and shots are data, as any enemy's are |
| a shot | `"code"` in the shot, in place of `"scene"` |
| a thing in a room | a definition with `"scene": "res://engine/mods/scripted_object.tscn"` and `"code"` |
| a sequence of a room | a thing of the `"kind": "scripted_sequence"` with `"code_file"`, told to `start` by a trigger, a rule, or other code |
| a state of Samus's | a file of code, which other code puts her in: `player:enter_state("code/lifted.luau")` |
| an answer to a decision | `{ "code": "..." }` in `decisions.json`: the function of the decision's name is given the room and the answer it would have had, and returns true or false |
| an answer to a moment | `"runs"` in a rule: the function `on_` and the moment's name is given the room and who it was by |
| answers to the moments of every room | `code/events.luau`, which nothing names. [Code that answers moments](#code-that-answers-moments) |
| a way to play | `modes/<name>.json`, `{ "name", "description", "code" }`: it is offered as a new game begins, after the difficulty. [A way to play](#a-way-to-play) |
| a page of your own | `pages/<name>.json`, `{ "name", "code" }`: it is opened from your mod's page among the mods |
| a way to play with the controls | `controls/<name>.json` and its code beside it: [Controls](#controls) |

A definition's `"numbers"` are for its code: `self:number("speed")` gives one, so that another definition can use the same code
with other numbers.

### Code that answers moments

From game version 2.2.0, the file `code/events.luau` is run because your mod, or the option that holds it, is on. Each time
[a moment](mod-api/names.md#moments) happens, in any room, its function `on_` and the moment's name is given the room, and then
each name a rule could give as `by`:

```lua
--!strict
local Events = {}

function Events.on_item_collected(room, name, definition)
	if name == "my_hall_boots" then
		room:tell("MyGate", "open")
	end
end

function Events.on_trigger_entered(room, name)
	if name == "MyThreshold" and not room:has_fact("my_mod_warned") then
		room:record_fact("my_mod_warned")
		room:tell("MyWarning", "start")
	end
end

return Events
```

- Every mod's function is called, that of the mod laid over the rest last: none takes another's place. The game's own items and
  triggers are told of too. So look first at whether the name is one of yours, and give yours names no other mod uses.
- An item comes with the name its place is `remembered_as`, and then its definition; a trigger, with its name in the room.
- `on_trigger_entered` is called once each time Samus comes into a trigger, if its `only_when`, where it has one, holds. It is
  not called again until she has left and come back.

To mark out an area, place a `trigger` with a `size` and no `target`. In a room of the game's, give only that:

```json
// rooms/crateria/landing_site.room
{ "things": { "MyThreshold": { "kind": "trigger", "at": [1200, 1100], "size": [32, 96] } } }
```

### A way to play

A way to play has the screen from the moment it is chosen until it begins a game. Its code may write on a black screen
(`self:write`), or add rows in the look of the game's menus as a page of your own does (`self:add_row`, `self:set_value`,
`self:say`, and `on_chosen` and `on_moved_to` given back), with BACK beneath them; `self:words("menu_back")` gives the game's
words, or your mod's from its `languages` folder, in the player's language.

It may read the content's data files as tables (`self:read_data("my_mode/settings.json")`), the world as its rooms give it
(`self:world()`: its rooms, exits, item places and item types), and chance from a seed (`self:random(seed):below(6)`). Work
that takes long is a job, run off the game's own thread: `self:run_job(Module.make, settings)` runs `Module.make(worker,
settings)` in a state of the code of its own, where `worker` reads data, the world and chance as the mode does, and says how
long the job has worked (`worker:seconds_spent()`); the mode asks `job:is_done()` on its updates and takes `job:result()`.
The game goes on while a job works, and leaving the way to play stops its jobs. A job's function is one its file returns. Numbers, booleans, text and tables of them pass to it and back.

It begins its game with `self:begin_game(room, entry_point, layout)`. The layout, which may be left out, lays the world out
anew: where every exit leads, what lies at every place an item does, where every room lies on the maps, and what stands at
exits, the objectives and the escape. It is all play reads of it: play never calls the code. `self:begin_new_game()`
begins the game itself instead, with its opening. The project's Randomizer mod is one.

### Controls

A control scheme turns what the player presses into what they want. It is offered beside CLASSIC and MODERN as the STYLE in
SETTINGS, CONTROLS, or, for a touch screen, as the SCHEME. Its data, `controls/<name>.json`, says which inputs it has, which is
what the player puts buttons on:

```json
{
  "name": "AIM LOCK",
  "for": "physical",
  "code": "controls/aim_lock.luau",
  "inputs": {
    "left": { "name": "mapping_left" },
    "right": { "name": "mapping_right" },
    "up": { "name": "mapping_up" },
    "aim_lock": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
  }
}
```

Its code gives one function, `step`, called once an update with what each input is doing, Samus as she stands, and the player's
settings of the controls. It returns [intents](mod-api/names.md#intents):

```lua
--!strict
local Scheme = {}

function Scheme.step(self, inputs, situation, configuration)
	return {
		left = inputs.left,
		right = inputs.right,
		up = inputs.up,
		stand_still = inputs.aim_lock,
	}
end

return Scheme
```

- `inputs.left.held` is whether it is down, and `inputs.left.pressed` whether it went down on this update. Pass an input on as it
  is, or give `true` or `false`. An intent you leave out is not asked for.
- `situation` is Samus as she stands: her `state` (`"standing"`, `"crouching"`, `"spin_jumping"` and the rest), `form`, `aim`,
  `facing`, whether she is `on_ground`, `in_anothers_hands` or `boosting`, whether she `may_crawl`, the item `in_hand`, whether she
  `spins_toward_wall` within reach, and whether play is `held_to_cartridge`. `configuration` is the player's settings of the controls:
  `control_style`, `auto_run`, `moonwalk` and the rest. Say what the player intends; the game settles it into what Samus does as it
  does its own schemes', and she does it.
- Some intents say how she is played and ask for nothing themselves, as `auto_run`, which has her run with no button held, and
  `no_moonwalk`. Give `true` for as long as it is to be so. One you leave out is the player's: AUTO RUN and MOONWALK.
- An input named as one of the game's own (`left`, `jump`, `missile`) starts on the buttons the player has for that. A `name` may
  be the name of some of the game's words, which are in every language, or the words themselves.
- For a touch screen, `"for": "touch"`, give no `buttons` but where each input is laid, under `screen`:
  `"jump": { "corner": "bottom_right", "at": { "x": 34, "y": 52 }, "size": 66 }`. One of `"kind": "stick"` has how far it is pulled,
  `inputs.move.x` and `.y`, from -1 to 1. That is where each stands at first: the player can move and resize it, under LAYOUT on the
  TOUCH page.
- A scheme with inputs named `menu_up`, `menu_down`, `menu_left`, `menu_right`, `confirm` and `cancel`, all of them, moves about the
  menus too. One with none leaves the menus to the game.
- The words `<item>_controls_<name>`, as `missile_tank_controls_aim_lock`, say in an item's message how it is used under your scheme.
- Everything of a scheme lies in `controls/`, which nothing else of your mod may use. It does not change play, and TAS SYNC
  plays by CLASSIC.

The project's own GBA mod ([`Mods/gba`](../Mods/gba)) is one whole.

### Sounds of your own

A sound is an Ogg Vorbis file, `sounds/<name>.ogg`, and code has it heard by that name: `self:sound("my_jump")`. Different sounds
of yours are heard together, and the same one asked for again starts again. They fall silent as a door is passed, the game is
paused or a message is shown.

A name that begins with `samus_`, `enemy_` or `room_` is one of the game's three libraries', of each of which one sound is heard at
a time, as on the cartridge: a new one cuts off the last.

### What code cannot do

- It reaches no files, no network and no clock, and no other mod. A file may `require` another file of your mod's code by
  its path, `require("code/shared.luau")`, which is run once and gives every file that requires it the same table; things
  of the game work together by words they tell each other (`room:tell("Gate", "open")`) and by facts.
- Chance is the game's: `room:random_below(6)`. Luau's own `math.random` is not there, so that a recording played again is the
  same.
- Nothing stops code that never ends. After a second the game says which mod it is, and the player stops it with Escape, a
  controller's Start, or a touch on the screen.

## Looks: graphics of your own

A look is a new way for something to look, drawn over the game and changing nothing of it. It is a folder of your mod,
`looks/<name>/`, holding `look.json`, its shaders and, where it needs any, its code:

```json
// looks/mist/look.json
{
  "of": "rooms",
  "areas": ["crateria"],
  "display": { "effects_3d": true, "reduced_motion": false },
  "pens": {
    "mist": { "depth": "overlay", "shader": "looks/mist/mist.gdshader", "covers": "view", "values": { "colour": [0.3, 0.6, 1.0] } }
  },
  "code": "looks/mist/mist.luau"
}
```

- `of` says what it is a look of: `hud` for [a style of the HUD](#a-style-of-the-hud), `message` for [a message](#a-look-of-a-message), or `rooms`: the `rooms` it names by
  their files, or every room of the `areas` it names, or, naming neither, every room.
- `display` says what [the display](mod-api/names.md#display-conditions) must be for it to be shown. A look that flashes may
  ask `soft_flashes`, which holds while the player has SOFT FLASHES on, under which every light of the game's moves by a fifth
  of its peak an update at most; your code asks it too, with `self:shows("soft_flashes")`.
- `pens`, `passes` and `code` are told of below.

**A pen** draws at one of [the room's depths](mod-api/names.md#look-depths), just in front of what lies there. It may cover the
room the display shows (`"covers": "view"`) or the whole room with its shader each frame, and draws whatever your code draws with
it.

- What came into the room later is drawn over what came before it at the same depth: a shot is drawn over your pen at `launched`.
- Some depths are there to be read from or drawn over all the rest: `mid_ground`, in front of the room's mid-ground and behind its
  wall tiles; `behind_tiles_in_front`, in front of everything standing and launched in the room and behind its tiles in front;
  `in_front_of_room`, over a drop left to be taken, which lies in front of every tile; and `over_room`, in front of everything the
  room draws, its fog and the covers of its hidden areas too, and behind everything that is not the room's.
- The room's own light falls on what it draws. `lit_by` says otherwise, naming [the kinds of
  light](mod-api/names.md#look-light-kinds) that do: `["room", "glows", "behind_front"]` for all that fall on the game's own rain,
  a ship's glow and Samus's visor's too, and `[]` for none, as none falls on the picture behind the room.
- `reads_beneath` gives its shader the picture beneath it, copied for it at its depth: at `mid_ground`, all that lies behind the wall
  tiles, the picture behind the room among it.
- `reads_beneath_at` gives it, in place of that, the picture as it is at a depth drawn before its own, copied there for it: a pen
  over the tiles in front with `"reads_beneath_at": "behind_tiles_in_front"` reads the room without them. The pens of a look that
  read one depth share its copy.
- `reads_solid` gives it where the room is solid (`look:solid`, below).

The game keeps one copy of the picture beneath, which every shader reads as it was last copied. So no pen of a look shown may copy
it after a named depth's copy and before the pen that reads that: where one would, play stops, naming both pens, their looks and
their depths. A shader that takes in `look:beneath` with neither in its pen's data reads the picture as it was last copied.

**A shader** is a file of [Godot's shading language](https://docs.godotengine.org/en/stable/tutorials/shaders/shader_reference/index.html),
a `.gdshader` in the look's folder. Draw what you can with one: it is far quicker than code. The vertex of what a pen draws is in
the room's pixels. It is given each of these where it has a uniform of the name:

| Uniform | What it is |
| --- | --- |
| `view` | the part of the room on the display, as x, y, width and height |
| `room_size` | how wide and high the room is |
| `player_body`, `player_speed` | her body, as x, y, width and height, and how fast she moves, in pixels an update |
| `liquid_surface` | how far down the room its liquid's surface lies, -1 where there is none |
| `light_left`, `light_shining` | how much light the world's darkness leaves, and the colour that undoes it |

Where it declares `global uniform float light_given;` it is given how much of its strength every light and glow of the game's gives
off as the darkness is set, none at none. And it may take in these parts, each with a line such as `#include "look:time"`:

- `look:time`: the look clock, `game_time`, in seconds.
- `look:noise`: a smooth noise, `noise(at)`.
- `look:beneath`: the picture beneath it, read by whole pixels, and lit already: what draws it again multiplies it by
  `light_shining`.
- `look:liquid_bend`: how a liquid bends what lies behind it.
- `look:solid`, for a pen or pass whose data has `"reads_solid": true`: where the room is solid, a texel a tile (`look_solid`,
  `look_tile_size` pixels a tile across). `solid_tile_at(at)` says whether the tile a point of the room lies in is solid at any of
  its pixels, as `solid_at` tells your code, so a slope counts as its tile, and past the room's edges is solid. It is made for the
  room once a look asks, shared by every look that does, and written again only when a block breaks or grows back.
- `look:tiles`, for a pass whose data has `"reads_tiles": true`: the room's tiles, and the picture laid behind the room that scrolls
  with it, as the game draws them, each pixel as its file has it before the room's light and changes of colour fall on it.
  `tile_picture_at(at)` is the pixel a point of the room lies in, in the picture its tile was last drawn with, and
  `tile_front_at(at)` in the part of that picture drawn in front of the room's things; `backdrop_at(at)` and
  `backdrop_front_at(at)` are the same of the picture behind the room. Each is wholly clear where there is none. Nothing is drawn
  again for it, and what it holds is written again only when what a tile shows changes.

The game offers parts of its own beside these, the very code its own liquids are drawn by, for a look that draws the room's
liquid in the game's place. Each takes in the parts it needs, and has uniforms your code sets with `pen:set`, named and
explained in the part:

- `look:liquid`: what the liquids share: where the surface lies (`surface`, `surfaced`), REDUCED MOTION (`steady`), Samus's
  body (`player`), a whole-number hash and noise the same on any graphics card (`whole_hash(at)`, `whole_noise(at)`), and how what
  lies behind is read by whole pixels (`pixel_read`) and bent (`liquid_bend(at, time, below)`).
- `look:liquid_splash`: splashes thrown up, and foam: `splash_at(at, row)` is how bright what is thrown is so many rows over the
  surface, and `foam_at(at, below)` the foam under it, by the splashes given it (`splash0` to `splash15`, `crossing0` to
  `crossing15`, `rings_until`).
- `look:water_body`: water below its surface: `water_body` is the water at a pixel, `water_stirred` lays foam and Samus's bubbles
  over it, `water_thrown` colours a splash, and `wake_bend(at)` bends it behind her, by her way (`trail0` to `trail31`,
  `trail_until`) and the water's colours (`shallow`, `deep`).
- `look:hot_liquid`, for a pen that also has `"reads_solid": true`: lava and acid at a point of the room, `lava_at` and `acid_at`,
  the surface standing `raised` whole pixels over where it lies, in the liquid's colours (`body`, `hot`).

All of them read the picture beneath, for a pen with `"reads_beneath": true`. A shader that takes one in gives nothing of its own a name the part has.

**Code**, which a look needs only for what its shaders cannot do, gives `step(self)`, called once for each update of play, and
`draw(self)`, called once for each frame shown, after its updates have been played.

- `self:pen("mist")` is a pen, which begins afresh as `draw` is called. It draws `rect`, `picture`, `picture_part` and `words`, makes
  lights with `light` (below), and gives its shader values with `set`.
- `pen:carry("middle", x, y)` gives the next thing it draws a value of its own, for that drawing alone, which its shader takes as an
  `instance uniform` of the name. A drawing given none has each as the shader sets it.
- `self:make_picture(width, height, pixels)` makes a picture of your look's own from colours your code worked out, row by row, which
  `pen:picture_made(picture, x, y)` draws and its shader reads as any picture it draws, a texel a pixel
  (`texelFetch(TEXTURE, ...)`): so many numbers your shader works from, each channel held as one of a picture's 256 steps. It is
  written once, as it is made, and goes with your look.
- `pen:glyph("A", "looks/runes/runes.ttf", x, y, size, scale)` draws one character in a font file of your look's own, a `.ttf` or an `.otf`,
  standing on the line at `y`, in the tint set, and answers whether the font has it. It has hard edges: give the size at which a pixel of
  the font's grid is one pixel, and `scale` for how large that is shown. `pen:glyph_width("A", "looks/runes/runes.ttf", size)` is how far
  on the font has the next character begin, a space's among them, and nil where the font lacks it: lay a line with it, as the font would.
- `self:room()` is the room as a look sees it: its player, its enemies, its liquid, its view.

A look sees the game and never changes it. Its code is offered nothing that changes play, requires no code outside
`looks/`, and has a chance of its own (`self:random()`, the same each time in the same room), and its clock, the look
clock, holds while play is held. So everything in `looks/` is only look, and stays on under TAS SYNC.

What your look is handed of a thing, as a shot, may be kept and asked again in later frames, until the thing is gone: then
asking it anything stops the mod, but whether it is gone, `shot:gone()`, which every thing a look sees answers. A look that
keeps a shot to draw it asks that first each frame, and stops drawing it once it is gone.

A shader that does not compile stops the game as the mod is laid, saying which file and line. The Example mod's
`looks/landing_mist` is a look of the Landing Site, with comments.

### Passes: what changes over time

A **pass** is a picture of the look's own, so many cells across and down, that its shader draws anew each frame play has
moved on, from what it drew before. It is how a look works out a trail, a surface's waves or a spreading glow, quickly,
in place of a loop in code:

```json
"passes": { "trail": { "shader": "looks/landing_mist/trail.gdshader", "width": 96, "height": 56, "covers": "view", "precise": true } }
```

Its shader reads what it drew before as `last`, the updates since as `steps`, the part of the room it lies over as
`pass_area` and the part it lay over before as `last_area`, and with `"reads_solid": true` where the room is solid and with
`"reads_tiles": true` the room's tiles as they are drawn (`look:tiles`, above), as a pen's does. Every pen's shader of the look reads it as `pass_trail` and `pass_trail_area`. `precise` gives each cell more than 8 bits a colour. Code gives its shader values with
`self:pass("trail"):set(...)`.

A simulation that takes several steps to settle, as a fluid's pressure does, asks for `"rounds": 16`: the pass is then drawn
that many times for each update of play, each round from the picture the round before drew, its shader told which round of the
frame it is as `pass_round`, from nought, and how many the frame draws as `pass_rounds` (more where the frame played more than
one update). A pass reads another of its look's passes with `"reads": ["velocity"]`, as `pass_velocity` and
`pass_velocity_area`, a pen's way: the passes are drawn in the order your data gives them, so one before it is read as drawn
this frame, one after as drawn the frame before.

Numbers your code works out once, as what a simulation starts with, are handed to a pass as a picture your look made
(`self:make_picture`, above): `self:pass("flow"):set_picture("start", picture)` gives its shader's `uniform sampler2D start`,
which it reads a texel a pixel, each channel one of 256 steps; two channels of a pixel hold a number as finely as 16 bits.

A pass that only some rooms of your look need names them, `"rooms": ["rooms/maridia/glass_tunnel.room"]`, as a look names
its own: in any other room it is not made or drawn, costs nothing, and your code must not ask for it there. A pass that reads
one not made in a room is refused there.

### Bits

`self:throw("dust", x, y, speed_x, speed_y)` throws a bit of the kind `bits/dust.json` in the look's folder. The game moves
it from then on, once each update of play, and has it meet the room's terrain:

```json
{ "palette": [[0.75, 0.7, 0.6, 0.9], [0.6, 0.55, 0.5, 0.0]], "cooling": 40, "size": 1, "depth": "things",
  "gravity": 0.06, "drag": 0.96, "strike": "rest" }
```

It cools through its `palette` over `cooling` updates and is gone: blending from colour to colour, or, with `step`, holding
each colour that many updates and going out over its last few; with `step`, `tail` draws so many pixels behind it back along
its way, each a step cooler, as a spark's. `strike` says what it does where it meets the terrain
(`rest`, `gone`, or `pass` through), `lit: false` draws it as a thing that gives its own light, out of the room's darkness,
`lit_by` names the kinds of light that fall on one that does not, as a pen's does,
and `below` has it gone as it falls back past the room's liquid or the line it was thrown from.
[Every value](mod-api/world.md#bitkinddata) is in the reference. A throw may give a table of what that bit has of its own,
each left out as its kind has it: `self:throw("dust", x, y, speed_x, speed_y, { colours = self:room():colours_at(x, y + 2),
size = 2, life = 30, wait = 4, sway = 1 })`. A `tag` of your choosing (`{ tag = "death3" }`) lets your look take its bits back
later, as a death's become the drop it leaves: `self:take_back("death3")` hands you every bit thrown with it that has been
thrown and is not gone, resting or flying, each with where it lies (`x`, `y`, a whole pixel), its `colour` and how much of it
is drawn (`alpha`) as it has cooled, and they are gone from the game's bits from then; one still waiting to be thrown stays.

### A look's light

`pen:light(x, y, reach, strength, red, green, blue, options)` has a light shine where it is asked, for the frame it is
asked in: ask again each frame it is to shine, as a rectangle is drawn. It lights the room as the game's own lamps do, the
rock, Samus and what stands about her: `reach` is how far it reaches from its middle, in pixels, and `strength` is as
strong as the game's own lights are (Samus's body glowing is 1.5, a lamp over lava 0.62). `options` may give
`{ down = 40, shadows = true, air = true }`, each left out it has not: with `down` it is a flat oval, as bright all over
nearly to its edge, `reach` across and `down` down, and otherwise round, brightest at its middle; with `shadows` the
room's blocks cast shadows in it; with `air` it shows in the room's air, as a lamp's beam does. It is dark with LIGHTING
off, given as the darkness gives every light, and with SOFT FLASHES on it moves by a fifth of its strongest an update and
fades out once it is no longer asked for, with nothing asked of your code: each light keeps its place by the order it is
asked for in a frame. A light has no depth, so which pen makes it does not matter to it. To stand a light clear of the
rock as the game's own lamps stand, ask `self:room():stops_light_at(x, y)`, whether light meets rock at a pixel: not always
where `solid_at` says the room is solid, as rock is drawn where Samus passes and light passes glass she cannot.

### Signals and cues

What happens in play that a look could not see is told to it after the update, by its code's function `on_` and its name,
with where it happened and one table of its facts as they were then, since what it happened to may be gone by the time the
look is told: `on_player_landed(self, x, y, landing)`, where `landing.speed` is how fast she came down, and
[the rest of the signals](mod-api/names.md#look-signals), each with [its facts](mod-api/reference.md). Of some there is more to
say:

- **A block's tiles** (`on_block_broke`) are told with the picture they stood in (`breaking.picture`, which `pen:picture_part` draws)
  and its colours, and the kinds of the hit that broke them (`breaking.kinds`, none where no hit did, as under her feet).
- **An enemy's death** (`on_enemy_died`) is told with the colours of the pictures it showed, and:
  - `death.enemy`, the enemy as your look was handed it while it lived, the same as `self:room():enemies()` gave, to match with what
    your look kept of it, which can be asked nothing more;
  - `death.frozen`, whether it was frozen;
  - `death.hit`, the hit that emptied its health, nil where nothing struck it: which way it was going (`way_x`, `way_y`), its `kinds`,
    and where whoever caused it stood (`by_x`, `by_y`);
  - `death.pictures`, each picture it was showing, which `pen:picture_seen(picture)` draws where it was drawn, as the game showed it,
    its colours changed and mirrored as they were, and whose `picture:pixels()` gives every pixel of it drawn, where and in what
    colour, in one list.

A **cue** is told the same way, by `on_cue(self, cue, x, y, thing)`: a name of the game's or of a mod's own, shown where it happens, as
a boss's code does with `self:room():shows("example_flame_spat", x, y)`. Where the game shows one of a thing, `thing` is that thing as
it was then, its body and colours, and otherwise nil. The game shows:

| Shown by | Cues |
| --- | --- |
| Samus | `shinespark_crashed` |
| Crocomire | `crocomire_bridge_crumbling`, `crocomire_bridge_collapsing`, `crocomire_melting`, `crocomire_skeleton_falls_apart` |
| Mother Brain's tank and its shards | `mother_brain_glass_shattered`, `mother_brain_glass_shard_thrown` |
| a Zebetite | `zebetite_chipped`, `zebetite_fell` |
| Kraid's rocks | `kraid_rock_thrown`, `kraid_rock_flying`, `kraid_rock_shattered` |
| Maridia's glass tube, at its crack as it bursts | `glass_tube_shattered` |

Nothing of play follows either.

### What a look asks as play goes

What a look can see for itself is asked of the room as it steps; the whole of it is [in the reference](mod-api/reference.md).

Of the ground, at a pixel of `self:room()`:

- `colours_at(x, y)`: the colours of the tile drawn there, the most used first, for bits of the ground or the wall; and
  `colour_at(x, y)`, the colour of the one pixel of it there.
- `tile_picture_at(x, y)`: the picture the tile there is drawn with now, which `pen:picture_part` draws; of a tile whose pictures turn,
  as falling sand's do, the one it shows now.
- `pull_at(x, y)`: how the room's terrain pulls down there, as its sand does, nil where nothing does: how far it pulls each update
  (`speed`), whether it holds up what stands in it (`holds_up`, a pit's bottom), and whether it stops what moves up and down in it,
  which sinks by the pull alone (`stops_vertical_speed`).

Of the rest:

- `self:play_sound("samus_map_expand", 2)` has a sound heard, one of the game's or your own from `sounds/`, so many times as loud as it
  is. A look has one channel, so a new sound cuts off its last. It is apart from the game's sounds: nothing of play waits on it.
- `pen:value("names")` gives a number the pen's shader has: what the look's `values` give it, or what an option of your mod's, whose own
  `look.json` is laid over the look's, gives in their place. So your code can tell whether the option is on.
- `self:room():colour_effect_brightness(name)`: how bright the room's colour effect of that name (its `effect_name`) shows now, from its
  dimmest step's colours (0) to its brightest's (1), as its lightning's flash rises and falls; nil where none of the name runs.
- `self:room():player():does("boosting")`: what the player is doing, by [these names](mod-api/names.md#what-the-player-is-doing);
  and `self:room():player():charge_shown()`, the picture of the charge at her cannon.
- `self:room():enemies()`: its enemies, each with the pictures it shows (`pictures`), and how solid each of them is shown (`solidity`), whether a
  shot can hit it now where the display shows it (`hittable`), and, for a boss once it has risen to its fight, the boss it is
  (`boss`).
- `self:room():items_lying()`: the items lying in it, each with its body and the colours of the picture it shows now; and
  `self:room():shake()`, how hard the room shakes.

### A style of the HUD

A look `"of": "hud"` is a style of the HUD: the player chooses it at HUD in the graphics settings, beside CLASSIC and FLOATING,
and it is shown while it is chosen, in whatever room play is in, going on from room to room as one look.

```json
// looks/glass/look.json
{
  "of": "hud",
  "hud": { "name": "hud_style_glass", "inset": 2, "glows": true, "countdown": { "top": 26, "under_map": 64 } },
  "pens": {
    "shade": { "depth": "under_hud", "shader": "looks/glass/shade.gdshader", "covers": "view" },
    "marks": { "depth": "on_hud" },
    "glass": { "depth": "over_hud", "shader": "looks/glass/glass.gdshader", "covers": "view", "reads_hud": true }
  },
  "code": "looks/glass/glass.luau"
}
```

- The game goes on drawing the HUD, as FLOATING does: the energy, what is carried, the map and an escape's countdown.
  [`hud`](mod-api/world.md#lookhuddata) says what the style is called (`name`, some words of yours from `languages/`, or the words
  themselves) and how the HUD is laid out for it: how much further in from the display's edges, whether the energy and what is carried
  glow, and where the countdown stands.
- Its pens draw at [the HUD's depths](mod-api/names.md#hud-depths): under the HUD, over the game's covers too (`over_covers`), on it, or over it. They draw in the HUD's pixels, with
  nought at the corner of the standard screen; `view` is all of the display. They throw no bits.
- One pen at `under_hud` may read the room beneath it (`"reads_beneath": true`), as a room's pen does (`hint_screen_texture`), to blur
  or bend it. It reads the room as it is drawn and nothing of the HUD, which is drawn in a picture of its own. All your pens at
  `under_hud` are then drawn with the room, so the player's filter goes over them, and the pause screen and the screen's fades cover
  them. The copy it reads is made each frame the pen is shown: hide it (`pen:set_shown(false)`) while it has nothing to draw.
- A pen with `"reads_hud": true` is given the HUD as a picture as large as the display, `uniform sampler2D hud_picture`, with what your
  pens at `on_hud` drew. The HUD is then drawn nowhere else: your pen shows it, bent, coloured or a part at a time.
- `self:hud()` is what the HUD shows ([its facts](mod-api/reference.md)): the places of its parts, the item selected and the things carried, the countdown, the
  stations of the room and the work one is at, whether the energy is low and when the player was last hit. While the player's death is played,
  `death` says how long it has been and how long they have been going: the look clock holds through most of it, and `draw` alone is
  called, so draw by those counts. `pause` says how far a pause has come on or gone: the pages of the pause screen stay the game's, and
  a look draws what it has of its own over them or, as play darkens, over the room. Heat that
  hurts the player you are told of (`on_player_burned`). `raining` says whether rain falls on the room now, whichever look draws it. `self:room()` is the room play is in.
- `self:hud().energy` is the energy as the HUD draws it, each thing by the rectangle it takes up: its tanks (`tanks`), its two figures
  (`figures`), the reserve tanks beside them (`reserves`) and the mark that says they refill it by themselves (`auto`, nil while it is
  not drawn). So you can tell how far across it reaches. `amount` is how much there is and `shown` the value it shows as: after a
  change it rolls to the new amount as a counter's wheels turn, and is between two whole values meanwhile. The game draws it so.
- The game works out how else the HUD answers play and tells you, and that is yours to draw: the rest of the HUD's picture is at rest.
  `self:hud().countdown.bright` is how many times as bright as it is the countdown shows, more than 1 for a moment on each
  new second, and `self:hud().moved` how far the HUD lies from its place as it moves with the player: the energy (`energy`), what is
  in the middle (`middle`) and the map (`map`), each `x` and `y` in whole pixels. With REDUCED MOTION nothing rolls or moves.
- `self:hud().name` is the name of the area, station or boss the player has come to, nil while none is due or a countdown or a pause has
  its place: its `lines` as they are now, their letters settling, each with its place, lettering and colour for `pen:words`; its `rules`, as far as
  they have drawn outward; the rectangle it all takes up (`takes`), clear of the energy and the map; how long it has shown (`updates`) and shows for (`lasts`); and `reads`, true
  once it reads whole, when a sound of yours is due (`self:play_sound`): the game sounds a name only where it draws it itself.
- `self:hud().map` is the map of the area play is in, nil in a room on none: its cells (`cells`), each with its column and row, whether
  it has been explored or revealed by a station, whether it is secret, the picture the map draws it from now (which `pen:picture_part`
  draws) and the ways out of it that are walled up; how much of a room a cell takes (`cell_width`, `cell_height`); and the cell the
  room begins at (`room_column`, `room_row`) and the one the player is in (`player_column`, `player_row`). The list of cells is made
  each time you ask for it: ask once, as what you show begins.
- `draw_countdown(self, countdown)` draws an escape's countdown in the game's place, as the functions below do: the HUD shows it only
  where yours calls `self:draw_base()`, and it comes up anew as it is shown again.
- `draw_energy(self, energy)` draws the energy's tanks in the game's place, on a pen at `on_hud`, in the frame it is called in; its two
  figures and the rest of the energy's part stay the game's. It is handed how much there is (`amount`), the tanks as the game would draw
  them (`tanks`, each its place and whether it is full) and what a full and an empty one are drawn with (`full_tank`, `empty_tank`: a
  picture, or a square of a colour), the figures as the game draws them (`figures`, what each shows, its place and colour) and the colour
  of a leading nought.
- `draw_page(self, page)` draws [the pages of words](mod-api/names.md#pages-in-the-huds-style) the game shows in the style of the HUD, the
  game over page, the warning at Ceres and the map of a saved game, each frame one shows: its words are in `hud_picture`, and `page` says which it is, where
  its lines lie, how long it has shown and, once it goes, for how long. The look is made anew for each page, and its `step` and `draw`
  are not called there. The map of a saved game has pictures among its words, and the whole display for its first line: a later line lies
  over an earlier. It is made anew as the game is loaded and again as play comes up, while the page goes on, so draw by what `page` says alone. Left out, or with no pen that reads the HUD, the pages are the game's own.
- `"curves_banners": true` in `hud` has the band MODERN BANNERS shows messages on curve as a visor's glass does, and
  `"darkens_banners": false` leaves the display's corners as they are under it. An option of your mod's may give either: its own
  `look.json` is laid over the look's.
- A look that tells that a station's work is done names the station's messages in `tells_done`. The game leaves them out only where your mod
  also answers the decision `hud_tells_work_done` yes, since play then goes on without waiting for the message; so TAS SYNC keeps them.
- `self:words("name")` gives words in the player's language, `pen:words(text, x, y, "lettering/cut_4.json")` writes in one of the
  game's letterings, and `self:width_of(text, lettering)` measures them. Any look may use these.

The player's choice is kept while your mod is off, FLOATING being shown meanwhile. The project's Visor HUD mod
([`Mods/visor`](../Mods/visor)) is one whole.

### A look of a message

A look `"of": "message"` is shown with each message on the band of MODERN BANNERS, an item's or a station's notice, whatever the HUD.
It is made as the message is shown and gone with it. With MODERN BANNERS off the messages are in the cartridge's box, and it is not
made.

```json
// looks/runes/look.json
{
  "of": "message",
  "pens": { "letters": { "depth": "on_message", "shader": "looks/runes/ink.gdshader" } },
  "code": "looks/runes/runes.luau"
}
```

- `draw_message_words(self, message)` draws the band's words in the game's place, as the functions below do: every letter of them, the
  answers of a question among them. What is drawn among the words, a button's key or an item's icon, stays the game's, and so do the
  rule and the item's picture. Left out, or where yours calls `self:draw_base()`, the band draws its own words, an
  item's first in the Chozo's script, which decodes into the player's letters.
- Its pens draw [in the band's words](mod-api/names.md#message-depths), in the picture the band is drawn from: the band turns every colour in
  it to its own light, curves it, types its lines and glows about it. They draw in the pixels of the standard screen, and `view` is the
  part of it the band's words may be drawn in.
- `message`, which `self:message()` gives too, is [the message as a look sees it](mod-api/reference.md#seen_message): whether it is an
  item's (`message:is_item()`) or a notice; its lines (`message:lines()`), each with which of its words it is, where it lies, its
  letters and the keys of buttons among them; how much of each the band has typed (`message:typed()`); how long it is held for
  (`message:holds_for()`) and has been shown (`message:shown_for()`), in updates; and whether it is closing (`message:closing()`).
  `pen:words(letter.text, letter.x, letter.y, letter.lettering)` writes a letter where the band does, in the band's lettering.
- The words are drawn, and `draw` called before them, as the message is first shown, again as the answer chosen moves, and again after a
  `step` that calls `self:redraw()`, not each frame: what your pens drew stays, so ask only where it changes.
- The band shows each line no further across than its own words reach. Where what you draw of one is longer, say so as you draw it:
  `self:reaches(index, right)`, the line by its place in `message:lines()`, and how far across the screen yours reaches. The band shows
  that line so far, and is dark under it, until the words are drawn again; how long the line takes to be typed is as it was.
- A button's key is drawn beneath your pens. To have it elsewhere, take its rectangle out of the picture with a pen whose shader's
  `render_mode` is `blend_sub`, and draw one of your own.
- `step(self)` is called once for each update the message is shown, from the band's first showing until it is gone, though play is held
  under it and the look clock stands (`self:time()`, `self:updates()`): count by `message:shown_for()`. So it does the same however fast
  the display is.
- It names no rooms, has no passes and throws no bits, and its pens read nothing beneath them.

### Taking the game's place

A function of a look's code may take the place of the game's own drawing of something, the game's own looks among it: the
game's effects in depth are looks of the game's own, written in its code for speed, and a mod's look of the same function
takes their place as a higher mod's does. Leave it out, and the game draws as it does; give it, and yours is called in its
place; give it empty, and nothing is drawn there, the game's own look not either. Within it, `self:draw_base()` has the next
one down draw: a lower mod's look of the function, or the game's own look, and under them the thing's own picture. Within a
`draw_` function, `self:base_draws()` asks, with nothing drawn, whether `self:draw_base()` would have a look beneath draw the
thing in the game's place: a lower mod's look of the function counts as drawing, and the game's own look only where it would
draw that thing (the game's water draws only the liquid it is placed beside, and with the 3D effects on). So a look can draw
only what the game would have drawn its own look of, and leave the rest to their own pictures. There is nothing to list in
data.

What you can take the place of, by name:

- `draw_liquid(self, liquid)`: a room's liquid, which the game's own water (`real_water`) and lava or acid
  (`boiling_liquid`) draw in its place where a room places them; handed the liquid as a look sees it, its kind, where its
  surface lies and where it rests, its tide left out (`liquid:level()`), the colours of its picture, the most used first
  (`liquid:colours()`), and the colour its picture is drawn in on average (`liquid:average_colour()`). It also tells you what goes
  through the liquid, as the game works it out for its own look, so that yours need watch nobody: ask as you draw, as it is of the
  last update played.
  - `liquid:splashes()`, `liquid:splashes_until()` and `liquid:splashing()`: the last sixteen splashes thrown, each in the place
    `look:liquid_splash` takes it (the first as `splash0` and `crossing0`), when the last is over (`rings_until`), and how tall,
    how full and with what drops this liquid splashes.
  - `liquid:way()` and `liquid:way_until()`: of water, the last thirty-two points of the player's way under it, as
    `look:water_body` takes them (`trail0`, `trail_until`).
  - `liquid:drops()`: where what the splashes threw up lands back on the surface, on which update and how heavily.
  - `liquid:bodies()`: the player and the enemies near the surface: where each is across the room, how far it reaches to each side,
    how much of it lies under the surface and how far its top does, and where it lay as the frame before was drawn.
- `load_real_water(self, thing)`: the game's own water, which a room's liquid lays (`water_look`), or the room places by it
  (`"kind": "real_water"`).
- `load_boiling_liquid(self, thing)`: the game's own lava or acid, which a room's liquid lays (`boiling_look`), or the room
  places by it (`"kind": "boiling_liquid"`), with the lamps that give off its light.
- `load_liquid_lamps(self, liquid)`: the lamps over the game's own lava or acid alone, made the first frame they would
  shine, handed the liquid they are the lamps of as a look sees it; never asked where the liquid is not there. Should your
  look stop being shown, as the display changes, the game's are made, and let go of again, your function called anew, as
  yours is shown again. With it
  taken the game's lava or acid is drawn still, and lights no lamps of its own: light it yourself with `pen:light`,
  each frame it is to shine ([A look's light](#a-looks-light)).
- `load_heat_shimmer(self, thing)`: the game's own shimmer of a hot room's air, which its `room_heat` lays, or the room places
  itself (`"kind": "heat_shimmer"`), with the
  cartridge's swaying of what lies behind the room, which shows in its place with the 3D effects off.
- `load_real_fog(self, fog)`: the game's own fog through a room, or haze low over its floors (`"kind": "real_fog"`),
  with the cartridge's fog pictures, which show in its place with the 3D effects off: handed the fog as a look sees it,
  whether it is a low haze (`fog:low()`), how far it drifts each second, as its data file has it (`fog:drift_x()`,
  `fog:drift_y()`), and, for a low haze, where the ground lies beneath each tile as the game works it out
  (`fog:ground_at(column, row)`, its `top` at the tile's first pixel across and how far it `fall`s for each pixel across, nil
  where there is none; `fog:tile_size()`).
- `load_dripping_water(self, drips)`: the game's own water dripping from a ceiling (`"kind": "dripping_water"`), with the
  cartridge's drip blocks, which are drawn in its place with the 3D effects off: handed where its drips hang, as the game drips
  from them (`drips:drips()`, each with its `x` and `y` in the room's pixels).
- `load_falling_spores(self, thing)`: the game's own spores falling through a room (`"kind": "falling_spores"`), with the
  cartridge's spore pictures, which show in its place with the 3D effects off.
- `load_step_bubbles(self, toe)`: each burst of bubbles that rises where Samus steps running under water, made in play;
  handed where it rises from, her toe as the picture of her stride puts her foot down.
- `load_murder_beam(self, shot)`: the void the Murder Beam's charged shot tears in space, made with each such shot.
- `load_var_beam(self, shot)`: the VAR Beam's look of its shots, black and white, made with each shot.
- `load_chainsaw_spin(self, shot)`: the Chainsaw's shot spinning, made with each shot.
- `load_shot_in_depth(self, shot)`: a beam shot of Samus's drawn in depth, made with each shot. With it taken, the shot's
  own picture shows, as with the 3D effects off; so for each of these that follow.
- `load_blast_in_depth(self, seen)`: a blast drawn in depth (a shot's burst, a missile's or a bomb's explosion, an enemy's
  death), made with each; handed the shot it is the burst of, or else where it stands (`seen_position`).
- `load_spit_in_depth(self, seen)`: what an enemy spits, drawn in depth, made with each; handed the shot, the enemy (a
  rinka), or where it stands (an energy drop).
- `load_spark_in_depth(self, seen)`: a Wrecked Ship spark drawn in depth, made with each as it comes near the display;
  handed the shot, the enemy, or where it stands.
- `load_bolt_in_depth(self, seen)`: a space pirate's eye beam drawn in depth, made with each, handed the shot; and Samus's
  grapple beam drawn as a bolt, made with each line she shoots, handed her.
- `load_flare_in_depth(self, samus)`: the flare at Samus's cannon drawn in depth, made with each charge as it first glows;
  and the burst at her cannon her grapple beam leaves from, made with each line she shoots. Handed her, whose charge
  shows (`samus:charge_shown()`, the picture of it, nil while none shows) as the flare is made and not as the burst is.
- `load_power_bomb_in_depth(self, bomb)`: a power bomb's explosion drawn anew, the picture drawn in toward it and its ball of
  fire, made with each bomb as it is laid, handed it as a look sees a shot. With it taken, the bomb draws the cartridge's
  oval.
- `draw_power_bomb_blast(self, bomb)`: the cartridge's oval of a power bomb's blast, called each frame shown while the bomb
  is in the room, from the update it is laid: handed the bomb, where it lies (`bomb:position()`), how much of its fuse is
  left and how long it is (`bomb:fuse_left()`, `bomb:fuse_updates()`), whether its blast is under way (`bomb:exploding()`),
  the step of the blast shown now (`bomb:step()`, from nought, nil while none is) and whether that blast is the crystal
  flash's it started (`bomb:crystal_flash()`), and for each step of that blast the oval the game shows and its colour
  (`bomb:steps()`, `bomb:oval_at(step)`, `bomb:glow_at(step)`) and how far its hit reaches (`bomb:reach_steps()`,
  `bomb:reach_at(step)`), and how far down the blast reaches for how far across (`bomb:down_of(across)`). The bomb, its
  blast, its sound and what it hits are the game's; the oval is drawn only where your function calls `self:draw_base()`.
- `load_dust_crumble(self, enemy)`: an enemy a power bomb kills crumbling to dust, made as each dies, handed it. With it
  taken, its death shows as the cartridge's.
- `load_crumble_dust(self, dust)`: the dust falling from each picture of the game's crumbling to dust, made with the
  crumbling, handed the picture it falls from: `dust:piece()`, with where the foot of it is (`x`, `y`), how far either
  side of that its dust falls from (`wide`) and the update of the look clock its last row comes apart on (`ends`), as
  `self:updates()` counts them. With it taken, the picture crumbles with no dust of the game's.
- `load_morph_ball_in_depth(self, item)`: the Morph Ball lying in its room as a 3D model, made as its item is first known to
  be the Morph Ball, handed the item as a look sees a thing of the room. With it taken, the item's own pictures show.
- `draw_ceres_steam_up(self, vent)`, and `draw_ceres_steam_down`, `draw_ceres_steam_left`, `draw_ceres_steam_right`: a
  steam vent, by the name of its definition's file (`objects/ceres_steam_up.json`), which the game's steam draws in its
  place. Its pictures are made clear, and play goes on reading them. Handed the vent as a look sees it: where it is
  (`vent:position()`), its definition (`vent:definition()`), whether it jets now (`vent:jets()`, its jet bursting, lengthening
  or full) and which way it points (`vent:way_x()`, `vent:way_y()`, a step of one, nil while it shows nothing).
- `draw_glass_tube(self, tube)`: Maridia's glass tube, by the name of its definition's file (`objects/glass_tube.json`), each
  frame shown while it is in the room: handed the tube as a look sees it, the picture each of its shards shows now where it is
  drawn, and the mirror image across the tube of each shard shown at both (`tube:shards()`, each as a picture the game showed,
  which `pen:picture_seen` draws). Its shards' and bubbles' pictures are made clear while your function draws in its place; the
  tube, its bursting and its sounds are the game's. As it bursts it shows the cue `glass_tube_shattered`.
- `draw_<name>(self, effect)` for an effect the game plays from a data file, by that file's name, as `draw_big_dust_cloud`
  for `effects/big_dust_cloud.json`: handed the effect as a look sees it, the middle of its picture, that picture as a picture
  the game showed (`effect:picture_seen()`, which `pen:picture_seen` draws, nil while it shows none), its colours and the
  step of its timeline it shows (`effect:step()`, from nought, as its file lists them). Its pictures are made clear while
  your function draws in its place.
- `draw_diving_splash(self, effect)` and `draw_lava_spray(self, effect)`: the splash the game leaves where the player's feet cross the
  surface of water, and of lava or acid, handed as any effect is. Where the game's own water, lava or acid is drawn, it throws a
  splash of its own in their place, a crown, a jet and drops, on the game's pixels; with yours in its place it throws none for
  the player's feet, and still those of enemies, of wading and of a head coming up. With `draw_liquid` taken and not these, the
  cartridge's splash shows.
- `draw_bubbles(self, effect)`: the bubbles of Samus's breath under water, handed as any effect is. Beside the game's own water,
  whatever draws the liquid, the game draws a puff of bubbles of its own in their place, just over the liquid.
- `draw_mother_brain_glass_shard(self, shard)`: a shard of Mother Brain's glass as it flies, by the name of its data file
  (`bosses/mother_brain_glass_shard.json`): handed the shot as a look sees it, where it is, the middle of its picture and
  the step of its timeline it shows (`shard:step()`). Its pictures are made clear while your function draws in its place.
- `draw_<name>(self, shot)` for a shot launched from the data file of a kind of shot, by that file's name, as
  `draw_bomb_burst` for the burst of Samus's bomb (`samus/shots/bomb_burst.json`): handed the shot as a look sees it, as
  the glass's shard is, and the picture it shows as a picture the game showed (`shot:picture_seen()`, which `pen:picture_seen`
  draws, nil while it shows none). Its pictures are made clear while your function draws in its place.
- `draw_eye_door_spit(self, spit)`: what the eye of an eye door spits, by the name of its data file
  (`enemies/eye_door_spit.json`), forming, flying and bursting: handed the shot as a look sees it, and which of its timelines
  it plays, by its file (`spit:timeline()`), as it is spat (`enemies/eye_door_spit/fired.json`), bursts on the room
  (`enemies/eye_door_spit/burst.json`) or is struck by a shot (`enemies/eye_door_spit/shot.json`). Its pictures are made clear
  while your function draws in its place.
- `draw_pickup(self, drop)`: a drop lying in the room, what an enemy leaves to be taken, each by this one name: handed the
  drop as a look sees it, what of the room it takes up (`drop:body()`, as you are told it when it is taken or runs out), the
  picture it shows now (`drop:picture()`, by its path) and where what it shows lies (`drop:picture_rect()`), that
  picture as an enemy's are handed as it dies (`drop:picture_seen()`, which `pen:picture_seen` draws and whose `pixels()` gives
  each pixel of it drawn, where and in what colour; draw a drop by this one, as a Missile or a Super Missile left shows part of
  the picture of one flying, turned to point up, which `drop:picture()` names as its file has it), whether
  that picture is its flash (`drop:flashes()`) and how long it has left (`drop:updates_left()`). Its picture is made clear
  while your function draws in its place. As it is left you are told `on_drop_made(self, x, y, made)`, with the drop
  (`made.drop`, the same as `draw_pickup` is handed) and the enemy it came from (`made.enemy`, the same as its death was told
  with, whether it left the drop as it died or its remains left it after; nil for a drop no enemy left); as it goes,
  `on_drop_taken` or, its time run out, `on_drop_ran_out`.
- `draw_<name>(self, remains)` for what an enemy leaves where it died, by the name of the data file of the death it plays, as
  `draw_enemy_death_small` for `effects/enemy_death_small.json`: handed the remains as a look sees them, where they lie
  (`remains:position()`, where the enemy stood as its death is told), the middle of the picture they show
  (`remains:middle()`) and whether the game shows the death crumbling to dust in their place (`remains:crumbles()`, as it
  shows an enemy a power bomb kills with the 3D effects on), settled before your look first draws them. Their pictures are
  made clear while your function draws in their place.
- `load_particle_rain(self, rain)`: the game's own rain, which the Landing Site places (`"kind": "particle_rain"`), with
  its far rain behind the room, its splashes, the bolt that strikes as the lightning flashes and the sky it lifts out of the dark,
  and the cartridge's rain pictures, which show in its place with the 3D effects off: handed the
  rain as a look sees it, whether it falls now (`rain:falls()`), always at the beginning and otherwise as the session's weather
  rains, as the game's rain would.

- `load_<name>(self, thing)` for a thing a room places that is only looked at, as the rain (`load_particle_rain`): the
  game's is not made while your look is shown, and your look draws in its place with its own pens and passes. It is handed
  what it takes the place of as a look sees it, where the game gives that, as it gives the rain, and otherwise the name the
  room's file gives the thing. It is called once, as the thing would be made: as the room is set up, or, for a thing the
  game makes in play, in the middle of the update that makes it, before that update's `step`. Should
  your look stop being shown in the room, as the display changes, the game's is made, and let go of again as yours is
  shown again.
- `draw_<name>(self, thing)` for a thing play needs, as the room's liquid (`draw_liquid`), called each frame shown and given
  the thing as a look sees it: the thing is still there, and its sound and what it does are the game's; what is drawn of it
  is yours, and the game's only where your function calls `self:draw_base()`.

## When something is wrong

A file of a mod is read when the game needs it, and code runs when it is called, so a mistake is met where it is. Play then stops
on a screen that says which mod, which file, which line where there is one, and what is wrong, with **TITLE** and **MODS**
beneath. The whole error is in the game's log.

**While you make a mod,** start the game with your mod's folder: `SuperMetroidRebirth.exe --mod="C:\path\to\my-mod"`. It is played
with where it lies, for that run alone, and nothing is installed. On your mod's page **READ AGAIN** takes its files as they are
now, code and all, with no restart. (It stands in **UPDATE**'s place, for a mod with no `source`.)

## Saved games

A saved game holds nothing of mods. It is played with them as the player's MODS page has them: your mod on or off, its options as
they are there, at the version installed. So an update of your mod reaches every game, and a game may go on without it: one saved in a
room of yours cannot be played until the mod is on again.

## Mods that need each other

In the manifest, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` names the mods yours needs switched on, with the versions that
serve, and `"conflicts": ["other-mod"]` those it cannot be beside. The player is told, and your mod is left out until it is
put right.
