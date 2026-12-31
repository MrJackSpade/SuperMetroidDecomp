# What the game offers mods' code: kraid_lint

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kraid_lint

One of the three spikes in Kraid's belly. Once Kraid stands at its full height each, in its turn, pushes out of the belly, flashes as it gathers, and fires across the room, to be loaded again after a while. A spike in flight is a platform Samus can ride; its point knocks her back and hurts her, once for each time it comes out. A touch of Kraid's arm sets the lowest one off at once.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kraid_lint: what you can call

#### `self:height()`

How far below Kraid's place it sits, in pixels; above, when less than nothing.

**Gives** whole number.

#### `self:set_height(height)`

Sets it: how far below Kraid's place it sits, in pixels; above, when less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | How far below Kraid's place it sits, in pixels; above, when less than nothing. |

#### `self:emerge_offset()`

How far right of Kraid's place it comes out, in pixels; left, when less than nothing.

**Gives** whole number.

#### `self:set_emerge_offset(emerge_offset)`

Sets it: how far right of Kraid's place it comes out, in pixels; left, when less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `emerge_offset` | whole number | How far right of Kraid's place it comes out, in pixels; left, when less than nothing. |

#### `self:initial_delay()`

How many updates after Kraid has grown it first comes out.

**Gives** whole number.

#### `self:set_initial_delay(initial_delay)`

Sets it: how many updates after Kraid has grown it first comes out.

| Given | Written as | What it is |
| --- | --- | --- |
| `initial_delay` | whole number | How many updates after Kraid has grown it first comes out. |

#### `self:fires_when_arm_touched()`

Whether it is the one a touch of Kraid's arm sets off.

**Gives** boolean.

#### `self:set_fires_when_arm_touched(fires_when_arm_touched)`

Sets it: whether it is the one a touch of Kraid's arm sets off.

| Given | Written as | What it is |
| --- | --- | --- |
| `fires_when_arm_touched` | boolean | Whether it is the one a touch of Kraid's arm sets off. |

#### `self:take_kraids_colours(colours)`

Shows it in the colours of Kraid's parts at once, in place of those it showed before, unless it shows its flash's this update. A change is worked out for it by the picture it shows, so while it shows none it is shown none.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change of colours Kraid's parts are in, kept until he gives another. |

#### `self:arm_touched()`

A touch of Kraid's arm has the one it sets off fire at once, from its first turn on.

#### `self:show_own_colours()`

Shows it in its flash's colours or in Kraid's, whichever it shows this update.

#### `self:set_flashing(flashing)`

Has it show its flash's colours, or Kraid's again.

| Given | Written as | What it is |
| --- | --- | --- |
| `flashing` | boolean | Whether its flash's colours are shown, from now until it is told otherwise. |

#### `self:strike_samus()`

Its point, meeting Samus, knocks her back and hurts her, and then is harmless until it comes out again.

#### `self:show_as_platform(shown)`

Shows or hides it; hidden, it is no platform either.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether it is in sight and can be stood on. |

#### `self:set_x(x)`

Puts it at a place across the room, at the height it is at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across, in whole pixels; the part of a pixel it has is kept, as the cartridge sets only the whole of its place, which its last flight left a half over. |

#### `self:kraid()`

The Kraid it belongs to; null until its first turn finds him.

**Gives** kraid or nil.

#### `self:set_kraid(kraid?)`

