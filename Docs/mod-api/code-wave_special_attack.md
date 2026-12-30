# What the game offers mods' code: wave_special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## wave_special_attack

A light of the wave beam's special attack: the four swing to and fro through her like weights on springs, for their lifetime.

It has all a [special_attack](code-special_attack.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### wave_special_attack: what you can call

#### `self:pulse_sound()`

The sound of the wave lights swinging back through her.

**Gives** text.

#### `self:set_pulse_sound(pulse_sound)`

Sets it: the sound of the wave lights swinging back through her.

| Given | Written as | What it is |
| --- | --- | --- |
| `pulse_sound` | text | The sound of the wave lights swinging back through her. |

#### `self:drawn(speed, toward)`

A speed drawn a little further toward where she is, up to its limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, less than nothing for left or up. |
| `toward` | whole number | How far she is along it, in whole pixels: less than nothing for left or up of it. |

**Gives** number: the speed after the pull.

#### `self:starts()`

Where each wave light starts, from her, as her values gave them when it was set going.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_starts(starts)`

Sets it: where each wave light starts, from her, as her values gave them when it was set going.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts` | table, a list of something of the game's own, to keep and to give back | Where each wave light starts, from her, as her values gave them when it was set going. |

#### `self:swing()`

The speed it swings at, which it moves by itself.

**Gives** x: number, y: number.

#### `self:set_swing(x, y)`

Sets it: the speed it swings at, which it moves by itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it swings at, which it moves by itself. Across. |
| `y` | number | The speed it swings at, which it moves by itself. Down. |

### wave_special_attack: what your code may give

#### `pulse_sound(self)`

The sound of the wave lights swinging back through her.

**Gives** text.

#### `drawn(self, speed, toward)`

A speed drawn a little further toward where she is, up to its limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, less than nothing for left or up. |
| `toward` | whole number | How far she is along it, in whole pixels: less than nothing for left or up of it. |

**Gives** number: the speed after the pull.
