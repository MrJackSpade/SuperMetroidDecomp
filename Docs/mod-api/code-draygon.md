# What the game offers mods' code: draygon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## draygon

Draygon: the great crustacean of Maridia. After its brood has danced it swoops down across its chamber from either side, or swims slowly through spitting goop that sticks to Samus and slows her. A slowed Samus it seizes, carries to the middle, and spirals upward with, lashing her with its tail, until she struggles free. Its wall cannons fire all the while. Each hit makes its swoops steeper. If Samus grapples a broken cannon while it holds her, the current runs through them both and it takes far more than she does. Dead, it drifts to the floor, its brood gathers over it, and it sinks away.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### draygon: what you can call

#### `self:health_band()`

Which band of its health it is in, from nothing up; its belly reddens from each to the next.

**Gives** whole number.

#### `self:coloured(picture)`

A picture of its body or eye, in the colours of the health it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path, which may hold "{health}". |

**Gives** text: the picture's path in those colours.

#### `self:scattered(scatter)`

A place taken by chance: a corner and, added to it each way, some binary digits of a number drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `scatter` | something of the game's own, to keep and to give back | The corner, and how many digits are added to it each way. |

**Gives** x: number, y: number: the place taken, as an offset in pixels.

#### `self:cannons_fire()`

Whether its wall cannons fire during what it is doing now.

**Gives** boolean.

#### `self:breathes()`

Whether its breath bubbles up during what it is doing now.

**Gives** boolean.

#### `self:step_dancers()`

Moves each of its brood that has set off one step along the dance; one that has finished is gone.

#### `self:move_burial_brood()`

Moves the brood that buries it one update on their way.

#### `self:build_swoop()`

Works out the heights of a swoop: up from the swim line faster and faster, as far as the height it started the fight at. A swoop goes down through them and then back up.

#### `self:height_at(place)`

The height of a swoop at one of its places; the place past the last is the height the swoop began at.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | The place among swoop heights, counted from the swim line, or their number for the one past the last. |

**Gives** whole number: how far down the room it is, in pixels.

#### `self:set_swoop_speed(distance, way)`

Sets its speed across to cover a distance in the time half a swoop takes.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far across it is to get in that time, in pixels, whichever way. |
| `way` | one of "left", "right" | The way it goes, which its pass is then said to go. |

#### `self:swim_along()`

Swims one update along its goop pass, bobbing about the swim line: its height's whole pixels are set, its part of a pixel kept.

#### `self:end_goop_spitting()`

Stops its spitting for this pass: it swims on out of the chamber.

#### `self:has_left_arena()`

Whether its pass has carried it out of the chamber.

**Gives** boolean: true once it is out of the chamber on the side it was flying to.

#### `self:put_at(x, y)`

Puts it at a place by whole pixels, as the cartridge writes its place. The part of a pixel it lay at, across and down, stays: what its last move along a bearing left it, which goes on into the moves after.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across the room, in whole pixels. |
| `y` | whole number | How far down the room, in whole pixels. |

#### `self:move_toward(target_x, target_y, speed)`

Moves it straight toward a place at a speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place, whose whole pixels alone are aimed at. Across. |
| `target_y` | number | The place, whose whole pixels alone are aimed at. Down. |
| `speed` | whole number | How many pixels it moves this update. |

#### `self:drift(bearing, speed)`

Moves it along a bearing, as the cartridge counts an angle, at a whole number of pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `bearing` | whole number | The bearing: none right, a quarter turn up. |
| `speed` | whole number | How many pixels it moves this update. |

#### `self:whole_pixels(speed)`

A speed that is a whole number of pixels, as the cartridge splits one along an angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed; one with a part of a pixel throws. |

**Gives** whole number: the speed's whole pixels.

#### `self:mouth()`

Where its mouth is.

**Gives** x: number, y: number.

#### `self:carry_samus(samus)`

Keeps Samus in its claws. Once she has struggled free it lets her be and flies off, but only after it has put her in its claws once more: it sees that she is free as it carries her, so the first carry after she breaks free still drags her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, put in its claws while it holds them and left alone otherwise. |

#### `self:step_tail_whip(samus)`

Holds Samus through one update of a lash of its tail, and goes back to its spiral when the lash is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, who may struggle free meanwhile. |

#### `self:let_samus_go()`

