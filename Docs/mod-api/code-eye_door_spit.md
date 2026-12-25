# What the game offers mods' code: eye_door_spit

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## eye_door_spit

What the eye of an eye door spits. It forms in front of the eye, then flies at where Samus was, gathering speed all the way, and bursts on terrain, its eye destroyed or not. A shot stops it where it is in a cloud of fire, which its settings play as its end. It harms her at a touch from the update it is spat, forming, flying and bursting alike, as the cartridge's does, which is never told to pass her by.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### eye_door_spit: what you can call

#### `self:burst()`

Stops it where it is and starts its burst, whose timeline's cue "end" takes it away.

#### `self:two_fifty_sixths(count)`

So many 256ths of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many; less than nothing for a distance left or up. |

**Gives** number: the distance.

#### `self:speed()`

The speed it flies at now, set as it takes aim and growing on each update of its flight.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the speed it flies at now, set as it takes aim and growing on each update of its flight.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at now, set as it takes aim and growing on each update of its flight. Across. |
| `y` | number | The speed it flies at now, set as it takes aim and growing on each update of its flight. Down. |

#### `self:gain()`

What its speed gains on each update of its flight: a sixteenth of the speed it was aimed with.

**Gives** x: number, y: number.

#### `self:set_gain(x, y)`

Sets it: what its speed gains on each update of its flight: a sixteenth of the speed it was aimed with.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | What its speed gains on each update of its flight: a sixteenth of the speed it was aimed with. Across. |
| `y` | number | What its speed gains on each update of its flight: a sixteenth of the speed it was aimed with. Down. |

#### `self:flying()`

Whether it is in flight: from its cue "fly" until its cue "stop" or its burst.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether it is in flight: from its cue "fly" until its cue "stop" or its burst.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether it is in flight: from its cue "fly" until its cue "stop" or its burst. |

### eye_door_spit: what your code may give

#### `burst(self)`

Stops it where it is and starts its burst, whose timeline's cue "end" takes it away.

#### `two_fifty_sixths(self, count)`

So many 256ths of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many; less than nothing for a distance left or up. |

**Gives** number: the distance.
