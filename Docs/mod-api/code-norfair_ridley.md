# What the game offers mods' code: norfair_ridley

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## norfair_ridley

Ridley's fight in its lair in Norfair. Once it has shown itself and the lava has risen it picks its attacks by what Samus is doing: a long swoop across the room; bouncing on its tail like a pogo stick, breathing fire every other bounce; sweeping from wall to wall when she spin jumps; or lunging to seize her, carry her up and drop her. A power bomb sends it lunging at once, or out of the blast's way. The more it is hurt the harder it flies. With its health gone it fights on until a lunge takes hold of her or ten have missed; then it roars, blows apart, and the lava drains away.

It has all a [ridley](code-ridley.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### norfair_ridley: what you can call

#### `self:told_of_liquid()`

What is told "rise" as the room comes out of the dark and "drain" as his death roar ends: what sends the room's liquid up for the fight and away after it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_liquid(told_of_liquid)`

Sets it: what is told "rise" as the room comes out of the dark and "drain" as his death roar ends: what sends the room's liquid up for the fight and away after it.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_liquid` | something of the game's own, to keep and to give back | What is told "rise" as the room comes out of the dark and "drain" as his death roar ends: what sends the room's liquid up for the fight and away after it. |

#### `self:told_of_arena()`

What shows the arena's colours for him. It is told "hidden" as he is set up: the arena's own pictures are hidden in black. It is told "reveal_" and a step's number, counted from none, as the room comes out of the dark a step at a time; the last stays.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_arena(told_of_arena)`

Sets it: what shows the arena's colours for him. It is told "hidden" as he is set up: the arena's own pictures are hidden in black. It is told "reveal_" and a step's number, counted from none, as the room comes out of the dark a step at a time; the last stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_arena` | something of the game's own, to keep and to give back | What shows the arena's colours for him. It is told "hidden" as he is set up: the arena's own pictures are hidden in black. It is told "reveal_" and a step's number, counted from none, as the room comes out of the dark a step at a time; the last stays. |

#### `self:arena_entry()`

Where it makes for as it leaves the ground, and its fight begins.

**Gives** x: number, y: number.

#### `self:death_spot()`

Where it dies, in the middle of the room.

**Gives** x: number, y: number.

#### `self:meet_shots_with_tail_armour()`

Tries her shots against the armour of his tail where the tail now lies, as the cartridge does once his tail has moved, late in his own turn: the tip and the joint behind it stop the first shot that reaches them, unless he passes through her shots altogether just then.

#### `self:read_norfair_values()`

Reads what he is given for his fight in Norfair.

#### `self:enter_norfair()`

Sets it up for its fight in Norfair.

#### `self:norfair_may_take_off()`

Whether it may take off yet in Norfair: once the room has come out of the dark.

**Gives** boolean: true once it may.

#### `self:behave_in_norfair(hurt)`

One update of it in Norfair; `hurt` says its hurt holds, which is not as long as its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether its hurt holds: it then acts only every other update. |

#### `self:power_bomb_is_out()`

Whether a power bomb of Samus's lies waiting or is going off.

**Gives** boolean: true while there is one.

#### `self:power_bomb()`

The power bomb of Samus's that lies waiting or is going off; null with none.

**Gives** shot or nil: the power bomb; none while there is none.

#### `self:update_intangibility()`

Out of the window in which it meets Samus it cannot touch or be touched.

#### `self:is_in_touch_window()`

Whether it lies in the window in which it meets Samus: from its margins left of and above the view's corner, as wide and as tall as the window, the far edges outside, and nothing above or left of the room. The display's too without TAS SYNC (about play).

**Gives** boolean: true while it can meet her.

#### `self:step_fight(samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it fights. |

#### `self:select_attack(samus)`

Picks its next attack by what Samus is doing, and begins it at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what they are doing and how low they are. |

#### `self:across(facing_left, turning, facing_right)`

A place across the room that depends on the way it faces: left, turning, or right.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_left` | whole number | The place when it faces left, in pixels. |
| `turning` | whole number | The place while it turns about. |
| `facing_right` | whole number | The place when it faces right. |

**Gives** whole number: the place for the way it faces now.

#### `self:swoop(turn, heading_facing_right, speed, next_updates)`

One update of a leg of its swoop: its heading turns, by 256ths of a step, toward an angle given for when it faces right, and its speed moves toward a speed. Returns whether the leg is over, when whoever asked goes on to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading_facing_right` | whole number | The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left. |
| `speed` | number | The speed it moves toward, in pixels an update. |
| `next_updates` | whole number | How many updates the leg that follows lasts. |

**Gives** boolean: true once the leg is over.

#### `self:turn_to_face_room()`

Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn after two updates where it starts the rest after one, the picture he shows held meanwhile.

#### `self:begin_pogo()`

Begins its bouncing on its tail.

#### `self:launch_pogo()`

Throws it up from a bounce, by one of the four launches its health allows.

#### `self:choose_pogo_way(samus)`

Picks the way its next bounce goes: back from an edge, and otherwise nearly always toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it bounces toward. |

#### `self:step_pogo_tail()`

The tail's part in the pogo: it swings round to point down, bounces, draws up and stabs.

#### `self:tail_touches_terrain()`

Whether the end of its tail has reached the floor.

**Gives** boolean: true while it is against the floor.

#### `self:probe(at_x, at_y)`

Whether the pixel at a place is solid, a slope counting as a wall whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

**Gives** boolean: true for a solid pixel.

#### `self:can_seize(samus)`

Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held in place by it or against a wall by it), damage boosting, or seized by Draygon.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked whether they can be carried off. |

