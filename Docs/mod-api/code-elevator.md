# What the game offers mods' code: elevator

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## elevator

An elevator, update for update as the cartridge's. Samus arms it by standing on the blocks it rests on; a press of its way on its next turn starts the ride. It then moves each turn with Samus held above it until her own step down meets the door of its shaft. In the room the ride reaches, the elevator there starts from where rides arrive, with Samus on it, and comes back to rest before she is let go, still facing forward. One whose door the world's layout leads nowhere, which the room walls up as it comes in, takes no ride: it would carry her into a shaft no door leaves. It lays the door of its shaft and the place play begins at on it (lays), which a room's file does not place.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### elevator: what you can call

#### `self:goes_down()`

Whether it takes Samus down; otherwise up.

**Gives** boolean.

#### `self:set_goes_down(goes_down)`

Sets it: whether it takes Samus down; otherwise up.

| Given | Written as | What it is |
| --- | --- | --- |
| `goes_down` | boolean | Whether it takes Samus down; otherwise up. |

#### `self:way_out()`

What the door of its shaft is called in the room; empty for an elevator with none.

**Gives** text.

#### `self:set_way_out(way_out)`

Sets it: what the door of its shaft is called in the room; empty for an elevator with none.

| Given | Written as | What it is |
| --- | --- | --- |
| `way_out` | text | What the door of its shaft is called in the room; empty for an elevator with none. |

#### `self:leads_to_room()`

The room that door leads to, by its file.

**Gives** text.

#### `self:set_leads_to_room(leads_to_room)`

Sets it: the room that door leads to, by its file.

| Given | Written as | What it is |
| --- | --- | --- |
| `leads_to_room` | text | The room that door leads to, by its file. |

#### `self:leads_to_exit()`

The door of that room it leads to, by its name there.

**Gives** text.

#### `self:set_leads_to_exit(leads_to_exit)`

Sets it: the door of that room it leads to, by its name there.

| Given | Written as | What it is |
| --- | --- | --- |
| `leads_to_exit` | text | The door of that room it leads to, by its name there. |

#### `self:begins_at()`

What the place on it is called where a game taken up here begins; empty for an elevator with none.

**Gives** text.

#### `self:set_begins_at(begins_at)`

Sets it: what the place on it is called where a game taken up here begins; empty for an elevator with none.

| Given | Written as | What it is |
| --- | --- | --- |
| `begins_at` | text | What the place on it is called where a game taken up here begins; empty for an elevator with none. |

#### `self:arrives_at_y()`

The height in the room at which it stands as a ride arrives, in pixels.

**Gives** whole number.

#### `self:set_arrives_at_y(arrives_at_y)`

Sets it: the height in the room at which it stands as a ride arrives, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `arrives_at_y` | whole number | The height in the room at which it stands as a ride arrives, in pixels. |

#### `self:rests_on()`

The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_rests_on(left, top, width, height)`

Sets it: the blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels. |
| `top` | whole number | The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels. |
| `width` | whole number | The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels. |
| `height` | whole number | The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels. |

#### `self:speed()`

How far it moves each update of a ride, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it moves each update of a ride, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it moves each update of a ride, as a number of pixels. |

#### `self:holds_samus_above()`

How far above it Samus's middle is held, in pixels.

**Gives** whole number.

#### `self:set_holds_samus_above(holds_samus_above)`

Sets it: how far above it Samus's middle is held, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `holds_samus_above` | whole number | How far above it Samus's middle is held, in pixels. |

#### `self:departure_sound()`

The sound of it setting off, by name.

**Gives** text.

#### `self:set_departure_sound(departure_sound)`

Sets it: the sound of it setting off, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `departure_sound` | text | The sound of it setting off, by name. |

#### `self:rest_sound()`

The sound asked for as it comes to rest, by name.

**Gives** text.

#### `self:set_rest_sound(rest_sound)`

Sets it: the sound asked for as it comes to rest, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_sound` | text | The sound asked for as it comes to rest, by name. |

#### `self:lays(content)`

The door of its shaft (way out), across the shaft's end its way, and the place play begins at (begins at), over the middle of the blocks it rests on with the view on the screen that place is on: both there whether or not the elevator is, as the way up from Green Brinstar's main shaft is when Samus comes in where the elevator is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Not needed: neither has a definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.

