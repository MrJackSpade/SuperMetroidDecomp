# What the game offers mods' code: crocomire_spike_piece

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crocomire_spike_piece

One piece of the spike wall Crocomire's skeleton breaks through. It is thrown up and falls, gathering speed across faster and faster up to its own limit, and bursts into dust on the floor. It harms nothing.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crocomire_spike_piece: what you can call

#### `self:begin(growth, most_quickening, fastest, launch_speed, gravity, landing_y, dust, crumble_sound, landing_sound)`

Sets the piece off.

| Given | Written as | What it is |
| --- | --- | --- |
| `growth` | number | How much its quickening across grows each update. |
| `most_quickening` | number | The most its quickening across grows to. |
| `fastest` | whole number | The most whole pixels an update it moves across. |
| `launch_speed` | number | The speed down it starts with; up, when less than nothing. |
| `gravity` | number | The speed down it gains each update. |
| `landing_y` | whole number | How far down the room it lands, in pixels. |
| `dust` | text | The effect it leaves where it lands, by the data file of its timeline; empty for none. |
| `crumble_sound` | text | The sound of it crumbling as it lands, by name; empty for none. |
| `landing_sound` | text | The sound of its landing, by name; empty for none. |

#### `self:growth()`

How much its quickening across grows each update.

**Gives** number.

#### `self:set_growth(growth)`

Sets it: how much its quickening across grows each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `growth` | number | How much its quickening across grows each update. |

#### `self:most_quickening()`

The most its quickening across grows to.

**Gives** number.

#### `self:set_most_quickening(most_quickening)`

Sets it: the most its quickening across grows to.

| Given | Written as | What it is |
| --- | --- | --- |
| `most_quickening` | number | The most its quickening across grows to. |

#### `self:fastest()`

The most whole pixels an update it moves across.

**Gives** whole number.

#### `self:set_fastest(fastest)`

Sets it: the most whole pixels an update it moves across.

| Given | Written as | What it is |
| --- | --- | --- |
| `fastest` | whole number | The most whole pixels an update it moves across. |

#### `self:quickening()`

How much speed across it gains this update, its whole 256ths alone counted.

**Gives** number.

#### `self:set_quickening(quickening)`

Sets it: how much speed across it gains this update, its whole 256ths alone counted.

| Given | Written as | What it is |
| --- | --- | --- |
| `quickening` | number | How much speed across it gains this update, its whole 256ths alone counted. |

#### `self:across()`

Its speed across, to the right.

**Gives** number.

#### `self:set_across(across)`

Sets it: its speed across, to the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed across, to the right. |

#### `self:fall()`

Its speed down; up, while less than nothing.

**Gives** number.

#### `self:set_fall(fall)`

Sets it: its speed down; up, while less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall` | number | Its speed down; up, while less than nothing. |

#### `self:gravity()`

The speed down it gains each update.

**Gives** number.

#### `self:set_gravity(gravity)`

Sets it: the speed down it gains each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity` | number | The speed down it gains each update. |

#### `self:landing_y()`

The height in the room it lands at, in pixels.

**Gives** whole number.

#### `self:set_landing_y(landing_y)`

Sets it: the height in the room it lands at, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_y` | whole number | The height in the room it lands at, in pixels. |

#### `self:dust()`

The effect it leaves where it lands, by the data file of its timeline; empty for none.

**Gives** text.

#### `self:set_dust(dust)`

Sets it: the effect it leaves where it lands, by the data file of its timeline; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `dust` | text | The effect it leaves where it lands, by the data file of its timeline; empty for none. |

#### `self:crumble_sound()`

The sound of it crumbling as it lands, by name; empty for none.

**Gives** text.

#### `self:set_crumble_sound(crumble_sound)`

Sets it: the sound of it crumbling as it lands, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumble_sound` | text | The sound of it crumbling as it lands, by name; empty for none. |

#### `self:landing_sound()`

The sound of its landing, by name; empty for none.

**Gives** text.

#### `self:set_landing_sound(landing_sound)`

Sets it: the sound of its landing, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_sound` | text | The sound of its landing, by name; empty for none. |

### crocomire_spike_piece: what your code may give

#### `begin(self, growth, most_quickening, fastest, launch_speed, gravity, landing_y, dust, crumble_sound, landing_sound)`

Sets the piece off.

| Given | Written as | What it is |
| --- | --- | --- |
| `growth` | number | How much its quickening across grows each update. |
| `most_quickening` | number | The most its quickening across grows to. |
| `fastest` | whole number | The most whole pixels an update it moves across. |
| `launch_speed` | number | The speed down it starts with; up, when less than nothing. |
| `gravity` | number | The speed down it gains each update. |
| `landing_y` | whole number | How far down the room it lands, in pixels. |
| `dust` | text | The effect it leaves where it lands, by the data file of its timeline; empty for none. |
| `crumble_sound` | text | The sound of it crumbling as it lands, by name; empty for none. |
| `landing_sound` | text | The sound of its landing, by name; empty for none. |
