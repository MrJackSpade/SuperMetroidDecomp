# What the game offers mods' code: refilling_from_reserves_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## refilling_from_reserves_state

Being refilled from the reserve tanks after her energy ran out: energy comes back a little each update until she is full, which empties the tanks of what is left, or the tanks are empty. Where her reserves keep the rest (reserves keep the rest), being full leaves in them what she did not need, and the refill ends on the update after its last, the first that gives her nothing. She neither moves nor can be hit meanwhile, and everything else in the room waits. Her safety from a hurt runs down beneath it, unless the refill holds it (refill holds safety): then every update of it, its last too, keeps what is left of it. What she was doing is kept beneath it, neither left nor played, and she goes on in it once the refill is over. The energy is given as each update begins: on the update that leaves the tanks empty she is her own again before anything of it is decided, and that whole update is played, she and the enemies moving, as the cartridge's refill lets time run again before its last update's play.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### refilling_from_reserves_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:most_given(samus)`

The most the refill gives her on one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose data says it. |

**Gives** whole number: how much energy.

#### `self:sound_refill(owner)`

Asks for the refill's sound on every eighth update of the game's clock.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose game's clock and sounds are used. |

#### `self:stand_her_up_beneath()`

Stands her up beneath the refill, as the end of an X-ray scope's beam stranded open does as the refill holds time still: what she was doing is left for standing, or a crouch in a crouching body, at its end, as the cartridge's end of the scope puts her pose and her movement at rest whatever she was doing, and keeps her boost and her speed across: Reserve Mode's way into the Blue Suit (https://wiki.supermetroid.run/Shinespark_Suit#Reserve_Mode).

#### `self:finish(samus)`

Ends the refill as an update begins: she goes on in what she was doing as it began, as she was then, a landing she was settling from among it, as the cartridge's refill leaves her pose and its count where they were. The X-ray scope does not take her back: the refill gave her its hold, and she is her own again at rest, with time running, while the scope's beam goes on with its course (step beam). Stood up beneath the refill, she stands, or crouches in a crouching body (stand her up beneath).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, given back to what the refill covered. |

#### `self:look_field()`

The look she is refilled in, by her body and her footing as it began: "morph_ball", "standing" or "falling".

**Gives** text.

#### `self:set_look_field(look_field)`

Sets it: the look she is refilled in, by her body and her footing as it began: "morph_ball", "standing" or "falling".

| Given | Written as | What it is |
| --- | --- | --- |
| `look_field` | text | The look she is refilled in, by her body and her footing as it began: "morph_ball", "standing" or "falling". |

#### `self:stood_up()`

Whether the X-ray scope's beam, ending while the refill holds time still, stood her up beneath it (stand her up beneath).

**Gives** boolean.

#### `self:set_stood_up(stood_up)`

Sets it: whether the X-ray scope's beam, ending while the refill holds time still, stood her up beneath it (stand her up beneath).

| Given | Written as | What it is |
| --- | --- | --- |
| `stood_up` | boolean | Whether the X-ray scope's beam, ending while the refill holds time still, stood her up beneath it (stand her up beneath). |

### refilling_from_reserves_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `most_given(self, samus)`

The most the refill gives her on one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose data says it. |

**Gives** whole number: how much energy.

#### `sound_refill(self, owner)`

Asks for the refill's sound on every eighth update of the game's clock.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose game's clock and sounds are used. |

#### `stand_her_up_beneath(self)`

Stands her up beneath the refill, as the end of an X-ray scope's beam stranded open does as the refill holds time still: what she was doing is left for standing, or a crouch in a crouching body, at its end, as the cartridge's end of the scope puts her pose and her movement at rest whatever she was doing, and keeps her boost and her speed across: Reserve Mode's way into the Blue Suit (https://wiki.supermetroid.run/Shinespark_Suit#Reserve_Mode).

#### `finish(self, samus)`

Ends the refill as an update begins: she goes on in what she was doing as it began, as she was then, a landing she was settling from among it, as the cartridge's refill leaves her pose and its count where they were. The X-ray scope does not take her back: the refill gave her its hold, and she is her own again at rest, with time running, while the scope's beam goes on with its course (step beam). Stood up beneath the refill, she stands, or crouches in a crouching body (stand her up beneath).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, given back to what the refill covered. |
