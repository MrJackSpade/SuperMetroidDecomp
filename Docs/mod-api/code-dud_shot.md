# What the game offers mods' code: dud_shot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dud_shot

A still shot of an enemy's that her shots cannot destroy, as the cartridge's indestructible dud is: it does not move itself, the enemy that fired it placing it; it touches Samus; and it stops her beams and missiles with the dud's sound and takes nothing from them, in the room's pass of her shots against the enemies' shots. A plasma shot goes on through it, sounding the dud all the same; a bomb and what she strikes with her body never meet it. An enemy whose shot meets Samus and her shots only some of the time says when (meets).

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dud_shot: what you can call

#### `self:meets()`

Whether it meets Samus and her shots on this update.

**Gives** boolean.

### dud_shot: what your code may give

#### `meets(self)`

Whether it meets Samus and her shots on this update.

**Gives** boolean.
