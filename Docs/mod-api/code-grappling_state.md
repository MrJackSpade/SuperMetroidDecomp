# What the game offers mods' code: grappling_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## grappling_state

Swinging on the grapple beam in her swinging pose: she is nothing but the end of the line, which the line's swing puts where it turns to (grapple swing); nothing moves her body through the room. Letting go of the attack, or losing what the line held, lets go: hanging still and straight down she drops, standing, on the update after, and otherwise she flies off at twice the swing's speed along the line's own direction, facing the way it turned. Stopped by her hand at one of the exact angles the swing's data names, she is left in that angle's pose: held crouched, or against a wall.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### grappling_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:rope_start()`

Where the line ends by her as she swings, which her body hangs from: none before she is first placed.

**Gives** x: number or nil, y: number or nil.

#### `self:fly_off(owner, swing, look, view?)`

She flies off a swing she let go of (release), aiming ahead: the flight is its own movement (grapple released state), shown as `look` on its first update.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, given the speed the swing lets her go with; the flight turns her to the facing it gives. |
| `swing` | something of the game's own, to keep and to give back | The swing she let go of, not hanging still. |
| `look` | text | The look the swing had her in. |
| `view` | something of the game's own, to keep and to give back; may be left out | How slowly the view followed her on it; null where it followed as ever. |

**Gives** grapple_released_state: the flight.

#### `self:swing()`

The swing of the line that holds her, taken from her beam as she enters; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_swing(swing?)`

Sets it: the swing of the line that holds her, taken from her beam as she enters; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `swing` | something of the game's own, to keep and to give back; may be left out | The swing of the line that holds her, taken from her beam as she enters; null before. |

#### `self:dropping()`

Whether she let go hanging still and straight down, to be dropped on the next update.

**Gives** boolean.

#### `self:set_dropping(dropping)`

Sets it: whether she let go hanging still and straight down, to be dropped on the next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `dropping` | boolean | Whether she let go hanging still and straight down, to be dropped on the next update. |

### grappling_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `rope_start(self)`

Where the line ends by her as she swings, which her body hangs from: none before she is first placed.

**Gives** x: number or nil, y: number or nil.

#### `fly_off(self, owner, swing, look, view?)`

She flies off a swing she let go of (release), aiming ahead: the flight is its own movement (grapple released state), shown as `look` on its first update.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, given the speed the swing lets her go with; the flight turns her to the facing it gives. |
| `swing` | something of the game's own, to keep and to give back | The swing she let go of, not hanging still. |
| `look` | text | The look the swing had her in. |
| `view` | something of the game's own, to keep and to give back; may be left out | How slowly the view followed her on it; null where it followed as ever. |

**Gives** grapple_released_state: the flight.
