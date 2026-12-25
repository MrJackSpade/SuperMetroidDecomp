# What the game offers mods' code: placed_item

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## placed_item

An item of this game as a room places it: one that may lie in a Chozo ball. The ball is a barrier around it, which it lays in the room beside itself (lays), and is there until the item has been taken.

It has all a [item](code-item.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### placed_item: what you can call

#### `self:in_ball()`

Whether it lies in a Chozo ball.

**Gives** boolean.

#### `self:set_in_ball(in_ball)`

Sets it: whether it lies in a Chozo ball.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_ball` | boolean | Whether it lies in a Chozo ball. |

#### `self:ball_when()`

When its ball is there, the item not taken: for an item that lies bare where its room has none for it, as the Gravity Suit does in a game whose items are all there before Phantoon is beaten. Null for one in its ball wherever it lies.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_ball_when(ball_when?)`

Sets it: when its ball is there, the item not taken: for an item that lies bare where its room has none for it, as the Gravity Suit does in a game whose items are all there before Phantoon is beaten. Null for one in its ball wherever it lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `ball_when` | something of the game's own, to keep and to give back; may be left out | When its ball is there, the item not taken: for an item that lies bare where its room has none for it, as the Gravity Suit does in a game whose items are all there before Phantoon is beaten. Null for one in its ball wherever it lies. |

#### `self:lays(content)`

Its ball, where it lies in one: there when the item is, or as ball when says, and gone for good once the item has been taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the ball from its definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it; nothing for one in no ball.

#### `self:ball(content)`

A new ball around it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the ball from its definition. |

**Gives** barrier: the ball.

### placed_item: what your code may give

#### `in_ball(self)`

Whether it lies in a Chozo ball.

**Gives** boolean.

#### `ball_when(self)`

When its ball is there, the item not taken: for an item that lies bare where its room has none for it, as the Gravity Suit does in a game whose items are all there before Phantoon is beaten. Null for one in its ball wherever it lies.

**Gives** something of the game's own, to keep and to give back or nil.

#### `lays(self, content)`

Its ball, where it lies in one: there when the item is, or as ball when says, and gone for good once the item has been taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the ball from its definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it; nothing for one in no ball.

#### `ball(self, content)`

A new ball around it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the ball from its definition. |

**Gives** barrier: the ball.
