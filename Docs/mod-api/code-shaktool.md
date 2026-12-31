# What the game offers mods' code: shaktool

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shaktool

Shaktool: a digging machine, a chain of seven parts with a saw at each end and its head in the middle. One saw stays put while the rest of the chain curls round it and straightens out ahead; when the far saw meets a wall the chain pauses, each part nodding in its turn, and either turns end for end or curls back the other way. Its far saw cuts through what it is made to cut as it moves, and so it digs its way along. Only its saws can be shot, each with health of its own: its arms and its head take no notice of Samus or her shots, as the cartridge's do. The first saw destroyed takes the whole machine with it. It has an attack, which the cartridge holds and cut off from ever beginning ($AA:DAE4, $AA:D99F), and which it makes only where attacks says so, for mods: now and then as it curls, the chain stops, its head recoils and fires three orbs the way it points, and its arms recoil after it, before it goes on.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shaktool: what you can call

#### `self:starts_clockwise()`

Whether its chain curls clockwise to start with.

**Gives** boolean.

#### `self:set_starts_clockwise(starts_clockwise)`

Sets it: whether its chain curls clockwise to start with.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_clockwise` | boolean | Whether its chain curls clockwise to start with. |

#### `self:attacks()`

Whether it now and then stops as it curls and fires three orbs from its head. The game's own does not.

**Gives** boolean.

#### `self:set_attacks(attacks)`

Sets it: whether it now and then stops as it curls and fires three orbs from its head. The game's own does not.

| Given | Written as | What it is |
| --- | --- | --- |
| `attacks` | boolean | Whether it now and then stops as it curls and fires three orbs from its head. The game's own does not. |

#### `self:starting_places(first_x, first_y)`

Where in the room each part is as it enters its room: each at its starting angle about the part before it.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_x` | number | Where its first part is: where its room's file places it. Across. |
| `first_y` | number | Where its first part is: where its room's file places it. Down. |

**Gives** table, a list of table of `x`, `y`: each part's place, the first first.

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: its chain as it lies when it enters its room: its head, where it stands then, and each other part about it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:part_of(hurtbox)`

Which of its parts, counted from nought, `hurtbox` is.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurtbox` | text, the name of the part | The collider a hit landed on, named "Hurtbox" and the part's number from one; any other is an error. |

**Gives** whole number: the part's number, from 0.

#### `self:face_head()`

Points the head midway between the way it hangs from the chain and the way the chain goes on from it, the part after it not yet turned this update.

#### `self:wrapped(angle)`

An angle in 256ths of a step brought into one turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, any number of turns either way. |

**Gives** whole number: the same angle within one turn.

#### `self:reach(angle)`

How far a part sits from the one before it at an angle: straight up at nothing, turning clockwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of an angle step, of which only whole steps count. |

**Gives** x: number, y: number: how far across and down it sits.

#### `self:part_rect(at_x, at_y)`

The room a part takes up when it is at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the part's middle is. Across. |
| `at_y` | number | Where in the room the part's middle is. Down. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle, in the room's pixels.

#### `self:orbit(part)`

Puts a part where its angle has it about the part before, and turns its angle on.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought; never the first, which has none before it. |

#### `self:drive_tail()`

Moves the far saw on; a wall in its way pauses the chain and turns it about.

#### `self:stop_for(timelines)`

Stops the chain for each part to play a timeline of its own, until one's cue sets it moving again: the far saw from this update, the parts before it, whose turns this update are over, from the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | table, a list of text | Each part's timeline, by name. |

#### `self:move_part(at_x, at_y, across, down, slopes)`

Moves the far saw at `at` a pixel at a time, stopping short of terrain and of what stands as part of the room. Before each pixel it cuts what it is about to run into (cut ahead), and passes through what it has broken. Returns whether it was stopped.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where the saw is, which is moved as far as it gets. Across. |
| `at_y` | number | Where the saw is, which is moved as far as it gets. Down. |
| `across` | whole number | How far right it goes, in whole pixels, left when less than nothing; nothing when it goes down. |
| `down` | whole number | How far down it goes, in whole pixels, up when less than nothing; nothing when it goes across. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | Whether sloped ground stops it, as it does going down, or is passed over, as it is going across. |

**Gives** at_x: number, at_y: number, blocked: boolean: where it ended, and whether anything stopped it.

#### `self:cut_ahead(body_left, body_top, body_width, body_height, across, down, slopes)`

