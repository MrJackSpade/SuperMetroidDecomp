# What the game offers mods' code: magdollite

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## magdollite

A Magdollite: a creature of lava. Its head watches Samus from the surface; when she comes within range it sinks, and a pillar of lava with a hand on top rises as high as she stands and flings blobs of lava at her, then sinks back, and the head comes up again.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### magdollite: what you can call

#### `self:speed()`

How fast its pillar rises and falls, as a number of pixels an update.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast its pillar rises and falls, as a number of pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast its pillar rises and falls, as a number of pixels an update. |

#### `self:range()`

How near across Samus must be, in pixels, for it to attack.

**Gives** whole number.

#### `self:set_range(range)`

Sets it: how near across Samus must be, in pixels, for it to attack.

| Given | Written as | What it is |
| --- | --- | --- |
| `range` | whole number | How near across Samus must be, in pixels, for it to attack. |

#### `self:listed_at()`

Where its pillar came in the original's list of the room's enemies, counting from nought. The original decides by this, and nothing else, whether a pillar that reaches its full height grows one last length there.

**Gives** whole number.

#### `self:set_listed_at(listed_at)`

Sets it: where its pillar came in the original's list of the room's enemies, counting from nought. The original decides by this, and nothing else, whether a pillar that reaches its full height grows one last length there.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed_at` | whole number | Where its pillar came in the original's list of the room's enemies, counting from nought. The original decides by this, and nothing else, whether a pillar that reaches its full height grows one last length there. |

#### `self:listed_after()`

The enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where that place holds nothing the Godot room places.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_listed_after(listed_after)`

Sets it: the enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where that place holds nothing the Godot room places.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed_after` | something of the game's own, to keep and to give back | The enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where that place holds nothing the Godot room places. |

#### `self:listed_second_after()`

The enemy the room lists second after its overlay, written by the rooms' generator; empty as listed after is.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_listed_second_after(listed_second_after)`

Sets it: the enemy the room lists second after its overlay, written by the rooms' generator; empty as listed after is.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed_second_after` | something of the game's own, to keep and to give back | The enemy the room lists second after its overlay, written by the rooms' generator; empty as listed after is. |

#### `self:round()`

Its glow going round its steps, by its own count of updates.

**Gives** something of the game's own, to keep and to give back.

#### `self:take_out(listed)`

Takes the enemy at `listed` out of the room with no death, if the room places one there and it still lives.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed` | something of the game's own, to keep and to give back | The path from this enemy to that one, as the room gives it; empty for none. |

#### `self:step_glow()`

Moves its glow on: as the cartridge's glow steps once the enemies have had their update, each step shows from the update its time comes, counted from the room's setup.

#### `self:show_glow()`

Shows the step of its glow it has come to on all of it and on the lava it has thrown that still flies.

#### `self:number(parts, at)`

The whole number a cue carries after its name.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |
| `at` | whole number | Which part of the cue, the name being 0. |

**Gives** whole number: the number.

#### `self:hand_above(lengths)`

How far above the pillar's foot the hand sits when the pillar is `lengths` long.

| Given | Written as | What it is |
| --- | --- | --- |
| `lengths` | whole number | How many lengths the pillar is; none counts as one. |

**Gives** whole number: how far above, in pixels.

#### `self:set_head_and_pillar(y)`

Puts the head and the pillar's foot at one height.

| Given | Written as | What it is |
| --- | --- | --- |
| `y` | whole number | The height in the room, in whole pixels; each keeps the part of a pixel it had. |

#### `self:step_pillar()`

Moves the pillar on by one update: it rises to Samus's height, growing as it goes, and falls back shrinking.

#### `self:step_hand()`

Moves the hand on by one update: it rides the top of the pillar, and throws when the pillar is up.

#### `self:on_hand_cue(cue)`

Acts on one cue of the hand's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue as the timeline writes it: its name, and any numbers it carries after colons. |

#### `self:show_pillar_parts()`

Moves the pillar's and hand's pictures on, puts them where they are, and sizes the hurtbox to cover head to hand.

#### `self:head()`

What its head is doing.

**Gives** one of "waiting", "submerging", "submerged", "waiting_for_arm", "arm_landed", "emerging", "surfaced".

#### `self:set_head(head)`

Sets it: what its head is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `head` | one of "waiting", "submerging", "submerged", "waiting_for_arm", "arm_landed", "emerging", "surfaced" | What its head is doing. |

#### `self:pillar()`

What its pillar is doing.

**Gives** one of "dormant", "released", "rising", "at_apex", "falling".

#### `self:set_pillar(pillar)`

Sets it: what its pillar is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `pillar` | one of "dormant", "released", "rising", "at_apex", "falling" | What its pillar is doing. |

#### `self:hand()`

What its hand is doing.

**Gives** one of "waiting_for_attack", "throwing", "thrown", "rising_with_pillar", "falling_with_pillar".

#### `self:set_hand(hand)`

Sets it: what its hand is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand` | one of "waiting_for_attack", "throwing", "thrown", "rising_with_pillar", "falling_with_pillar" | What its hand is doing. |

