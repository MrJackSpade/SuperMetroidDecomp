# What the game offers mods' code: gunship

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## gunship

Samus's gunship. It hovers where it landed, bobbing. When she stands on its hatch and presses down it takes her in, refills everything she carries, asks whether to save, and lets her out again. Told to "land", it comes down out of the sky with her aboard. Once the escape has begun, taking her in is the end: it fires its engines and leaves the planet.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### gunship: what you can call

#### `self:take_samus_in(samus)`

With Samus standing on its hatch, a press of down takes her in.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be standing within 8 pixels of the ship's middle; she is turned to face forward. |

#### `self:answered(yes)`

Her answer has come back: a yes saves, and either way the pad opens to let her out, with its sound. It is acted on as it comes back, on the turn that asked, and the pad's wait counts from the ship's next turn: the cartridge's ship asks, saves and opens its pad in one turn (`$A2:AB1F`).

| Given | Written as | What it is |
| --- | --- | --- |
| `yes` | boolean | What she answered; no where the ship has no question to ask. |

#### `self:let_her_out()`

The pad opens to let her out.

#### `self:begin_saving(yes)`

Her answer has come back, where the HUD tells of the saving: a yes saves, as a station does as its work begins, with its sound, and she waits it out.

| Given | Written as | What it is |
| --- | --- | --- |
| `yes` | boolean | What she answered; a no lets her out at once. |

#### `self:save()`

Saves the game, to resume at the entry point it names.

#### `self:refill(samus)`

Gives her refill each of her energy and of each kind of ammunition, her reserves taking the energy she has no room for.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose inventory is filled, no further than full. |

**Gives** boolean: whether she is still short of anything.

#### `self:open_hatch()`

Its hatch opens, with its sound, timer counting it open.

#### `self:close_hatch()`

Its hatch closes, with its sound, each time: behind Samus landed (`$A2:A982`), over her going in (`$A2:AA8F`) and behind her coming out (`$A2:ABA0`).

#### `self:show_pad(timeline)`

Starts a timeline of its hatch, shown from its next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | Where it lies in the assets tree; empty to leave the hatch as it is. |

#### `self:raise_dust(samus, to_left)`

Raises the clouds of dust of one side of the ship, from the nearest out. They are drawn to its right: to its left each is the one of its right mirrored.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, whom the clouds rise about. |
| `to_left` | boolean | Whether they rise to the ship's left. |

#### `self:accelerate(samus)`

Rises with her a little faster than on the update before, up to nearly ten pixels an update, where its speed drops back to nine and grows again.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who is moved, the ship being set about her. |

#### `self:band_fan(map)`

The light the band throws down, as a picture (band fan).

| Given | Written as | What it is |
| --- | --- | --- |
| `map` | something of the game's own, to keep and to give back | The glow's map of the picture its hull shows, in which the band is black. |

**Gives** something of the game's own, to keep and to give back: the picture of the light.

#### `self:fan_of(band, map_width)`

The light a band of pixels throws down (fan of).

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | table, a list of table of `x`, `y` | Where each of the band's pixels lies in the rows the light is made about. |
| `map_width` | whole number | How many pixels wide the map is. |

**Gives** something of the game's own, to keep and to give back: the picture of the light.

#### `self:told_when_away()`

What is told to "start" once it has left the planet: the departure that follows it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_away(told_when_away)`

Sets it: what is told to "start" once it has left the planet: the departure that follows it.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_away` | something of the game's own, to keep and to give back | What is told to "start" once it has left the planet: the departure that follows it. |

#### `self:save_question()`

The question it asks once it has refilled her, by name, answered yes or no.

**Gives** text.

#### `self:set_save_question(save_question)`

Sets it: the question it asks once it has refilled her, by name, answered yes or no.

| Given | Written as | What it is |
| --- | --- | --- |
| `save_question` | text | The question it asks once it has refilled her, by name, answered yes or no. |

#### `self:saved_message()`

The message shown once the game is saved, by name.

**Gives** text.

#### `self:set_saved_message(saved_message)`

Sets it: the message shown once the game is saved, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `saved_message` | text | The message shown once the game is saved, by name. |

#### `self:saves_at()`

The entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it loads a game saved there.

**Gives** text.

#### `self:set_saves_at(saves_at)`

Sets it: the entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it loads a game saved there.

| Given | Written as | What it is |
| --- | --- | --- |
| `saves_at` | text | The entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it loads a game saved there. |

#### `self:has_her_aboard()`

Whether she is inside it now: coming down with it and rising out of it, taken in, refilled, asked and let out again, or leaving the planet. Her visor gives off no light while she is: it showed through the hull.

**Gives** boolean.

#### `self:work_done()`

How much of its saving it has done, from 0 to 1; none while it is not saving.