**Gives** boolean: true while it can take hold of her.

#### `self:from_claws(samus)`

How far Samus is from its claws, by the whole pixels each is on: the cartridge measures between the two whole places, and what part of a pixel either is at takes no part.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose middle is measured to. |

**Gives** across: whole number, down: whole number: how far across and how far down she is from them, in whole pixels.

#### `self:claws_reach(samus, across, down)`

Whether its claws are within a reach of Samus's body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it would seize or strike, her body as large as her pose makes it. |
| `across` | whole number | How far beyond her body's side the claws may be, in pixels. |
| `down` | whole number | How far above or below her body they may be, in pixels. |

**Gives** boolean: true while she is within that reach.

#### `self:seize(samus)`

Takes hold of Samus. With its health gone that is the end of it; otherwise it carries her off.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held as she is from now until she is let go. |

#### `self:step_to_death_spot()`

Makes for the middle of the room, where it dies.

#### `self:begin_carry()`

Begins carrying Samus up toward a side of the room.

#### `self:carry_samus(samus)`

Keeps Samus in its claws, drawing her in to them a little each update. She is put on the whole pixel the claws' whole place and her hold give, and keeps what part of a pixel she was at, as the cartridge sets only the whole of her place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds. |

#### `self:let_samus_go()`

Lets Samus go, with a lash of its tail after her.

#### `self:miss_lunge()`

A lunge that did not take hold: with its health gone and its lunges spent it dies; otherwise it hovers, or gets out of a power bomb's way.

#### `self:dodge()`

Keeps to the corner of the room farthest from a power bomb until it is over.

#### `self:begin_dying()`

Begins its death, if its health is gone: it makes for the middle of the room.

#### `self:begin_death_roar()`

Begins its last roar, whether or not it has reached the middle of the room.

#### `self:kept_maps()`

The session's explored maps the cartridge keeps, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_kept_maps(kept_maps)`

Sets it: the session's explored maps the cartridge keeps, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `kept_maps` | something of the game's own, to keep and to give back | The session's explored maps the cartridge keeps, handed as this is made. |

#### `self:arena_reveal_words()`

