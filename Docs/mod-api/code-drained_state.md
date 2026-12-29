# What the game offers mods' code: drained_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## drained_state

Drained of her strength, as Mother Brain's beam and the giant Metroid leave her. Whatever drains her says how she is: pinned in the beam, fallen to her knees, stood up, or frozen as she takes in the hyper beam. On her knees she tries to rise when Up is pressed: able to, she gets to her feet and is her own again; unable, she sinks back. She cannot move or fire until she is.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### drained_state: what you can call

#### `self:posed()`

How she is.

**Gives** one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released".

#### `self:set_posed(posed)`

Sets it: how she is.

| Given | Written as | What it is |
| --- | --- | --- |
| `posed` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | How she is. |

#### `self:can_stand()`

Whether she has the strength to get up when Up is pressed.

**Gives** boolean.

#### `self:set_can_stand(can_stand)`

Sets it: whether she has the strength to get up when Up is pressed.

| Given | Written as | What it is |
| --- | --- | --- |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed. |

#### `self:glows()`

Whether she glows with every colour in turn.

**Gives** boolean.

#### `self:set_glows(glows)`

Sets it: whether she glows with every colour in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `glows` | boolean | Whether she glows with every colour in turn. |

#### `self:glow_hold()`

How many updates each colour of her glow is held.

**Gives** whole number.

#### `self:set_glow_hold(glow_hold)`

Sets it: how many updates each colour of her glow is held.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_hold` | whole number | How many updates each colour of her glow is held. |

#### `self:begin_glow()`

Has her glow, each colour held for an update.

#### `self:slow_glow(most)`

Has each colour of her glow held an update longer, up to a most.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most updates a colour is held. |

#### `self:end_glow()`

Ends her glow.

#### `self:glow_step()`

Which colour of her glow shows.

**Gives** whole number.

#### `self:set_glow_step(glow_step)`

Sets it: which colour of her glow shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_step` | whole number | Which colour of her glow shows. |

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:put(pose)`

Puts her in a pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose; one that passes by itself begins its timeline from the start. |

#### `self:release()`

Lets her go from the beam that pinned her: her move on this update is her own, that of the knockback whose pose the cartridge pins her in, ended (move once over), and she leaves this state for it.

#### `self:passing_timeline(owner)`

The name of the timeline of the passing pose she is in, as her picture chooses it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose timeline for the way she faces comes before one for either way. |

**Gives** text: the timeline's name.

#### `self:collapse_left()`

The updates of her collapse still to come as she is let fall (let fall drained), through which she is held still.

**Gives** whole number.

#### `self:set_collapse_left(collapse_left)`

Sets it: the updates of her collapse still to come as she is let fall (let fall drained), through which she is held still.

| Given | Written as | What it is |
| --- | --- | --- |
| `collapse_left` | whole number | The updates of her collapse still to come as she is let fall (let fall drained), through which she is held still. |

#### `self:landing_left()`

The counts of her landing still to run, once she has landed on her knees; none before she has.

**Gives** whole number.

#### `self:set_landing_left(landing_left)`

Sets it: the counts of her landing still to run, once she has landed on her knees; none before she has.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_left` | whole number | The counts of her landing still to run, once she has landed on her knees; none before she has. |

#### `self:passing()`

What plays the pose that passes by itself, struggling, getting up or released; null while she is in none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_passing(passing?)`

Sets it: what plays the pose that passes by itself, struggling, getting up or released; null while she is in none.

| Given | Written as | What it is |
| --- | --- | --- |
| `passing` | something of the game's own, to keep and to give back; may be left out | What plays the pose that passes by itself, struggling, getting up or released; null while she is in none. |

#### `self:glow_wait()`

How many more updates the colour of her glow is held.

**Gives** whole number.

#### `self:set_glow_wait(glow_wait)`

Sets it: how many more updates the colour of her glow is held.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_wait` | whole number | How many more updates the colour of her glow is held. |

#### `self:moves_as()`

What she was doing, which goes on moving her beneath the drained look; none where the drain moves her itself.

**Gives** player_state or nil.

#### `self:released()`

Whether the beam that pinned her has let her go (release).

**Gives** boolean.

#### `self:set_released(released)`

Sets it: whether the beam that pinned her has let her go (release).

| Given | Written as | What it is |
| --- | --- | --- |
| `released` | boolean | Whether the beam that pinned her has let her go (release). |

### drained_state: what your code may give

#### `posed(self)`

How she is.

**Gives** one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released".

#### `can_stand(self)`

Whether she has the strength to get up when Up is pressed.

**Gives** boolean.

#### `glows(self)`

Whether she glows with every colour in turn.

**Gives** boolean.

#### `glow_hold(self)`

How many updates each colour of her glow is held.

**Gives** whole number.

#### `begin_glow(self)`

Has her glow, each colour held for an update.

#### `slow_glow(self, most)`

Has each colour of her glow held an update longer, up to a most.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most updates a colour is held. |

#### `end_glow(self)`

Ends her glow.

#### `glow_step(self)`

Which colour of her glow shows.

**Gives** whole number.

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `put(self, pose)`

Puts her in a pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose; one that passes by itself begins its timeline from the start. |

#### `release(self)`

Lets her go from the beam that pinned her: her move on this update is her own, that of the knockback whose pose the cartridge pins her in, ended (move once over), and she leaves this state for it.

#### `passing_timeline(self, owner)`

The name of the timeline of the passing pose she is in, as her picture chooses it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose timeline for the way she faces comes before one for either way. |

**Gives** text: the timeline's name.
