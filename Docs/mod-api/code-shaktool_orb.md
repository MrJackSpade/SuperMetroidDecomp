# What the game offers mods' code: shaktool_orb

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shaktool_orb

One of the three orbs of Shaktool's attack. The first flies the way it was fired until it meets the room's blocks or Samus, and is gone. The other two, which hurt nobody, wait where they were fired until their timeline's cue "set_off", fly after it, and are gone once it is.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shaktool_orb: what you can call

#### `self:follow(lead)`

Makes it one that waits, and then flies after `lead` for as long as that is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `lead` | shaktool_orb | The first orb. |

#### `self:speed()`

The speed it flies at, by which it moves itself.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the speed it flies at, by which it moves itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at, by which it moves itself. Across. |
| `y` | number | The speed it flies at, by which it moves itself. Down. |

#### `self:flying()`

Whether it flies.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether it flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether it flies. |

#### `self:lead()`

The orb it flies after; null for the first.

**Gives** shaktool_orb or nil.

#### `self:set_lead(lead?)`

Sets it: the orb it flies after; null for the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `lead` | shaktool_orb; may be left out | The orb it flies after; null for the first. |

### shaktool_orb: what your code may give

#### `follow(self, lead)`

Makes it one that waits, and then flies after `lead` for as long as that is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `lead` | shaktool_orb | The first orb. |