Lets Samus go, if it holds her: she stands, on the ground or not, as the cartridge lets her go.

#### `self:takes_current(samus)`

While it carries Samus or winds upward with her and she has her grapple beam on a live wire, the current runs through it: it is made hurt, flashing as long as a shot makes it (its own flash and eight updates more, on the cartridge as here), and does nothing else on that update. The current's harm is done while it is hurt (while hurt). Returns whether that is so.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, whose grapple's line is asked whether it holds onto something. |

**Gives** boolean: true on an update the current runs through it.

#### `self:stand_samus_up()`

Lets Samus go as its death does, whether it holds her or not: the cartridge's release stands her up wherever she is and whatever she was doing, a shinespark among it, with no speed left but her dash's.

#### `self:begin_death()`

Starts its death: it lets Samus go and drifts down to where it will lie. A touch or hit on it with its health gone starts it over, however long it has been dying, until its cry makes it intangible. It has her grapple line drop her too, whether a line is out or none, as the cartridge's does: on her next update she is stood where she then is, so one its letting go left falling stands in the air once more and falls again from rest.

#### `self:smoke(clock)`

Leaves smoke over where it lies, at random places, every eighth update.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates, by which every eighth is told. |

#### `self:look_at(samus, side)`

Turns its eye toward Samus, looking out to `side`: the cartridge's aim from its eye to her, between whole pixels. Only when that aim changes does the eye start over on a look, the one of up, right, down and left nearest the aim, an aim halfway between two taking the later clockwise; until then it goes on with what it shows, its blink among them.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it watches. |
| `side` | one of "left", "right" | The side its eye looks out to, which says where the eye is and which of its looks are shown. |

#### `self:eye_follows_from(cue)`

Acts on a cue "track_eye:" with a side, which sets its eye following Samus looking out to that side: its body's as it turns, and always the left as its eye's blink ends, whichever way it faces, as on the cartridge. Returns whether the cue was one.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | Any cue of its body's timelines or its parts'. |

**Gives** boolean: true for a cue that was one of those, which is acted on.

#### `self:face(way)`

Turns it to face a way, and starts its body, eye, tail and arms over on their timelines for that way: its body's first step sets its eye following Samus, and its eye blinks until her aim from it changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way it turns to, which may be the way it faces already. |

#### `self:shift_body()`

Puts its body and eye where a lash of its tail has shifted them.

#### `self:dance()`

The steps of its brood's dance, one an update, which each dancer takes in turn from where it waits.

**Gives** table, a list of table of `x`, `y`.

#### `self:dancer_delays()`

How many updates into the dance each dancer sets off, one for each dancer there is.

**Gives** table, a list of whole number.

#### `self:buriers()`

Those of its brood that come to bury it, as its data gives them.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:dancers()`

The dancers still in the room, each with when it sets off and the number of the step it takes next.

**Gives** table, a list of table of `sprite`, `delay`, `step`.

#### `self:burying()`

Its brood come to bury it, each with how far it drifts an update; empty until it lies on the floor.

**Gives** table, a list of table of `sprite`, `drift_x`, `drift_y`.

#### `self:swoop_heights()`

The heights in the room its swoops go through, in pixels, from the swim line up: worked out anew before each swoop to the right.

**Gives** table, a list of whole number.

#### `self:boxes()`

The rectangle of each of its colliders by name, for each way it faces.

**Gives** something of the game's own, to keep and to give back.

#### `self:health_bands()`

The set of its pictures, by number, that each band of its health shows.

**Gives** something of the game's own, to keep and to give back.

#### `self:cannon_turns()`

For each number its choice of cannon can draw, the cannon that fires, empty for none, and where its shot appears.

**Gives** table, a list of table of `cannon`, `from_x`, `from_y`.

#### `self:cannon_choice()`

Which binary digits of a number drawn choose the cannon: the first of them, and how many.

**Gives** from: whole number, digits: whole number.

#### `self:set_cannon_choice(from, digits)`

Sets it: which binary digits of a number drawn choose the cannon: the first of them, and how many.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | Which binary digits of a number drawn choose the cannon: the first of them, and how many. |
| `digits` | whole number | Which binary digits of a number drawn choose the cannon: the first of them, and how many. |

#### `self:scattered_drops()`

What it scatters once it has sunk away.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_scattered_drops(scattered_drops)`

Sets it: what it scatters once it has sunk away.