The word that has his arena shown at each step of its coming out of the dark, by the step's number (told of arena).

**Gives** table, a list of text.

#### `self:set_arena_reveal_words(arena_reveal_words)`

Sets it: the word that has his arena shown at each step of its coming out of the dark, by the step's number (told of arena).

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_reveal_words` | table, a list of text | The word that has his arena shown at each step of its coming out of the dark, by the step's number (told of arena). |

#### `self:arena_hidden()`

The arena's own pictures hidden in black, and each step of their coming out of the dark.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_arena_hidden(arena_hidden)`

Sets it: the arena's own pictures hidden in black, and each step of their coming out of the dark.

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_hidden` | something of the game's own, to keep and to give back | The arena's own pictures hidden in black, and each step of their coming out of the dark. |

#### `self:arena_reveal()`

The arena's colours at each step of its coming out of the dark, in order; the last stays.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:bands()`

The bands of its health, lowest first: the first it is below holds.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:armour_meets_shots()`

Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

**Gives** boolean.

#### `self:set_armour_meets_shots(armour_meets_shots)`

Sets it: whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `armour_meets_shots` | boolean | Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn. |

#### `self:armour_stopped()`

Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

**Gives** boolean.

#### `self:set_armour_stopped(armour_stopped)`

Sets it: whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `armour_stopped` | boolean | Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn. |

#### `self:phase()`

What it is doing in Norfair, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:mode()`

How its fight in Norfair stands.

**Gives** one of "not_fighting", "fighting", "power_bomb_dodge", "dying".

#### `self:set_mode(mode)`

Sets it: how its fight in Norfair stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `mode` | one of "not_fighting", "fighting", "power_bomb_dodge", "dying" | How its fight in Norfair stands. |

#### `self:band()`

The band its health is in; set as it comes into its room in Norfair, and not before.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_band(band)`

Sets it: the band its health is in; set as it comes into its room in Norfair, and not before.

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | something of the game's own, to keep and to give back | The band its health is in; set as it comes into its room in Norfair, and not before. |

#### `self:timer()`

How many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop. |

#### `self:swoop_timer()`

How many more updates the leg of its swoop lasts.

**Gives** whole number.

#### `self:set_swoop_timer(swoop_timer)`

Sets it: how many more updates the leg of its swoop lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_timer` | whole number | How many more updates the leg of its swoop lasts. |

#### `self:reveal_left()`

How many more updates its arena takes to come out of the dark, before which it does not take off.

**Gives** whole number.

#### `self:set_reveal_left(reveal_left)`

Sets it: how many more updates its arena takes to come out of the dark, before which it does not take off.

| Given | Written as | What it is |
| --- | --- | --- |
| `reveal_left` | whole number | How many more updates its arena takes to come out of the dark, before which it does not take off. |

#### `self:hold()`

The hold its claws have on Samus while it carries her.

**Gives** something of the game's own, to keep and to give back.

#### `self:grab_offset()`

How far from its claws it holds Samus, which draws in to nothing.

**Gives** x: number, y: number.

#### `self:set_grab_offset(x, y)`

Sets it: how far from its claws it holds Samus, which draws in to nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far from its claws it holds Samus, which draws in to nothing. Across. |
| `y` | number | How far from its claws it holds Samus, which draws in to nothing. Down. |

#### `self:target_field()`

Where it carries Samus to before it rises with her.

**Gives** x: number, y: number.

#### `self:set_target_field(x, y)`

Sets it: where it carries Samus to before it rises with her.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it carries Samus to before it rises with her. Across. |
| `y` | number | Where it carries Samus to before it rises with her. Down. |

#### `self:pogo_bounces()`

How many times it has bounced since it last breathed fire as it did.

**Gives** whole number.

#### `self:set_pogo_bounces(pogo_bounces)`

