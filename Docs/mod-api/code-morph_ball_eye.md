# What the game offers mods' code: morph_ball_eye

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## morph_ball_eye

The eye set in the wall near the Morph Ball. Once the world has given Samus the Morph Ball (not one she carried over from another, the Spacetime Beam's reset) it opens when she comes near, turns to follow her and plays a beam of light on her, and closes again when she goes. It does nothing else.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### morph_ball_eye: what you can call

#### `self:faces()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_faces(faces)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `faces` | one of "left", "right" | The way it faces. |

#### `self:mounted_on()`

The side its socket is on.

**Gives** one of "left", "right", "above", "below".

#### `self:set_mounted_on(mounted_on)`

Sets it: the side its socket is on.

| Given | Written as | What it is |
| --- | --- | --- |
| `mounted_on` | one of "left", "right", "above", "below" | The side its socket is on. |

#### `self:look()`

The look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's there: the word its pictures are named with in place of look placeholder, as they are read. Empty where its pictures name no look.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's there: the word its pictures are named with in place of look placeholder, as they are read. Empty where its pictures name no look.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's there: the word its pictures are named with in place of look placeholder, as they are read. Empty where its pictures name no look. |

#### `self:opens_within()`

How near Samus must come for it to open, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `self:set_opens_within(x, y)`

Sets it: how near Samus must come for it to open, in pixels across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must come for it to open, in pixels across and down. Across. |
| `y` | whole number | How near Samus must come for it to open, in pixels across and down. Down. |

#### `self:stays_open_within()`

How near Samus must stay for it to stay open, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `self:set_stays_open_within(x, y)`

Sets it: how near Samus must stay for it to stay open, in pixels across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must stay for it to stay open, in pixels across and down. Across. |
| `y` | whole number | How near Samus must stay for it to stay open, in pixels across and down. Down. |

#### `self:in_look(picture)`

A picture its data names, in the look it is drawn in.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its path, with look placeholder where the look's word goes; given back as it is where the eye has no look. |

**Gives** text: the picture's path in that look.

#### `self:look_at()`

Turns it to look along the way to Samus: the cartridge's aim between whole pixels, which counts up from right, taken backward to count clockwise from right as its angle does. Its aims go from straight down round its left to straight up; on round its right they come again mirrored, the last first.

#### `self:step_beam()`

Its light comes on, at no width, as the eye opens, and widens from the next update; it wavers while it is on, and starts to fade the update after it finds the eye no longer open. It takes its step before the eye takes its own.

#### `self:show_beam()`

Shows its light as a wedge from it toward Samus, as wide as the beam is now and as bright, out to its end 512 pixels away: with the lights on, a light of the room; with them off, the cartridge's wedge.

#### `self:show_added(shown)`

Its wedge as the cartridge draws it, as the game looked before its lights: the light added to everything already drawn, the room's front tiles and Samus too, from a line above the eye, each edge leaving the eye the way the cartridge's fine sine points it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its light is on with the lights off; otherwise the wedge is hidden. |

#### `self:show_light(shown)`

Its wedge as a light of the room (the experiment of #3999), evenly bright to its sides as the cartridge's wedge is: stopped by the terrain, as her visor's is, fading into rock and showing in the room's air.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its light is on with the lights on; otherwise the light is put out. |

#### `self:play(name)`

Starts the timeline of that name.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | "closed", "opening" or "closing". |

#### `self:step_look()`

Moves the timeline it is showing on by one update.

#### `self:show_step(step)`

Shows a step of its timeline the way it faces, or, for one of its looks, the other way: a glance away as it closes.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step, whose picture is drawn to the left. |

#### `self:show_aim(aim, to_right)`

Shows one of its aims, in place of its timeline's picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | text | The aim, by its path in the assets tree, which looks to the left. |
| `to_right` | boolean | Whether it is mirrored, to look to the right. |

#### `self:glow()`

Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next, round and round, on the eye and its socket. It glows with its room's face blocks only because each counts alike, as the face blocks do among themselves.

#### `self:timelines()`

The timelines its data gives, their pictures in the look it is drawn in; none until that is read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data gives, their pictures in the look it is drawn in; none until that is read.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data gives, their pictures in the look it is drawn in; none until that is read. |

#### `self:look_field()`

The timeline it plays, shut, opening or closing; null before it has entered a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_look_field(look_field?)`

Sets it: the timeline it plays, shut, opening or closing; null before it has entered a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `look_field` | something of the game's own, to keep and to give back; may be left out | The timeline it plays, shut, opening or closing; null before it has entered a room. |

#### `self:mount_picture()`

The picture of its socket, as it is below the eye.

**Gives** text.

#### `self:set_mount_picture(mount_picture)`

Sets it: the picture of its socket, as it is below the eye.

| Given | Written as | What it is |
| --- | --- | --- |
| `mount_picture` | text | The picture of its socket, as it is below the eye. |

#### `self:mounts()`

For each side its socket can be on, by name, where it sits from the eye.

**Gives** something of the game's own, to keep and to give back.

#### `self:aims()`

The pictures of it looking to its left, clockwise from straight down to straight up, evenly apart.

**Gives** table, a list of text.

#### `self:doing()`

What the eye is doing now.

**Gives** one of "waiting_for_samus", "opening", "open", "closing".

#### `self:set_doing(doing)`

Sets it: what the eye is doing now.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting_for_samus", "opening", "open", "closing" | What the eye is doing now. |

#### `self:timer()`

How many updates of its opening or closing are left.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many updates of its opening or closing are left.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many updates of its opening or closing are left. |

#### `self:angle()`

The way it looks and its light points, in 256ths of a turn clockwise from the right; kept as it was once she goes.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the way it looks and its light points, in 256ths of a turn clockwise from the right; kept as it was once she goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The way it looks and its light points, in 256ths of a turn clockwise from the right; kept as it was once she goes. |

#### `self:beam()`

What its light is doing now.

**Gives** one of "off", "widening", "full", "fading".

#### `self:set_beam(beam)`

Sets it: what its light is doing now.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam` | one of "off", "widening", "full", "fading" | What its light is doing now. |

#### `self:half_width()`

How wide the light is to each side now, in 256ths of a step of angle.

**Gives** whole number.

#### `self:set_half_width(half_width)`

Sets it: how wide the light is to each side now, in 256ths of a step of angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `half_width` | whole number | How wide the light is to each side now, in 256ths of a step of angle. |

#### `self:width_growth()`

How much it widened on the last update, in the same, which grows as it widens.

**Gives** whole number.

#### `self:set_width_growth(width_growth)`

Sets it: how much it widened on the last update, in the same, which grows as it widens.

| Given | Written as | What it is |
| --- | --- | --- |
| `width_growth` | whole number | How much it widened on the last update, in the same, which grows as it widens. |

#### `self:shade()`

How many updates the light has wavered for.

**Gives** whole number.

#### `self:set_shade(shade)`

Sets it: how many updates the light has wavered for.

| Given | Written as | What it is |
| --- | --- | --- |
| `shade` | whole number | How many updates the light has wavered for. |

#### `self:light()`

How bright the light is, from 0 to 1 of its brightest.

**Gives** number.

#### `self:set_light(light)`

Sets it: how bright the light is, from 0 to 1 of its brightest.

| Given | Written as | What it is |
| --- | --- | --- |
| `light` | number | How bright the light is, from 0 to 1 of its brightest. |

#### `self:glow_levels()`

The levels of its glow, in the order it goes through them and round again: each a change of the colours of its pictures in the looks that glow, as the cartridge's eye shares the face blocks' colours in the rooms that have them. A look that does not is named by none, and shows no change.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_glow_levels(glow_levels)`

Sets it: the levels of its glow, in the order it goes through them and round again: each a change of the colours of its pictures in the looks that glow, as the cartridge's eye shares the face blocks' colours in the rooms that have them. A look that does not is named by none, and shows no change.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_levels` | table, a list of something of the game's own, to keep and to give back | The levels of its glow, in the order it goes through them and round again: each a change of the colours of its pictures in the looks that glow, as the cartridge's eye shares the face blocks' colours in the rooms that have them. A look that does not is named by none, and shows no change. |

#### `self:glow_field()`

Its glow going round its levels; none before it is in a room, and not begun until it glows.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_glow_field(glow_field?)`

Sets it: its glow going round its levels; none before it is in a room, and not begun until it glows.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_field` | something of the game's own, to keep and to give back; may be left out | Its glow going round its levels; none before it is in a room, and not begun until it glows. |

### morph_ball_eye: what your code may give

#### `faces(self)`

The way it faces.

**Gives** one of "left", "right".

#### `mounted_on(self)`

The side its socket is on.

**Gives** one of "left", "right", "above", "below".

#### `look(self)`

The look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's there: the word its pictures are named with in place of look placeholder, as they are read. Empty where its pictures name no look.

**Gives** text.

#### `opens_within(self)`

How near Samus must come for it to open, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `stays_open_within(self)`

How near Samus must stay for it to stay open, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `in_look(self, picture)`

A picture its data names, in the look it is drawn in.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its path, with look placeholder where the look's word goes; given back as it is where the eye has no look. |

**Gives** text: the picture's path in that look.

#### `look_at(self)`

Turns it to look along the way to Samus: the cartridge's aim between whole pixels, which counts up from right, taken backward to count clockwise from right as its angle does. Its aims go from straight down round its left to straight up; on round its right they come again mirrored, the last first.

#### `step_beam(self)`

Its light comes on, at no width, as the eye opens, and widens from the next update; it wavers while it is on, and starts to fade the update after it finds the eye no longer open. It takes its step before the eye takes its own.

#### `show_beam(self)`

Shows its light as a wedge from it toward Samus, as wide as the beam is now and as bright, out to its end 512 pixels away: with the lights on, a light of the room; with them off, the cartridge's wedge.

#### `show_added(self, shown)`

Its wedge as the cartridge draws it, as the game looked before its lights: the light added to everything already drawn, the room's front tiles and Samus too, from a line above the eye, each edge leaving the eye the way the cartridge's fine sine points it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its light is on with the lights off; otherwise the wedge is hidden. |

#### `show_light(self, shown)`

Its wedge as a light of the room (the experiment of #3999), evenly bright to its sides as the cartridge's wedge is: stopped by the terrain, as her visor's is, fading into rock and showing in the room's air.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether its light is on with the lights on; otherwise the light is put out. |

#### `play(self, name)`

Starts the timeline of that name.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | "closed", "opening" or "closing". |

#### `step_look(self)`

Moves the timeline it is showing on by one update.

#### `show_step(self, step)`

Shows a step of its timeline the way it faces, or, for one of its looks, the other way: a glance away as it closes.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step, whose picture is drawn to the left. |

#### `show_aim(self, aim, to_right)`

Shows one of its aims, in place of its timeline's picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | text | The aim, by its path in the assets tree, which looks to the left. |
| `to_right` | boolean | Whether it is mirrored, to look to the right. |

#### `glow(self)`

Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next, round and round, on the eye and its socket. It glows with its room's face blocks only because each counts alike, as the face blocks do among themselves.