Sets it: the Kraid it belongs to; null until its first turn finds him.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid` | kraid; may be left out | The Kraid it belongs to; null until its first turn finds him. |

#### `self:phase()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:wait()`

How many more updates it waits inside his belly, or gathers.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates it waits inside his belly, or gathers.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates it waits inside his belly, or gathers. |

#### `self:travel()`

How far it has come out of his belly, in pixels.

**Gives** whole number.

#### `self:set_travel(travel)`

Sets it: how far it has come out of his belly, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `travel` | whole number | How far it has come out of his belly, in pixels. |

#### `self:placed_at()`

Kraid's count of his spikes' settings back (lints placed) as it last took its height from him. Until he first sets them it lies where its room places it, as the cartridge's does.

**Gives** whole number.

#### `self:set_placed_at(placed_at)`

Sets it: kraid's count of his spikes' settings back (lints placed) as it last took its height from him. Until he first sets them it lies where its room places it, as the cartridge's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `placed_at` | whole number | Kraid's count of his spikes' settings back (lints placed) as it last took its height from him. Until he first sets them it lies where its room places it, as the cartridge's does. |

#### `self:harmless()`

Whether it hurts no one and is met by no shot, from its striking Samus or flying too far left until it next comes out.

**Gives** boolean.

#### `self:set_harmless(harmless)`

Sets it: whether it hurts no one and is met by no shot, from its striking Samus or flying too far left until it next comes out.

| Given | Written as | What it is |
| --- | --- | --- |
| `harmless` | boolean | Whether it hurts no one and is met by no shot, from its striking Samus or flying too far left until it next comes out. |

#### `self:shown()`

Whether it is in sight.

**Gives** boolean.

#### `self:set_shown(shown)`

Sets it: whether it is in sight.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether it is in sight. |

#### `self:begun()`

Whether it has taken note that Kraid has grown.

**Gives** boolean.

#### `self:set_begun(begun)`

Sets it: whether it has taken note that Kraid has grown.

| Given | Written as | What it is |
| --- | --- | --- |
| `begun` | boolean | Whether it has taken note that Kraid has grown. |

#### `self:hidden_for_growth()`

Whether it has gone out of sight for Kraid's growing, which it does once.

**Gives** boolean.

#### `self:set_hidden_for_growth(hidden_for_growth)`

Sets it: whether it has gone out of sight for Kraid's growing, which it does once.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden_for_growth` | boolean | Whether it has gone out of sight for Kraid's growing, which it does once. |

#### `self:kraid_colours()`

The colours of Kraid's parts, as Kraid last gave them.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_kraid_colours(kraid_colours?)`

Sets it: the colours of Kraid's parts, as Kraid last gave them.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid_colours` | something of the game's own, to keep and to give back; may be left out | The colours of Kraid's parts, as Kraid last gave them. |

#### `self:colours_shown()`

The colours last shown on it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_colours_shown(colours_shown?)`

Sets it: the colours last shown on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_shown` | something of the game's own, to keep and to give back; may be left out | The colours last shown on it. |

#### `self:flash_colours()`

The colours of its hurt flash, which it shows as it gathers.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_flash_colours(flash_colours)`

Sets it: the colours of its hurt flash, which it shows as it gathers.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_colours` | something of the game's own, to keep and to give back | The colours of its hurt flash, which it shows as it gathers. |

#### `self:flashing()`

Whether it shows its flash's colours this update, in place of Kraid's.

**Gives** boolean.

#### `self:set_flashing(flashing)`

Sets it: whether it shows its flash's colours this update, in place of Kraid's.

| Given | Written as | What it is |
| --- | --- | --- |
| `flashing` | boolean | Whether it shows its flash's colours this update, in place of Kraid's. |

### kraid_lint: what your code may give

#### `height(self)`

How far below Kraid's place it sits, in pixels; above, when less than nothing.

**Gives** whole number.

#### `emerge_offset(self)`

How far right of Kraid's place it comes out, in pixels; left, when less than nothing.

**Gives** whole number.

#### `initial_delay(self)`

How many updates after Kraid has grown it first comes out.

**Gives** whole number.

#### `fires_when_arm_touched(self)`

Whether it is the one a touch of Kraid's arm sets off.

**Gives** boolean.

#### `take_kraids_colours(self, colours)`

Shows it in the colours of Kraid's parts at once, in place of those it showed before, unless it shows its flash's this update. A change is worked out for it by the picture it shows, so while it shows none it is shown none.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change of colours Kraid's parts are in, kept until he gives another. |

#### `arm_touched(self)`

A touch of Kraid's arm has the one it sets off fire at once, from its first turn on.

#### `show_own_colours(self)`

Shows it in its flash's colours or in Kraid's, whichever it shows this update.

#### `set_flashing(self, flashing)`

Has it show its flash's colours, or Kraid's again.

| Given | Written as | What it is |
| --- | --- | --- |
| `flashing` | boolean | Whether its flash's colours are shown, from now until it is told otherwise. |

#### `strike_samus(self)`

Its point, meeting Samus, knocks her back and hurts her, and then is harmless until it comes out again.

#### `show_as_platform(self, shown)`

Shows or hides it; hidden, it is no platform either.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether it is in sight and can be stood on. |

#### `set_x(self, x)`

Puts it at a place across the room, at the height it is at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across, in whole pixels; the part of a pixel it has is kept, as the cartridge sets only the whole of its place, which its last flight left a half over. |