#### `self:is_stood_on(under_left, under_top, under_width, under_height, from_left)`

Whether a step down stopped over `under`, the row of pixels beneath Samus's feet, met the blocks it rests on first: her blocks are tried from the left or from the right, and the first one met is the one she stands on.

| Given | Written as | What it is |
| --- | --- | --- |
| `under_left` | whole number | In the room, in pixels, as wide as her body. |
| `under_top` | whole number | In the room, in pixels, as wide as her body. |
| `under_width` | whole number | In the room, in pixels, as wide as her body. |
| `under_height` | whole number | In the room, in pixels, as wide as her body. |
| `from_left` | boolean | Whether her blocks are tried from the left, and not from the right. |

**Gives** boolean: true where it met them first.

#### `self:fast_elevators()`

FAST ELEVATORS, as Super Metroid Redux's are (elevator pace).

**Gives** boolean.

#### `self:wait_for_press(journey, samus)`

Its door armed, it starts the ride on a fresh press of its way; without one the door is disarmed.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's ride, which is begun or whose door is disarmed. |
| `samus` | player | Samus, whose press is read, and whose shots, bombs and charge are gone as the ride begins. |

#### `self:carry_display(samus)`

Carries the display with Samus on the ride that takes her away, at the height the ride shows her at.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, where it holds her now. |

#### `self:return_to_rest(journey, samus, step)`

Moves back toward where it rests by `step`. One that takes her up receives her from above and stops once it is no higher than its rest; one that takes her down receives her from below and stops only once it is above its rest. It then stands at its rest, and she is let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's ride, ended as it comes to rest. |
| `samus` | player | Samus, held above it until then. |
| `step` | number | In pixels, either way as a positive number. |

#### `self:move_by(pixels)`

Moves it up or down, through whatever is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | number | Downward as a positive number, parts of a pixel among them. |

#### `self:hold(samus)`

Puts Samus above it: over its middle, keeping what part of a pixel she had across, and at a whole pixel's height.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose speed up or down is taken from her too. |

#### `self:step_rest_look()`

Shows its timeline, where its data has one, and moves it on an update.

#### `self:journey()`

The session's elevator's journey, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_journey(journey)`

Sets it: the session's elevator's journey, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's elevator's journey, handed as this is made. |

#### `self:rest_y()`

The height in the room at which it rests, in whole pixels: where the room's scene has it.

**Gives** whole number.

#### `self:set_rest_y(rest_y)`

Sets it: the height in the room at which it rests, in whole pixels: where the room's scene has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_y` | whole number | The height in the room at which it rests, in whole pixels: where the room's scene has it. |

#### `self:shaft_leads()`

Whether its shaft has a door its way over it: none where the world's layout leads its door nowhere.

**Gives** boolean.

#### `self:set_shaft_leads(shaft_leads)`

Sets it: whether its shaft has a door its way over it: none where the world's layout leads its door nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `shaft_leads` | boolean | Whether its shaft has a door its way over it: none where the world's layout leads its door nowhere. |

#### `self:timelines()`

The timelines its data gives; none until that is read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data gives; none until that is read.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data gives; none until that is read. |

#### `self:shown_below_top()`

How far below the display's standard top Samus is shown on the ride it takes her away on: the display is carried with her, so that she rides at an even height where the camera, which follows as the cartridge's does, holds still and then catches up. Null but on such a ride.

**Gives** whole number or nil.

#### `self:set_shown_below_top(shown_below_top?)`