Sets it: how many times it has bounced since it last breathed fire as it did.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_bounces` | whole number | How many times it has bounced since it last breathed fire as it did. |

#### `self:pogo_way()`

The way across its bounces go.

**Gives** one of "left", "right".

#### `self:set_pogo_way(pogo_way)`

Sets it: the way across its bounces go.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_way` | one of "left", "right" | The way across its bounces go. |

#### `self:pogo_rise_gain()`

The speed down it gains each update as it rises from this bounce.

**Gives** number.

#### `self:set_pogo_rise_gain(pogo_rise_gain)`

Sets it: the speed down it gains each update as it rises from this bounce.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_rise_gain` | number | The speed down it gains each update as it rises from this bounce. |

#### `self:pogo_fall_gain()`

The speed down it gains each update as it falls to the next.

**Gives** number.

#### `self:set_pogo_fall_gain(pogo_fall_gain)`

Sets it: the speed down it gains each update as it falls to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_fall_gain` | number | The speed down it gains each update as it falls to the next. |

#### `self:hurt_lag()`

How far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8.

**Gives** whole number.

#### `self:set_hurt_lag(hurt_lag)`

Sets it: how far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_lag` | whole number | How far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8. |

#### `self:death_lunges_made()`

How many lunges it has made with its health gone.

**Gives** whole number.

#### `self:set_death_lunges_made(death_lunges_made)`

Sets it: how many lunges it has made with its health gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_lunges_made` | whole number | How many lunges it has made with its health gone. |

#### `self:scattered_drops()`

What it scatters when it is gone.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_scattered_drops(scattered_drops)`

Sets it: what it scatters when it is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `scattered_drops` | something of the game's own, to keep and to give back | What it scatters when it is gone. |

#### `self:drop_scatter()`

Where about it its drops are scattered.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drop_scatter(drop_scatter)`

Sets it: where about it its drops are scattered.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop_scatter` | something of the game's own, to keep and to give back | Where about it its drops are scattered. |

### norfair_ridley: what your code may give

#### `told_of_liquid(self)`

What is told "rise" as the room comes out of the dark and "drain" as his death roar ends: what sends the room's liquid up for the fight and away after it.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_arena(self)`

What shows the arena's colours for him. It is told "hidden" as he is set up: the arena's own pictures are hidden in black. It is told "reveal_" and a step's number, counted from none, as the room comes out of the dark a step at a time; the last stays.

**Gives** something of the game's own, to keep and to give back.

#### `arena_entry(self)`

Where it makes for as it leaves the ground, and its fight begins.

**Gives** x: number, y: number.

#### `death_spot(self)`

Where it dies, in the middle of the room.

**Gives** x: number, y: number.

#### `meet_shots_with_tail_armour(self)`

Tries her shots against the armour of his tail where the tail now lies, as the cartridge does once his tail has moved, late in his own turn: the tip and the joint behind it stop the first shot that reaches them, unless he passes through her shots altogether just then.

#### `read_norfair_values(self)`

Reads what he is given for his fight in Norfair.

#### `enter_norfair(self)`

Sets it up for its fight in Norfair.

#### `norfair_may_take_off(self)`

Whether it may take off yet in Norfair: once the room has come out of the dark.

**Gives** boolean: true once it may.

#### `behave_in_norfair(self, hurt)`

One update of it in Norfair; `hurt` says its hurt holds, which is not as long as its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether its hurt holds: it then acts only every other update. |

#### `power_bomb_is_out(self)`

Whether a power bomb of Samus's lies waiting or is going off.

**Gives** boolean: true while there is one.

#### `power_bomb(self)`

The power bomb of Samus's that lies waiting or is going off; null with none.

**Gives** shot or nil: the power bomb; none while there is none.

#### `update_intangibility(self)`

Out of the window in which it meets Samus it cannot touch or be touched.

#### `is_in_touch_window(self)`

Whether it lies in the window in which it meets Samus: from its margins left of and above the view's corner, as wide and as tall as the window, the far edges outside, and nothing above or left of the room. The display's too without TAS SYNC (about play).

