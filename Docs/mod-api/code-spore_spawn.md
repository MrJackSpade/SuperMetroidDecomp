# What the game offers mods' code: spore_spawn

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spore_spawn

Spore Spawn: a great pod hanging on a stalk from the ceiling of its chamber. It lowers itself, then swings in a figure of eight, shut tight, while the ceiling rains spores; every so often it stops and opens, and only then can its core be hurt. Each hurt sends it swinging the other way, faster once it is weak, and shows how hurt it is in its colours. Killed, it drifts back to the middle, hardens into a husk Samus can climb, and the ceiling above it crumbles.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spore_spawn: what you can call

#### `self:husk()`

Whether this is the husk left after the fight: solid, still and harmless.

**Gives** boolean.

#### `self:set_husk(husk)`

Sets it: whether this is the husk left after the fight: solid, still and harmless.

| Given | Written as | What it is |
| --- | --- | --- |
| `husk` | boolean | Whether this is the husk left after the fight: solid, still and harmless. |

#### `self:arena_view()`

The floor the view's top is kept at or below until it dies, so that the view does not rise above its chamber; empty for none. It is not in the room in a randomizer game, where Samus may come in above the chamber.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_arena_view(arena_view)`

Sets it: the floor the view's top is kept at or below until it dies, so that the view does not rise above its chamber; empty for none. It is not in the room in a randomizer game, where Samus may come in above the chamber.

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_view` | something of the game's own, to keep and to give back | The floor the view's top is kept at or below until it dies, so that the view does not rise above its chamber; empty for none. It is not in the room in a randomizer game, where Samus may come in above the chamber. |

#### `self:hold_place()`

Takes one of the room's places for what enemies launch, for a part of it; null when none is free.

**Gives** something of the game's own, to keep and to give back or nil: what holds the place; none when no place is free.

#### `self:react_while_flashing()`

What a hit on its core does while it flashes hurt: it swings, faster once weak, and the first of an opening shuts it.

#### `self:show_hardening(shade)`

Shows it, its stalk and the room's own pictures, its level and its background, in the colours of a step of its hardening, at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The step's name in its data; one its data does not have throws. |

#### `self:show_own_colours(body, stalk)`

Shows its body and its stalk in other colours at once, in place of those it showed them in before.

| Given | Written as | What it is |
| --- | --- | --- |
| `body` | something of the game's own, to keep and to give back | The change of its body's colours. |
| `stalk` | something of the game's own, to keep and to give back | The change of its stalk's colours, shown on each link. |

#### `self:scatter(effect, across_bits, down_bits, centre_across, centre_down, holds_place?)`

Leaves an effect at a random place about itself: a fresh number gives how far across and down, within the given bit widths, less the centring. One that holds a place is not made when the room has none free, and is the cartridge's dust, gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for none, a number being drawn all the same. |
| `across_bits` | whole number | How many binary digits of the number, from its lowest, are how far across it lies, in pixels. |
| `down_bits` | whole number | How many of its digits, from its ninth, are how far down. |
| `centre_across` | whole number | What is taken off how far across. |
| `centre_down` | whole number | What is taken off how far down. |
| `holds_place` | boolean; may be left out | Whether it holds one of the room's places for what enemies launch while it plays. |

#### `self:release_spores()`

Counts each emitter's wait down, and opens any whose wait has run out.

#### `self:show_shell_parts()`

Puts its stalk and its emitters where they are, and lets go the spore of any emitter that has opened. The links of its stalk run from the ceiling to where it is now: the first at the ceiling, the others a quarter, a half and three quarters of the way from the stalk's bend.

#### `self:emitter_wait()`

How many updates each emitter waits before it lets out another spore; at none it opens.

**Gives** table, a list of whole number.

#### `self:emitter_players()`

What each emitter plays; null for one that is not there.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:emitters()`

Where each emitter is from the middle it swings about, and whether its spores first drift left.

**Gives** table, a list of table of `place_x`, `place_y`, `drifts_left`.

#### `self:core_takes_shots_in()`

Whether its core can be hurt in each of its poses, by the pose's name.

**Gives** table of boolean by text.

#### `self:ceiling_crumble()`

The change to the terrain that brings the ceiling above it down as it dies; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_ceiling_crumble(ceiling_crumble?)`

Sets it: the change to the terrain that brings the ceiling above it down as it dies; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceiling_crumble` | something of the game's own, to keep and to give back; may be left out | The change to the terrain that brings the ceiling above it down as it dies; null until its values are read. |

#### `self:health_shades()`

The colours of its body and its stalk as hurt as it may be, most health first, by the least health each is shown at.

**Gives** something of the game's own, to keep and to give back.

#### `self:hardening()`

Each step of its hardening, in turn: the step's name, and its body, its stalk and the room's own pictures in its colours.

**Gives** table, a list of table of `shade`, `body`, `stalk`, `room`.

#### `self:moving()`

How it moves.

**Gives** one of "idle", "descending", "swinging", "setup_death", "dying".

#### `self:set_moving(moving)`

Sets it: how it moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `moving` | one of "idle", "descending", "swinging", "setup_death", "dying" | How it moves. |

#### `self:centre()`

Where the room placed it, in the middle of its chamber: what it swings about and dies at.

**Gives** x: number, y: number.

#### `self:set_centre(x, y)`

Sets it: where the room placed it, in the middle of its chamber: what it swings about and dies at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the room placed it, in the middle of its chamber: what it swings about and dies at. Across. |
| `y` | number | Where the room placed it, in the middle of its chamber: what it swings about and dies at. Down. |