| Given | Written as | What it is |
| --- | --- | --- |
| `scattered_drops` | something of the game's own, to keep and to give back | What it scatters once it has sunk away. |

#### `self:drop_scatter()`

Where about it its drops are scattered, and where about it the blasts of its death are.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drop_scatter(drop_scatter)`

Sets it: where about it its drops are scattered, and where about it the blasts of its death are.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop_scatter` | something of the game's own, to keep and to give back | Where about it its drops are scattered, and where about it the blasts of its death are. |

#### `self:dying_scatter()`

Where about it its drops are scattered, and where about it the blasts of its death are.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_dying_scatter(dying_scatter)`

Sets it: where about it its drops are scattered, and where about it the blasts of its death are.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying_scatter` | something of the game's own, to keep and to give back | Where about it its drops are scattered, and where about it the blasts of its death are. |

#### `self:shown()`

The last picture its body's timeline gave, which it goes on showing through steps with none.

**Gives** text.

#### `self:set_shown(shown)`

Sets it: the last picture its body's timeline gave, which it goes on showing through steps with none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | text | The last picture its body's timeline gave, which it goes on showing through steps with none. |

#### `self:body_shift()`

How far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_body_shift(x, y)`

Sets it: how far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels. Across. |
| `y` | whole number | How far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels. Down. |

#### `self:intangible()`

Whether its dying cry has put it out of reach of every hit and touch.

**Gives** boolean.

#### `self:set_intangible(intangible)`

Sets it: whether its dying cry has put it out of reach of every hit and touch.

| Given | Written as | What it is |
| --- | --- | --- |
| `intangible` | boolean | Whether its dying cry has put it out of reach of every hit and touch. |

#### `self:phase()`

What it is doing.

**Gives** one of "intro_delay", "intro_dance", "swoop_setup_right", "swoop_setup_left", "swoop_down", "swoop_apex", "swoop_up", "goop_setup", "goop_approach", "goop_spit", "goop_recovery", "try_grab", "repel_grapple", "carry", "flail", "begin_tail_whip", "tail_whip", "final_whips", "final_whips_wait", "release", "fly_up", "dying", "dying_wait", "dying_sink".

#### `self:set_phase(phase)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `phase` | one of "intro_delay", "intro_dance", "swoop_setup_right", "swoop_setup_left", "swoop_down", "swoop_apex", "swoop_up", "goop_setup", "goop_approach", "goop_spit", "goop_recovery", "try_grab", "repel_grapple", "carry", "flail", "begin_tail_whip", "tail_whip", "final_whips", "final_whips_wait", "release", "fly_up", "dying", "dying_wait", "dying_sink" | What it is doing. |

#### `self:after_goop()`

The swoop it sets up once the pass of goop under way has left the chamber.

**Gives** one of "intro_delay", "intro_dance", "swoop_setup_right", "swoop_setup_left", "swoop_down", "swoop_apex", "swoop_up", "goop_setup", "goop_approach", "goop_spit", "goop_recovery", "try_grab", "repel_grapple", "carry", "flail", "begin_tail_whip", "tail_whip", "final_whips", "final_whips_wait", "release", "fly_up", "dying", "dying_wait", "dying_sink".

#### `self:set_after_goop(after_goop)`

Sets it: the swoop it sets up once the pass of goop under way has left the chamber.

| Given | Written as | What it is |
| --- | --- | --- |
| `after_goop` | one of "intro_delay", "intro_dance", "swoop_setup_right", "swoop_setup_left", "swoop_down", "swoop_apex", "swoop_up", "goop_setup", "goop_approach", "goop_spit", "goop_recovery", "try_grab", "repel_grapple", "carry", "flail", "begin_tail_whip", "tail_whip", "final_whips", "final_whips_wait", "release", "fly_up", "dying", "dying_wait", "dying_sink" | The swoop it sets up once the pass of goop under way has left the chamber. |

#### `self:pass()`

The way its swoop or its pass of goop goes across the chamber.

**Gives** one of "left", "right".

#### `self:set_pass(pass)`

Sets it: the way its swoop or its pass of goop goes across the chamber.

| Given | Written as | What it is |
| --- | --- | --- |
| `pass` | one of "left", "right" | The way its swoop or its pass of goop goes across the chamber. |

#### `self:left_start()`

