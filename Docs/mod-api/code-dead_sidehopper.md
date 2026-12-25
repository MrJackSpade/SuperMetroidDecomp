# What the game offers mods' code: dead_sidehopper

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dead_sidehopper

The Sidehopper the giant Metroid feeds on. It is alive when Samus arrives, hopping across the room, and goes on hopping with the Metroid on its back; then the life drains out of it, its colour going a shade at a time, and it is a husk: solid, and crumbling to dust when Samus comes to rest against it, shoots it or touches it. One placed already dead is a husk from the start.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dead_sidehopper: what you can call

#### `self:already_dead()`

Whether it is a husk from the start.

**Gives** boolean.

#### `self:set_already_dead(already_dead)`

Sets it: whether it is a husk from the start.

| Given | Written as | What it is |
| --- | --- | --- |
| `already_dead` | boolean | Whether it is a husk from the start. |

#### `self:wakes_when_view_left_of()`

It starts to hop once the view's left edge is left of this, in the room's pixels.

**Gives** whole number.

#### `self:set_wakes_when_view_left_of(wakes_when_view_left_of)`

Sets it: it starts to hop once the view's left edge is left of this, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `wakes_when_view_left_of` | whole number | It starts to hop once the view's left edge is left of this, in the room's pixels. |

#### `self:terrain_from()`

Left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain.

**Gives** whole number.

#### `self:set_terrain_from(terrain_from)`

Sets it: left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `terrain_from` | whole number | Left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain. |

#### `self:start_place()`

Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height.

**Gives** x: whole number, y: whole number.

#### `self:set_start_place(x, y)`

Sets it: where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height. Across. |
| `y` | whole number | Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height. Down. |

#### `self:living_half_height()`

How far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's.

**Gives** whole number.

#### `self:set_living_half_height(living_half_height)`

Sets it: how far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's.

| Given | Written as | What it is |
| --- | --- | --- |
| `living_half_height` | whole number | How far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's. |

#### `self:dust_from()`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_dust_from(x, y)`

Sets it: where its dust rises from, from its middle, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where its dust rises from, from its middle, in pixels. Across. |
| `y` | whole number | Where its dust rises from, from its middle, in pixels. Down. |

#### `self:show_own_colours(colours)`

Shows `colours` on its pictures, in place of the drain's colours shown before.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change; one that changes nothing gives its pictures back their own colours. |

#### `self:go_as_fed_on()`

The Metroid fed on it before Samus came back: it is gone from the room.

#### `self:begin_draining()`

The Metroid has fed: the life begins to drain out of it.

#### `self:stand_tall(half_height)`

Has every collider of its reach `half_height` up and down from its middle, as wide as before.

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How far each reaches up and down, in pixels. |

#### `self:hop()`

Carries it through one update of a hop; when it comes down, the hop is over.

#### `self:step_husk()`

As a husk it lies until it is disturbed, and then crumbles away.

#### `self:crumble()`

Starts the husk crumbling at once.

#### `self:leave_dust()`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `self:doing()`

What it is doing.

**Gives** one of "waiting_for_view", "hopping", "landing", "begin_pause", "pause", "draining", "husk".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting_for_view", "hopping", "landing", "begin_pause", "pause", "draining", "husk" | What it is doing. |

#### `self:speed()`

How fast it moves in its hop, in pixels an update.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: how fast it moves in its hop, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How fast it moves in its hop, in pixels an update. Across. |
| `y` | number | How fast it moves in its hop, in pixels an update. Down. |

#### `self:next_launch()`

The number in launches of the speed its next hop leaves the ground at.

**Gives** whole number.

#### `self:set_next_launch(next_launch)`

Sets it: the number in launches of the speed its next hop leaves the ground at.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_launch` | whole number | The number in launches of the speed its next hop leaves the ground at. |

#### `self:floor()`

How far down the room the level floor it first hops on is, in pixels.

**Gives** whole number.

#### `self:set_floor(floor)`

Sets it: how far down the room the level floor it first hops on is, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `floor` | whole number | How far down the room the level floor it first hops on is, in pixels. |

#### `self:timer()`

How many more updates its pause lasts, or the shade it is drained to.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many more updates its pause lasts, or the shade it is drained to.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many more updates its pause lasts, or the shade it is drained to. |

#### `self:stage()`

How far drained it is: none while it lives, latched on once the Metroid has fed, drain stages for a husk.

**Gives** whole number.

#### `self:set_stage(stage)`

Sets it: how far drained it is: none while it lives, latched on once the Metroid has fed, drain stages for a husk.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | How far drained it is: none while it lives, latched on once the Metroid has fed, drain stages for a husk. |

#### `self:crumble_field()`

How the husk's rows come apart; null until something disturbs it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_crumble_field(crumble_field?)`

Sets it: how the husk's rows come apart; null until something disturbs it.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumble_field` | something of the game's own, to keep and to give back; may be left out | How the husk's rows come apart; null until something disturbs it. |

#### `self:drain()`

The change of its colours each stage after latched on shows, the husk's last.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_drain(drain)`

Sets it: the change of its colours each stage after latched on shows, the husk's last.

| Given | Written as | What it is |
| --- | --- | --- |
| `drain` | table, a list of something of the game's own, to keep and to give back | The change of its colours each stage after latched on shows, the husk's last. |

#### `self:drained()`

The change of its colours one placed already dead lies in.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drained(drained)`

Sets it: the change of its colours one placed already dead lies in.

| Given | Written as | What it is |
| --- | --- | --- |
| `drained` | something of the game's own, to keep and to give back | The change of its colours one placed already dead lies in. |

#### `self:husk_half_height()`

How far the husk's colliders reach up and down from its middle, as its data gives them.

**Gives** whole number.

#### `self:set_husk_half_height(husk_half_height)`

Sets it: how far the husk's colliders reach up and down from its middle, as its data gives them.

| Given | Written as | What it is |
| --- | --- | --- |
| `husk_half_height` | whole number | How far the husk's colliders reach up and down from its middle, as its data gives them. |

### dead_sidehopper: what your code may give

#### `already_dead(self)`

Whether it is a husk from the start.

**Gives** boolean.

#### `wakes_when_view_left_of(self)`

It starts to hop once the view's left edge is left of this, in the room's pixels.

**Gives** whole number.

#### `terrain_from(self)`

Left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain.

**Gives** whole number.

#### `start_place(self)`

Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height.

**Gives** x: whole number, y: whole number.

#### `living_half_height(self)`

How far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's.

**Gives** whole number.

#### `dust_from(self)`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.

#### `show_own_colours(self, colours)`

Shows `colours` on its pictures, in place of the drain's colours shown before.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change; one that changes nothing gives its pictures back their own colours. |

#### `go_as_fed_on(self)`

The Metroid fed on it before Samus came back: it is gone from the room.

#### `begin_draining(self)`

The Metroid has fed: the life begins to drain out of it.

#### `stand_tall(self, half_height)`

Has every collider of its reach `half_height` up and down from its middle, as wide as before.

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How far each reaches up and down, in pixels. |

#### `hop(self)`

Carries it through one update of a hop; when it comes down, the hop is over.

#### `step_husk(self)`

As a husk it lies until it is disturbed, and then crumbles away.

#### `crumble(self)`

Starts the husk crumbling at once.

#### `leave_dust(self)`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.
