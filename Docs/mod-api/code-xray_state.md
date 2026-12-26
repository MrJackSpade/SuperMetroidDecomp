# What the game offers mods' code: xray_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## xray_state

Looking through the X-ray scope: taken up with the scope selected, while the run action is held she stands, or crouches, still; up and down swing the scope's cone, and what the cone passes over is shown for what it is. Everything else in the room waits. The way behind her held turns her round in it, as she turns standing or crouched, and the cone keeps its swing the other way.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### xray_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look the player is shown in, by its name.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look the player is shown in, by its name. |

#### `self:is_turning()`

Whether she is turning round in the scope. The cartridge turns her in its turning poses, which are no kind of standing or crouching, so an update that ends in the turn does not count as one she rested on.

**Gives** boolean.

#### `self:turn(samus)`

Plays the turn she may make in the scope, for as long as time is held still in it, as the cartridge plays it in her input: the way behind her held turns her at once, and the turn's pictures count on as the update ends, so that on the update its last picture is on its last count she is back in the scope's own look.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by the way behind her and whether it is held. |

#### `self:leave_beam_on()`

Lets her go with the beam left on its course, as a refill from the reserves that covered the scope ends.

#### `self:look_at(samus, swing)`

Her look with the scope swung so far from level: her head is held one of five ways, changing where the scope's angle from straight up passes each of the angles her data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values give those angles. |
| `swing` | whole number | How far from level, in 256ths of a turn, less than nothing for up. |

**Gives** text: the look's name.

#### `self:stance()`

What her looks in the scope begin with, as she stood or crouched when she took it up: "xray_standing" or "xray_crouching".

**Gives** text.

#### `self:set_stance(stance)`

Sets it: what her looks in the scope begin with, as she stood or crouched when she took it up: "xray_standing" or "xray_crouching".

| Given | Written as | What it is |
| --- | --- | --- |
| `stance` | text | What her looks in the scope begin with, as she stood or crouched when she took it up: "xray_standing" or "xray_crouching". |

#### `self:beam_goes_on()`

Whether she is let go with the scope's beam left on its course: a refill from the reserves that covered the scope gives her back to herself, not to the scope, as the cartridge's does, and the beam goes on.

**Gives** boolean.

#### `self:set_beam_goes_on(beam_goes_on)`

Sets it: whether she is let go with the scope's beam left on its course: a refill from the reserves that covered the scope gives her back to herself, not to the scope, as the cartridge's does, and the beam goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam_goes_on` | boolean | Whether she is let go with the scope's beam left on its course: a refill from the reserves that covered the scope gives her back to herself, not to the scope, as the cartridge's does, and the beam goes on. |

#### `self:turn_field()`

What is left of a turn she makes in the scope, counted by its pictures; over while she is not turning.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_turn_field(turn_field)`

Sets it: what is left of a turn she makes in the scope, counted by its pictures; over while she is not turning.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_field` | something of the game's own, to keep and to give back | What is left of a turn she makes in the scope, counted by its pictures; over while she is not turning. |

#### `self:under_open_beam()`

Whether the scope's state was taken under its beam already open, holding time still about her own control (under its open beam): the beam is not opened afresh, and her speeds are left as they are.

**Gives** boolean.

### xray_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `is_turning(self)`

Whether she is turning round in the scope. The cartridge turns her in its turning poses, which are no kind of standing or crouching, so an update that ends in the turn does not count as one she rested on.

**Gives** boolean.

#### `turn(self, samus)`

Plays the turn she may make in the scope, for as long as time is held still in it, as the cartridge plays it in her input: the way behind her held turns her at once, and the turn's pictures count on as the update ends, so that on the update its last picture is on its last count she is back in the scope's own look.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by the way behind her and whether it is held. |

#### `leave_beam_on(self)`

Lets her go with the beam left on its course, as a refill from the reserves that covered the scope ends.

#### `look_at(self, samus, swing)`

Her look with the scope swung so far from level: her head is held one of five ways, changing where the scope's angle from straight up passes each of the angles her data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values give those angles. |
| `swing` | whole number | How far from level, in 256ths of a turn, less than nothing for up. |

**Gives** text: the look's name.
