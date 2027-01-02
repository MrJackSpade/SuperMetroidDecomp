# What the game offers mods' code: metroid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## metroid

A Metroid: it homes in on Samus, clamps onto her head, and drains her energy for as long as it holds. Shots only knock it back; ice freezes it once enough has landed, and only missiles hurt it while it is frozen. A power bomb's blast hurts it frozen or not. A bomb set off while it holds her shakes it loose.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### metroid: what you can call

#### `self:ice_damage_to_freeze()`

How much ice damage freezes it.

**Gives** whole number.

#### `self:set_ice_damage_to_freeze(ice_damage_to_freeze)`

Sets it: how much ice damage freezes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `ice_damage_to_freeze` | whole number | How much ice damage freezes it. |

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: its brain as it begins to chase, and its shell over it, seen through as it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:died_clinging()`

Whether what emptied its health struck it while it clung to Samus.

**Gives** boolean.

#### `self:set_died_clinging(died_clinging)`

Sets it: whether what emptied its health struck it while it clung to Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `died_clinging` | boolean | Whether what emptied its health struck it while it clung to Samus. |

#### `self:drain(samus)`

Drains one update's share of an energy from her, lessened by her suit, at once: a part more than it holds over takes a whole energy, with no hurt, flash or knockback.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it touches, whose suit lessens the share and whose energy is lost. |

#### `self:fly(across, down)`

Flies one update at the given speeds, down and then across, each stopped dead by whatever it meets.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed right, in pixels an update; left when less than nothing. |
| `down` | number | Its speed down, in pixels an update; up when less than nothing. |

#### `self:restarted(player?, visual)`

One of its outer visuals' timelines started again and shown from its first step.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | something of the game's own, to keep and to give back; may be left out | What steps the visual's timeline now; null for none, which gives none back. |
| `visual` | text | The visual that shows it, by its node's name. |

**Gives** something of the game's own, to keep and to give back or nil: what steps the timeline, from its start; none where the visual has none.

#### `self:pull(distance)`

The pull toward its aim across a distance: a 1024th of the distance, counted in 256ths of a pixel and rounded down, as the cartridge's arithmetic rounds it: a distance of 53 pulls by 13 of them, and one of 53 the other way by 14.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far past its aim it is along one axis, in whole pixels, right or down; what is given back is taken from its speed. |

**Gives** number: the pull, in pixels an update.

#### `self:limited(speed, fastest)`

A speed held within the fastest either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |
| `fastest` | number | The most it may be, right or left, down or up; not below nothing. |

**Gives** number: the speed, no faster than that either way.

#### `self:closing(aim, at)`

The whole-pixel speed it closes at along one axis: flat out toward its aim, the distance counted round a 256-pixel span.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | whole number | Where in the room its aim is along the axis, in pixels. |
| `at` | whole number | Where in the room it is itself along the axis, in pixels. |

**Gives** whole number: the speed, in whole pixels an update; less than nothing for left or up.

#### `self:step_visual(player?, visual)`

Moves one of its outer visuals on by one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | something of the game's own, to keep and to give back; may be left out | What steps the visual's timeline; null for none, which moves nothing. |
| `visual` | text | The visual that shows it, by its node's name. |

#### `self:step_shell()`

Steps its shell, which the cartridge shows every other update so that it is seen through: shown steadily instead, at half its strength, the picture it last showed held over the updates its timeline shows none, so it does not flash (the owner's, 2026-12-01). What it shows, and when its picture changes, are the timeline's.

#### `self:show_shell()`

Shows its shell as its timeline stands, at half its strength, holding the picture it last showed over a step that shows none.

#### `self:cries()`

The sounds of its eight cries, by name, of which its cue "cry" sounds one at random.

**Gives** table, a list of text.

#### `self:moving()`

How it is moving, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:escape_moves_left()`

How many of escape moves it has yet to make; they count down while it is frozen too.

**Gives** whole number.

#### `self:set_escape_moves_left(escape_moves_left)`

