# What the game offers mods' code: crystal_flash_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crystal_flash_state

A crystal flash: at the edge of death, lying where a power bomb of hers lay as its blast ends, with the right actions held, her ammunition is turned into energy. She is upright from its start, where she is and whatever is around her; she rises a little, through anything; one piece of ammunition at a time, missiles, then super missiles, then power bombs, becomes energy; and it finishes with her standing where it left her, in the air or not. It is no shield: what a hurt left her is ended as it begins, as its rise ends, on every update of the taking and as it lets her go, so whatever touches her while her ammunition is taken hurts her on every update, and nothing knocks her back.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crystal_flash_state: what you can call

#### `self:goes_on_beneath_a_suit()`

A flash goes on beneath a suit however far it has come.

**Gives** boolean.

#### `self:go_on_from_suit(samus)`

The suit has left her in the front view, and gives her back to the flash, which goes on in it where it was held.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `self:is_in_the_front_view()`

Whether the flash goes on in the front view a suit left her in: a pose the cartridge counts as standing, so a bomb's throw takes her out of it as out of a stand (takes upright bomb jump).

**Gives** boolean.

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:let_fall_drained(updates, can_stand)`

Lets her fall drained while the flash goes on: it carries her for `updates` updates, its last among them, and then she falls drained (let fall drained).

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many of her updates pass until she falls, the one she falls on counted; one at least. |
| `can_stand` | boolean | Whether, once on her knees, she has the strength to get up. |

#### `self:rising()`

How many more updates she rises for.

**Gives** whole number.

#### `self:set_rising(rising)`

Sets it: how many more updates she rises for.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | whole number | How many more updates she rises for. |

#### `self:kind()`

Which of ammunition is being taken; their number once all of them have been.

**Gives** whole number.

#### `self:set_kind(kind)`

Sets it: which of ammunition is being taken; their number once all of them have been.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | whole number | Which of ammunition is being taken; their number once all of them have been. |

#### `self:risen_to()`

The height she had risen to as the rise ended, in whole pixels.

**Gives** whole number.

#### `self:set_risen_to(risen_to)`

Sets it: the height she had risen to as the rise ended, in whole pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `risen_to` | whole number | The height she had risen to as the rise ended, in whole pixels. |

#### `self:finishing()`

How many updates of the finish are left; null until the last of her ammunition is taken.

**Gives** whole number or nil.

#### `self:set_finishing(finishing?)`

Sets it: how many updates of the finish are left; null until the last of her ammunition is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `finishing` | whole number; may be left out | How many updates of the finish are left; null until the last of her ammunition is taken. |

#### `self:in_the_front_view()`

Whether a suit's collecting, laid over the flash, has left her in the front view: the flash's finish then lets her go in it, as the cartridge's finish leaves the pose she has, the suit's.

**Gives** boolean.

#### `self:set_in_the_front_view(in_the_front_view)`

Sets it: whether a suit's collecting, laid over the flash, has left her in the front view: the flash's finish then lets her go in it, as the cartridge's finish leaves the pose she has, the suit's.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_the_front_view` | boolean | Whether a suit's collecting, laid over the flash, has left her in the front view: the flash's finish then lets her go in it, as the cartridge's finish leaves the pose she has, the suit's. |

#### `self:falls_drained_in()`

The updates left before she falls drained out of the flash, when she has been let fall in it; none otherwise.

**Gives** whole number or nil.

#### `self:set_falls_drained_in(falls_drained_in?)`

Sets it: the updates left before she falls drained out of the flash, when she has been let fall in it; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_drained_in` | whole number; may be left out | The updates left before she falls drained out of the flash, when she has been let fall in it; none otherwise. |

#### `self:stands_once_fallen()`

Whether she, let fall drained in the flash, has the strength to get up once on her knees.

**Gives** boolean.

#### `self:set_stands_once_fallen(stands_once_fallen)`

Sets it: whether she, let fall drained in the flash, has the strength to get up once on her knees.

| Given | Written as | What it is |
| --- | --- | --- |
| `stands_once_fallen` | boolean | Whether she, let fall drained in the flash, has the strength to get up once on her knees. |

### crystal_flash_state: what your code may give

#### `goes_on_beneath_a_suit(self)`

A flash goes on beneath a suit however far it has come.

**Gives** boolean.

#### `go_on_from_suit(self, samus)`

The suit has left her in the front view, and gives her back to the flash, which goes on in it where it was held.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `is_in_the_front_view(self)`

Whether the flash goes on in the front view a suit left her in: a pose the cartridge counts as standing, so a bomb's throw takes her out of it as out of a stand (takes upright bomb jump).

**Gives** boolean.

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `let_fall_drained(self, updates, can_stand)`

Lets her fall drained while the flash goes on: it carries her for `updates` updates, its last among them, and then she falls drained (let fall drained).

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many of her updates pass until she falls, the one she falls on counted; one at least. |
| `can_stand` | boolean | Whether, once on her knees, she has the strength to get up. |
