# What the game offers mods' code: draygon_goop

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## draygon_goop

A gob of Draygon's goop. It flies straight; coming near Samus it sticks to her, and each one stuck halves her speed across again. A stuck one wears off after a while, or is thrown off by anything her body alone can hurt with. A power bomb's blast clears every one it reaches and frees her of them all. Its settings say what a shot does to it in flight and what it may leave.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### draygon_goop: what you can call

#### `self:play_turn(room)`

Its own turn: following her while stuck, or flying on and sticking where it comes near her or has touched her.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose player it sticks to. |

#### `self:stuck()`

Whether it has stuck to Samus.

**Gives** boolean.

#### `self:set_stuck(stuck)`

Sets it: whether it has stuck to Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `stuck` | boolean | Whether it has stuck to Samus. |

#### `self:place()`

Which it is of those stuck to her, counted from one as it stuck, by which it sits lower down her.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: which it is of those stuck to her, counted from one as it stuck, by which it sits lower down her.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Which it is of those stuck to her, counted from one as it stuck, by which it sits lower down her. |

#### `self:stuck_for()`

How many more updates it stays stuck.

**Gives** whole number.

#### `self:set_stuck_for(stuck_for)`

Sets it: how many more updates it stays stuck.

| Given | Written as | What it is |
| --- | --- | --- |
| `stuck_for` | whole number | How many more updates it stays stuck. |

#### `self:touched()`

Whether its hit landed on Samus since its last turn, which sticks it to her on its next.

**Gives** boolean.

#### `self:set_touched(touched)`

Sets it: whether its hit landed on Samus since its last turn, which sticks it to her on its next.

| Given | Written as | What it is |
| --- | --- | --- |
| `touched` | boolean | Whether its hit landed on Samus since its last turn, which sticks it to her on its next. |

### draygon_goop: what your code may give

#### `play_turn(self, room)`

Its own turn: following her while stuck, or flying on and sticking where it comes near her or has touched her.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose player it sticks to. |