Cuts the blocks along the edge the far saw's square leads with, moved a pixel the way given: tile by tile, from the top of an edge it leads with across or from the left of one it leads with up or down, up to the first tile that stops it and is not cut. So the cartridge's far saw breaks the blocks its move reaches, and only those.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_left` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_top` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_width` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_height` | whole number | The square the saw takes up once it is moved that pixel. |
| `across` | whole number | 1 when it goes right, -1 when left, 0 when it goes up or down. |
| `down` | whole number | 1 when it goes down, -1 when up, 0 when it goes across. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | What sloped ground is to the move, by which a tile stops it or not. |

#### `self:tile_of(pixel, size)`

The tile a pixel lies in, counted from the room's top left, below nought too.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | How far right or down the room the pixel is, less than nothing for one outside it to the left or above. |
| `size` | whole number | How many pixels a tile is along it. |

**Gives** whole number: the tile's number, less than nothing for one left of or above the room.

#### `self:meet_wall()`

Answers the far saw meeting a wall: the chain turns end for end, or the next time curls back the other way.

#### `self:turn_end_for_end()`

Turns the chain end for end: the saws change places, and each part takes the mirrored angle of its opposite number.

#### `self:opposite(angle)`

The angle straight opposite, in whole steps.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a step. |

**Gives** whole number: the angle half a turn on.

#### `self:on_link_cue(part, cue)`

Acts on a cue of one part's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought. |
| `cue` | text | The cue, "lower", "raise", "recoil", "recover", "fire_orbs" or "resume"; any other is an error. |

#### `self:head_angle()`

The way its head was last turned, in angle steps clockwise from straight up.

**Gives** whole number.

#### `self:fire_orbs()`

Fires the three orbs of its attack from its head, the way that points: the first flies at once and the others set off after it. Each needs a place among what the room's enemies launch, and is not fired without one.

#### `self:nudge(part, angle)`

Moves a part a pixel the way an angle points: straight up at nothing, turning clockwise. As on the cartridge, a pixel along the sine across and along the sine a quarter turn behind down, in 256ths of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought. |
| `angle` | whole number | The angle, in whole angle steps, 256 to a turn. |

#### `self:step_link(part)`

Moves a part's picture on, acting on its cues.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought; the head has no player of its own, and is not moved. |

#### `self:place_parts()`

Puts the parts, their pictures, their colliders and the enemy itself where they are.

#### `self:start_angle()`

The angle each part starts at about the part before it, from its data, in 256ths of an angle step.

**Gives** table, a list of whole number.

#### `self:start_turn()`

How far each part's angle turns an update as the chain curls at first, from its data, in 256ths of an angle step.

**Gives** table, a list of whole number.

#### `self:look_field()`

The timeline each part shows, by name, from its data.

**Gives** table, a list of text.

#### `self:bob()`

The timeline each part nods by when the chain stops at a wall, by name, from its data.

**Gives** table, a list of text.

#### `self:attack()`

The timeline each part plays when the chain stops to attack, by name, from its data.

**Gives** table, a list of text.

#### `self:orbit_field()`

How far across a part sits from the one before it at each of the 256 angle steps, from its data.

**Gives** table, a list of number.

#### `self:angle()`

The angle each part is at about the part before it, clockwise from straight up, in 256ths of an angle step.

**Gives** table, a list of whole number.

#### `self:turn()`

How far each part's angle turns an update while the chain curls, in 256ths of an angle step; set anew at every wall.

**Gives** table, a list of whole number.

#### `self:at()`

Where in the room each part is.

**Gives** table, a list of table of `x`, `y`.

#### `self:players()`

What steps each part's timeline; null for the head, whose timeline is the enemy's own.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:health_of_parts()`

The health of each part, its own and full as it enters its room.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:paused()`

Whether the chain is stopped, at a wall or to attack, until the cue "resume" of a part's timeline.

**Gives** boolean.

#### `self:set_paused(paused)`

Sets it: whether the chain is stopped, at a wall or to attack, until the cue "resume" of a part's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `paused` | boolean | Whether the chain is stopped, at a wall or to attack, until the cue "resume" of a part's timeline. |

#### `self:straightening()`

Whether the chain has curled far enough and straightens out ahead, every part turning alike.

**Gives** boolean.

#### `self:set_straightening(straightening)`

Sets it: whether the chain has curled far enough and straightens out ahead, every part turning alike.

| Given | Written as | What it is |
| --- | --- | --- |
| `straightening` | boolean | Whether the chain has curled far enough and straightens out ahead, every part turning alike. |

