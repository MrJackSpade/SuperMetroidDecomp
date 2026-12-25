# What the game offers mods' code: torizo_eye_beam

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## torizo_eye_beam

A beam from Golden Torizo's eyes: it flies straight and bursts on what it meets. Where one bursts on the floor, flames follow if the Torizo is letting them burn when the cue "floor_flames" of its timeline comes.

It has all a [cued_projectile](code-cued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### torizo_eye_beam: what you can call

#### `self:fired_by(torizo)`

Tells it which Torizo fired it.

| Given | Written as | What it is |
| --- | --- | --- |
| `torizo` | torizo | The Torizo, asked as the beam bursts on the floor whether it lets flames burn there. |

#### `self:torizo()`

The Torizo whose eyes it came from; null until it is told.

**Gives** torizo or nil.

#### `self:set_torizo(torizo?)`

Sets it: the Torizo whose eyes it came from; null until it is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `torizo` | torizo; may be left out | The Torizo whose eyes it came from; null until it is told. |

### torizo_eye_beam: what your code may give

#### `fired_by(self, torizo)`

Tells it which Torizo fired it.

| Given | Written as | What it is |
| --- | --- | --- |
| `torizo` | torizo | The Torizo, asked as the beam bursts on the floor whether it lets flames burn there. |
