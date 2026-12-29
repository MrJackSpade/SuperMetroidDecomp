# What the game offers mods' code: special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## special_attack

One of the four lights of a special attack: what a full charge lets loose when power bombs are selected and Samus carries just one of the wave, ice, spazer and plasma beams. Each kind is a class of its own, which moves its lights its own way about her (wave special attack, ice special attack, spazer special attack, plasma special attack); what all four share is here. While any is out she can neither fire nor charge.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### special_attack: what you can call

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

#### `self:out_for()`

How many updates it has been out.

**Gives** whole number.

#### `self:set_out_for(out_for)`

Sets it: how many updates it has been out.

| Given | Written as | What it is |
| --- | --- | --- |
| `out_for` | whole number | How many updates it has been out. |

#### `self:beam_shots()`

The ability of the one beam its attack is of, whose shot it becomes when it is turned away.

**Gives** text.

#### `self:turns_charged()`

Whether the shot it becomes when turned away is a charged one, as the attack was.

**Gives** boolean.

#### `self:hold_now()`

How long it holds her from firing on this update, asked before its step.

**Gives** whole number.

#### `self:holds_as_it_goes()`

Whether a light that goes on this update still holds her weapons and drops her charge.

**Gives** boolean.

#### `self:begin(part, facing_right, lights, values)`

Sets the light going as the `part`th of its four, turning the way Samus faces. A spazer light is paired with the other of `lights` that wheels its way. An ice light circles her as far and holds her as long as her `values` give.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which of the four it is, from 0 to 3. |
| `facing_right` | boolean | Whether Samus faces right, when the ice and plasma lights turn clockwise. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values, for the ice attack's circle. |

#### `self:begin_own(facing_right, lights, values)`

Sets the light going as its kind does, its part known.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_right` | boolean | Whether Samus faces right. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values. |

#### `self:before_first_step(samus)`

What it does before its first step is counted; nothing but for a wave light, which takes its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |

#### `self:step_light(room, samus)`

Plays one update of the light, as its kind moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about. |

#### `self:grow_ring(step)`

Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as its reach passes 255 falls back onto Samus and grows outward again from what lies past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many pixels wider it grows each way. |

#### `self:falls_as()`

The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_falls_as(falls_as?)`

Sets it: the shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_as` | something of the game's own, to keep and to give back; may be left out | The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is. |

#### `self:fall_as(shot?)`

Says which shot it falls as once the attack lets it go.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | something of the game's own, to keep and to give back; may be left out | The shot; null for none. |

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

### special_attack: what your code may give

#### `refused_by(self, first?)`

Whether an attack of this light's kind is refused while `first`, the light holding the first place of her shots, lives: the ice and plasma attacks start nothing while a light of their own kind is there, as the cartridge's routines for them look at that place's step. The wave and spazer attacks take the places over.

| Given | Written as | What it is |
| --- | --- | --- |
| `first` | special_attack; may be left out | The light that holds that place; null where a shot of another sort holds it, or nothing. |

**Gives** boolean: true where it is refused.

#### `end_sound(self)`

The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.

**Gives** text.

#### `part(self)`

Which of the attack's four lights it is, from 0, which is also the place it holds among her shots.

**Gives** whole number.

#### `angle(self)`

The way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light.

**Gives** whole number.

#### `turn(self)`

How far that angle turns each update, less than nothing for anticlockwise.

**Gives** whole number.

#### `radius(self)`

How far from her, or from the point above her, it lies, in pixels.

**Gives** whole number.

#### `out_for(self)`

How many updates it has been out.

**Gives** whole number.

#### `beam_shots(self)`

The ability of the one beam its attack is of, whose shot it becomes when it is turned away.

**Gives** text.

#### `turns_charged(self)`

Whether the shot it becomes when turned away is a charged one, as the attack was.

**Gives** boolean.

#### `hold_now(self)`

How long it holds her from firing on this update, asked before its step.

**Gives** whole number.

#### `holds_as_it_goes(self)`

Whether a light that goes on this update still holds her weapons and drops her charge.

**Gives** boolean.

#### `begin(self, part, facing_right, lights, values)`

Sets the light going as the `part`th of its four, turning the way Samus faces. A spazer light is paired with the other of `lights` that wheels its way. An ice light circles her as far and holds her as long as her `values` give.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which of the four it is, from 0 to 3. |
| `facing_right` | boolean | Whether Samus faces right, when the ice and plasma lights turn clockwise. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values, for the ice attack's circle. |

#### `begin_own(self, facing_right, lights, values)`

Sets the light going as its kind does, its part known.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_right` | boolean | Whether Samus faces right. |
| `lights` | table, a list of special_attack | The attack's four lights, this one among them, in order. |
| `values` | something of the game's own, to keep and to give back | Her values. |

#### `before_first_step(self, samus)`

What it does before its first step is counted; nothing but for a wave light, which takes its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |

#### `step_light(self, room, samus)`

Plays one update of the light, as its kind moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose view it leaves. |
| `samus` | player | Samus, whom it stays about. |

#### `grow_ring(self, step)`

Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as its reach passes 255 falls back onto Samus and grows outward again from what lies past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many pixels wider it grows each way. |

#### `falls_as(self)`

The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own harm and pictures. Null for a light that falls as it is.

**Gives** something of the game's own, to keep and to give back or nil.

#### `fall_as(self, shot?)`

Says which shot it falls as once the attack lets it go.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | something of the game's own, to keep and to give back; may be left out | The shot; null for none. |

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
