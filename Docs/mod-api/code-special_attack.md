# What the game offers mods' code: special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## special_attack

One of the four lights of a special attack: what a full charge lets loose when power bombs are selected and Samus carries just one of the wave, ice, spazer and plasma beams. Each kind moves its lights its own way about her: the ice ones circle her and then fly outward; the plasma ones swell out, draw in and burst away; the spazer ones wheel overhead, meet and rain down; the wave ones swing to and fro through her like weights on springs. While any is out she can neither fire nor charge.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### special_attack: what you can call

#### `self:kind()`

Which kind this light belongs to.

**Gives** one of "wave", "ice", "spazer", "plasma".

#### `self:set_kind(kind)`

Sets it: which kind this light belongs to.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | one of "wave", "ice", "spazer", "plasma" | Which kind this light belongs to. |

#### `self:refused_by(first?)`

Whether an attack of this light's kind is refused while `first`, the light holding the first place of her shots, lives: the ice and plasma attacks start nothing while a light of their own kind is there, as the cartridge's routines for them look at that place's step. The wave and spazer attacks take the places over.

| Given | Written as | What it is |
| --- | --- | --- |
| `first` | special_attack; may be left out | The light that holds that place; null where a shot of another sort holds it, or nothing. |

**Gives** boolean: true where it is refused.

#### `self:end_sound()`

The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.

**Gives** text.

#### `self:set_end_sound(end_sound)`

Sets it: the sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.

| Given | Written as | What it is |
| --- | --- | --- |
| `end_sound` | text | The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going. |

#### `self:pulse_sound()`

The sound of the wave lights swinging back through her.

**Gives** text.

#### `self:set_pulse_sound(pulse_sound)`

Sets it: the sound of the wave lights swinging back through her.

| Given | Written as | What it is |
| --- | --- | --- |
| `pulse_sound` | text | The sound of the wave lights swinging back through her. |

#### `self:begin(part, facing_right, lights, values)`

Sets the light going as the `part`th of its four, turning the way Samus faces. A spazer light is paired with the other of `lights` that wheels its way. An ice light circles her as far and holds her as long as her `values` give.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which of the four it is, from 0 to 3. |
| `facing_right` | boolean | Whether Samus faces right, when the ice and plasma lights turn clockwise. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values, for the ice attack's circle. |

#### `self:step_ice(room, samus)`

Plays one update of an ice light: it circles her for its lifetime, then flies outward until it leaves the view.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about wherever she goes. |

#### `self:step_plasma(room, samus)`

Plays one update of a plasma light, turning about her: its ring swells, draws in, and bursts away out of the view.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about wherever she goes. |

#### `self:grow_ring(step)`

Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as its reach passes 255 falls back onto Samus and grows outward again from what lies past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many pixels wider it grows each way. |

#### `self:step_spazer(room, samus)`

Plays one update of a spazer light: it wheels half-way round her, meets the others overhead, wheels out and falls; one that comes near the view's top falls at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, by whose view it falls and is gone. |
| `samus` | player | Samus, whom it stays about until it falls. |

#### `self:falls_as()`

The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_falls_as(falls_as?)`

Sets it: the shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_as` | something of the game's own, to keep and to give back; may be left out | The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is. |

#### `self:begin_fall()`

Has a spazer light fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.

#### `self:step_wave(room, samus)`

Plays one update of a wave light, which swings through her and back for its lifetime. The last of the four is heard each time its swing across turns about.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is heard in and leaves. |
| `samus` | player | Samus, toward whose whole pixel it is drawn. |

#### `self:drawn(speed, toward)`

A speed drawn a little further toward where she is, up to its limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, less than nothing for left or up. |
| `toward` | whole number | How far she is along it, in whole pixels: less than nothing for left or up of it. |

**Gives** number: the speed after the pull.

#### `self:place(samus, above)`

Puts the light at its angle and distance from her, or from a point above her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by the whole pixel she is at. |
| `above` | whole number | How many pixels above her the point is; none for her own place. |

#### `self:has_left_view(room)`

Whether it lies past the view: more than 32 pixels beyond either side, or above its sixteenth row or below its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, by where the game's view of it is. |

**Gives** boolean: true once it is past it.

#### `self:sound(room, sound)`

Asks for one of the attack's sounds, on the weapons' channel.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose game it is heard in. |
| `sound` | text | The sound's name; empty for none. |

#### `self:part()`

Which of the attack's four lights it is, from 0, which is also the place it holds among her shots.

**Gives** whole number.

#### `self:set_part(part)`

Sets it: which of the attack's four lights it is, from 0, which is also the place it holds among her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which of the attack's four lights it is, from 0, which is also the place it holds among her shots. |

#### `self:angle()`

The way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light. |

#### `self:turn()`

How far that angle turns each update, less than nothing for anticlockwise.

**Gives** whole number.

#### `self:set_turn(turn)`

Sets it: how far that angle turns each update, less than nothing for anticlockwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far that angle turns each update, less than nothing for anticlockwise. |

#### `self:radius()`