#### `self:origin_y()`

The height in the room it was placed at, in pixels, which its head and its pillar are put back by.

**Gives** whole number.

#### `self:set_origin_y(origin_y)`

Sets it: the height in the room it was placed at, in pixels, which its head and its pillar are put back by.

| Given | Written as | What it is |
| --- | --- | --- |
| `origin_y` | whole number | The height in the room it was placed at, in pixels, which its head and its pillar are put back by. |

#### `self:pillar_y()`

The height in the room of its pillar's foot.

**Gives** number.

#### `self:set_pillar_y(pillar_y)`

Sets it: the height in the room of its pillar's foot.

| Given | Written as | What it is |
| --- | --- | --- |
| `pillar_y` | number | The height in the room of its pillar's foot. |

#### `self:risen()`

How many whole pixels the pillar has risen since it was let go, less what it has come back down.

**Gives** whole number.

#### `self:set_risen(risen)`

Sets it: how many whole pixels the pillar has risen since it was let go, less what it has come back down.

| Given | Written as | What it is |
| --- | --- | --- |
| `risen` | whole number | How many whole pixels the pillar has risen since it was let go, less what it has come back down. |

#### `self:lengths()`

How many lengths long the pillar is; none until it is first let go.

**Gives** whole number.

#### `self:set_lengths(lengths)`

Sets it: how many lengths long the pillar is; none until it is first let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `lengths` | whole number | How many lengths long the pillar is; none until it is first let go. |

#### `self:hand_at()`

Where in the room the hand is, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_hand_at(x, y)`

Sets it: where in the room the hand is, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where in the room the hand is, in pixels. Across. |
| `y` | whole number | Where in the room the hand is, in pixels. Down. |

#### `self:throw_from()`

Where the hand was as its throw began, in pixels: its timeline's shifts are measured from there, and it goes back there after.

**Gives** x: whole number, y: whole number.

#### `self:set_throw_from(x, y)`

Sets it: where the hand was as its throw began, in pixels: its timeline's shifts are measured from there, and it goes back there after.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where the hand was as its throw began, in pixels: its timeline's shifts are measured from there, and it goes back there after. Across. |
| `y` | whole number | Where the hand was as its throw began, in pixels: its timeline's shifts are measured from there, and it goes back there after. Down. |

#### `self:throws()`

The way it throws, settled as the throw begins.

**Gives** one of "left", "right".

#### `self:set_throws(throws)`

Sets it: the way it throws, settled as the throw begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `throws` | one of "left", "right" | The way it throws, settled as the throw begins. |

#### `self:cooldown()`

The updates left before the head next looks whether Samus is within range.

**Gives** whole number of updates left.

#### `self:set_cooldown(cooldown)`

Sets it: the updates left before the head next looks whether Samus is within range.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown` | whole number of updates left | The updates left before the head next looks whether Samus is within range. |

#### `self:parts_shown()`

Whether its pillar and hand are seen: from the head's cue "sink_and_show" to its cue "surface_and_hide".

**Gives** boolean.

#### `self:set_parts_shown(parts_shown)`

Sets it: whether its pillar and hand are seen: from the head's cue "sink_and_show" to its cue "surface_and_hide".

| Given | Written as | What it is |
| --- | --- | --- |
| `parts_shown` | boolean | Whether its pillar and hand are seen: from the head's cue "sink_and_show" to its cue "surface_and_hide". |

#### `self:pillar_player()`

What steps the timeline of the pillar at its length; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_pillar_player(pillar_player?)`

Sets it: what steps the timeline of the pillar at its length; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `pillar_player` | something of the game's own, to keep and to give back; may be left out | What steps the timeline of the pillar at its length; null until it has entered its room. |

#### `self:hand_player()`

What steps the hand's timeline; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_hand_player(hand_player?)`

Sets it: what steps the hand's timeline; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand_player` | something of the game's own, to keep and to give back; may be left out | What steps the hand's timeline; null until it has entered its room. |

#### `self:grows_at_full_height()`