**Gives** number or nil.

#### `self:done_message()`

The message that says its work is done.

**Gives** text.

#### `self:ground_at_rest()`

The part of the room, in its pixels, whose terrain is the ship's hull, where it rests. Only what is seen reads it: rain, which falls on the hull where the ship is.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:from_rest()`

How far the ship is now from where it rests, in whole pixels right and down.

**Gives** right: whole number, down: whole number.

#### `self:shown_at_rest(content)`

What it shows as its room is entered: its hatch shut, and its hull over it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its hatch and its hull.

#### `self:triggered(what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one it does not know is an error. |

#### `self:place_about(samus)`

Sets the ship about Samus: its place a set height above her whole place, keeping its own part of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, whose height alone the ship is set by. |

#### `self:move_with_samus(samus, down)`

Moves the ship, and Samus with it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, moved as far as the ship is. |
| `down` | number | How far, less than nothing for up. |

#### `self:bob()`

It bobs where it hovers.

#### `self:escape()`

The session's escape's countdown, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_escape(escape)`

Sets it: the session's escape's countdown, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape` | something of the game's own, to keep and to give back | The session's escape's countdown, handed as this is made. |

#### `self:journey()`

The session's elevator's journey, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_journey(journey)`

Sets it: the session's elevator's journey, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's elevator's journey, handed as this is made. |

#### `self:phase()`

What it is doing now, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:timer()`

How many updates are left of the hatch's opening or closing, of the saving, or of the wait before the engines.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many updates are left of the hatch's opening or closing, of the saving, or of the wait before the engines.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many updates are left of the hatch's opening or closing, of the saving, or of the wait before the engines. |

#### `self:rest_y()`

The height in the room at which it rests, in whole pixels: where the room's scene has it.

**Gives** whole number.

#### `self:set_rest_y(rest_y)`

Sets it: the height in the room at which it rests, in whole pixels: where the room's scene has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_y` | whole number | The height in the room at which it rests, in whole pixels: where the room's scene has it. |

#### `self:bob_field()`

Which beat of its bobbing comes next, of bobs.

**Gives** whole number.

#### `self:set_bob_field(bob_field)`

Sets it: which beat of its bobbing comes next, of bobs.

| Given | Written as | What it is |
| --- | --- | --- |
| `bob_field` | whole number | Which beat of its bobbing comes next, of bobs. |

#### `self:bob_wait()`

How many updates there are until that beat.

**Gives** whole number.

#### `self:set_bob_wait(bob_wait)`

Sets it: how many updates there are until that beat.

| Given | Written as | What it is |
| --- | --- | --- |
| `bob_wait` | whole number | How many updates there are until that beat. |

#### `self:hover_wait()`

How many updates there are until its hover is heard again.

**Gives** whole number.

#### `self:set_hover_wait(hover_wait)`

Sets it: how many updates there are until its hover is heard again.

| Given | Written as | What it is |
| --- | --- | --- |
| `hover_wait` | whole number | How many updates there are until its hover is heard again. |

#### `self:pad()`

The hatch's timeline as it plays; null for a hatch whose data names none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_pad(pad?)`

Sets it: the hatch's timeline as it plays; null for a hatch whose data names none.

| Given | Written as | What it is |
| --- | --- | --- |
| `pad` | something of the game's own, to keep and to give back; may be left out | The hatch's timeline as it plays; null for a hatch whose data names none. |

#### `self:brake()`

Which update of its settling comes next, of landing brakes.

**Gives** whole number.

#### `self:set_brake(brake)`

Sets it: which update of its settling comes next, of landing brakes.

| Given | Written as | What it is |
| --- | --- | --- |
| `brake` | whole number | Which update of its settling comes next, of landing brakes. |

#### `self:rumble()`

How many updates it has shaken for as its engines catch.

**Gives** whole number.

#### `self:set_rumble(rumble)`

Sets it: how many updates it has shaken for as its engines catch.

| Given | Written as | What it is |
| --- | --- | --- |
| `rumble` | whole number | How many updates it has shaken for as its engines catch. |

#### `self:escape_speed()`

How fast it rises as it leaves, in pixels an update, once it gathers speed.

**Gives** number.

#### `self:set_escape_speed(escape_speed)`

Sets it: how fast it rises as it leaves, in pixels an update, once it gathers speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape_speed` | number | How fast it rises as it leaves, in pixels an update, once it gathers speed. |

#### `self:dust_effects()`

The effects of the dust its engines raise to its right, one for each place of dust across.

**Gives** table, a list of text.

#### `self:band_light()`

The band's light, made once, as it is first shown, and a child of the gunship from then on, freed with it; none before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_band_light(band_light?)`

Sets it: the band's light, made once, as it is first shown, and a child of the gunship from then on, freed with it; none before.