How far from her, or from the point above her, it lies, in pixels.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how far from her, or from the point above her, it lies, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How far from her, or from the point above her, it lies, in pixels. |

#### `self:age_field()`

How many updates it has been out.

**Gives** whole number.

#### `self:set_age_field(age_field)`

Sets it: how many updates it has been out.

| Given | Written as | What it is |
| --- | --- | --- |
| `age_field` | whole number | How many updates it has been out. |

#### `self:circle_hold()`

How long an ice light holds her from firing on each update it circles.

**Gives** whole number.

#### `self:set_circle_hold(circle_hold)`

Sets it: how long an ice light holds her from firing on each update it circles.

| Given | Written as | What it is |
| --- | --- | --- |
| `circle_hold` | whole number | How long an ice light holds her from firing on each update it circles. |

#### `self:stage()`

How far the light has got.

**Gives** one of "first", "second", "third", "last".

#### `self:set_stage(stage)`

Sets it: how far the light has got.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | one of "first", "second", "third", "last" | How far the light has got. |

#### `self:swing()`

The speed a wave light swings at, which it moves by itself; nothing for any other.

**Gives** x: number, y: number.

#### `self:set_swing(x, y)`

Sets it: the speed a wave light swings at, which it moves by itself; nothing for any other.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed a wave light swings at, which it moves by itself; nothing for any other. Across. |
| `y` | number | The speed a wave light swings at, which it moves by itself; nothing for any other. Down. |

#### `self:partner()`

The other spazer light that wheels the same way, which goes with this one; null for another kind.

**Gives** special_attack or nil.

#### `self:set_partner(partner?)`

Sets it: the other spazer light that wheels the same way, which goes with this one; null for another kind.

| Given | Written as | What it is |
| --- | --- | --- |
| `partner` | special_attack; may be left out | The other spazer light that wheels the same way, which goes with this one; null for another kind. |

### special_attack: what your code may give

#### `kind(self)`

Which kind this light belongs to.

**Gives** one of "wave", "ice", "spazer", "plasma".

#### `refused_by(self, first?)`

Whether an attack of this light's kind is refused while `first`, the light holding the first place of her shots, lives: the ice and plasma attacks start nothing while a light of their own kind is there, as the cartridge's routines for them look at that place's step. The wave and spazer attacks take the places over.

| Given | Written as | What it is |
| --- | --- | --- |
| `first` | special_attack; may be left out | The light that holds that place; null where a shot of another sort holds it, or nothing. |

**Gives** boolean: true where it is refused.

#### `end_sound(self)`

The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.

**Gives** text.

#### `pulse_sound(self)`

The sound of the wave lights swinging back through her.

**Gives** text.

#### `begin(self, part, facing_right, lights, values)`

Sets the light going as the `part`th of its four, turning the way Samus faces. A spazer light is paired with the other of `lights` that wheels its way. An ice light circles her as far and holds her as long as her `values` give.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which of the four it is, from 0 to 3. |
| `facing_right` | boolean | Whether Samus faces right, when the ice and plasma lights turn clockwise. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values, for the ice attack's circle. |

#### `step_ice(self, room, samus)`

Plays one update of an ice light: it circles her for its lifetime, then flies outward until it leaves the view.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about wherever she goes. |

#### `step_plasma(self, room, samus)`

Plays one update of a plasma light, turning about her: its ring swells, draws in, and bursts away out of the view.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about wherever she goes. |

#### `grow_ring(self, step)`

Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as its reach passes 255 falls back onto Samus and grows outward again from what lies past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many pixels wider it grows each way. |

#### `step_spazer(self, room, samus)`

Plays one update of a spazer light: it wheels half-way round her, meets the others overhead, wheels out and falls; one that comes near the view's top falls at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, by whose view it falls and is gone. |
| `samus` | player | Samus, whom it stays about until it falls. |

#### `falls_as(self)`

The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

**Gives** something of the game's own, to keep and to give back or nil.

#### `begin_fall(self)`

Has a spazer light fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.

#### `step_wave(self, room, samus)`

Plays one update of a wave light, which swings through her and back for its lifetime. The last of the four is heard each time its swing across turns about.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is heard in and leaves. |
| `samus` | player | Samus, toward whose whole pixel it is drawn. |

#### `drawn(self, speed, toward)`

A speed drawn a little further toward where she is, up to its limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, less than nothing for left or up. |
| `toward` | whole number | How far she is along it, in whole pixels: less than nothing for left or up of it. |

**Gives** number: the speed after the pull.

#### `place(self, samus, above)`

Puts the light at its angle and distance from her, or from a point above her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by the whole pixel she is at. |
| `above` | whole number | How many pixels above her the point is; none for her own place. |

#### `has_left_view(self, room)`

Whether it lies past the view: more than 32 pixels beyond either side, or above its sixteenth row or below its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, by where the game's view of it is. |

**Gives** boolean: true once it is past it.

#### `sound(self, room, sound)`

Asks for one of the attack's sounds, on the weapons' channel.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose game it is heard in. |
| `sound` | text | The sound's name; empty for none. |