#### `self:turns_end_for_end_next()`

Whether the chain turns end for end at the next wall its far saw meets, and does not curl back the other way.

**Gives** boolean.

#### `self:set_turns_end_for_end_next(turns_end_for_end_next)`

Sets it: whether the chain turns end for end at the next wall its far saw meets, and does not curl back the other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_end_for_end_next` | boolean | Whether the chain turns end for end at the next wall its far saw meets, and does not curl back the other way. |

#### `self:clockwise()`

Whether its chain curls clockwise now.

**Gives** boolean.

#### `self:set_clockwise(clockwise)`

Sets it: whether its chain curls clockwise now.

| Given | Written as | What it is |
| --- | --- | --- |
| `clockwise` | boolean | Whether its chain curls clockwise now. |

#### `self:head_reversed()`

Whether its head points the opposite way along the chain, as it does each other time the chain has turned end for end.

**Gives** boolean.

#### `self:set_head_reversed(head_reversed)`

Sets it: whether its head points the opposite way along the chain, as it does each other time the chain has turned end for end.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_reversed` | boolean | Whether its head points the opposite way along the chain, as it does each other time the chain has turned end for end. |

#### `self:head_plays_next()`

The timeline its head starts on its next turn, the chain having stopped; none otherwise.

**Gives** text or nil.

#### `self:set_head_plays_next(head_plays_next?)`

Sets it: the timeline its head starts on its next turn, the chain having stopped; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_plays_next` | text; may be left out | The timeline its head starts on its next turn, the chain having stopped; none otherwise. |

#### `self:head_way()`

The way its head was last turned, of the eight clockwise from straight up.

**Gives** whole number.

#### `self:set_head_way(head_way)`

Sets it: the way its head was last turned, of the eight clockwise from straight up.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_way` | whole number | The way its head was last turned, of the eight clockwise from straight up. |

#### `self:target_field()`

The angle the chain curls toward from the last wall, at which every part comes to point alike, in 256ths of an angle step.

**Gives** whole number.

#### `self:set_target_field(target_field)`

Sets it: the angle the chain curls toward from the last wall, at which every part comes to point alike, in 256ths of an angle step.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_field` | whole number | The angle the chain curls toward from the last wall, at which every part comes to point alike, in 256ths of an angle step. |

#### `self:curled()`

How far the far saw has turned in this curl, in 256ths of an angle step, by which the chain knows when to straighten.

**Gives** whole number.

#### `self:set_curled(curled)`

Sets it: how far the far saw has turned in this curl, in 256ths of an angle step, by which the chain knows when to straighten.

| Given | Written as | What it is |
| --- | --- | --- |
| `curled` | whole number | How far the far saw has turned in this curl, in 256ths of an angle step, by which the chain knows when to straighten. |

#### `self:head_picture()`

The picture its head was last shown in, kept over the steps of its timeline that show none.

**Gives** text.

#### `self:set_head_picture(head_picture)`

Sets it: the picture its head was last shown in, kept over the steps of its timeline that show none.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_picture` | text | The picture its head was last shown in, kept over the steps of its timeline that show none. |

#### `self:struck()`

The part the latest hit landed on.

**Gives** whole number.

#### `self:set_struck(struck)`

Sets it: the part the latest hit landed on.

| Given | Written as | What it is |
| --- | --- | --- |
| `struck` | whole number | The part the latest hit landed on. |

### shaktool: what your code may give

#### `starts_clockwise(self)`

Whether its chain curls clockwise to start with.

**Gives** boolean.

#### `attacks(self)`

Whether it now and then stops as it curls and fires three orbs from its head. The game's own does not.

**Gives** boolean.

#### `starting_places(self, first_x, first_y)`

Where in the room each part is as it enters its room: each at its starting angle about the part before it.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_x` | number | Where its first part is: where its room's file places it. Across. |
| `first_y` | number | Where its first part is: where its room's file places it. Down. |

**Gives** table, a list of table of `x`, `y`: each part's place, the first first.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: its chain as it lies when it enters its room: its head, where it stands then, and each other part about it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `part_of(self, hurtbox)`

Which of its parts, counted from nought, `hurtbox` is.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurtbox` | text, the name of the part | The collider a hit landed on, named "Hurtbox" and the part's number from one; any other is an error. |

**Gives** whole number: the part's number, from 0.

#### `face_head(self)`

Points the head midway between the way it hangs from the chain and the way the chain goes on from it, the part after it not yet turned this update.

