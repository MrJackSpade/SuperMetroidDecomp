# What the game offers mods' code: puyo

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## puyo

A Puyo: a blob that hops toward Samus, resting between hops. Near her it hops higher, and chance makes its next hop small, big or long. A hop that meets a wall or a ceiling drops straight down, bounces once, and is followed by one giant hop before it goes back to its ordinary ones.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### puyo: what you can call

#### `self:hop_cooldown()`

How many updates it rests between hops.

**Gives** whole number.

#### `self:set_hop_cooldown(hop_cooldown)`

Sets it: how many updates it rests between hops.

| Given | Written as | What it is |
| --- | --- | --- |
| `hop_cooldown` | whole number | How many updates it rests between hops. |

#### `self:big_hop_distance()`

How near across Samus must be, in pixels, for its ordinary hop to be the big one.

**Gives** whole number.

#### `self:set_big_hop_distance(big_hop_distance)`

Sets it: how near across Samus must be, in pixels, for its ordinary hop to be the big one.

| Given | Written as | What it is |
| --- | --- | --- |
| `big_hop_distance` | whole number | How near across Samus must be, in pixels, for its ordinary hop to be the big one. |

#### `self:begin_hop()`

Settles which hop comes now and which follows, turns it toward Samus, and finds where on the curve the hop starts.

#### `self:fly(rising)`

Moves one update of a hop: up or down along the curve, and across.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up; no matter to a drop. |

#### `self:move(rising)`

Moves the hop one update. Returns whether the hop is over: landed, or turned into a drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up, back along the curve, and not down, on along it. |

**Gives** boolean: true once the hop is over.

#### `self:begin_drop()`

Turns the hop into a straight drop.

#### `self:show_tilt(rising)`

Shows it leaning into the hop: far over while it is fastest, less so as it slows, upright at the top.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up, when it leans the way it goes; on its way down it leans back. |

#### `self:curve()`

The speed curve, once the Puyo is in its room.

**Gives** something of the game's own, to keep and to give back.

#### `self:hops()`

The hops its data gives it, each by its name.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:curve_field()`

The curve its hops rise and fall by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve_field(curve_field?)`

Sets it: the curve its hops rise and fall by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve_field` | something of the game's own, to keep and to give back; may be left out | The curve its hops rise and fall by, read as it enters its room; null until then. |

#### `self:doing()`

What it is doing.

**Gives** one of "grounded", "rising", "falling".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "grounded", "rising", "falling" | What it is doing. |

#### `self:rest()`

The updates left before its next hop.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates left before its next hop.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates left before its next hop. |

#### `self:next()`

The hop that comes next, by name; an ordinary one is settled anew as it begins.

**Gives** text.

#### `self:set_next(next)`

Sets it: the hop that comes next, by name; an ordinary one is settled anew as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `next` | text | The hop that comes next, by name; an ordinary one is settled anew as it begins. |

#### `self:hop()`

The hop it is making, or made last, by name.

**Gives** text.

#### `self:set_hop(hop)`

Sets it: the hop it is making, or made last, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `hop` | text | The hop it is making, or made last, by name. |

#### `self:place()`

Where on its curve its hop is, in 256ths of a mark: the speed there is how far up or down it moves.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve its hop is, in 256ths of a mark: the speed there is how far up or down it moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve its hop is, in 256ths of a mark: the speed there is how far up or down it moves. |

#### `self:launch_place()`

Where on its curve its hop started, in 256ths of a mark, by which it is seen how far it leans.

**Gives** whole number.

#### `self:set_launch_place(launch_place)`

Sets it: where on its curve its hop started, in 256ths of a mark, by which it is seen how far it leans.

| Given | Written as | What it is |
| --- | --- | --- |
| `launch_place` | whole number | Where on its curve its hop started, in 256ths of a mark, by which it is seen how far it leans. |

#### `self:turn_back()`

The way its next hop goes, set by the wall or ceiling that cut its last one short; null to go toward Samus.

**Gives** one of "left", "right" or nil.

#### `self:set_turn_back(turn_back?)`

Sets it: the way its next hop goes, set by the wall or ceiling that cut its last one short; null to go toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_back` | one of "left", "right"; may be left out | The way its next hop goes, set by the wall or ceiling that cut its last one short; null to go toward Samus. |

#### `self:dropping()`

Whether a wall or a ceiling has cut its hop short, so that it drops at that hop's drop speed.

**Gives** boolean.

#### `self:set_dropping(dropping)`

Sets it: whether a wall or a ceiling has cut its hop short, so that it drops at that hop's drop speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `dropping` | boolean | Whether a wall or a ceiling has cut its hop short, so that it drops at that hop's drop speed. |

### puyo: what your code may give

#### `hop_cooldown(self)`

How many updates it rests between hops.

**Gives** whole number.

#### `big_hop_distance(self)`

How near across Samus must be, in pixels, for its ordinary hop to be the big one.

**Gives** whole number.

#### `begin_hop(self)`

Settles which hop comes now and which follows, turns it toward Samus, and finds where on the curve the hop starts.

#### `fly(self, rising)`

Moves one update of a hop: up or down along the curve, and across.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up; no matter to a drop. |

#### `move(self, rising)`

Moves the hop one update. Returns whether the hop is over: landed, or turned into a drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up, back along the curve, and not down, on along it. |

**Gives** boolean: true once the hop is over.

#### `begin_drop(self)`

Turns the hop into a straight drop.

#### `show_tilt(self, rising)`

Shows it leaning into the hop: far over while it is fastest, less so as it slows, upright at the top.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether the hop is on its way up, when it leans the way it goes; on its way down it leans back. |

#### `curve(self)`

The speed curve, once the Puyo is in its room.

**Gives** something of the game's own, to keep and to give back.