Sets it: how far below the display's standard top Samus is shown on the ride it takes her away on: the display is carried with her, so that she rides at an even height where the camera, which follows as the cartridge's does, holds still and then catches up. Null but on such a ride.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_below_top` | whole number; may be left out | How far below the display's standard top Samus is shown on the ride it takes her away on: the display is carried with her, so that she rides at an even height where the camera, which follows as the cartridge's does, holds still and then catches up. Null but on such a ride. |

#### `self:shown_shift()`

How far below the camera's top the display's standard top is shown on the ride it receives: it comes evenly, over what is left of the ride, to where the room puts it, where the room would move it at once as the shaft's screens open and close. Null but on such a ride.

**Gives** number or nil.

#### `self:set_shown_shift(shown_shift?)`

Sets it: how far below the camera's top the display's standard top is shown on the ride it receives: it comes evenly, over what is left of the ride, to where the room puts it, where the room would move it at once as the shaft's screens open and close. Null but on such a ride.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_shift` | number; may be left out | How far below the camera's top the display's standard top is shown on the ride it receives: it comes evenly, over what is left of the ride, to where the room puts it, where the room would move it at once as the shaft's screens open and close. Null but on such a ride. |

### elevator: what your code may give

#### `goes_down(self)`

Whether it takes Samus down; otherwise up.

**Gives** boolean.

#### `way_out(self)`

What the door of its shaft is called in the room; empty for an elevator with none.

**Gives** text.

#### `leads_to_room(self)`

The room that door leads to, by its file.

**Gives** text.

#### `leads_to_exit(self)`

The door of that room it leads to, by its name there.

**Gives** text.

#### `begins_at(self)`

What the place on it is called where a game taken up here begins; empty for an elevator with none.

**Gives** text.

#### `arrives_at_y(self)`

The height in the room at which it stands as a ride arrives, in pixels.

**Gives** whole number.

#### `rests_on(self)`

The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `speed(self)`

How far it moves each update of a ride, as a number of pixels.

**Gives** number.

#### `holds_samus_above(self)`

How far above it Samus's middle is held, in pixels.

**Gives** whole number.

#### `departure_sound(self)`

The sound of it setting off, by name.

**Gives** text.

#### `rest_sound(self)`

The sound asked for as it comes to rest, by name.

**Gives** text.

#### `lays(self, content)`

The door of its shaft (way out), across the shaft's end its way, and the place play begins at (begins at), over the middle of the blocks it rests on with the view on the screen that place is on: both there whether or not the elevator is, as the way up from Green Brinstar's main shaft is when Samus comes in where the elevator is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Not needed: neither has a definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.

#### `is_stood_on(self, under_left, under_top, under_width, under_height, from_left)`

Whether a step down stopped over `under`, the row of pixels beneath Samus's feet, met the blocks it rests on first: her blocks are tried from the left or from the right, and the first one met is the one she stands on.

| Given | Written as | What it is |
| --- | --- | --- |
| `under_left` | whole number | In the room, in pixels, as wide as her body. |
| `under_top` | whole number | In the room, in pixels, as wide as her body. |
| `under_width` | whole number | In the room, in pixels, as wide as her body. |
| `under_height` | whole number | In the room, in pixels, as wide as her body. |
| `from_left` | boolean | Whether her blocks are tried from the left, and not from the right. |

**Gives** boolean: true where it met them first.

#### `fast_elevators(self)`

FAST ELEVATORS, as Super Metroid Redux's are (elevator pace).

**Gives** boolean.

#### `wait_for_press(self, journey, samus)`

Its door armed, it starts the ride on a fresh press of its way; without one the door is disarmed.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's ride, which is begun or whose door is disarmed. |
| `samus` | player | Samus, whose press is read, and whose shots, bombs and charge are gone as the ride begins. |

#### `carry_display(self, samus)`

Carries the display with Samus on the ride that takes her away, at the height the ride shows her at.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, where it holds her now. |

#### `return_to_rest(self, journey, samus, step)`

Moves back toward where it rests by `step`. One that takes her up receives her from above and stops once it is no higher than its rest; one that takes her down receives her from below and stops only once it is above its rest. It then stands at its rest, and she is let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's ride, ended as it comes to rest. |
| `samus` | player | Samus, held above it until then. |
| `step` | number | In pixels, either way as a positive number. |

#### `move_by(self, pixels)`

Moves it up or down, through whatever is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | number | Downward as a positive number, parts of a pixel among them. |

#### `hold(self, samus)`

Puts Samus above it: over its middle, keeping what part of a pixel she had across, and at a whole pixel's height.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose speed up or down is taken from her too. |

#### `step_rest_look(self)`

Shows its timeline, where its data has one, and moves it on an update.