Where the room placed it, up and to the left of the chamber: where its swoops to the right begin.

**Gives** x: number, y: number.

#### `self:set_left_start(x, y)`

Sets it: where the room placed it, up and to the left of the chamber: where its swoops to the right begin.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the room placed it, up and to the left of the chamber: where its swoops to the right begin. Across. |
| `y` | number | Where the room placed it, up and to the left of the chamber: where its swoops to the right begin. Down. |

#### `self:wait()`

The updates left before its brood dances, of a lash of its tail, or before it sinks away.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: the updates left before its brood dances, of a lash of its tail, or before it sinks away.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | The updates left before its brood dances, of a lash of its tail, or before it sinks away. |

#### `self:danced()`

How many updates its brood has danced.

**Gives** whole number.

#### `self:set_danced(danced)`

Sets it: how many updates its brood has danced.

| Given | Written as | What it is |
| --- | --- | --- |
| `danced` | whole number | How many updates its brood has danced. |

#### `self:swoop_left()`

The place in swoop heights its swoop is at, counted down on its way down and up again on its way up.

**Gives** whole number.

#### `self:set_swoop_left(swoop_left)`

Sets it: the place in swoop heights its swoop is at, counted down on its way down and up again on its way up.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_left` | whole number | The place in swoop heights its swoop is at, counted down on its way down and up again on its way up. |

#### `self:swoop_start_y()`

The height it was at as its swoop to the right was worked out, in pixels, which both ways' swoops begin at.

**Gives** whole number.

#### `self:set_swoop_start_y(swoop_start_y)`

Sets it: the height it was at as its swoop to the right was worked out, in pixels, which both ways' swoops begin at.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_start_y` | whole number | The height it was at as its swoop to the right was worked out, in pixels, which both ways' swoops begin at. |

#### `self:across_speed()`

Its speed across in a swoop or a pass of goop, signed.

**Gives** number.

#### `self:set_across_speed(across_speed)`

Sets it: its speed across in a swoop or a pass of goop, signed.

| Given | Written as | What it is |
| --- | --- | --- |
| `across_speed` | number | Its speed across in a swoop or a pass of goop, signed. |

#### `self:quickening()`

How much speed down a swoop gains each update: more for each hit to its eye, and back to its least as its tail lands.

**Gives** number.

#### `self:set_quickening(quickening)`

Sets it: how much speed down a swoop gains each update: more for each hit to its eye, and back to its least as its tail lands.

| Given | Written as | What it is |
| --- | --- | --- |
| `quickening` | number | How much speed down a swoop gains each update: more for each hit to its eye, and back to its least as its tail lands. |

#### `self:goops_left()`

How many spits are left in this pass of goop, counted down before each: as it comes to none the spitting is over in its place.

**Gives** whole number.

#### `self:set_goops_left(goops_left)`

Sets it: how many spits are left in this pass of goop, counted down before each: as it comes to none the spitting is over in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `goops_left` | whole number | How many spits are left in this pass of goop, counted down before each: as it comes to none the spitting is over in its place. |

#### `self:goop_angle()`

How far its bobbing about the swim line has turned, as an angle.

**Gives** whole number.

#### `self:set_goop_angle(goop_angle)`

Sets it: how far its bobbing about the swim line has turned, as an angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `goop_angle` | whole number | How far its bobbing about the swim line has turned, as an angle. |

#### `self:holds()`

Whether it has Samus in its claws.

**Gives** boolean.

#### `self:set_holds(holds)`

Sets it: whether it has Samus in its claws.

| Given | Written as | What it is |
| --- | --- | --- |
| `holds` | boolean | Whether it has Samus in its claws. |

#### `self:grip()`