**Gives** boolean: true while it can meet her.

#### `step_fight(self, samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it fights. |

#### `select_attack(self, samus)`

Picks its next attack by what Samus is doing, and begins it at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what they are doing and how low they are. |

#### `across(self, facing_left, turning, facing_right)`

A place across the room that depends on the way it faces: left, turning, or right.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_left` | whole number | The place when it faces left, in pixels. |
| `turning` | whole number | The place while it turns about. |
| `facing_right` | whole number | The place when it faces right. |

**Gives** whole number: the place for the way it faces now.

#### `swoop(self, turn, heading_facing_right, speed, next_updates)`

One update of a leg of its swoop: its heading turns, by 256ths of a step, toward an angle given for when it faces right, and its speed moves toward a speed. Returns whether the leg is over, when whoever asked goes on to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading_facing_right` | whole number | The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left. |
| `speed` | number | The speed it moves toward, in pixels an update. |
| `next_updates` | whole number | How many updates the leg that follows lasts. |

**Gives** boolean: true once the leg is over.

#### `turn_to_face_room(self)`

Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn after two updates where it starts the rest after one, the picture he shows held meanwhile.

#### `begin_pogo(self)`

Begins its bouncing on its tail.

#### `launch_pogo(self)`

Throws it up from a bounce, by one of the four launches its health allows.

#### `choose_pogo_way(self, samus)`

Picks the way its next bounce goes: back from an edge, and otherwise nearly always toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it bounces toward. |

#### `step_pogo_tail(self)`

The tail's part in the pogo: it swings round to point down, bounces, draws up and stabs.

#### `tail_touches_terrain(self)`

Whether the end of its tail has reached the floor.

**Gives** boolean: true while it is against the floor.

#### `probe(self, at_x, at_y)`

Whether the pixel at a place is solid, a slope counting as a wall whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

**Gives** boolean: true for a solid pixel.

#### `can_seize(self, samus)`

Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held in place by it or against a wall by it), damage boosting, or seized by Draygon.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked whether they can be carried off. |

**Gives** boolean: true while it can take hold of her.

#### `from_claws(self, samus)`

How far Samus is from its claws, by the whole pixels each is on: the cartridge measures between the two whole places, and what part of a pixel either is at takes no part.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose middle is measured to. |

**Gives** across: whole number, down: whole number: how far across and how far down she is from them, in whole pixels.

#### `claws_reach(self, samus, across, down)`

Whether its claws are within a reach of Samus's body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it would seize or strike, her body as large as her pose makes it. |
| `across` | whole number | How far beyond her body's side the claws may be, in pixels. |
| `down` | whole number | How far above or below her body they may be, in pixels. |

**Gives** boolean: true while she is within that reach.

#### `seize(self, samus)`

Takes hold of Samus. With its health gone that is the end of it; otherwise it carries her off.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held as she is from now until she is let go. |

#### `step_to_death_spot(self)`

Makes for the middle of the room, where it dies.

#### `begin_carry(self)`

Begins carrying Samus up toward a side of the room.

#### `carry_samus(self, samus)`

Keeps Samus in its claws, drawing her in to them a little each update. She is put on the whole pixel the claws' whole place and her hold give, and keeps what part of a pixel she was at, as the cartridge sets only the whole of her place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds. |

#### `let_samus_go(self)`

Lets Samus go, with a lash of its tail after her.

#### `miss_lunge(self)`

A lunge that did not take hold: with its health gone and its lunges spent it dies; otherwise it hovers, or gets out of a power bomb's way.

#### `dodge(self)`

Keeps to the corner of the room farthest from a power bomb until it is over.

#### `begin_dying(self)`

Begins its death, if its health is gone: it makes for the middle of the room.

#### `begin_death_roar(self)`

Begins its last roar, whether or not it has reached the middle of the room.