| Given | Written as | What it is |
| --- | --- | --- |
| `band_light` | something of the game's own, to keep and to give back; may be left out | The band's light, made once, as it is first shown, and a child of the gunship from then on, freed with it; none before. |

### gunship: what your code may give

#### `take_samus_in(self, samus)`

With Samus standing on its hatch, a press of down takes her in.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be standing within 8 pixels of the ship's middle; she is turned to face forward. |

#### `answered(self, yes)`

Her answer has come back: a yes saves, and either way the pad opens to let her out, with its sound. It is acted on as it comes back, on the turn that asked, and the pad's wait counts from the ship's next turn: the cartridge's ship asks, saves and opens its pad in one turn (`$A2:AB1F`).

| Given | Written as | What it is |
| --- | --- | --- |
| `yes` | boolean | What she answered; no where the ship has no question to ask. |

#### `let_her_out(self)`

The pad opens to let her out.

#### `begin_saving(self, yes)`

Her answer has come back, where the HUD tells of the saving: a yes saves, as a station does as its work begins, with its sound, and she waits it out.

| Given | Written as | What it is |
| --- | --- | --- |
| `yes` | boolean | What she answered; a no lets her out at once. |

#### `save(self)`

Saves the game, to resume at the entry point it names.

#### `refill(self, samus)`

Gives her refill each of her energy and of each kind of ammunition, her reserves taking the energy she has no room for.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose inventory is filled, no further than full. |

**Gives** boolean: whether she is still short of anything.

#### `open_hatch(self)`

Its hatch opens, with its sound, timer counting it open.

#### `close_hatch(self)`

Its hatch closes, with its sound, each time: behind Samus landed (`$A2:A982`), over her going in (`$A2:AA8F`) and behind her coming out (`$A2:ABA0`).

#### `show_pad(self, timeline)`

Starts a timeline of its hatch, shown from its next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | Where it lies in the assets tree; empty to leave the hatch as it is. |

#### `raise_dust(self, samus, to_left)`

Raises the clouds of dust of one side of the ship, from the nearest out. They are drawn to its right: to its left each is the one of its right mirrored.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, whom the clouds rise about. |
| `to_left` | boolean | Whether they rise to the ship's left. |

#### `accelerate(self, samus)`

Rises with her a little faster than on the update before, up to nearly ten pixels an update, where its speed drops back to nine and grows again.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who is moved, the ship being set about her. |

#### `band_fan(self, map)`

The light the band throws down, as a picture (band fan).

| Given | Written as | What it is |
| --- | --- | --- |
| `map` | something of the game's own, to keep and to give back | The glow's map of the picture its hull shows, in which the band is black. |

**Gives** something of the game's own, to keep and to give back: the picture of the light.

#### `fan_of(self, band, map_width)`

The light a band of pixels throws down (fan of).

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | table, a list of table of `x`, `y` | Where each of the band's pixels lies in the rows the light is made about. |
| `map_width` | whole number | How many pixels wide the map is. |

**Gives** something of the game's own, to keep and to give back: the picture of the light.

#### `told_when_away(self)`

What is told to "start" once it has left the planet: the departure that follows it.

**Gives** something of the game's own, to keep and to give back.

#### `save_question(self)`

The question it asks once it has refilled her, by name, answered yes or no.

**Gives** text.

#### `saved_message(self)`

The message shown once the game is saved, by name.

**Gives** text.

#### `saves_at(self)`

The entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it loads a game saved there.

**Gives** text.

#### `has_her_aboard(self)`

Whether she is inside it now: coming down with it and rising out of it, taken in, refilled, asked and let out again, or leaving the planet. Her visor gives off no light while she is: it showed through the hull.

**Gives** boolean.

#### `work_done(self)`

How much of its saving it has done, from 0 to 1; none while it is not saving.

**Gives** number or nil.

#### `done_message(self)`

The message that says its work is done.

**Gives** text.

#### `ground_at_rest(self)`

The part of the room, in its pixels, whose terrain is the ship's hull, where it rests. Only what is seen reads it: rain, which falls on the hull where the ship is.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `from_rest(self)`

How far the ship is now from where it rests, in whole pixels right and down.

**Gives** right: whole number, down: whole number.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: its hatch shut, and its hull over it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its hatch and its hull.

#### `triggered(self, what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one it does not know is an error. |

#### `place_about(self, samus)`

Sets the ship about Samus: its place a set height above her whole place, keeping its own part of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, whose height alone the ship is set by. |

#### `move_with_samus(self, samus, down)`

Moves the ship, and Samus with it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, aboard, moved as far as the ship is. |
| `down` | number | How far, less than nothing for up. |

#### `bob(self)`

It bobs where it hovers.
