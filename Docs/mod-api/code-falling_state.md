# What the game offers mods' code: falling_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## falling_state

Falling through the air, having walked off a floor or been let go in the air, until landing. Steering against the way the player faces turns them in the air.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### falling_state: what you can call

#### `self:arm()`

How the arm is held in the stance the fall is in: at rest before it has one.

**Gives** one of "at_rest", "forward", "out".

#### `self:stance()`

The stance the player holds in this fall; none before they have held one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:stance_field()`

The stance the player last held in this fall, once they have held one, and the one this update's input asks for.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_stance_field(stance_field?)`

Sets it: the stance the player last held in this fall, once they have held one, and the one this update's input asks for.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance_field` | something of the game's own, to keep and to give back; may be left out | The stance the player last held in this fall, once they have held one, and the one this update's input asks for. |

#### `self:stance_asked()`

The stance this update's input asks for, taken up once the fall has moved.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_stance_asked(stance_asked)`

Sets it: the stance this update's input asks for, taken up once the fall has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance_asked` | something of the game's own, to keep and to give back | The stance this update's input asks for, taken up once the fall has moved. |

#### `self:stance_entered()`

The stance the player was in as the fall began, which the first stance they hold in it changes from.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_stance_entered(stance_entered)`

Sets it: the stance the player was in as the fall began, which the first stance they hold in it changes from.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance_entered` | something of the game's own, to keep and to give back | The stance the player was in as the fall began, which the first stance they hold in it changes from. |

#### `self:aims_before_turning()`

Whether this update's input is read with up and down before the way behind (passes over behind).

**Gives** boolean.

#### `self:set_aims_before_turning(aims_before_turning)`

Sets it: whether this update's input is read with up and down before the way behind (passes over behind).

| Given | Written as | What it is |
| --- | --- | --- |
| `aims_before_turning` | boolean | Whether this update's input is read with up and down before the way behind (passes over behind). |

#### `self:off_floor()`

Whether the player walked off a floor into this fall, and so begins it from rest.

**Gives** boolean.

#### `self:begun_plain()`

Whether the fall begins in the plain stance, aiming level with the arm at rest, whatever is held.

**Gives** boolean.

### falling_state: what your code may give

#### `arm(self)`

How the arm is held in the stance the fall is in: at rest before it has one.

**Gives** one of "at_rest", "forward", "out".

#### `stance(self)`

The stance the player holds in this fall; none before they have held one.

**Gives** something of the game's own, to keep and to give back or nil.
