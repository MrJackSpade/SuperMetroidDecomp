# What the game offers mods' code: mother_brain_glass

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_glass

The glass of Mother Brain's tank. Missiles and super missiles that strike it count against it, and so do shots that land on Mother Brain's head inside it. As the count rises it cracks, and at some counts a pane bursts and throws shards; with the last burst it is gone for good, and Mother Brain is open to the room.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_glass: what you can call

#### `self:told_of_tank()`

What is told "stage_" and a stage's number, counted from none, as it comes to that stage, its first as its room is set up, "shattered" as its last pane bursts, and "gone" once it is gone for good: what makes the room's blocks the tank as it then is, and records that it is gone, so that the room is without it from then on.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_tank(told_of_tank)`

Sets it: what is told "stage_" and a stage's number, counted from none, as it comes to that stage, its first as its room is set up, "shattered" as its last pane bursts, and "gone" once it is gone for good: what makes the room's blocks the tank as it then is, and records that it is gone, so that the room is without it from then on.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_tank` | something of the game's own, to keep and to give back | What is told "stage_" and a stage's number, counted from none, as it comes to that stage, its first as its room is set up, "shattered" as its last pane bursts, and "gone" once it is gone for good: what makes the room's blocks the tank as it then is, and records that it is gone, so that the room is without it from then on. |

#### `self:count_head_shot()`

Counts a shot that landed on Mother Brain's head inside the tank.

#### `self:shown_at_rest(content)`

It shows nothing of itself: its tank is drawn by the things of its room that are its panes, by the patches it lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from. |

**Gives** table, a list of something of the game's own, to keep and to give back: nothing.

#### `self:patches_at_rest(content)`

The patches of its room's tiles it lays as its room is entered: its first stage's, which what it tells lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from. |

**Gives** table, a list of text: the patch's name.

#### `self:show(stage)`

Shows `stage`, one it comes to as it breaks: what it tells makes the room's blocks as that stage's patch has them, and the glass stands over its cells.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | something of the game's own, to keep and to give back | The stage, one of stages. |

#### `self:stand_over(cells)`

Has the glass solid and struck over `cells`, in blocks from its place, and over the room's open tiles that continue them, and nowhere else. Its solids stand as the room's own blocks do, as the cartridge's glass is blocks of the room: its first pane is one block, and the rest of the pane, below it and behind it, the room's extension cells that continue that block, met as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `cells` | table, a list of table of `x`, `y` | The blocks, across and down from its place; none for it to stand nowhere. |

#### `self:throw(places)`

Throws shards from the places given, each a chance way: mostly up or down, a little across.

| Given | Written as | What it is |
| --- | --- | --- |
| `places` | table, a list of whole number | How far across from its own place each shard flies from, in pixels, one shard for each. |

#### `self:cells()`

The colliders it stands and is struck by, a solid and a hurtbox for each cell it may be: those of its scene for the first.

**Gives** table, a list of table of `solid`, `hurtbox`.

#### `self:stages()`

The stages of its breaking, in order; the last of them bursts.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:stage()`

The number of the stage it is in.

**Gives** whole number.

#### `self:set_stage(stage)`

Sets it: the number of the stage it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The number of the stage it is in. |

#### `self:hits()`

How many shots have told against it: those that struck it and those that struck Mother Brain's head inside.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many shots have told against it: those that struck it and those that struck Mother Brain's head inside.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many shots have told against it: those that struck it and those that struck Mother Brain's head inside. |

#### `self:hold()`

How many more updates it waits between the two throws of a burst's shards, or before it is gone for good.

**Gives** whole number.

#### `self:set_hold(hold)`

Sets it: how many more updates it waits between the two throws of a burst's shards, or before it is gone for good.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | whole number | How many more updates it waits between the two throws of a burst's shards, or before it is gone for good. |

#### `self:bursting()`

Whether a pane has burst and the second throw of its shards is to come.

**Gives** boolean.

#### `self:set_bursting(bursting)`

Sets it: whether a pane has burst and the second throw of its shards is to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `bursting` | boolean | Whether a pane has burst and the second throw of its shards is to come. |

#### `self:shattering()`

Whether its last pane has burst and thrown all its shards, so that it is gone once its wait is over.

**Gives** boolean.

#### `self:set_shattering(shattering)`

Sets it: whether its last pane has burst and thrown all its shards, so that it is gone once its wait is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `shattering` | boolean | Whether its last pane has burst and thrown all its shards, so that it is gone once its wait is over. |

### mother_brain_glass: what your code may give

#### `told_of_tank(self)`

What is told "stage_" and a stage's number, counted from none, as it comes to that stage, its first as its room is set up, "shattered" as its last pane bursts, and "gone" once it is gone for good: what makes the room's blocks the tank as it then is, and records that it is gone, so that the room is without it from then on.

**Gives** something of the game's own, to keep and to give back.

#### `count_head_shot(self)`

Counts a shot that landed on Mother Brain's head inside the tank.

#### `shown_at_rest(self, content)`

It shows nothing of itself: its tank is drawn by the things of its room that are its panes, by the patches it lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from. |

**Gives** table, a list of something of the game's own, to keep and to give back: nothing.

#### `patches_at_rest(self, content)`

The patches of its room's tiles it lays as its room is entered: its first stage's, which what it tells lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from. |

**Gives** table, a list of text: the patch's name.

#### `show(self, stage)`

Shows `stage`, one it comes to as it breaks: what it tells makes the room's blocks as that stage's patch has them, and the glass stands over its cells.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | something of the game's own, to keep and to give back | The stage, one of stages. |

#### `stand_over(self, cells)`

Has the glass solid and struck over `cells`, in blocks from its place, and over the room's open tiles that continue them, and nowhere else. Its solids stand as the room's own blocks do, as the cartridge's glass is blocks of the room: its first pane is one block, and the rest of the pane, below it and behind it, the room's extension cells that continue that block, met as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `cells` | table, a list of table of `x`, `y` | The blocks, across and down from its place; none for it to stand nowhere. |

#### `throw(self, places)`

Throws shards from the places given, each a chance way: mostly up or down, a little across.

| Given | Written as | What it is |
| --- | --- | --- |
| `places` | table, a list of whole number | How far across from its own place each shard flies from, in pixels, one shard for each. |
