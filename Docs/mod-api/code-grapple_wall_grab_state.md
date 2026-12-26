# What the game offers mods' code: grapple_wall_grab_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## grapple_wall_grab_state

Holding onto a wall with the grapple beam, as the cartridge has it: a swing stopped by her hand at one of the angles its data names leaves her against the wall, in the wall's own pose. She stays while the attack is held and the line holds. Let go, the pose and the line stay for a window of updates more, in each of which a fresh press of the jump with a wall within the probe's reach on the side she faces is a wall jump, away from it. The update that finds the window run out drops her, and feels for no wall. A wall jump or a drop is made on the update after it is decided, as the line ends; she does not move meanwhile. Dropped, she is crouched aiming diagonally down, as the wall's pose is.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### grapple_wall_grab_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:at()`

Where in the room her middle is put, against the wall.

**Gives** x: number, y: number.

#### `self:window()`

The updates left of the window after she let go; below nothing while she still holds on.

**Gives** whole number.

#### `self:set_window(window)`

Sets it: the updates left of the window after she let go; below nothing while she still holds on.

| Given | Written as | What it is |
| --- | --- | --- |
| `window` | whole number | The updates left of the window after she let go; below nothing while she still holds on. |

#### `self:ending()`

What was decided on the update before, to be done on the next.

**Gives** one of "none", "drop", "wall_jump".

#### `self:set_ending(ending)`

Sets it: what was decided on the update before, to be done on the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `ending` | one of "none", "drop", "wall_jump" | What was decided on the update before, to be done on the next. |

### grapple_wall_grab_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
