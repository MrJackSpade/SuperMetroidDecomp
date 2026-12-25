# What the game offers mods' code: work_robot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## work_robot

A Work Robot of the Wrecked Ship. With the power off it stands dead, a solid thing to climb on. With the power on it tramps back and forth, turning at walls and ledges, and fires lasers level, up and down as it goes. It cannot be destroyed, but a shot makes it flinch and holds its fire for a while, and Samus can ride on its head.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### work_robot: what you can call

#### `self:powered()`

Whether the ship's power is on, so that it walks.

**Gives** boolean.

#### `self:set_powered(powered)`

Sets it: whether the ship's power is on, so that it walks.

| Given | Written as | What it is |
| --- | --- | --- |
| `powered` | boolean | Whether the ship's power is on, so that it walks. |

#### `self:pose()`

For one without power, the timeline of the pose it stands in.

**Gives** text.

#### `self:set_pose(pose)`

Sets it: for one without power, the timeline of the pose it stands in.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | For one without power, the timeline of the pose it stands in. |

#### `self:laser_is_heard()`

Whether a laser it fires is heard. The cartridge asks for the sound only when its body reaches into the view's columns, its bottom reaches the view's top or below, and its top lies less than a view's height below the top of the room, wherever the view stands down the room: one lower in its room fires silently even in view.

**Gives** boolean: true where it is.

#### `self:footstep_is_heard()`

Whether its step is heard. The cartridge asks for it only when its place lies past the view's left and top edges and no further than a view's width and height beyond them: a pixel to the right of and below the view itself.

**Gives** boolean: true where it is.

#### `self:cool()`

Counts its cooldown down by one.

#### `self:take_step(parts)`

Takes the step a cue describes: a wall or a ledge turns it round.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `self:flinch()`

Flinches from a shot, toward or away from Samus, and holds its fire a while longer.

#### `self:feels_floor(side)`

Whether there is floor a body's width to one side of it, felt as the cartridge feels it: by moving a pixel down from there. It is left at its own whole pixels, with the part of a pixel that move left it at.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side it feels on, whichever way it faces. |

**Gives** boolean: true where there is floor.

#### `self:cooldown()`

How many more of its steps, "cool" cues and held-off lasers must count down before it may fire again.

**Gives** whole number.

#### `self:set_cooldown(cooldown)`

Sets it: how many more of its steps, "cool" cues and held-off lasers must count down before it may fire again.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown` | whole number | How many more of its steps, "cool" cues and held-off lasers must count down before it may fire again. |

#### `self:fall_speed()`

How far down it tries to move each update, which grows while it is in the air and is kept when it lands.

**Gives** number.

#### `self:set_fall_speed(fall_speed)`

Sets it: how far down it tries to move each update, which grows while it is in the air and is kept when it lands.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall_speed` | number | How far down it tries to move each update, which grows while it is in the air and is kept when it lands. |

#### `self:glow()`

The glow a powered robot shows on itself; none for one without power.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_glow(glow?)`

Sets it: the glow a powered robot shows on itself; none for one without power.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | something of the game's own, to keep and to give back; may be left out | The glow a powered robot shows on itself; none for one without power. |

### work_robot: what your code may give

#### `powered(self)`

Whether the ship's power is on, so that it walks.

**Gives** boolean.

#### `pose(self)`

For one without power, the timeline of the pose it stands in.

**Gives** text.

#### `laser_is_heard(self)`

Whether a laser it fires is heard. The cartridge asks for the sound only when its body reaches into the view's columns, its bottom reaches the view's top or below, and its top lies less than a view's height below the top of the room, wherever the view stands down the room: one lower in its room fires silently even in view.

**Gives** boolean: true where it is.

#### `footstep_is_heard(self)`

Whether its step is heard. The cartridge asks for it only when its place lies past the view's left and top edges and no further than a view's width and height beyond them: a pixel to the right of and below the view itself.

**Gives** boolean: true where it is.

#### `cool(self)`

Counts its cooldown down by one.

#### `take_step(self, parts)`

Takes the step a cue describes: a wall or a ledge turns it round.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `flinch(self)`

Flinches from a shot, toward or away from Samus, and holds its fire a while longer.

#### `feels_floor(self, side)`

Whether there is floor a body's width to one side of it, felt as the cartridge feels it: by moving a pixel down from there. It is left at its own whole pixels, with the part of a pixel that move left it at.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side it feels on, whichever way it faces. |

**Gives** boolean: true where there is floor.