The grip it holds Samus in, from its grab until she breaks free or it lets her go; none while it holds her not.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_grip(grip?)`

Sets it: the grip it holds Samus in, from its grab until she breaks free or it lets her go; none while it holds her not.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back; may be left out | The grip it holds Samus in, from its grab until she breaks free or it lets her go; none while it holds her not. |

#### `self:passes_through_samus()`

Whether its touch and her shots pass each other by, from its chase after her until it has let her go or flown off.

**Gives** boolean.

#### `self:set_passes_through_samus(passes_through_samus)`

Sets it: whether its touch and her shots pass each other by, from its chase after her until it has let her go or flown off.

| Given | Written as | What it is |
| --- | --- | --- |
| `passes_through_samus` | boolean | Whether its touch and her shots pass each other by, from its chase after her until it has let her go or flown off. |

#### `self:spiral_radius()`

How far across its spiral reaches from the chamber's middle, which grows as it winds.

**Gives** number.

#### `self:set_spiral_radius(spiral_radius)`

Sets it: how far across its spiral reaches from the chamber's middle, which grows as it winds.

| Given | Written as | What it is |
| --- | --- | --- |
| `spiral_radius` | number | How far across its spiral reaches from the chamber's middle, which grows as it winds. |

#### `self:spiral_angle()`

How far round its spiral it is, as an angle.

**Gives** whole number.

#### `self:set_spiral_angle(spiral_angle)`

Sets it: how far round its spiral it is, as an angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `spiral_angle` | whole number | How far round its spiral it is, as an angle. |

#### `self:spiral_turn()`

How far it turns along its spiral each update, in 256ths of an angle's step, which slowly lessens.

**Gives** whole number.

#### `self:set_spiral_turn(spiral_turn)`

Sets it: how far it turns along its spiral each update, in 256ths of an angle's step, which slowly lessens.

| Given | Written as | What it is |
| --- | --- | --- |
| `spiral_turn` | whole number | How far it turns along its spiral each update, in 256ths of an angle's step, which slowly lessens. |

#### `self:spiral_y()`

The height in the room its spiral winds about, which rises as it winds.

**Gives** number.

#### `self:set_spiral_y(spiral_y)`

Sets it: the height in the room its spiral winds about, which rises as it winds.

| Given | Written as | What it is |
| --- | --- | --- |
| `spiral_y` | number | The height in the room its spiral winds about, which rises as it winds. |

#### `self:eye_aim()`

The aim its eye last looked along, the cartridge's angle: straight up before its first look.

**Gives** whole number.

#### `self:set_eye_aim(eye_aim)`

Sets it: the aim its eye last looked along, the cartridge's angle: straight up before its first look.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye_aim` | whole number | The aim its eye last looked along, the cartridge's angle: straight up before its first look. |

#### `self:eye_follows()`

The side its eye looks out to as it follows Samus, which its timelines name; null while it does not follow her, before its body's first step and once it is dying.

**Gives** one of "left", "right" or nil.

#### `self:set_eye_follows(eye_follows?)`

Sets it: the side its eye looks out to as it follows Samus, which its timelines name; null while it does not follow her, before its body's first step and once it is dying.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye_follows` | one of "left", "right"; may be left out | The side its eye looks out to as it follows Samus, which its timelines name; null while it does not follow her, before its body's first step and once it is dying. |

### draygon: what your code may give

#### `health_band(self)`

Which band of its health it is in, from nothing up; its belly reddens from each to the next.

**Gives** whole number.

#### `coloured(self, picture)`

A picture of its body or eye, in the colours of the health it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path, which may hold "{health}". |

**Gives** text: the picture's path in those colours.

#### `scattered(self, scatter)`

A place taken by chance: a corner and, added to it each way, some binary digits of a number drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `scatter` | something of the game's own, to keep and to give back | The corner, and how many digits are added to it each way. |

**Gives** x: number, y: number: the place taken, as an offset in pixels.

#### `cannons_fire(self)`

Whether its wall cannons fire during what it is doing now.

**Gives** boolean.

#### `breathes(self)`

Whether its breath bubbles up during what it is doing now.

**Gives** boolean.

#### `step_dancers(self)`

Moves each of its brood that has set off one step along the dance; one that has finished is gone.

#### `move_burial_brood(self)`

Moves the brood that buries it one update on their way.

#### `build_swoop(self)`

Works out the heights of a swoop: up from the swim line faster and faster, as far as the height it started the fight at. A swoop goes down through them and then back up.

#### `height_at(self, place)`

The height of a swoop at one of its places; the place past the last is the height the swoop began at.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | The place among swoop heights, counted from the swim line, or their number for the one past the last. |

**Gives** whole number: how far down the room it is, in pixels.

#### `set_swoop_speed(self, distance, way)`

Sets its speed across to cover a distance in the time half a swoop takes.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far across it is to get in that time, in pixels, whichever way. |
| `way` | one of "left", "right" | The way it goes, which its pass is then said to go. |

#### `swim_along(self)`

