# What the game offers mods' code: bomb_burst

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bomb_burst

The burst one of Samus's bombs leaves. Its settings do all it does where it burst. What is its own is what becomes of it where a Reflec sends it on: a burst flying to the right as the explosion of her beam, or down as the explosion of her missile. That one flies as a missile does and strikes the room as one, for as long as the explosion plays, and hits as the bomb did. It holds the bomb's place, and leaves nothing.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bomb_burst: what you can call

#### `self:reaches(area_left, area_top, area_width, area_height)`

Whether it reaches into `area` where it burst, as the cartridge's test for the one enemy shot that looks for her bombs' bursts has it (Mother Brain's bomb, $86:C1B8). One sent on reaches nothing so: that test passes by a bomb whose count is not nought, and one sent on counts its speed there.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What asks, in room pixels. |
| `area_top` | whole number | What asks, in room pixels. |
| `area_width` | whole number | What asks, in room pixels. |
| `area_height` | whole number | What asks, in room pixels. |

**Gives** boolean: true where it does.

#### `self:own_speed(across, down)`

The speed one sent on has of itself, before what it takes of her movement.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | 1 where it is sent right, 0 where it is sent down. |
| `down` | whole number | 1 where it is sent down, 0 where it is sent right. |

**Gives** x: number, y: number: the speed.

#### `self:sent()`

Whether it is one that was sent on, and flies.

**Gives** boolean.

#### `self:set_sent(sent)`

Sets it: whether it is one that was sent on, and flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `sent` | boolean | Whether it is one that was sent on, and flies. |

#### `self:to_set_off()`

Whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on.

**Gives** samus: samus or nil, across: whole number or nil, down: whole number or nil.

#### `self:set_to_set_off(samus?, across?, down?)`

Sets it: whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus; may be left out | Whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on. |
| `across` | whole number; may be left out | Whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on. |
| `down` | whole number; may be left out | Whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on. |

### bomb_burst: what your code may give

#### `reaches(self, area_left, area_top, area_width, area_height)`

Whether it reaches into `area` where it burst, as the cartridge's test for the one enemy shot that looks for her bombs' bursts has it (Mother Brain's bomb, $86:C1B8). One sent on reaches nothing so: that test passes by a bomb whose count is not nought, and one sent on counts its speed there.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What asks, in room pixels. |
| `area_top` | whole number | What asks, in room pixels. |
| `area_width` | whole number | What asks, in room pixels. |
| `area_height` | whole number | What asks, in room pixels. |

**Gives** boolean: true where it does.

#### `own_speed(self, across, down)`

The speed one sent on has of itself, before what it takes of her movement.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | 1 where it is sent right, 0 where it is sent down. |
| `down` | whole number | 1 where it is sent down, 0 where it is sent right. |

**Gives** x: number, y: number: the speed.
