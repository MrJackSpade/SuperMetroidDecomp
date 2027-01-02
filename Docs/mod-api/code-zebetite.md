# What the game offers mods' code: zebetite

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## zebetite

The Zebetites: the living barriers before Mother Brain. Only one stands at a time. It mends itself a little every update, so it falls only to a quick run of missiles. A hit that empties its health fells it, and it falls on its next turn of its own, which the hit's hurt holds off, standing as it is until then; then the next one along takes its place, and how many have fallen is remembered for good. Some are a single column, some a pair of stubs, one above and one below: the upper is the Zebetite, and it makes the lower on its first turn, as an enemy of its own, as the cartridge's makes its linked half. The two share their health: a hit on either leaves both at what it left the one struck, and both mend; the lower, emptied, simply falls, and the upper's fall brings on the next.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### zebetite: what you can call

#### `self:fallen_fact()`

The fact recorded for each one that has fallen, with its number after it.

**Gives** text.

#### `self:set_fallen_fact(fallen_fact)`

Sets it: the fact recorded for each one that has fallen, with its number after it.

| Given | Written as | What it is |
| --- | --- | --- |
| `fallen_fact` | text | The fact recorded for each one that has fallen, with its number after it. |

#### `self:share_health()`

Gives the other stub of its pair the health it has, and its flash.

#### `self:show_chipped()`

Shows its looks that a hit has taken some of its health.

#### `self:make_lower()`

Makes the lower stub of the pair standing, an enemy of its own of this same definition.

#### `self:fall()`

It falls. The lower stub of a pair is simply gone; the Zebetite is remembered fallen, and the next one along stands in its place, or with none left it is gone.

#### `self:stand()`

Stands the barrier whose turn it is where it belongs, or is gone if none is left: at its upper stub where it is a pair, whose lower stub it makes on its first turn.

#### `self:shown_at_rest(content)`

What it shows, as a picture of its room shows it: each of the barriers, whole, where it stands, a column or the two stubs of a pair, wherever its room's file places it. Only the first stands as the room is entered, and each of the others stands in its place once the one before has fallen: a picture of the room shows where all of them stand.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:shape(half_height)`

Sizes its column.

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How far its hurtbox and its solid reach above and below its middle, in pixels; their width stays. |

#### `self:show_health()`

Shows the picture for its health.

#### `self:leave_fall_effect()`

Leaves the effect of its fall where it stood.

#### `self:barriers()`

The barriers, in the order they stand.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:pictures()`

The timeline one that stands alone shows, for each band of its health.

**Gives** something of the game's own, to keep and to give back.

#### `self:pair_pictures()`

The timeline each of a pair shows, for each band of its health.

**Gives** something of the game's own, to keep and to give back.

#### `self:barrier_now()`

Which of the barriers stands, counted from nought; as many as there are once all have fallen.

**Gives** whole number.

#### `self:set_barrier_now(barrier_now)`

Sets it: which of the barriers stands, counted from nought; as many as there are once all have fallen.

| Given | Written as | What it is |
| --- | --- | --- |
| `barrier_now` | whole number | Which of the barriers stands, counted from nought; as many as there are once all have fallen. |

#### `self:upper()`

The upper stub of the pair this is the lower stub of; none for the Zebetite itself.

**Gives** zebetite or nil.

#### `self:set_upper(upper?)`

Sets it: the upper stub of the pair this is the lower stub of; none for the Zebetite itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `upper` | zebetite; may be left out | The upper stub of the pair this is the lower stub of; none for the Zebetite itself. |

#### `self:partner()`

The other stub of its pair, while both stand.

**Gives** zebetite or nil.

#### `self:set_partner(partner?)`

Sets it: the other stub of its pair, while both stand.

| Given | Written as | What it is |
| --- | --- | --- |
| `partner` | zebetite; may be left out | The other stub of its pair, while both stand. |

#### `self:makes_lower()`

Whether the pair standing has yet to make its lower stub: on its first turn of its own.

**Gives** boolean.

#### `self:set_makes_lower(makes_lower)`

Sets it: whether the pair standing has yet to make its lower stub: on its first turn of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `makes_lower` | boolean | Whether the pair standing has yet to make its lower stub: on its first turn of its own. |

### zebetite: what your code may give

#### `fallen_fact(self)`

The fact recorded for each one that has fallen, with its number after it.

**Gives** text.

#### `share_health(self)`

Gives the other stub of its pair the health it has, and its flash.

#### `show_chipped(self)`

Shows its looks that a hit has taken some of its health.

#### `make_lower(self)`

Makes the lower stub of the pair standing, an enemy of its own of this same definition.

#### `fall(self)`

It falls. The lower stub of a pair is simply gone; the Zebetite is remembered fallen, and the next one along stands in its place, or with none left it is gone.

#### `stand(self)`

Stands the barrier whose turn it is where it belongs, or is gone if none is left: at its upper stub where it is a pair, whose lower stub it makes on its first turn.

#### `shown_at_rest(self, content)`

What it shows, as a picture of its room shows it: each of the barriers, whole, where it stands, a column or the two stubs of a pair, wherever its room's file places it. Only the first stands as the room is entered, and each of the others stands in its place once the one before has fallen: a picture of the room shows where all of them stand.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `shape(self, half_height)`

Sizes its column.

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How far its hurtbox and its solid reach above and below its middle, in pixels; their width stays. |

#### `show_health(self)`

Shows the picture for its health.

#### `leave_fall_effect(self)`

Leaves the effect of its fall where it stood.