#### `self:angle()`

How far round its swing it is, as an angle.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: how far round its swing it is, as an angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | How far round its swing it is, as an angle. |

#### `self:radius()`

How wide it swings, in pixels from the middle.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how wide it swings, in pixels from the middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How wide it swings, in pixels from the middle. |

#### `self:turn()`

How far round its swing goes each update, in steps of an angle; the other way, where less than nothing.

**Gives** whole number.

#### `self:set_turn(turn)`

Sets it: how far round its swing goes each update, in steps of an angle; the other way, where less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far round its swing goes each update, in steps of an angle; the other way, where less than nothing. |

#### `self:spores_held_back()`

Whether no more spores are let out, as its timeline has it.

**Gives** boolean.

#### `self:set_spores_held_back(spores_held_back)`

Sets it: whether no more spores are let out, as its timeline has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `spores_held_back` | boolean | Whether no more spores are let out, as its timeline has it. |

#### `self:hurt_this_opening()`

Whether its core has been hurt since it last opened, after which another hurt does not shut it again.

**Gives** boolean.

#### `self:set_hurt_this_opening(hurt_this_opening)`

Sets it: whether its core has been hurt since it last opened, after which another hurt does not shut it again.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_this_opening` | boolean | Whether its core has been hurt since it last opened, after which another hurt does not shut it again. |

#### `self:dying()`

Whether it has been killed; it stays in the room as a husk.

**Gives** boolean.

#### `self:set_dying(dying)`

Sets it: whether it has been killed; it stays in the room as a husk.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying` | boolean | Whether it has been killed; it stays in the room as a husk. |

#### `self:hardened()`

Whether, killed, it has hardened into the husk, solid and met by shots again.

**Gives** boolean.

#### `self:set_hardened(hardened)`

Sets it: whether, killed, it has hardened into the husk, solid and met by shots again.

| Given | Written as | What it is |
| --- | --- | --- |
| `hardened` | boolean | Whether, killed, it has hardened into the husk, solid and met by shots again. |

#### `self:core_takes_shots()`

Whether its core can be hurt in the pose it is in.

**Gives** boolean.

#### `self:set_core_takes_shots(core_takes_shots)`

Sets it: whether its core can be hurt in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `core_takes_shots` | boolean | Whether its core can be hurt in the pose it is in. |

#### `self:stalk()`

What every link of its stalk plays; null until it is in its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_stalk(stalk?)`

Sets it: what every link of its stalk plays; null until it is in its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `stalk` | something of the game's own, to keep and to give back; may be left out | What every link of its stalk plays; null until it is in its room. |

#### `self:stalk_holds()`

What holds each link of its stalk's place among the room's places for what enemies launch, for good: on the cartridge each is a shot of its own. Null for a link the room had no place for, which is not there.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:emitter_holds()`

What holds each emitter's place among the room's places for what enemies launch, until it dies: on the cartridge each is a shot of its own. Null for an emitter the room had no place for, which is not there and lets out nothing.

**Gives** table, a list of something of the game's own, to keep and to give back.

### spore_spawn: what your code may give

#### `husk(self)`

Whether this is the husk left after the fight: solid, still and harmless.

**Gives** boolean.

#### `arena_view(self)`

The floor the view's top is kept at or below until it dies, so that the view does not rise above its chamber; empty for none. It is not in the room in a randomizer game, where Samus may come in above the chamber.

**Gives** something of the game's own, to keep and to give back.

#### `hold_place(self)`

Takes one of the room's places for what enemies launch, for a part of it; null when none is free.

**Gives** something of the game's own, to keep and to give back or nil: what holds the place; none when no place is free.

#### `react_while_flashing(self)`

What a hit on its core does while it flashes hurt: it swings, faster once weak, and the first of an opening shuts it.

#### `show_hardening(self, shade)`

Shows it, its stalk and the room's own pictures, its level and its background, in the colours of a step of its hardening, at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The step's name in its data; one its data does not have throws. |

#### `show_own_colours(self, body, stalk)`

Shows its body and its stalk in other colours at once, in place of those it showed them in before.

| Given | Written as | What it is |
| --- | --- | --- |
| `body` | something of the game's own, to keep and to give back | The change of its body's colours. |
| `stalk` | something of the game's own, to keep and to give back | The change of its stalk's colours, shown on each link. |

#### `scatter(self, effect, across_bits, down_bits, centre_across, centre_down, holds_place)`

Leaves an effect at a random place about itself: a fresh number gives how far across and down, within the given bit widths, less the centring. One that holds a place is not made when the room has none free, and is the cartridge's dust, gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for none, a number being drawn all the same. |
| `across_bits` | whole number | How many binary digits of the number, from its lowest, are how far across it lies, in pixels. |
| `down_bits` | whole number | How many of its digits, from its ninth, are how far down. |
| `centre_across` | whole number | What is taken off how far across. |
| `centre_down` | whole number | What is taken off how far down. |
| `holds_place` | boolean | Whether it holds one of the room's places for what enemies launch while it plays. |

#### `release_spores(self)`

Counts each emitter's wait down, and opens any whose wait has run out.

#### `show_shell_parts(self)`

Puts its stalk and its emitters where they are, and lets go the spore of any emitter that has opened. The links of its stalk run from the ceiling to where it is now: the first at the ceiling, the others a quarter, a half and three quarters of the way from the stalk's bend.
