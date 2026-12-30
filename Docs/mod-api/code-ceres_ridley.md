# What the game offers mods' code: ceres_ridley

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ceres_ridley

Ridley's fight aboard Ceres station, the baby Metroid's capsule in its claws. It hovers, then breathes fire, lunges at Samus or swoops across the room, and hovers again. After enough hits it makes as if to leave, drops the capsule, snatches it back up and flies off; if Samus's energy runs low it simply goes. Once it is gone the station's self-destruct begins, which is for others to run: it tells them so. Where play is not held to the cartridge's (cartridge play) hits kill it instead, more of them (hits to end fight): it blows apart, the capsule falls to the floor and stays there, and the self-destruct begins.

It has all a [ridley](code-ridley.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ceres_ridley: what you can call

#### `self:told_when_gone()`

The things told once it has flown off, so that the station's last moments may begin.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_gone(told_when_gone)`

Sets it: the things told once it has flown off, so that the station's last moments may begin.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_gone` | something of the game's own, to keep and to give back | The things told once it has flown off, so that the station's last moments may begin. |

#### `self:told_when_killed()`

What is told "killed" once it has been killed and its capsule lies on the floor, before those that wait for it to be gone are told: what records that it was killed here.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_killed(told_when_killed)`

Sets it: what is told "killed" once it has been killed and its capsule lies on the floor, before those that wait for it to be gone are told: what records that it was killed here.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_killed` | something of the game's own, to keep and to give back | What is told "killed" once it has been killed and its capsule lies on the floor, before those that wait for it to be gone are told: what records that it was killed here. |

#### `self:gone_message()`

What they are told.

**Gives** text.

#### `self:set_gone_message(gone_message)`

Sets it: what they are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `gone_message` | text | What they are told. |

#### `self:hover_point()`

Where it hovers between its attacks aboard Ceres.

**Gives** x: number, y: number.

#### `self:retreat_point()`

Where it makes for as it leaves Ceres, above the room.

**Gives** x: number, y: number.

#### `self:hits_times()`

How many times the hits its data gives it takes now: once where play is held to the cartridge's.

**Gives** whole number.

#### `self:hits_to_end_fight()`

How many hits end its fight aboard Ceres now, driving it off or killing it.

**Gives** whole number.

#### `self:read_ceres_bands()`

Reads the bands of the hits he takes aboard Ceres.

#### `self:show_ceres_band()`

While it fights, takes the colours of the band its hits have reached; before the first its own stay.

#### `self:enter_ceres()`

Sets it up for its fight aboard Ceres.

#### `self:ceres_cut_fireballing_short()`

Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `self:shake_on_hitting_wall(proposed_x, proposed_y)`

Aboard Ceres, flying hard into the left wall shakes the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `self:behave_on_ceres()`

One update of it aboard Ceres.

#### `self:step_ceres_fight(samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it lunges at, whose low energy sends it off. |

#### `self:tell_gone()`

Tells those that wait for it that it is gone.

#### `self:hide_all_but_capsule()`

Hides all of it but the capsule, as it breaks up.

#### `self:ceres_swoop(turn, heading, next_updates)`

One update of a leg of its swoop, turning leftward toward a heading. Says when its time is up, and whoever asked goes on to the next leg.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading` | whole number | The heading it turns no further than, in the same, from straight down toward the right. |
| `next_updates` | whole number | How many updates the leg that follows lasts. |

**Gives** boolean: true once the leg is over.

#### `self:begin_hover()`

Has it hover, before chance picks its next attack.

#### `self:begin_retreat()`

Has it leave Ceres for good, up out of the room.

#### `self:raise_ceiling()`

Lets it fly up out of the room.

#### `self:step_baby()`

Moves the capsule: in its arms or its feet, or falling to the floor.

#### `self:own_colours()`

Its own colours, once it has shown itself.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_own_colours(own_colours)`

Sets it: its own colours, once it has shown itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `own_colours` | something of the game's own, to keep and to give back | Its own colours, once it has shown itself. |

#### `self:ceres_bands()`

The bands of hits taken that show a look of its health, most hits first.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:ceres_band_colours()`

The colours of the band of hits it shows, or none before the first.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_ceres_band_colours(ceres_band_colours?)`

Sets it: the colours of the band of hits it shows, or none before the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceres_band_colours` | something of the game's own, to keep and to give back; may be left out | The colours of the band of hits it shows, or none before the first. |

#### `self:ceres_phase()`

What it is doing in its fight aboard Ceres, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:fighting()`

Whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits.

**Gives** boolean.

#### `self:set_fighting(fighting)`

Sets it: whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits.

| Given | Written as | What it is |
| --- | --- | --- |
| `fighting` | boolean | Whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits. |

#### `self:ceres_timer()`

How many more updates it goes on with what it is doing aboard Ceres, where that has a length.

**Gives** whole number.

#### `self:set_ceres_timer(ceres_timer)`

Sets it: how many more updates it goes on with what it is doing aboard Ceres, where that has a length.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceres_timer` | whole number | How many more updates it goes on with what it is doing aboard Ceres, where that has a length. |

#### `self:hover_wait()`

How many more updates it hovers, unless it comes to its hovering place first.

**Gives** whole number.

#### `self:set_hover_wait(hover_wait)`

Sets it: how many more updates it hovers, unless it comes to its hovering place first.

| Given | Written as | What it is |
| --- | --- | --- |
| `hover_wait` | whole number | How many more updates it hovers, unless it comes to its hovering place first. |

#### `self:fireball_wait()`

How many more updates it may spend too high to breathe fire before it swoops instead.

**Gives** whole number.

#### `self:set_fireball_wait(fireball_wait)`

Sets it: how many more updates it may spend too high to breathe fire before it swoops instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `fireball_wait` | whole number | How many more updates it may spend too high to breathe fire before it swoops instead. |

#### `self:roar_hold()`

How many more updates it holds its opening roar aboard Ceres before it takes off.

**Gives** whole number.

#### `self:set_roar_hold(roar_hold)`

Sets it: how many more updates it holds its opening roar aboard Ceres before it takes off.

| Given | Written as | What it is |
| --- | --- | --- |
| `roar_hold` | whole number | How many more updates it holds its opening roar aboard Ceres before it takes off. |

#### `self:hits()`

How many hits it has taken aboard Ceres.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many hits it has taken aboard Ceres.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many hits it has taken aboard Ceres. |

#### `self:fireball_base()`

Where it was as it began to breathe fire, which it wavers about.

**Gives** x: number, y: number.

#### `self:set_fireball_base(x, y)`

Sets it: where it was as it began to breathe fire, which it wavers about.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was as it began to breathe fire, which it wavers about. Across. |
| `y` | number | Where it was as it began to breathe fire, which it wavers about. Down. |

#### `self:baby()`

Where the capsule is, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:baby_position()`

The capsule's place in the room.

**Gives** x: number, y: number.

#### `self:set_baby_position(x, y)`

Sets it: the capsule's place in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The capsule's place in the room. Across. |
| `y` | number | The capsule's place in the room. Down. |

#### `self:baby_fall()`

How fast the capsule falls; none while it is held or lies.

**Gives** number.

#### `self:set_baby_fall(baby_fall)`

Sets it: how fast the capsule falls; none while it is held or lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_fall` | number | How fast the capsule falls; none while it is held or lies. |

#### `self:baby_timeline()`

What the capsule plays; null until he has come into his room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_baby_timeline(baby_timeline?)`

Sets it: what the capsule plays; null until he has come into his room.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_timeline` | something of the game's own, to keep and to give back; may be left out | What the capsule plays; null until he has come into his room. |

### ceres_ridley: what your code may give

#### `told_when_gone(self)`

The things told once it has flown off, so that the station's last moments may begin.

**Gives** something of the game's own, to keep and to give back.

#### `told_when_killed(self)`

What is told "killed" once it has been killed and its capsule lies on the floor, before those that wait for it to be gone are told: what records that it was killed here.

**Gives** something of the game's own, to keep and to give back.

#### `gone_message(self)`

What they are told.

**Gives** text.

#### `hover_point(self)`

Where it hovers between its attacks aboard Ceres.

**Gives** x: number, y: number.

#### `retreat_point(self)`

Where it makes for as it leaves Ceres, above the room.

**Gives** x: number, y: number.

#### `hits_times(self)`

How many times the hits its data gives it takes now: once where play is held to the cartridge's.

**Gives** whole number.

#### `hits_to_end_fight(self)`

How many hits end its fight aboard Ceres now, driving it off or killing it.

**Gives** whole number.

#### `ceres_take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

What a hit does to it aboard Ceres.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit met; its tail stops none. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit.

#### `read_ceres_bands(self)`

Reads the bands of the hits he takes aboard Ceres.

#### `show_ceres_band(self)`

While it fights, takes the colours of the band its hits have reached; before the first its own stay.

#### `enter_ceres(self)`

Sets it up for its fight aboard Ceres.

#### `ceres_cut_fireballing_short(self)`

Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `shake_on_hitting_wall(self, proposed_x, proposed_y)`

Aboard Ceres, flying hard into the left wall shakes the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `behave_on_ceres(self)`

One update of it aboard Ceres.

#### `step_ceres_fight(self, samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it lunges at, whose low energy sends it off. |

#### `tell_gone(self)`

Tells those that wait for it that it is gone.

#### `hide_all_but_capsule(self)`

Hides all of it but the capsule, as it breaks up.

#### `ceres_swoop(self, turn, heading, next_updates)`

One update of a leg of its swoop, turning leftward toward a heading. Says when its time is up, and whoever asked goes on to the next leg.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading` | whole number | The heading it turns no further than, in the same, from straight down toward the right. |
| `next_updates` | whole number | How many updates the leg that follows lasts. |

**Gives** boolean: true once the leg is over.

#### `begin_hover(self)`

Has it hover, before chance picks its next attack.

#### `begin_retreat(self)`

Has it leave Ceres for good, up out of the room.

#### `raise_ceiling(self)`

Lets it fly up out of the room.

#### `step_baby(self)`

Moves the capsule: in its arms or its feet, or falling to the floor.