#### `wrapped(self, angle)`

An angle in 256ths of a step brought into one turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, any number of turns either way. |

**Gives** whole number: the same angle within one turn.

#### `reach(self, angle)`

How far a part sits from the one before it at an angle: straight up at nothing, turning clockwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of an angle step, of which only whole steps count. |

**Gives** x: number, y: number: how far across and down it sits.

#### `part_rect(self, at_x, at_y)`

The room a part takes up when it is at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the part's middle is. Across. |
| `at_y` | number | Where in the room the part's middle is. Down. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle, in the room's pixels.

#### `orbit(self, part)`

Puts a part where its angle has it about the part before, and turns its angle on.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought; never the first, which has none before it. |

#### `drive_tail(self)`

Moves the far saw on; a wall in its way pauses the chain and turns it about.

#### `stop_for(self, timelines)`

Stops the chain for each part to play a timeline of its own, until one's cue sets it moving again: the far saw from this update, the parts before it, whose turns this update are over, from the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | table, a list of text | Each part's timeline, by name. |

#### `move_part(self, at_x, at_y, across, down, slopes)`

Moves the far saw at `at` a pixel at a time, stopping short of terrain and of what stands as part of the room. Before each pixel it cuts what it is about to run into (cut ahead), and passes through what it has broken. Returns whether it was stopped.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where the saw is, which is moved as far as it gets. Across. |
| `at_y` | number | Where the saw is, which is moved as far as it gets. Down. |
| `across` | whole number | How far right it goes, in whole pixels, left when less than nothing; nothing when it goes down. |
| `down` | whole number | How far down it goes, in whole pixels, up when less than nothing; nothing when it goes across. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | Whether sloped ground stops it, as it does going down, or is passed over, as it is going across. |

**Gives** at_x: number, at_y: number, blocked: boolean: where it ended, and whether anything stopped it.

#### `cut_ahead(self, body_left, body_top, body_width, body_height, across, down, slopes)`

Cuts the blocks along the edge the far saw's square leads with, moved a pixel the way given: tile by tile, from the top of an edge it leads with across or from the left of one it leads with up or down, up to the first tile that stops it and is not cut. So the cartridge's far saw breaks the blocks its move reaches, and only those.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_left` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_top` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_width` | whole number | The square the saw takes up once it is moved that pixel. |
| `body_height` | whole number | The square the saw takes up once it is moved that pixel. |
| `across` | whole number | 1 when it goes right, -1 when left, 0 when it goes up or down. |
| `down` | whole number | 1 when it goes down, -1 when up, 0 when it goes across. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | What sloped ground is to the move, by which a tile stops it or not. |

#### `tile_of(self, pixel, size)`

The tile a pixel lies in, counted from the room's top left, below nought too.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | How far right or down the room the pixel is, less than nothing for one outside it to the left or above. |
| `size` | whole number | How many pixels a tile is along it. |

**Gives** whole number: the tile's number, less than nothing for one left of or above the room.

#### `meet_wall(self)`

Answers the far saw meeting a wall: the chain turns end for end, or the next time curls back the other way.

#### `turn_end_for_end(self)`

Turns the chain end for end: the saws change places, and each part takes the mirrored angle of its opposite number.

#### `opposite(self, angle)`

The angle straight opposite, in whole steps.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a step. |

**Gives** whole number: the angle half a turn on.

#### `on_link_cue(self, part, cue)`

Acts on a cue of one part's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought. |
| `cue` | text | The cue, "lower", "raise", "recoil", "recover", "fire_orbs" or "resume"; any other is an error. |

#### `head_angle(self)`

The way its head was last turned, in angle steps clockwise from straight up.

**Gives** whole number.

#### `fire_orbs(self)`

Fires the three orbs of its attack from its head, the way that points: the first flies at once and the others set off after it. Each needs a place among what the room's enemies launch, and is not fired without one.

#### `nudge(self, part, angle)`

Moves a part a pixel the way an angle points: straight up at nothing, turning clockwise. As on the cartridge, a pixel along the sine across and along the sine a quarter turn behind down, in 256ths of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought. |
| `angle` | whole number | The angle, in whole angle steps, 256 to a turn. |

#### `step_link(self, part)`

Moves a part's picture on, acting on its cues.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | whole number | Which part, counted from nought; the head has no player of its own, and is not moved. |

#### `place_parts(self)`

Puts the parts, their pictures, their colliders and the enemy itself where they are.