Sets it: how many of escape moves it has yet to make; they count down while it is frozen too.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape_moves_left` | whole number | How many of escape moves it has yet to make; they count down while it is frozen too. |

#### `self:ice_left()`

How much more ice damage freezes it; none once it has frozen, so that any ice then freezes it again.

**Gives** whole number.

#### `self:set_ice_left(ice_left)`

Sets it: how much more ice damage freezes it; none once it has frozen, so that any ice then freezes it again.

| Given | Written as | What it is |
| --- | --- | --- |
| `ice_left` | whole number | How much more ice damage freezes it; none once it has frozen, so that any ice then freezes it again. |

#### `self:killed_by_missile()`

Whether what emptied its health was a missile or a super missile, which has it scatter more drops.

**Gives** boolean.

#### `self:set_killed_by_missile(killed_by_missile)`

Sets it: whether what emptied its health was a missile or a super missile, which has it scatter more drops.

| Given | Written as | What it is |
| --- | --- | --- |
| `killed_by_missile` | boolean | Whether what emptied its health was a missile or a super missile, which has it scatter more drops. |

#### `self:electricity()`

What steps the timeline of its visual "Electricity"; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_electricity(electricity?)`

Sets it: what steps the timeline of its visual "Electricity"; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `electricity` | something of the game's own, to keep and to give back; may be left out | What steps the timeline of its visual "Electricity"; null until it has entered its room. |

#### `self:shell()`

What steps the timeline of its visual "Shell"; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shell(shell?)`

Sets it: what steps the timeline of its visual "Shell"; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `shell` | something of the game's own, to keep and to give back; may be left out | What steps the timeline of its visual "Shell"; null until it has entered its room. |

#### `self:drained()`

The part of an energy it holds over from what it last drained: each of the cartridge's Metroids keeps its own, apart from Samus's and from the others'.

**Gives** something of the game's own, to keep and to give back.

### metroid: what your code may give

#### `ice_damage_to_freeze(self)`

How much ice damage freezes it.

**Gives** whole number.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: its brain as it begins to chase, and its shell over it, seen through as it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `died_clinging(self)`

Whether what emptied its health struck it while it clung to Samus.

**Gives** boolean.

#### `is_power_bomb(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether `hit` is a power bomb's blast.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true for a power bomb's.

#### `struck(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

What a hit that landed on it does unfrozen, beside any harm: a bomb shakes it loose from Samus, a power bomb's blast does no more to it, holding on or loose, and anything else knocks it back and may freeze it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `drain(self, samus)`

Drains one update's share of an energy from her, lessened by her suit, at once: a part more than it holds over takes a whole energy, with no hurt, flash or knockback.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it touches, whose suit lessens the share and whose energy is lost. |

#### `fly(self, across, down)`

Flies one update at the given speeds, down and then across, each stopped dead by whatever it meets.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed right, in pixels an update; left when less than nothing. |
| `down` | number | Its speed down, in pixels an update; up when less than nothing. |

#### `restarted(self, player?, visual)`

One of its outer visuals' timelines started again and shown from its first step.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | something of the game's own, to keep and to give back; may be left out | What steps the visual's timeline now; null for none, which gives none back. |
| `visual` | text | The visual that shows it, by its node's name. |

**Gives** something of the game's own, to keep and to give back or nil: what steps the timeline, from its start; none where the visual has none.

#### `pull(self, distance)`

The pull toward its aim across a distance: a 1024th of the distance, counted in 256ths of a pixel and rounded down, as the cartridge's arithmetic rounds it: a distance of 53 pulls by 13 of them, and one of 53 the other way by 14.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far past its aim it is along one axis, in whole pixels, right or down; what is given back is taken from its speed. |

**Gives** number: the pull, in pixels an update.

#### `limited(self, speed, fastest)`

A speed held within the fastest either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |
| `fastest` | number | The most it may be, right or left, down or up; not below nothing. |

**Gives** number: the speed, no faster than that either way.

#### `closing(self, aim, at)`

The whole-pixel speed it closes at along one axis: flat out toward its aim, the distance counted round a 256-pixel span.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | whole number | Where in the room its aim is along the axis, in pixels. |
| `at` | whole number | Where in the room it is itself along the axis, in pixels. |

**Gives** whole number: the speed, in whole pixels an update; less than nothing for left or up.

#### `step_visual(self, player?, visual)`

Moves one of its outer visuals on by one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | something of the game's own, to keep and to give back; may be left out | What steps the visual's timeline; null for none, which moves nothing. |
| `visual` | text | The visual that shows it, by its node's name. |

#### `step_shell(self)`

Steps its shell, which the cartridge shows every other update so that it is seen through: shown steadily instead, at half its strength, the picture it last showed held over the updates its timeline shows none, so it does not flash (the owner's, 2026-12-01). What it shows, and when its picture changes, are the timeline's.

#### `show_shell(self)`

Shows its shell as its timeline stands, at half its strength, holding the picture it last showed over a step that shows none.
