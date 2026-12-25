# What the game offers mods' code: boyon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## boyon

A Boyon: a blob that rests until Samus comes near across, and then bounces straight up and down on the spot for as long as she stays near, always finishing the bounce it is in. It moves by whole pixels only.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### boyon: what you can call

#### `self:speed_multiplier()`

What its bounce curve is multiplied by.

**Gives** whole number.

#### `self:set_speed_multiplier(speed_multiplier)`

Sets it: what its bounce curve is multiplied by.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_multiplier` | whole number | What its bounce curve is multiplied by. |

#### `self:jump_height()`

How high its bounce carries it, in pixels.

**Gives** whole number.

#### `self:set_jump_height(jump_height)`

Sets it: how high its bounce carries it, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_height` | whole number | How high its bounce carries it, in pixels. |

#### `self:reach()`

How near across Samus must come, in pixels, for it to bounce.

**Gives** whole number.

#### `self:set_reach(reach)`

Sets it: how near across Samus must come, in pixels, for it to bounce.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near across Samus must come, in pixels, for it to bounce. |

#### `self:speed_at(step)`

The speed of the bounce at a step down from the top of its arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many steps down from the top it is, the top being none. |

**Gives** number: the speed, in pixels an update.

#### `self:doing()`

What it is doing.

**Gives** one of "finding_baseline", "resting", "rising", "falling", "landed".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "finding_baseline", "resting", "rising", "falling", "landed" | What it is doing. |

#### `self:step()`

How many steps down from the top of its arc it is; -1 once it has risen past the top.

**Gives** whole number.

#### `self:set_step(step)`

Sets it: how many steps down from the top of its arc it is; -1 once it has risen past the top.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many steps down from the top of its arc it is; -1 once it has risen past the top. |

#### `self:baseline()`

The step at which a fall has brought it back to where it rests.

**Gives** whole number.

#### `self:set_baseline(baseline)`

Sets it: the step at which a fall has brought it back to where it rests.

| Given | Written as | What it is |
| --- | --- | --- |
| `baseline` | whole number | The step at which a fall has brought it back to where it rests. |

### boyon: what your code may give

#### `speed_multiplier(self)`

What its bounce curve is multiplied by.

**Gives** whole number.

#### `jump_height(self)`

How high its bounce carries it, in pixels.

**Gives** whole number.

#### `reach(self)`

How near across Samus must come, in pixels, for it to bounce.

**Gives** whole number.

#### `speed_at(self, step)`

The speed of the bounce at a step down from the top of its arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many steps down from the top it is, the top being none. |

**Gives** number: the speed, in pixels an update.
