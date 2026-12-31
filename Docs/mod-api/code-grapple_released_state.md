# What the game offers mods' code: grapple_released_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## grapple_released_state

Her flight after letting go of a swing on the grapple beam, as the cartridge flies her: it is not a jump. It begins on the update the swing lets go, with the speeds the swing gave her, and moves her on that update too. Her speed across only slows, by the release's own move values, whatever is held; her speed up wears away under gravity. It is over, and she is in an ordinary jump from the next update, once her rise has passed its top, on any update she moves down, or at a ceiling, and at once when she fires her grapple's line again. A flight over on the update it begins leaves her where she is on the next, and she is in the jump from the one after. On the update it begins she is still shown as she swung, and the view still follows her as it followed the swing's last update: slowly, if the swing was turning fast. A knockback waits through its first two updates, as it waits through the swing, and through those two her body is still the swing's. She faces as she swung until its first update has moved her, so the speed across the swing gave her carries her that way on it, and then the way the swing let her go: the cartridge's swing pose is hers until it changes her pose on the next ($9B:CB8B).

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### grapple_released_state: what you can call

#### `self:flight_form(owner)`

The body she flies in from the flight's second update: a jump's.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose forms are looked for by name. |

**Gives** text: the form's name.

#### `self:released(owner)`

What she is in once the flight is over: a jump that only takes her moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, let go. |

**Gives** player_state: the state.

#### `self:look()`

The swing's look on the update the flight begins, and a jump's from the next.

**Gives** text.

#### `self:swing_look()`

The look the swing left her in, shown until the flight's second update.

**Gives** text.

#### `self:swing_view()`

How slowly the view followed the swing's last update; null where it followed as ever.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:turns_to()`

The way she faces once the flight's first update has moved her.

**Gives** one of "left", "right".

#### `self:updates()`

How many updates of the flight have been played, the one it began on counted.

**Gives** whole number.

#### `self:set_updates(updates)`

Sets it: how many updates of the flight have been played, the one it began on counted.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates of the flight have been played, the one it began on counted. |

#### `self:over_at_once()`

Whether the flight was over on the update it began.

**Gives** boolean.

#### `self:set_over_at_once(over_at_once)`

Sets it: whether the flight was over on the update it began.

| Given | Written as | What it is |
| --- | --- | --- |
| `over_at_once` | boolean | Whether the flight was over on the update it began. |

### grapple_released_state: what your code may give

#### `flight_form(self, owner)`

The body she flies in from the flight's second update: a jump's.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose forms are looked for by name. |

**Gives** text: the form's name.

#### `released(self, owner)`

What she is in once the flight is over: a jump that only takes her moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, let go. |

**Gives** player_state: the state.

#### `look(self)`

The swing's look on the update the flight begins, and a jump's from the next.

**Gives** text.
