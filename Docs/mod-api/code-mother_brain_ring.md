# What the game offers mods' code: mother_brain_ring

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_ring

One of the rings Mother Brain breathes. It sits at her mouth a moment, harmless, and then flies straight. It bursts on Samus, on the giant Metroid that shields her, and, with a jolt, where it leaves the fighting floor.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_ring: what you can call

#### `self:held_by(owner)`

Has the ring sit at `owner`'s mouth before it flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain who breathed it. |

#### `self:owner()`

The Mother Brain who breathed it, at whose mouth it sits before it flies; null for none.

**Gives** mother_brain or nil.

#### `self:set_owner(owner?)`

Sets it: the Mother Brain who breathed it, at whose mouth it sits before it flies; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain; may be left out | The Mother Brain who breathed it, at whose mouth it sits before it flies; null for none. |

#### `self:speed()`

The velocity it was launched with, which it flies at once it leaves her mouth.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the velocity it was launched with, which it flies at once it leaves her mouth.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The velocity it was launched with, which it flies at once it leaves her mouth. Across. |
| `y` | number | The velocity it was launched with, which it flies at once it leaves her mouth. Down. |

#### `self:held()`

How many more updates it sits at her mouth, harming no one.

**Gives** whole number.

#### `self:set_held(held)`

Sets it: how many more updates it sits at her mouth, harming no one.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | whole number | How many more updates it sits at her mouth, harming no one. |

### mother_brain_ring: what your code may give

#### `held_by(self, owner)`

Has the ring sit at `owner`'s mouth before it flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain who breathed it. |
