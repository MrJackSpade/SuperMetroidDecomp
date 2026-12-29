# What the game offers mods' code: condition_region

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## condition_region

A region of the room that keeps the player in a condition (player conditions) for as long as their body is in it, and lets it go as they leave it or the room.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### condition_region: what you can call

#### `self:size()`

The region's width and height, in pixels; its top-left is where this node stands.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: the region's width and height, in pixels; its top-left is where this node stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The region's width and height, in pixels; its top-left is where this node stands. Across. |
| `y` | whole number | The region's width and height, in pixels; its top-left is where this node stands. Down. |

#### `self:condition()`

The condition it keeps the player in, by its name in the player's values.

**Gives** text.

#### `self:set_condition(condition)`

Sets it: the condition it keeps the player in, by its name in the player's values.

| Given | Written as | What it is |
| --- | --- | --- |
| `condition` | text | The condition it keeps the player in, by its name in the player's values. |

#### `self:steers_to_middle()`

Whether a condition that steers toward a place steers toward the region's middle (steers toward).

**Gives** boolean.

#### `self:set_steers_to_middle(steers_to_middle)`

Sets it: whether a condition that steers toward a place steers toward the region's middle (steers toward).

| Given | Written as | What it is |
| --- | --- | --- |
| `steers_to_middle` | boolean | Whether a condition that steers toward a place steers toward the region's middle (steers toward). |

#### `self:area()`

The region of the room it covers.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:keeps()`

Whether it keeps the player in its condition now.

**Gives** boolean.

#### `self:set_keeps(keeps)`

Sets it: whether it keeps the player in its condition now.

| Given | Written as | What it is |
| --- | --- | --- |
| `keeps` | boolean | Whether it keeps the player in its condition now. |

### condition_region: what your code may give

#### `size(self)`

The region's width and height, in pixels; its top-left is where this node stands.

**Gives** x: whole number, y: whole number.

#### `condition(self)`

The condition it keeps the player in, by its name in the player's values.

**Gives** text.

#### `steers_to_middle(self)`

Whether a condition that steers toward a place steers toward the region's middle (steers toward).

**Gives** boolean.

#### `area(self)`

The region of the room it covers.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `keeps(self)`

Whether it keeps the player in its condition now.

**Gives** boolean.
