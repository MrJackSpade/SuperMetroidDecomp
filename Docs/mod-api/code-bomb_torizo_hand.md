# What the game offers mods' code: bomb_torizo_hand

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bomb_torizo_hand

The statue hand that holds an item out to Samus, on the cartridge the Bombs. Once crumbles when holds it crumbles away piece by piece, and when the last piece has gone Bomb Torizo wakes.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bomb_torizo_hand: what you can call

#### `self:crumbles_when()`

What has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_crumbles_when(crumbles_when?)`

Sets it: what has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumbles_when` | something of the game's own, to keep and to give back; may be left out | What has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds. |

#### `self:look_for_its_statue()`

The look its statue takes once it has begun to crumble, by name; null while it rests whole.

**Gives** text or nil.

#### `self:shown_at_rest(content)`

What it shows as its room is entered: the first picture of its crumbling, whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `self:throw(name)`

Breaks a piece off and lets it fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The piece's name in its data; one its data does not have throws. |

#### `self:show_picture(picture)`

Shows a picture on every visual it has.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path in the assets tree; empty for nothing to be shown. |

#### `self:crumble()`

The steps of its crumbling, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:fragments()`

The pieces that break off it, by name.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:stage()`

How far it has come toward crumbling away, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:step()`

The number in crumble of the step it is at; -1 before the first.

**Gives** whole number.

#### `self:set_step(step)`

Sets it: the number in crumble of the step it is at; -1 before the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The number in crumble of the step it is at; -1 before the first. |

#### `self:hold()`

How many more updates that lasts.

**Gives** whole number.

#### `self:set_hold(hold)`

Sets it: how many more updates that lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | whole number | How many more updates that lasts. |

### bomb_torizo_hand: what your code may give

#### `crumbles_when(self)`

What has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds.

**Gives** something of the game's own, to keep and to give back or nil.

#### `look_for_its_statue(self)`

The look its statue takes once it has begun to crumble, by name; null while it rests whole.

**Gives** text or nil.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: the first picture of its crumbling, whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `throw(self, name)`

Breaks a piece off and lets it fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The piece's name in its data; one its data does not have throws. |

#### `show_picture(self, picture)`

Shows a picture on every visual it has.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path in the assets tree; empty for nothing to be shown. |
