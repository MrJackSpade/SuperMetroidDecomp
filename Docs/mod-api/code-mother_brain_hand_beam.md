# What the game offers mods' code: mother_brain_hand_beam

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_hand_beam

The glow at Mother Brain's hand as she fires its beam, and each piece of the beam. Each "piece" cue of its timeline has her lay down the next piece of the beam; "end" takes it away.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_hand_beam: what you can call

#### `self:fired_by(owner)`

Says whose hand it glows at.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain who fires it, asked for the next piece at each "piece" cue while she lives. |

#### `self:owner()`

The Mother Brain who lays the beam down; null until it is told.

**Gives** mother_brain or nil.

#### `self:set_owner(owner?)`

Sets it: the Mother Brain who lays the beam down; null until it is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain; may be left out | The Mother Brain who lays the beam down; null until it is told. |

### mother_brain_hand_beam: what your code may give

#### `fired_by(self, owner)`

Says whose hand it glows at.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain who fires it, asked for the next piece at each "piece" cue while she lives. |