Swims one update along its goop pass, bobbing about the swim line: its height's whole pixels are set, its part of a pixel kept.

#### `end_goop_spitting(self)`

Stops its spitting for this pass: it swims on out of the chamber.

#### `has_left_arena(self)`

Whether its pass has carried it out of the chamber.

**Gives** boolean: true once it is out of the chamber on the side it was flying to.

#### `put_at(self, x, y)`

Puts it at a place by whole pixels, as the cartridge writes its place. The part of a pixel it lay at, across and down, stays: what its last move along a bearing left it, which goes on into the moves after.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across the room, in whole pixels. |
| `y` | whole number | How far down the room, in whole pixels. |

#### `move_toward(self, target_x, target_y, speed)`

Moves it straight toward a place at a speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place, whose whole pixels alone are aimed at. Across. |
| `target_y` | number | The place, whose whole pixels alone are aimed at. Down. |
| `speed` | whole number | How many pixels it moves this update. |

#### `drift(self, bearing, speed)`

Moves it along a bearing, as the cartridge counts an angle, at a whole number of pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `bearing` | whole number | The bearing: none right, a quarter turn up. |
| `speed` | whole number | How many pixels it moves this update. |

#### `whole_pixels(self, speed)`

A speed that is a whole number of pixels, as the cartridge splits one along an angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed; one with a part of a pixel throws. |

**Gives** whole number: the speed's whole pixels.

#### `mouth(self)`

Where its mouth is.

**Gives** x: number, y: number.

#### `carry_samus(self, samus)`

Keeps Samus in its claws. Once she has struggled free it lets her be and flies off, but only after it has put her in its claws once more: it sees that she is free as it carries her, so the first carry after she breaks free still drags her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, put in its claws while it holds them and left alone otherwise. |

#### `step_tail_whip(self, samus)`

Holds Samus through one update of a lash of its tail, and goes back to its spiral when the lash is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, who may struggle free meanwhile. |

#### `let_samus_go(self)`

Lets Samus go, if it holds her: she stands, on the ground or not, as the cartridge lets her go.

#### `takes_current(self, samus)`

While it carries Samus or winds upward with her and she has her grapple beam on a live wire, the current runs through it: it is made hurt, flashing as long as a shot makes it (its own flash and eight updates more, on the cartridge as here), and does nothing else on that update. The current's harm is done while it is hurt (while hurt). Returns whether that is so.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, whose grapple's line is asked whether it holds onto something. |

**Gives** boolean: true on an update the current runs through it.

#### `stand_samus_up(self)`

Lets Samus go as its death does, whether it holds her or not: the cartridge's release stands her up wherever she is and whatever she was doing, a shinespark among it, with no speed left but her dash's.

#### `begin_death(self)`

Starts its death: it lets Samus go and drifts down to where it will lie. A touch or hit on it with its health gone starts it over, however long it has been dying, until its cry makes it intangible. It has her grapple line drop her too, whether a line is out or none, as the cartridge's does: on her next update she is stood where she then is, so one its letting go left falling stands in the air once more and falls again from rest.

#### `smoke(self, clock)`

Leaves smoke over where it lies, at random places, every eighth update.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates, by which every eighth is told. |

#### `look_at(self, samus, side)`

Turns its eye toward Samus, looking out to `side`: the cartridge's aim from its eye to her, between whole pixels. Only when that aim changes does the eye start over on a look, the one of up, right, down and left nearest the aim, an aim halfway between two taking the later clockwise; until then it goes on with what it shows, its blink among them.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it watches. |
| `side` | one of "left", "right" | The side its eye looks out to, which says where the eye is and which of its looks are shown. |

#### `eye_follows_from(self, cue)`

Acts on a cue "track_eye:" with a side, which sets its eye following Samus looking out to that side: its body's as it turns, and always the left as its eye's blink ends, whichever way it faces, as on the cartridge. Returns whether the cue was one.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | Any cue of its body's timelines or its parts'. |

**Gives** boolean: true for a cue that was one of those, which is acted on.

#### `face(self, way)`

Turns it to face a way, and starts its body, eye, tail and arms over on their timelines for that way: its body's first step sets its eye following Samus, and its eye blinks until her aim from it changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way it turns to, which may be the way it faces already. |

#### `shift_body(self)`

Puts its body and eye where a lash of its tail has shifted them.
