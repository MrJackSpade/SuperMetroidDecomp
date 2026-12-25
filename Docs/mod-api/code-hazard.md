# What the game offers mods' code: hazard

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## hazard

A fixture that hits the player on contact and cannot be destroyed.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### hazard: what you can call

#### `self:look_name()`

A look draws a hazard in its place by `draw_` and the name of its definition's file: `draw_ceres_steam_up` for one of `objects/ceres_steam_up.json`.

**Gives** text.

#### `self:show_own(shown)`

Its pictures are shown, or made clear, as the look that draws in its place has it: made clear, they go on being read by everything of play as ever.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its own pictures are seen; false while a look draws it in their place. |

#### `self:seen()`

It as a mod's look sees it, which its function is given: where it is and what it is; a hazard of the game's that knows more of itself may say more.

**Gives** something of the game's own, to keep and to give back.

#### `self:size()`

The hazard's width and height, in pixels; its top-left is where it stands.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: the hazard's width and height, in pixels; its top-left is where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The hazard's width and height, in pixels; its top-left is where it stands. Across. |
| `y` | whole number | The hazard's width and height, in pixels; its top-left is where it stands. Down. |

#### `self:starts_within_updates()`

The most updates it stays out of sight, covering nothing, once the room is entered: it draws a number from 1 to this for the wait, stays out for that many of its turns, and is there on the next. Zero for one that is there at once.

**Gives** whole number.

#### `self:set_starts_within_updates(starts_within_updates)`

Sets it: the most updates it stays out of sight, covering nothing, once the room is entered: it draws a number from 1 to this for the wait, stays out for that many of its turns, and is there on the next. Zero for one that is there at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_within_updates` | whole number | The most updates it stays out of sight, covering nothing, once the room is entered: it draws a number from 1 to this for the wait, stays out for that many of its turns, and is there on the next. Zero for one that is there at once. |

#### `self:area()`

The region of the room the hazard covers; empty while it covers nothing.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:touch()`

Hits the player if they are in the region it covers. Its touch is an enemy's: a player whose body is an attack (a body power at work) is not hit by it, and it, which nothing destroys, takes nothing of the attack.

#### `self:step_look()`

Moves what shows it on by one update and acts on its cues.

#### `self:reach_of(cue)`

Reads the region an "area:" cue names.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The whole cue, as "area:-8:0:16:32". |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the region, measured from where the hazard stands.

#### `self:show_at_rest()`

Shows its timeline at rest, if its data has one.

#### `self:shows_own()`

Whether its pictures are shown, not made clear for a look drawn in its place.

**Gives** boolean.

#### `self:set_shows_own(shows_own)`

Sets it: whether its pictures are shown, not made clear for a look drawn in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_own` | boolean | Whether its pictures are shown, not made clear for a look drawn in its place. |

#### `self:seen_field()`

What a look sees of it, once asked.

**Gives** seen_object or nil.

#### `self:set_seen_field(seen_field?)`

Sets it: what a look sees of it, once asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `seen_field` | seen_object; may be left out | What a look sees of it, once asked. |

#### `self:timelines()`

The timelines its data names, of which it shows "rest".

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data names, of which it shows "rest".

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data names, of which it shows "rest". |

#### `self:reach()`

The region its timeline last said it covers, from where it stands; null until it says, while it covers its own size.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_reach(left?, top?, width?, height?)`

Sets it: the region its timeline last said it covers, from where it stands; null until it says, while it covers its own size.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The region its timeline last said it covers, from where it stands; null until it says, while it covers its own size. |
| `top` | whole number; may be left out | The region its timeline last said it covers, from where it stands; null until it says, while it covers its own size. |
| `width` | whole number; may be left out | The region its timeline last said it covers, from where it stands; null until it says, while it covers its own size. |
| `height` | whole number; may be left out | The region its timeline last said it covers, from where it stands; null until it says, while it covers its own size. |

#### `self:safe()`

Whether it covers nothing now, as its timeline said or as it is still out of sight.

**Gives** boolean.

#### `self:set_safe(safe)`

Sets it: whether it covers nothing now, as its timeline said or as it is still out of sight.

| Given | Written as | What it is |
| --- | --- | --- |
| `safe` | boolean | Whether it covers nothing now, as its timeline said or as it is still out of sight. |

#### `self:waiting()`

Whether it has yet to come into sight, and how many more of its turns it stays out for.

**Gives** boolean.

#### `self:set_waiting(waiting)`

Sets it: whether it has yet to come into sight, and how many more of its turns it stays out for.

| Given | Written as | What it is |
| --- | --- | --- |
| `waiting` | boolean | Whether it has yet to come into sight, and how many more of its turns it stays out for. |

#### `self:starts_in()`

How many more of its turns it stays out of sight, while it is waiting.

**Gives** whole number.

#### `self:set_starts_in(starts_in)`

Sets it: how many more of its turns it stays out of sight, while it is waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_in` | whole number | How many more of its turns it stays out of sight, while it is waiting. |

### hazard: what your code may give

#### `look_name(self)`

A look draws a hazard in its place by `draw_` and the name of its definition's file: `draw_ceres_steam_up` for one of `objects/ceres_steam_up.json`.

**Gives** text.

#### `show_own(self, shown)`

Its pictures are shown, or made clear, as the look that draws in its place has it: made clear, they go on being read by everything of play as ever.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its own pictures are seen; false while a look draws it in their place. |

#### `seen(self)`

It as a mod's look sees it, which its function is given: where it is and what it is; a hazard of the game's that knows more of itself may say more.

**Gives** something of the game's own, to keep and to give back.

#### `size(self)`

The hazard's width and height, in pixels; its top-left is where it stands.

**Gives** x: whole number, y: whole number.

#### `starts_within_updates(self)`

The most updates it stays out of sight, covering nothing, once the room is entered: it draws a number from 1 to this for the wait, stays out for that many of its turns, and is there on the next. Zero for one that is there at once.

**Gives** whole number.

#### `area(self)`

The region of the room the hazard covers; empty while it covers nothing.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `touch(self)`

Hits the player if they are in the region it covers. Its touch is an enemy's: a player whose body is an attack (a body power at work) is not hit by it, and it, which nothing destroys, takes nothing of the attack.

#### `step_look(self)`

Moves what shows it on by one update and acts on its cues.

#### `reach_of(self, cue)`

Reads the region an "area:" cue names.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The whole cue, as "area:-8:0:16:32". |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the region, measured from where the hazard stands.

#### `show_at_rest(self)`

Shows its timeline at rest, if its data has one.