Whether its pillar grows one more length on reaching its full height, as its data says for where it is listed.

**Gives** boolean.

#### `self:set_grows_at_full_height(grows_at_full_height)`

Sets it: whether its pillar grows one more length on reaching its full height, as its data says for where it is listed.

| Given | Written as | What it is |
| --- | --- | --- |
| `grows_at_full_height` | boolean | Whether its pillar grows one more length on reaching its full height, as its data says for where it is listed. |

#### `self:glow()`

The steps of its glow, in the order it goes round through them.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:lava_glow()`

The same steps for the lava it throws, one for each of its own.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:lava()`

The lava it has thrown that may still fly; what has ended is dropped as the glow next steps.

**Gives** table, a list of shot.

#### `self:round_field()`

The round of colours it glows by; none until its data has been read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_round_field(round_field?)`

Sets it: the round of colours it glows by; none until its data has been read.

| Given | Written as | What it is |
| --- | --- | --- |
| `round_field` | something of the game's own, to keep and to give back; may be left out | The round of colours it glows by; none until its data has been read. |

#### `self:body_health()`

The health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes.

**Gives** whole number.

#### `self:set_body_health(body_health)`

Sets it: the health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_health` | whole number | The health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes. |

#### `self:overlay_health()`

The health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes.

**Gives** whole number.

#### `self:set_overlay_health(overlay_health)`

Sets it: the health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes.

| Given | Written as | What it is |
| --- | --- | --- |
| `overlay_health` | whole number | The health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes. |

### magdollite: what your code may give

#### `speed(self)`

How fast its pillar rises and falls, as a number of pixels an update.

**Gives** number.

#### `range(self)`

How near across Samus must be, in pixels, for it to attack.

**Gives** whole number.

#### `listed_at(self)`

Where its pillar came in the original's list of the room's enemies, counting from nought. The original decides by this, and nothing else, whether a pillar that reaches its full height grows one last length there.

**Gives** whole number.

#### `listed_after(self)`

The enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where that place holds nothing the Godot room places.

**Gives** something of the game's own, to keep and to give back.

#### `listed_second_after(self)`

The enemy the room lists second after its overlay, written by the rooms' generator; empty as listed after is.

**Gives** something of the game's own, to keep and to give back.

#### `round(self)`

Its glow going round its steps, by its own count of updates.

**Gives** something of the game's own, to keep and to give back.

#### `strike_trailing_parts(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

The blast's hit on the overlay and on the rising body, each of which answers it as the head does and loses the hit's damage. A part the hit destroys deletes the two enemies listed after it: the overlay's are the two listed after the creature, and the body's are its own overlay and the first of those. (A part's own death, its burst and what it would drop, is not carried: the head's hit deletes both parts on the same blast.)

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider it met, by which the reaction both parts share with the head is found. |

#### `take_out(self, listed)`

Takes the enemy at `listed` out of the room with no death, if the room places one there and it still lives.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed` | something of the game's own, to keep and to give back | The path from this enemy to that one, as the room gives it; empty for none. |

#### `step_glow(self)`

Moves its glow on: as the cartridge's glow steps once the enemies have had their update, each step shows from the update its time comes, counted from the room's setup.

#### `show_glow(self)`

Shows the step of its glow it has come to on all of it and on the lava it has thrown that still flies.

#### `number(self, parts, at)`

The whole number a cue carries after its name.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |
| `at` | whole number | Which part of the cue, the name being 0. |

**Gives** whole number: the number.

#### `hand_above(self, lengths)`

How far above the pillar's foot the hand sits when the pillar is `lengths` long.

| Given | Written as | What it is |
| --- | --- | --- |
| `lengths` | whole number | How many lengths the pillar is; none counts as one. |

**Gives** whole number: how far above, in pixels.

#### `set_head_and_pillar(self, y)`

Puts the head and the pillar's foot at one height.

| Given | Written as | What it is |
| --- | --- | --- |
| `y` | whole number | The height in the room, in whole pixels; each keeps the part of a pixel it had. |

#### `step_pillar(self)`

Moves the pillar on by one update: it rises to Samus's height, growing as it goes, and falls back shrinking.

#### `step_hand(self)`

Moves the hand on by one update: it rides the top of the pillar, and throws when the pillar is up.

#### `on_hand_cue(self, cue)`

Acts on one cue of the hand's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue as the timeline writes it: its name, and any numbers it carries after colons. |

#### `show_pillar_parts(self)`

Moves the pillar's and hand's pictures on, puts them where they are, and sizes the hurtbox to cover head to hand.
