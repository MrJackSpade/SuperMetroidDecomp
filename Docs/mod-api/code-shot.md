# What the game offers mods' code: shot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shot

Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shot: what you can call

#### `self:move_for_update(room)`

The update's move, and what it meets: held still once shot down, waiting while launched, or on its way.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in, whose view it is taken out for leaving where its settings say so. |

#### `self:before_travel(room)`

Called each update before the projectile changes speed and travels. A projectile of its own class acts here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:moves_itself()`

Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.

**Gives** boolean.

#### `self:steer(room)`

Sets the way the projectile goes this update, for a motion that decides it before moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose nearest enemy, or whose player, one that homes goes toward. |

#### `self:gain_speed()`

Changes the projectile's speed once it has moved this update, for a motion that gains speed: it leaves at the speed it was launched with, and the change is felt from the next update.

#### `self:travel(room)`

Moves the projectile for this update a pixel at a time, meeting terrain and targets as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |

#### `self:through_room(room)`

How the room's mover moves a shot through the room: nothing stops it but what it meets itself at each pixel it comes to (arrive), which says whether it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |

**Gives** something of the game's own, to keep and to give back: the options of the move, with where it stands now as where its next pixel is come to from.

#### `self:travel_leading_with_edge(room, offset_x, offset_y)`

Moves a projectile that meets terrain where each move ends: the whole of its move across, then, if nothing stopped it, the whole of its move down. Along each it meets solids and targets a pixel at a time, and the terrain once, by its leading edge or its middle, where the move ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |
| `offset_x` | number | The update's whole move, across and down. Across. |
| `offset_y` | number | The update's whole move, across and down. Down. |

#### `self:move_leading_with_edge(room, distance, across)`

Moves the projectile the whole of `distance` along one axis and tries its leading edge there. Returns whether it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: true while it carries on.

#### `self:move_against_terrain(room, distance, across)`

Moves the projectile by `distance`, across or down, and tries the side it then leads with against the terrain as one that meets terrain by its leading side is tried (leading side): a move of no distance tries the side where it lies. Stopped, it rests against the tile on whole pixels, no further back than where it began; it does not end, its hit lands on nothing and nothing is told. What stands as part of the room stops the side as a tile of its terrain does: a way out of the room, a wall to all but the player who leaves by it, and a solid that stands as terrain, as a door's cap does. For a projectile whose own class moves it so and says what meeting terrain then does. Returns whether it was stopped.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: true while it carries on.

#### `self:body_to_move()`

What of the projectile the room's mover moves: a body shaped as its area is now (area), which nothing else meets.

**Gives** text, the name of the part: the body, where the projectile stands.

#### `self:arrive(room, previous_x, previous_y)`

Meets what is where the projectile has come to, a pixel on from `previous` or the same place. Returns whether it carries on travelling this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `previous_x` | number | Where it stood before, which it is put back to by what stops it. Across. |
| `previous_y` | number | Where it stood before, which it is put back to by what stops it. Down. |

**Gives** boolean: true while it carries on.

#### `self:move_across_meeting_terrain(room, distance)`

Moves the projectile across by `distance` a pixel at a time, stopping short of terrain. For a projectile of its own class that moves itself and meets terrain its own way. Returns whether terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for leftward. |

**Gives** boolean: true where terrain stopped it.

#### `self:move_down_meeting_terrain(room, distance)`

Moves the projectile down by `distance`, upward when negative, a pixel at a time, stopping short of terrain. Returns whether terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for upward. |

**Gives** boolean: true where terrain stopped it.

#### `self:move_short_of_terrain(room, distance, across)`

Moves the projectile along one axis until terrain is in the way, a solid that stands as part of the room (standing solid in), or what is open to the player alone (open to player alone over): a way out of the room, or the block an item holds. A doorway is a wall to every shot, so a shot that meets the room this way stops at a doorway as at the wall about it, whether its door is shut or open.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: whether something stopped it short.

#### `self:faster(speed)`

A speed along one axis, gained on in the direction it already has.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update; one of nothing stays nothing. |

**Gives** number: the speed gained.

#### `self:toward(speed, to_target)`

A speed along one axis, steered toward where its target lies along that axis.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update. |
| `to_target` | number | How far off the target is along the axis; less than nothing for left or up, and at nothing the speed is kept. |

**Gives** number: the speed after the steering.

#### `self:limit(speed)`

A speed along one axis, held to the settings' limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update, held as fast either way; a limit of nothing holds none. |

**Gives** number: the speed, no faster than the limit.

#### `self:end_now()`

Ends it where it is, leaving what its data says it leaves.

#### `self:move_across(distance)`

Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:set_shown(shown)`

Shows or hides it, as one that flickers is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `self:lit()`

The pixels the light it carries reaches, about its place; null for one that carries none.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:recolour(source, swaps)`

Shows the pictures of one place in other colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | The folder of the pictures, or one picture's path. |
| `swaps` | table, a list of something of the game's own, to keep and to give back | Each colour changed, with what it is shown as; none to show them as they are. |

#### `self:shows_pictures_in(place)`

Whether it shows a picture of a place now.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | text | The folder of the pictures, or one picture's path. |

**Gives** boolean: true while the picture it shows is one of them.

#### `self:show_heading()`

Turns its picture from the nearest of the eight ways, which it is drawn as, to its heading; one with no heading is as it is drawn.

#### `self:lean()`

How far its picture is turned about its middle, in degrees clockwise, on the game's own pixels, until it is launched anew: for one that goes another way than its picture is drawn, as a level beam sent at a slant. What it meets is not turned.

**Gives** whole number.

#### `self:set_lean(lean)`

Sets it: how far its picture is turned about its middle, in degrees clockwise, on the game's own pixels, until it is launched anew: for one that goes another way than its picture is drawn, as a level beam sent at a slant. What it meets is not turned.

| Given | Written as | What it is |
| --- | --- | --- |
| `lean` | whole number | How far its picture is turned about its middle, in degrees clockwise, on the game's own pixels, until it is launched anew: for one that goes another way than its picture is drawn, as a level beam sent at a slant. What it meets is not turned. |

#### `self:look_file()`

The data file a look draws it by: that of the kind of shot it was launched from (shot file), or its kind's own, where its kind has one a look may draw it by; none for the rest, which are drawn as they are.

**Gives** text.

#### `self:shot_file()`

The data file of the kind of shot it was launched from (file), as `player/shots/bomb_burst.json`; none for one launched otherwise.

**Gives** text.

#### `self:set_shot_file(shot_file)`

Sets it: the data file of the kind of shot it was launched from (file), as `player/shots/bomb_burst.json`; none for one launched otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_file` | text | The data file of the kind of shot it was launched from (file), as `player/shots/bomb_burst.json`; none for one launched otherwise. |

#### `self:look_name()`

What a look draws it by: its data file's name, as `bomb_burst` for `player/shots/bomb_burst.json`.

**Gives** text.

#### `self:shows_own_picture()`

Whether its picture is shown, rather than made clear while a look draws in its place: one a look draws so the game's own looks pass over.

**Gives** boolean.

#### `self:show_own(shown)`

Its picture is shown, or made clear, as the look that draws in its place has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it; false to make it clear while the look draws in its place. |

#### `self:seen()`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `self:shown_step()`

Which step of its timeline it shows now, counted from nought; none where it plays none: for a look drawn in its place.

**Gives** whole number or nil.

#### `self:shown_timeline()`

The data file of the timeline it plays now; empty where it plays none, or one of no file: for a look drawn in its place.

**Gives** text.

#### `self:own_timeline()`

The data file of the timeline its settings give it, with nothing left to fill in; empty where they give none.

**Gives** text.

#### `self:shown_seen()`

The picture it shows now, as a look is handed one, fixed as it is now; none while it shows none: for a look drawn in its place.

**Gives** seen_picture or nil.

#### `self:restart_trail()`

Counts what it leaves behind it from the first again.

#### `self:leave_trail(room)`

Leaves what is due behind it, by the step of its timeline it showed as the update began and where it was then. Each is an effect that stands where the projectile does, and holds none of the room's places.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the effects are left in. |

#### `self:play_timeline(file)`

Starts the projectile on another timeline, by its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |

#### `self:stop_showing()`

Stops showing the projectile and playing its timeline. It goes on being there, unseen.

#### `self:hide_past_edges()`

Hides what it shows as soon as any of its picture is past an edge of the room it is going out over: a display wider or taller than the room shows black there, as rock, which a shot that no wall stops would be seen to fly through. One that comes in over an edge is shown. It goes on as it would, unseen.

#### `self:show_position()`

Puts its node where it is, so that it is drawn there.

#### `self:direction_name(velocity_x, velocity_y)`

The name of the way a projectile launched at `velocity` is going, for choosing its picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | Its speed across and down; only the signs count, and no speed at all reads as "right". Across. |
| `velocity_y` | number | Its speed across and down; only the signs count, and no speed at all reads as "right". Down. |

**Gives** text: one of the eight ways, as "up_left" or "down".

#### `self:meet_shots(shots)`

Tries each of the player's shots against this one of the enemies' shots, in its turn of the room's pass. Whether it stops shots at all is asked once, as its turn begins: the first of the player's shots to strike it shoots it down, and the rest that stand in its square on the same update are spent on it all the same, each starting its end over.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | something of the game's own, to keep and to give back | The player's shots in the room, in the order they are tried. |

#### `self:meet_shot(enemy_shot)`

Tries the player's shot against one of the enemies' shots, where each stands. The room does this for every pair once all have moved and the enemies' shots have been tried against the player. The two meet when their areas overlap; or, where the game gives squares for shots to meet in (shot meeting square), when they stand in the same square of the room, whatever their sizes.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy_shot` | shot | The enemies' shot it is tried against. |

#### `self:meets_shots()`

Whether the projectile is tried against the other side's shots at all. A projectile of its own class that never meets them, as a bomb does not, says so here.

**Gives** boolean.

#### `self:meets_shots_when_spent()`

Whether, spent by an enemy's answer, it is still tried against the enemies' shots in the room's pass of that update. It is: the answer only marks it, and it lies where it is until its own next update takes it away, shooting down what of theirs stands in its square meanwhile. A class whose shot the answer does take away says when it is not.

**Gives** boolean.

#### `self:square_of(pixel, square)`

The square along one axis that holds a whole pixel, counted from the room's corner.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | The pixel, along that axis of the room. |
| `square` | whole number | The side of a square, in pixels. |

**Gives** whole number: the square's number, less than nothing for one left of or above the room.

#### `self:finish_shot_down(room)`

Ends a projectile that was shot down, once its end has played out: what it drops is rolled and left where it lies, and it is gone with nothing else left behind. Its drop is a thing of its own among what the room's enemies launch and leave: it takes a free place while the projectile still holds its own, and where the room has none free nothing is rolled and nothing is left. A roll of nothing takes that place all the same, for the pause of a spent drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room its drop is left in. |

#### `self:is_hit_by(side)`

Whether hits of a side can land on it now, as one that can be shot down is hit by the player's.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `self:delivers_hit_now()`

Whether the projectile delivers its hit at the moment. Its settings say whether it ever does; a projectile of its own class that is harmless for part of its life says when here.

**Gives** boolean.

#### `self:harms_now()`

Whether it harms what it meets now: shot down, it does, whatever its settings said of it.

**Gives** boolean.

#### `self:outlasts_touch()`

Whether it stays through every touch of its target from here on, whatever its settings say and though it was shot down: it harms the one it touches again each time that one can be harmed. A kind whose pictures say when it becomes so sets it, as a cued projectile does on its timeline's cue.

**Gives** boolean.

#### `self:set_outlasts_touch(outlasts_touch)`

Sets it: whether it stays through every touch of its target from here on, whatever its settings say and though it was shot down: it harms the one it touches again each time that one can be harmed. A kind whose pictures say when it becomes so sets it, as a cued projectile does on its timeline's cue.

| Given | Written as | What it is |
| --- | --- | --- |
| `outlasts_touch` | boolean | Whether it stays through every touch of its target from here on, whatever its settings say and though it was shot down: it harms the one it touches again each time that one can be harmed. A kind whose pictures say when it becomes so sets it, as a cued projectile does on its timeline's cue. |

#### `self:meets_target_as()`

How it meets its target now: one that outlasts a touch stays; else, shot down, it ends on it, whatever its settings said of it.

**Gives** one of "ends", "passes_through", "passes_through_and_rehits", "stays_through_all".

#### `self:meet_enemy(enemy)`

Tries the player's shot against one enemy, where the shot stands. The enemy asks, through the room, in its own turn. An enemy that takes its turn with the room's objects is reached there as it is reached while the shot moves: by what of the shot meets terrain, for one that meets the room's things as it moves. One that stands as part of the room (is standing thing) is not reached here at all. Returns whether the enemy answered the shot at all, by ignoring it too.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy whose turn it is. |

**Gives** boolean: true where the enemy answered it.

#### `self:meet_targets_where_it_stands()`

Tries an enemy's shot against what it harms, where it stands. The room does this for each once all have moved and the room's objects have played.

#### `self:on_turned(player, across, down)`

Called when what its hit landed on turned it another way (i turns shots): -1, 0 or 1 across and down. A shot of the player's weapons is launched anew that way by them; a projectile of its own class that is no weapon's shot says here what becomes of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | The player whose shot it is. |
| `across` | whole number | -1 for left, 1 for right, 0 for neither. |
| `down` | whole number | -1 for up, 1 for down, 0 for neither. |

#### `self:on_met_target(room, target, result)`

Called for each target the projectile's hit landed on, with what the hit did.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `target` | something of the game's own, to keep and to give back | What the hit landed on. |
| `result` | one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched" | What the target made of it, ignoring it among the answers. |

#### `self:nearest_enemy(room)`

Where the nearest live enemy is, or null when there is none.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose enemies are looked through. |

**Gives** x: number or nil, y: number or nil: the place; none where no enemy is alive.

#### `self:on_moved_to_meet_terrain(room, across, distance)`

Called for a projectile that meets terrain where each move ends, once it has moved the whole of `distance` across or down and been tried against the terrain there, whether or not that ended it; not called for a move that something along its way cut short. A projectile of its own class that tries more of itself against the terrain than its settings say does so here (strike terrain at).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `distance` | number | How far it moved; less than nothing for left or up. |

#### `self:leads_into_terrain()`

Whether it meets terrain where each move ends, by what it leads with or by its middle, and not along the way.

**Gives** boolean.

#### `self:meet_terrain_at_middle(room)`

Tries the projectile's middle against the terrain where its move left it. Stopped, it ends there, inside what it met, and its hit lands on the terrain at that point. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain it is tried against. |

**Gives** boolean: true while it carries on.

#### `self:strike_terrain_at(room, point_x, point_y)`

Tries the point at `point` against the terrain as the middle of a projectile that meets terrain by its middle is tried: the terrain there takes the projectile's hit if it stops the projectile there, or if the projectile passes through terrain and hits it. Nothing else comes of it here: the projectile neither moves nor ends, and nothing is told. Returns whether the terrain stops it at that point. For a projectile whose own class tries a point besides its middle, which says what being stopped there does.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain, and what stands as part of it, take the hit. |
| `point_x` | number | The point, in the room; its whole pixel is what is tried. Across. |
| `point_y` | number | The point, in the room; its whole pixel is what is tried. Down. |

**Gives** boolean: true where the terrain stops it there.

#### `self:leading_strip(across, backward)`

The strip one pixel thick the projectile leads with, where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | boolean | Whether it goes across, and leads with a side; otherwise with its top or bottom. |
| `backward` | boolean | Whether it goes left, or up. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the strip, in the room's pixels.

#### `self:meet_terrain_with_side(room, across, backward, from_x, from_y)`

Tries the side the projectile leads with against the terrain, where its move from `from` left it: any tile the side lies in that stops a body stops it, and it rests against that tile on whole pixels, unless that would put it back behind where the move began. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain it is tried against. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `backward` | boolean | Whether it went left, or up. |
| `from_x` | number | Where the move began, which it is never put back behind. Across. |
| `from_y` | number | Where the move began, which it is never put back behind. Down. |

**Gives** boolean: true while it carries on.

#### `self:rest_against(stop, across, way, from_x, from_y)`

Puts the projectile where a tile that stopped its leading side leaves it: against that tile on whole pixels, its part of a pixel that way dropped, and no further back than where its move began.

| Given | Written as | What it is |
| --- | --- | --- |
| `stop` | something of the game's own, to keep and to give back | What stopped it, with how many pixels back its side then lies, where it says. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `way` | whole number | 1 for a move right or down, -1 for one left or up. |
| `from_x` | number | Where the move began. Across. |
| `from_y` | number | Where the move began. Down. |

#### `self:meet_terrain_at_launch(room)`

Tries a projectile that leads with its edge against the terrain where it was launched, before it has moved: across first, if it is launched across, then up or down if that did not stop it, each the way it will go. Where the game's rules say so (shot at launch tried going right and down), not yet moving it is tried as one going right and down is, whichever way it will go, but for one launched straight left, which is tried going left. Returns whether the terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it was launched into. |

**Gives** boolean: true while it carries on.

#### `self:meet_terrain_with_edge(room, across, backward)`

Tries the edge the projectile leads with against the terrain, where it stands: its hit lands on every tile the edge reached, and the terrain stops it only if every one of them does. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room. |
| `across` | boolean | Whether it is going across, and leads with a side; otherwise with its top or bottom. |
| `backward` | boolean | Whether it is going left, or up. |

**Gives** boolean: true while it carries on.

#### `self:strike_with_edge(room, edge_left, edge_top, edge_width, edge_height, across, reached_left, reached_top, reached_width, reached_height)`

Lands the projectile's hit where its front edge, `edge`, met the terrain on a move across or not as `across` says: on the tiles of `reached`, the part of the edge the room's scan reached, where it strikes terrain (strikes terrain now), and on whatever stands as part of the room in their squares, as on the tiles there. For a projectile whose own class reads the blocks its edge reaches some other way, as a game's scan of the blocks may.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain, and what stands as part of it, take the hit. |
| `edge_left` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_top` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_width` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_height` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `reached_left` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_top` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_width` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_height` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |

#### `self:strikes_terrain_now()`

Whether its hit lands on the terrain it meets now: it harms now, and its settings have it hit what it meets.

**Gives** boolean.

#### `self:terrain_stops(room)`

Whether the terrain stops the projectile where it stands, for one that meets it by its body or its middle: its body by anything solid in it and by the room's edge; its middle by what is solid at that point or a way out of the room there, and by nothing outside the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it stands in. |

**Gives** boolean: true where it is stopped.

#### `self:stops_within(room, area_left, area_top, area_width, area_height)`

Whether the terrain stops within `area` a projectile that does not meet it by its body: by what is solid there or a way out of the room there, and by nothing outside the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and ways out may stop it. |
| `area_left` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_top` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_width` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_height` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |

**Gives** boolean: true where something there stops it.

#### `self:meets_standing_things_at_end()`

Whether it meets the things that stand as part of the room, a door's cap or a gate, as it meets terrain: where each move ends, by the squares its edge reached or the square its middle lies in, and not at the first pixel its body touches them. One that leads with its edge does, and one tried by its middle: launched from within such a thing it flies on if its first move ends clear of it, as from within a block. One that leads with its side meets them as it moves.

**Gives** boolean.

#### `self:stands_as_part_of_room(target)`

Whether `target` is a thing that stands as part of the room: one with a solid that stands as terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `target` | something of the game's own, to keep and to give back | Anything its hit may land on. |

**Gives** boolean: true for one that stands so.

#### `self:squares_of(room, area_left, area_top, area_width, area_height)`

The whole squares of the room's tiles that `area` lies in.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose terrain gives the size of a tile. |
| `area_left` | whole number | What is widened to whole tiles, in room pixels. |
| `area_top` | whole number | What is widened to whole tiles, in room pixels. |
| `area_width` | whole number | What is widened to whole tiles, in room pixels. |
| `area_height` | whole number | What is widened to whole tiles, in room pixels. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the squares, as one rectangle of the room's pixels.

#### `self:hit_standing_things(room, squares_left, squares_top, squares_width, squares_height)`

Lands the hit of a shot of the player's on the things standing as part of the room that lie in `squares`, each once, but for one that only refused it: a door's cap or a gate's switch is shot so. What such a thing answers does not end the shot; the squares it lies in do, as blocks do. A projectile whose own class reads the squares its edge reaches its own way lands its hit on what stands on them so too (strike with edge).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room they stand in. |
| `squares_left` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_top` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_width` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_height` | whole number | The whole tiles the shot reached, in room pixels. |

#### `self:terrain_area()`

What of the projectile meets terrain along its way: all it covers, or its middle point alone when its settings say so.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:stop_against(room, previous_x, previous_y, next_x, next_y, hits_terrain)`

Stops the projectile against terrain or something solid it has met in moving from `previous` to `next`: it bounces off, or it ends there. Always returns false: it travels no further this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain takes the hit. |
| `previous_x` | number | Where it stood before the step, which it is put back to. Across. |
| `previous_y` | number | Where it stood before the step, which it is put back to. Down. |
| `next_x` | number | Where the step took it, into what stopped it. Across. |
| `next_y` | number | Where the step took it, into what stopped it. Down. |
| `hits_terrain` | boolean | Whether its hit lands on the terrain it met. |

**Gives** boolean: true while it carries on, as one that bounces does.

#### `self:standing_solid_in(room, area_left, area_top, area_width, area_height)`

Whether a solid that stands as part of the room, as a door's cap does, lies in `area`. Such a thing is a wall to a shot as the room's blocks are; the launcher's own is none to its shot.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose solids are looked through. |
| `area_left` | whole number | Where one is looked for, in room pixels. |
| `area_top` | whole number | Where one is looked for, in room pixels. |
| `area_width` | whole number | Where one is looked for, in room pixels. |
| `area_height` | whole number | Where one is looked for, in room pixels. |

**Gives** boolean: true where there is one.

#### `self:on_met_terrain(room)`

Called as the projectile is stopped by terrain or a solid, before it ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:burst_against_terrain_at(room, at_x, at_y)`

Has the projectile burst against terrain at `at` while it goes on itself: the room shakes as its settings say terrain met shakes it, and what its ending leaves, its effect, its burst and its sound, is left there, counted with what it leaves as it ends (left on ending). For a projectile whose own class tries a point besides its middle (strike terrain at).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it bursts in. |
| `at_x` | number | The point that met the terrain. Across. |
| `at_y` | number | The point that met the terrain. Down. |

#### `self:feel_terrain(room)`

What meeting terrain does besides the hit, as its settings say: the room shakes as terrain shakes it, and the sound of meeting terrain is asked for. A projectile of its own class that strikes terrain at a point of its own (strike terrain at) feels it so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room that shakes, and whose session the sound is asked of. |

#### `self:code_file()`

The file of a mod's code whose functions take the place of its own, which its kind of shot names; empty for none.

**Gives** text.

#### `self:set_code_file(code_file)`

Sets it: the file of a mod's code whose functions take the place of its own, which its kind of shot names; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `code_file` | text | The file of a mod's code whose functions take the place of its own, which its kind of shot names; empty for none. |

#### `self:direction()`

The way it goes, as its data files are named for it ("{direction}"): the way it was launched, until its own class, moving it itself, gives it another.

**Gives** text.

#### `self:set_direction(direction)`

Sets it: the way it goes, as its data files are named for it ("{direction}"): the way it was launched, until its own class, moving it itself, gives it another.

| Given | Written as | What it is |
| --- | --- | --- |
| `direction` | text | The way it goes, as its data files are named for it ("{direction}"): the way it was launched, until its own class, moving it itself, gives it another. |

#### `self:head(heading, speed)`

Sends a projectile just launched (launch) along any heading, not one of the eight ways alone. Its data files are named for the nearest of the eight, its picture is turned the rest of the way, and it meets the terrain as one launched that nearest way does. A motion that gains speed gains it along the heading, so its line stays straight.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | something of the game's own, to keep and to give back | The way it goes. |
| `speed` | number | How far it goes along that in an update. |

#### `self:set_way(velocity_x, velocity_y)`

Has it be named for, and meet the terrain as, one launched at `velocity`.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | A speed across and down, of which only the signs count. Across. |
| `velocity_y` | number | A speed across and down, of which only the signs count. Down. |

#### `self:launch_anew(velocity_x, velocity_y)`

Sends the projectile off anew at `velocity` from where it is: its hit travels that way, and it is of the size, in the picture or timeline and at the start of the weave that its settings give one launched that way. Whose it is, what it delivers and how it otherwise behaves stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | Its new speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its new speed across and down, in pixels an update. Down. |

#### `self:weapons_own_damage()`

The damage its weapon gives a shot of its kind, for one launched with another (`Weapons.LaunchFrom`); null for one that has its weapon's own. Launched anew, by what turned it another way, it does this damage: a turned shot's damage is read from its weapon again.

**Gives** whole number or nil.

#### `self:set_weapons_own_damage(weapons_own_damage?)`

Sets it: the damage its weapon gives a shot of its kind, for one launched with another (`Weapons.LaunchFrom`); null for one that has its weapon's own. Launched anew, by what turned it another way, it does this damage: a turned shot's damage is read from its weapon again.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapons_own_damage` | whole number; may be left out | The damage its weapon gives a shot of its kind, for one launched with another (`Weapons.LaunchFrom`); null for one that has its weapon's own. Launched anew, by what turned it another way, it does this damage: a turned shot's damage is read from its weapon again. |

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:velocity()`

Its speed.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: its speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed. Across. |
| `y` | number | Its speed. Down. |

#### `self:be_sent_at(speed_x, speed_y)`

Sends the projectile on at a speed, as what launched it does once it is in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | The speed it goes on at. Across. |
| `speed_y` | number | The speed it goes on at. Down. |

#### `self:hit()`

The hit it delivers.

**Gives** damage: whole number, kinds: text, the hit's kinds with a space between each, from_x: number or nil, where it came from, from_y: number or nil, where it came from.

#### `self:settings()`

How it behaves.

**Gives** something of the game's own, to keep and to give back.

#### `self:side()`

Whose it is.

**Gives** one of "player", "enemies", "neutral".

#### `self:launcher()`

Whatever launched it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:id()`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `self:takes_no_place()`

Whether it takes none of the room's count of places, as what launched it says (shots take places).

**Gives** boolean.

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:area()`

The pixels it covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:has_ended()`

Whether it has ended.

**Gives** boolean.

#### `self:set_has_ended(has_ended)`

Sets it: whether it has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_ended` | boolean | Whether it has ended. |

#### `self:age()`

How many updates it has been in its room.

**Gives** whole number.

#### `self:set_age(age)`

Sets it: how many updates it has been in its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `age` | whole number | How many updates it has been in its room. |

#### `self:ends_within(updates)`

Leaves it no more than `updates` updates still to last, as a game's rule that ends it sooner than its settings say does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most updates it may still last; one with fewer left keeps those. |

#### `self:updates_left()`

How many updates it has still to last, the one under way among them, however a game's rule has shortened it (ends within).

**Gives** whole number.

#### `self:enter_room(room)`

Takes its place in a room as it is launched into it: it shows its first picture and meets the terrain it was launched against.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `self:shown_middle()`

The middle of the picture it shows now, in the room, mirrored and turned as the picture is; its own place where it shows none: for a look drawn in its place.

**Gives** x: number, y: number.

#### `self:named(name)`

A picture's or timeline's name with its placeholders filled in: "{direction}" with the way the projectile was launched, and "{side}" with "left" or "right", the way across it is going now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The file's path as its settings write it; one with no placeholder comes back as it is. |

**Gives** text: the name, with nothing left to fill in.

#### `self:before_launched(room)`

Called as it is launched, just before on launched: where a base several kinds share does what all of them need done before any is told it is launched, as reading their values (valued projectile{ t values}).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is launched into. |

#### `self:on_launched(room)`

Called once as the projectile enters its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters. |

#### `self:take_turn()`

Plays one update: the projectile changes speed as its motion says, moves, and meets what is in its way. A size a step of its timeline gave it on this update is its own once it has moved.

#### `self:play_update()`

Plays the update itself: its timeline's step, its move and what it meets.

#### `self:play_on(room)`

Plays the update of one still in play: it ages, leaves its trail, moves and plays its timeline's step.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:step_timeline(room)`

Plays one update of its timeline: the step's cues, and the step's picture. A cue that turns it to another timeline leaves the rest of its step's cues behind, and the first update of the timeline it turns to is this one: it goes on from where it was sent at once. Returns false when a cue ended it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, handed on with each cue. |

**Gives** boolean: true while it is still in play after its cues.

#### `self:resize(cue)`

Takes the size a cue gives: "size:<width>:<height>" makes the projectile that many pixels wide and tall, as a shot that swells or spreads as its timeline plays is. On its first update the size is its own at once, as the size it is launched with; on any later one it is its own once that update's move is made ( size to come), since a shot of the player's plays its step before it moves, and the size its step gives is for the next move. Returns whether the cue was one.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | Any cue of its timeline's; one that begins "size:" and gives no usable size is an error. |

**Gives** boolean: true for a cue that gives a size.

#### `self:take_size(width, height)`

Makes the projectile so many pixels wide and tall from now on.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number | Its width, in pixels, half of it to either side of its middle. |
| `height` | whole number | Its height, in pixels, half of it above its middle and half below. |

#### `self:also_carry(kind)`

Has the projectile's hit carry `kind` too, beside the kinds it carries.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | something of the game's own, to keep and to give back | The kind of damage added, which what it meets from now on reacts to as well. |

#### `self:become_shot_of(type)`

Makes the projectile a shot of another type from now on, where it is and going as it goes: its hit's damage and kinds, its size and its timeline or picture become that type's. Its side, whoever launched it and how it otherwise behaves stay. A size its old timeline gave it on this update, still to be taken, is not taken: the new type's is its size from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | The type whose damage, kinds, size, pictures and trail it takes. |

#### `self:on_cue(room, cue)`

Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `self:takes_any_cue()`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's shot's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `self:is_shot_down()`

Whether it was shot down and is playing its end out where it is, or waits to go on its next update.

**Gives** boolean.

#### `self:is_spent()`

Whether an enemy's answer, or a shot of theirs, has spent it, so that it goes on its next update.

**Gives** boolean.

#### `self:ended_on_enemy()`

Whether an enemy's answer ended it. What it leaves then is not its own to be counted with it: whoever counts a projectile as out until what it left is gone too (left on ending) counts this one as gone at once.

**Gives** boolean.

#### `self:set_ended_on_enemy(ended_on_enemy)`

Sets it: whether an enemy's answer ended it. What it leaves then is not its own to be counted with it: whoever counts a projectile as out until what it left is gone too (left on ending) counts this one as gone at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `ended_on_enemy` | boolean | Whether an enemy's answer ended it. What it leaves then is not its own to be counted with it: whoever counts a projectile as out until what it left is gone too (left on ending) counts this one as gone at once. |

#### `self:settle_spent(room)`

Takes a spent shot away as the answer that spent it has it go.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is taken out of, and in which it leaves its ending where the answer lets it. |

#### `self:end_on(room, target)`

Ends the projectile on the answer of `target`, which its hit landed on as it moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it ends in. |
| `target` | something of the game's own, to keep and to give back | What answered; only an enemy makes what is left not counted with the shot (ended on enemy). |

#### `self:turn_on_launcher(room)`

Turns a shot of a player's on that player: from the next update it meets them as it meets what it is fired at (meet own shots), and goes on meeting everything else as before. For what sends a shot back at whoever fired it, and for a shot of the player's that something else lets loose.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, by whose count of updates the next one is told. |

#### `self:meets_launcher_at(update)`

Whether it meets the player who launched it on the update numbered `update`.

| Given | Written as | What it is |
| --- | --- | --- |
| `update` | whole number | The update, by the session's count. |

**Gives** boolean: true where it does on that update.

#### `self:go_leaving_nothing()`

Has the shot gone on its next update with nothing of its own left behind, unless something has spent it already.

#### `self:spend(how)`

Spends the shot, unless something has spent it already.

| Given | Written as | What it is |
| --- | --- | --- |
| `how` | one of "ends", "leaving_nothing" | How it is to go on its next update. |

#### `self:meet_targets(room, area_left, area_top, area_width, area_height, lands_on?, spends?)`

Delivers the projectile's hit to what lies in `area`, of the targets `lands_on` lets it be tried against, and does what each answer calls for. Returns whether it carries on travelling this update. Where `spends` is asked, as it is of the player's shot tried against one enemy in that enemy's turn, an answer that would end it only spends it (is spent).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room its hit is delivered in. |
| `area_left` | whole number | What of the projectile meets them, in room pixels. |
| `area_top` | whole number | What of the projectile meets them, in room pixels. |
| `area_width` | whole number | What of the projectile meets them, in room pixels. |
| `area_height` | whole number | What of the projectile meets them, in room pixels. |
| `lands_on` | something of the game's own, to keep and to give back; may be left out | Which targets are tried; null for every one. |
| `spends` | boolean; may be left out | Whether an answer that would end it marks it to go on its next update instead. |

**Gives** carries_on: boolean, answered: boolean: whether it carries on travelling this update, and whether anything answered its hit, by ignoring it too.

#### `self:end(room)`

Ends the projectile where it is, leaving its ending effect, burst and sound if it has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is taken out of and its ending left in. |

#### `self:leave_ending(room, at_x, at_y)`

Leaves at `at` what the projectile's settings say its ending leaves: its effect, its burst, its sound and its rumble.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is left in. |
| `at_x` | number | Where the effect and the burst lie. Across. |
| `at_y` | number | Where the effect and the burst lie. Down. |

#### `self:go_on_into(room, next, first?)`

Puts `next` in the room as what this projectile goes on into, as its burst is. Where it is given the very place whose turn is under way, or holds no place at all, as the player's shots do not, the update that ends the one is the first the other plays, in the same turn, as if the place went on with it. Given another place, it plays in that place's turn: later in this update for a place whose turn is still to come, and from the next for one whose turn has passed, as the first free place may be. `first` is told of it once it is in the room and before it plays. Returns whether it was put in the room: with no place free it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is put in. |
| `next` | shot | What the projectile goes on into, launched and in no room yet. |
| `first` | something of the game's own, to keep and to give back; may be left out | What is told of it before it plays; null for nobody. |

**Gives** boolean: true where the room had a place for it.

#### `self:on_ended(room)`

Called as the projectile ends, after it has left what its settings say it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:leave(room)`

Takes the projectile out of the room with no ending.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:room_field()`

The room it is in; null until it has entered one.

**Gives** room or nil.

#### `self:set_room_field(room_field?)`

Sets it: the room it is in; null until it has entered one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_field` | room; may be left out | The room it is in; null until it has entered one. |

#### `self:hit_field()`

The hit it delivers, given as it is launched.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_hit_field(hit_field?)`

Sets it: the hit it delivers, given as it is launched.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_field` | something of the game's own, to keep and to give back; may be left out | The hit it delivers, given as it is launched. |

#### `self:settings_field()`

How it behaves, given as it is launched.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_settings_field(settings_field)`

Sets it: how it behaves, given as it is launched.

| Given | Written as | What it is |
| --- | --- | --- |
| `settings_field` | something of the game's own, to keep and to give back | How it behaves, given as it is launched. |

#### `self:launcher_field()`

Whatever launched it, which it never hits; null where nothing did.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_launcher_field(launcher_field?)`

Sets it: whatever launched it, which it never hits; null where nothing did.

| Given | Written as | What it is |
| --- | --- | --- |
| `launcher_field` | something of the game's own, to keep and to give back; may be left out | Whatever launched it, which it never hits; null where nothing did. |

#### `self:hurtbox()`

What the other side's shots meet of it; null for one they pass by.

**Gives** text, the name of the part or nil.

#### `self:set_hurtbox(hurtbox?)`

Sets it: what the other side's shots meet of it; null for one they pass by.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurtbox` | text, the name of the part; may be left out | What the other side's shots meet of it; null for one they pass by. |

#### `self:body()`

What of it the room's mover moves, shaped as its area is; null until it is first moved so.

**Gives** text, the name of the part or nil.

#### `self:set_body(body?)`

Sets it: what of it the room's mover moves, shaped as its area is; null until it is first moved so.

| Given | Written as | What it is |
| --- | --- | --- |
| `body` | text, the name of the part; may be left out | What of it the room's mover moves, shaped as its area is; null until it is first moved so. |

#### `self:short_of_terrain()`

How it moves when it stops short of terrain, passing what stands of its launcher's; null until it first moves so.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_short_of_terrain(short_of_terrain?)`

Sets it: how it moves when it stops short of terrain, passing what stands of its launcher's; null until it first moves so.

| Given | Written as | What it is |
| --- | --- | --- |
| `short_of_terrain` | something of the game's own, to keep and to give back; may be left out | How it moves when it stops short of terrain, passing what stands of its launcher's; null until it first moves so. |

#### `self:visual()`

What draws it; null until it is in a room, and for one that shows nothing.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_visual(visual?)`

Sets it: what draws it; null until it is in a room, and for one that shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back; may be left out | What draws it; null until it is in a room, and for one that shows nothing. |

#### `self:timeline()`

What steps the timeline it plays; null while it plays none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_timeline(timeline?)`

Sets it: what steps the timeline it plays; null while it plays none.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back; may be left out | What steps the timeline it plays; null while it plays none. |

#### `self:left()`

The updates left before it ends of itself, for one whose settings say how long it lasts.

**Gives** whole number of updates left.

#### `self:set_left(left)`

Sets it: the updates left before it ends of itself, for one whose settings say how long it lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number of updates left | The updates left before it ends of itself, for one whose settings say how long it lasts. |

#### `self:width()`

How wide it is now, in pixels.

**Gives** whole number.

#### `self:set_width(width)`

Sets it: how wide it is now, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number | How wide it is now, in pixels. |

#### `self:height()`

How tall it is now, in pixels.

**Gives** whole number.

#### `self:set_height(height)`

Sets it: how tall it is now, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | How tall it is now, in pixels. |

#### `self:shook_for_target()`

Whether it has already shaken the room for a target its hit landed on, which it does once.

**Gives** boolean.

#### `self:set_shook_for_target(shook_for_target)`

Sets it: whether it has already shaken the room for a target its hit landed on, which it does once.

| Given | Written as | What it is |
| --- | --- | --- |
| `shook_for_target` | boolean | Whether it has already shaken the room for a target its hit landed on, which it does once. |

#### `self:launched_across()`

The way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along.

**Gives** whole number.

#### `self:set_launched_across(launched_across)`

Sets it: the way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along.

| Given | Written as | What it is |
| --- | --- | --- |
| `launched_across` | whole number | The way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along. |

#### `self:launched_down()`

The way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along.

**Gives** whole number.

#### `self:set_launched_down(launched_down)`

Sets it: the way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along.

| Given | Written as | What it is |
| --- | --- | --- |
| `launched_down` | whole number | The way it was launched along each axis: 1, -1, or 0 for an axis it was not launched along. |

#### `self:launched_at()`

Where it was launched from.

**Gives** x: number, y: number.

#### `self:set_launched_at(x, y)`

Sets it: where it was launched from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was launched from. Across. |
| `y` | number | Where it was launched from. Down. |

#### `self:launched_with()`

The speed it was launched at.

**Gives** x: number, y: number.

#### `self:set_launched_with(x, y)`

Sets it: the speed it was launched at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it was launched at. Across. |
| `y` | number | The speed it was launched at. Down. |

#### `self:flown()`

How many updates it has travelled on its settings' course.

**Gives** whole number.

#### `self:set_flown(flown)`

Sets it: how many updates it has travelled on its settings' course.

| Given | Written as | What it is |
| --- | --- | --- |
| `flown` | whole number | How many updates it has travelled on its settings' course. |

#### `self:already_hurt()`

What its hit is not tried against again: itself, and each target it has hit and gone on through.

**Gives** something of the game's own, to keep and to give back.

#### `self:heading()`

The heading it was sent along (head) and its speed along that, which an accelerating motion gains on; null for one launched by its speeds across and down.

**Gives** along: something of the game's own, to keep and to give back or nil, speed: number or nil.

#### `self:set_heading(along?, speed?)`

Sets it: the heading it was sent along (head) and its speed along that, which an accelerating motion gains on; null for one launched by its speeds across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `along` | something of the game's own, to keep and to give back; may be left out | The heading it was sent along (head) and its speed along that, which an accelerating motion gains on; null for one launched by its speeds across and down. |
| `speed` | number; may be left out | The heading it was sent along (head) and its speed along that, which an accelerating motion gains on; null for one launched by its speeds across and down. |

#### `self:lean_field()`

What lean says.

**Gives** whole number.

#### `self:set_lean_field(lean_field)`

Sets it: what lean says.

| Given | Written as | What it is |
| --- | --- | --- |
| `lean_field` | whole number | What lean says. |

#### `self:shows_own()`

Whether its picture is shown, not made clear for a look drawn in its place.

**Gives** boolean.

#### `self:set_shows_own(shows_own)`

Sets it: whether its picture is shown, not made clear for a look drawn in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_own` | boolean | Whether its picture is shown, not made clear for a look drawn in its place. |

#### `self:seen_field()`

What a look sees of it, once asked.

**Gives** seen_shot or nil.

#### `self:set_seen_field(seen_field?)`

Sets it: what a look sees of it, once asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `seen_field` | seen_shot; may be left out | What a look sees of it, once asked. |

#### `self:trail()`

The data file of what it leaves behind it, and how many of its updates are left to the next; none for one that leaves nothing.

**Gives** text.

#### `self:set_trail(trail)`

Sets it: the data file of what it leaves behind it, and how many of its updates are left to the next; none for one that leaves nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `trail` | text | The data file of what it leaves behind it, and how many of its updates are left to the next; none for one that leaves nothing. |

#### `self:trail_left()`

How many of its updates are left to the next thing it leaves behind it; 0 for one that leaves nothing.

**Gives** whole number.

#### `self:set_trail_left(trail_left)`

Sets it: how many of its updates are left to the next thing it leaves behind it; 0 for one that leaves nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `trail_left` | whole number | How many of its updates are left to the next thing it leaves behind it; 0 for one that leaves nothing. |

#### `self:past_edges()`

Whether what it shows is hidden, as it has gone out over an edge of the room.

**Gives** boolean.

#### `self:set_past_edges(past_edges)`

Sets it: whether what it shows is hidden, as it has gone out over an edge of the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `past_edges` | boolean | Whether what it shows is hidden, as it has gone out over an edge of the room. |

#### `self:size_to_come()`

The size a step of its timeline gave it on this update, which it has yet to take: the update's move is made, and the terrain met, by the size it had as the update began.

**Gives** width: whole number or nil, height: whole number or nil.

#### `self:set_size_to_come(width?, height?)`

Sets it: the size a step of its timeline gave it on this update, which it has yet to take: the update's move is made, and the terrain met, by the size it had as the update began.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number; may be left out | The size a step of its timeline gave it on this update, which it has yet to take: the update's move is made, and the terrain met, by the size it had as the update began. |
| `height` | whole number; may be left out | The size a step of its timeline gave it on this update, which it has yet to take: the update's move is made, and the terrain met, by the size it had as the update began. |

#### `self:fate()`

What has become of it: on its way, shot down, or spent; none until it is first asked, while it is on its way.

**Gives** the name of the state it is in or nil.

#### `self:meets_launcher_from()`

The update from which it meets the player who launched it; none while it never does, as a player's shot does not until something turns it on them.

**Gives** whole number or nil.

#### `self:set_meets_launcher_from(meets_launcher_from?)`

Sets it: the update from which it meets the player who launched it; none while it never does, as a player's shot does not until something turns it on them.

| Given | Written as | What it is |
| --- | --- | --- |
| `meets_launcher_from` | whole number; may be left out | The update from which it meets the player who launched it; none while it never does, as a player's shot does not until something turns it on them. |

#### `self:meeting_shots()`

Whether it is in its turn of the room's pass of the player's shots against the enemies', having stopped shots as its turn began: shot down by one of them, it is met by the rest of them all the same.

**Gives** boolean.

#### `self:set_meeting_shots(meeting_shots)`

Sets it: whether it is in its turn of the room's pass of the player's shots against the enemies', having stopped shots as its turn began: shot down by one of them, it is met by the rest of them all the same.

| Given | Written as | What it is |
| --- | --- | --- |
| `meeting_shots` | boolean | Whether it is in its turn of the room's pass of the player's shots against the enemies', having stopped shots as its turn began: shot down by one of them, it is met by the rest of them all the same. |

#### `self:through_room_field()`

The options of its moves through the room (through room), once made.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_through_room_field(through_room_field?)`

Sets it: the options of its moves through the room (through room), once made.

| Given | Written as | What it is |
| --- | --- | --- |
| `through_room_field` | something of the game's own, to keep and to give back; may be left out | The options of its moves through the room (through room), once made. |

#### `self:moves_in()`

The room the move under way is in.

**Gives** room or nil.

#### `self:set_moves_in(moves_in?)`

Sets it: the room the move under way is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves_in` | room; may be left out | The room the move under way is in. |

#### `self:came_from()`

Where it stood before the pixel it has come to, in the move under way.

**Gives** x: number, y: number.

#### `self:set_came_from(x, y)`

Sets it: where it stood before the pixel it has come to, in the move under way.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it stood before the pixel it has come to, in the move under way. Across. |
| `y` | number | Where it stood before the pixel it has come to, in the move under way. Down. |

### shot: what your code may give

#### `move_for_update(self, room)`

The update's move, and what it meets: held still once shot down, waiting while launched, or on its way.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in, whose view it is taken out for leaving where its settings say so. |

#### `before_travel(self, room)`

Called each update before the projectile changes speed and travels. A projectile of its own class acts here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `moves_itself(self)`

Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.

**Gives** boolean.

#### `steer(self, room)`

Sets the way the projectile goes this update, for a motion that decides it before moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose nearest enemy, or whose player, one that homes goes toward. |

#### `gain_speed(self)`

Changes the projectile's speed once it has moved this update, for a motion that gains speed: it leaves at the speed it was launched with, and the change is felt from the next update.

#### `travel(self, room)`

Moves the projectile for this update a pixel at a time, meeting terrain and targets as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |

#### `through_room(self, room)`

How the room's mover moves a shot through the room: nothing stops it but what it meets itself at each pixel it comes to (arrive), which says whether it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |

**Gives** something of the game's own, to keep and to give back: the options of the move, with where it stands now as where its next pixel is come to from.

#### `travel_leading_with_edge(self, room, offset_x, offset_y)`

Moves a projectile that meets terrain where each move ends: the whole of its move across, then, if nothing stopped it, the whole of its move down. Along each it meets solids and targets a pixel at a time, and the terrain once, by its leading edge or its middle, where the move ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |
| `offset_x` | number | The update's whole move, across and down. Across. |
| `offset_y` | number | The update's whole move, across and down. Down. |

#### `move_leading_with_edge(self, room, distance, across)`

Moves the projectile the whole of `distance` along one axis and tries its leading edge there. Returns whether it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and targets it meets. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: true while it carries on.

#### `move_against_terrain(self, room, distance, across)`

Moves the projectile by `distance`, across or down, and tries the side it then leads with against the terrain as one that meets terrain by its leading side is tried (leading side): a move of no distance tries the side where it lies. Stopped, it rests against the tile on whole pixels, no further back than where it began; it does not end, its hit lands on nothing and nothing is told. What stands as part of the room stops the side as a tile of its terrain does: a way out of the room, a wall to all but the player who leaves by it, and a solid that stands as terrain, as a door's cap does. For a projectile whose own class moves it so and says what meeting terrain then does. Returns whether it was stopped.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: true while it carries on.

#### `body_to_move(self)`

What of the projectile the room's mover moves: a body shaped as its area is now (area), which nothing else meets.

**Gives** text, the name of the part: the body, where the projectile stands.

#### `arrive(self, room, previous_x, previous_y)`

Meets what is where the projectile has come to, a pixel on from `previous` or the same place. Returns whether it carries on travelling this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `previous_x` | number | Where it stood before, which it is put back to by what stops it. Across. |
| `previous_y` | number | Where it stood before, which it is put back to by what stops it. Down. |

**Gives** boolean: true while it carries on.

#### `move_across_meeting_terrain(self, room, distance)`

Moves the projectile across by `distance` a pixel at a time, stopping short of terrain. For a projectile of its own class that moves itself and meets terrain its own way. Returns whether terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for leftward. |

**Gives** boolean: true where terrain stopped it.

#### `move_down_meeting_terrain(self, room, distance)`

Moves the projectile down by `distance`, upward when negative, a pixel at a time, stopping short of terrain. Returns whether terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for upward. |

**Gives** boolean: true where terrain stopped it.

#### `move_short_of_terrain(self, room, distance, across)`

Moves the projectile along one axis until terrain is in the way, a solid that stands as part of the room (standing solid in), or what is open to the player alone (open to player alone over): a way out of the room, or the block an item holds. A doorway is a wall to every shot, so a shot that meets the room this way stops at a doorway as at the wall about it, whether its door is shut or open.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves in. |
| `distance` | number | How far; less than nothing for left or up. |
| `across` | boolean | Whether it moves across; otherwise down. |

**Gives** boolean: whether something stopped it short.

#### `faster(self, speed)`

A speed along one axis, gained on in the direction it already has.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update; one of nothing stays nothing. |

**Gives** number: the speed gained.

#### `toward(self, speed, to_target)`

A speed along one axis, steered toward where its target lies along that axis.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update. |
| `to_target` | number | How far off the target is along the axis; less than nothing for left or up, and at nothing the speed is kept. |

**Gives** number: the speed after the steering.

#### `limit(self, speed)`

A speed along one axis, held to the settings' limit.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update, held as fast either way; a limit of nothing holds none. |

**Gives** number: the speed, no faster than the limit.

#### `end_now(self)`

Ends it where it is, leaving what its data says it leaves.

#### `move_across(self, distance)`

Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `move_down(self, distance)`

Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `set_shown(self, shown)`

Shows or hides it, as one that flickers is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `lit(self)`

The pixels the light it carries reaches, about its place; null for one that carries none.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `recolour(self, source, swaps)`

Shows the pictures of one place in other colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | The folder of the pictures, or one picture's path. |
| `swaps` | table, a list of something of the game's own, to keep and to give back | Each colour changed, with what it is shown as; none to show them as they are. |

#### `shows_pictures_in(self, place)`

Whether it shows a picture of a place now.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | text | The folder of the pictures, or one picture's path. |

**Gives** boolean: true while the picture it shows is one of them.

#### `show_heading(self)`

Turns its picture from the nearest of the eight ways, which it is drawn as, to its heading; one with no heading is as it is drawn.

#### `lean(self)`

How far its picture is turned about its middle, in degrees clockwise, on the game's own pixels, until it is launched anew: for one that goes another way than its picture is drawn, as a level beam sent at a slant. What it meets is not turned.

**Gives** whole number.

#### `look_file(self)`

The data file a look draws it by: that of the kind of shot it was launched from (shot file), or its kind's own, where its kind has one a look may draw it by; none for the rest, which are drawn as they are.

**Gives** text.

#### `shot_file(self)`

The data file of the kind of shot it was launched from (file), as `player/shots/bomb_burst.json`; none for one launched otherwise.

**Gives** text.

#### `look_name(self)`

What a look draws it by: its data file's name, as `bomb_burst` for `player/shots/bomb_burst.json`.

**Gives** text.

#### `shows_own_picture(self)`

Whether its picture is shown, rather than made clear while a look draws in its place: one a look draws so the game's own looks pass over.

**Gives** boolean.

#### `show_own(self, shown)`

Its picture is shown, or made clear, as the look that draws in its place has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it; false to make it clear while the look draws in its place. |

#### `seen(self)`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `shown_step(self)`

Which step of its timeline it shows now, counted from nought; none where it plays none: for a look drawn in its place.

**Gives** whole number or nil.

#### `shown_timeline(self)`

The data file of the timeline it plays now; empty where it plays none, or one of no file: for a look drawn in its place.

**Gives** text.

#### `own_timeline(self)`

The data file of the timeline its settings give it, with nothing left to fill in; empty where they give none.

**Gives** text.

#### `shown_seen(self)`

The picture it shows now, as a look is handed one, fixed as it is now; none while it shows none: for a look drawn in its place.

**Gives** seen_picture or nil.

#### `restart_trail(self)`

Counts what it leaves behind it from the first again.

#### `leave_trail(self, room)`

Leaves what is due behind it, by the step of its timeline it showed as the update began and where it was then. Each is an effect that stands where the projectile does, and holds none of the room's places.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the effects are left in. |

#### `play_timeline(self, file)`

Starts the projectile on another timeline, by its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |

#### `stop_showing(self)`

Stops showing the projectile and playing its timeline. It goes on being there, unseen.

#### `hide_past_edges(self)`

Hides what it shows as soon as any of its picture is past an edge of the room it is going out over: a display wider or taller than the room shows black there, as rock, which a shot that no wall stops would be seen to fly through. One that comes in over an edge is shown. It goes on as it would, unseen.

#### `show_position(self)`

Puts its node where it is, so that it is drawn there.

#### `direction_name(self, velocity_x, velocity_y)`

The name of the way a projectile launched at `velocity` is going, for choosing its picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | Its speed across and down; only the signs count, and no speed at all reads as "right". Across. |
| `velocity_y` | number | Its speed across and down; only the signs count, and no speed at all reads as "right". Down. |

**Gives** text: one of the eight ways, as "up_left" or "down".

#### `meet_shots(self, shots)`

Tries each of the player's shots against this one of the enemies' shots, in its turn of the room's pass. Whether it stops shots at all is asked once, as its turn begins: the first of the player's shots to strike it shoots it down, and the rest that stand in its square on the same update are spent on it all the same, each starting its end over.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | something of the game's own, to keep and to give back | The player's shots in the room, in the order they are tried. |

#### `meet_shot(self, enemy_shot)`

Tries the player's shot against one of the enemies' shots, where each stands. The room does this for every pair once all have moved and the enemies' shots have been tried against the player. The two meet when their areas overlap; or, where the game gives squares for shots to meet in (shot meeting square), when they stand in the same square of the room, whatever their sizes.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy_shot` | shot | The enemies' shot it is tried against. |

#### `meets_shots(self)`

Whether the projectile is tried against the other side's shots at all. A projectile of its own class that never meets them, as a bomb does not, says so here.

**Gives** boolean.

#### `meets_shots_when_spent(self)`

Whether, spent by an enemy's answer, it is still tried against the enemies' shots in the room's pass of that update. It is: the answer only marks it, and it lies where it is until its own next update takes it away, shooting down what of theirs stands in its square meanwhile. A class whose shot the answer does take away says when it is not.

**Gives** boolean.

#### `square_of(self, pixel, square)`

The square along one axis that holds a whole pixel, counted from the room's corner.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | The pixel, along that axis of the room. |
| `square` | whole number | The side of a square, in pixels. |

**Gives** whole number: the square's number, less than nothing for one left of or above the room.

#### `finish_shot_down(self, room)`

Ends a projectile that was shot down, once its end has played out: what it drops is rolled and left where it lies, and it is gone with nothing else left behind. Its drop is a thing of its own among what the room's enemies launch and leave: it takes a free place while the projectile still holds its own, and where the room has none free nothing is rolled and nothing is left. A roll of nothing takes that place all the same, for the pause of a spent drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room its drop is left in. |

#### `is_hit_by(self, side)`

Whether hits of a side can land on it now, as one that can be shot down is hit by the player's.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `delivers_hit_now(self)`

Whether the projectile delivers its hit at the moment. Its settings say whether it ever does; a projectile of its own class that is harmless for part of its life says when here.

**Gives** boolean.

#### `harms_now(self)`

Whether it harms what it meets now: shot down, it does, whatever its settings said of it.

**Gives** boolean.

#### `outlasts_touch(self)`

Whether it stays through every touch of its target from here on, whatever its settings say and though it was shot down: it harms the one it touches again each time that one can be harmed. A kind whose pictures say when it becomes so sets it, as a cued projectile does on its timeline's cue.

**Gives** boolean.

#### `meets_target_as(self)`

How it meets its target now: one that outlasts a touch stays; else, shot down, it ends on it, whatever its settings said of it.

**Gives** one of "ends", "passes_through", "passes_through_and_rehits", "stays_through_all".

#### `take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Takes a hit that landed on it, which shoots it down, is turned back by it or does nothing, as its settings say.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit landed on. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit.

#### `meet_enemy(self, enemy)`

Tries the player's shot against one enemy, where the shot stands. The enemy asks, through the room, in its own turn. An enemy that takes its turn with the room's objects is reached there as it is reached while the shot moves: by what of the shot meets terrain, for one that meets the room's things as it moves. One that stands as part of the room (is standing thing) is not reached here at all. Returns whether the enemy answered the shot at all, by ignoring it too.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy whose turn it is. |

**Gives** boolean: true where the enemy answered it.

#### `meet_targets_where_it_stands(self)`

Tries an enemy's shot against what it harms, where it stands. The room does this for each once all have moved and the room's objects have played.

#### `on_turned(self, player, across, down)`

Called when what its hit landed on turned it another way (i turns shots): -1, 0 or 1 across and down. A shot of the player's weapons is launched anew that way by them; a projectile of its own class that is no weapon's shot says here what becomes of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | The player whose shot it is. |
| `across` | whole number | -1 for left, 1 for right, 0 for neither. |
| `down` | whole number | -1 for up, 1 for down, 0 for neither. |

#### `on_met_target(self, room, target, result)`

Called for each target the projectile's hit landed on, with what the hit did.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `target` | something of the game's own, to keep and to give back | What the hit landed on. |
| `result` | one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched" | What the target made of it, ignoring it among the answers. |

#### `nearest_enemy(self, room)`

Where the nearest live enemy is, or null when there is none.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose enemies are looked through. |

**Gives** x: number or nil, y: number or nil: the place; none where no enemy is alive.

#### `on_moved_to_meet_terrain(self, room, across, distance)`

Called for a projectile that meets terrain where each move ends, once it has moved the whole of `distance` across or down and been tried against the terrain there, whether or not that ended it; not called for a move that something along its way cut short. A projectile of its own class that tries more of itself against the terrain than its settings say does so here (strike terrain at).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `distance` | number | How far it moved; less than nothing for left or up. |

#### `leads_into_terrain(self)`

Whether it meets terrain where each move ends, by what it leads with or by its middle, and not along the way.

**Gives** boolean.

#### `meet_terrain_at_middle(self, room)`

Tries the projectile's middle against the terrain where its move left it. Stopped, it ends there, inside what it met, and its hit lands on the terrain at that point. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain it is tried against. |

**Gives** boolean: true while it carries on.

#### `strike_terrain_at(self, room, point_x, point_y)`

Tries the point at `point` against the terrain as the middle of a projectile that meets terrain by its middle is tried: the terrain there takes the projectile's hit if it stops the projectile there, or if the projectile passes through terrain and hits it. Nothing else comes of it here: the projectile neither moves nor ends, and nothing is told. Returns whether the terrain stops it at that point. For a projectile whose own class tries a point besides its middle, which says what being stopped there does.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain, and what stands as part of it, take the hit. |
| `point_x` | number | The point, in the room; its whole pixel is what is tried. Across. |
| `point_y` | number | The point, in the room; its whole pixel is what is tried. Down. |

**Gives** boolean: true where the terrain stops it there.

#### `leading_strip(self, across, backward)`

The strip one pixel thick the projectile leads with, where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | boolean | Whether it goes across, and leads with a side; otherwise with its top or bottom. |
| `backward` | boolean | Whether it goes left, or up. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the strip, in the room's pixels.

#### `meet_terrain_with_side(self, room, across, backward, from_x, from_y)`

Tries the side the projectile leads with against the terrain, where its move from `from` left it: any tile the side lies in that stops a body stops it, and it rests against that tile on whole pixels, unless that would put it back behind where the move began. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain it is tried against. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `backward` | boolean | Whether it went left, or up. |
| `from_x` | number | Where the move began, which it is never put back behind. Across. |
| `from_y` | number | Where the move began, which it is never put back behind. Down. |

**Gives** boolean: true while it carries on.

#### `rest_against(self, stop, across, way, from_x, from_y)`

Puts the projectile where a tile that stopped its leading side leaves it: against that tile on whole pixels, its part of a pixel that way dropped, and no further back than where its move began.

| Given | Written as | What it is |
| --- | --- | --- |
| `stop` | something of the game's own, to keep and to give back | What stopped it, with how many pixels back its side then lies, where it says. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `way` | whole number | 1 for a move right or down, -1 for one left or up. |
| `from_x` | number | Where the move began. Across. |
| `from_y` | number | Where the move began. Down. |

#### `meet_terrain_at_launch(self, room)`

Tries a projectile that leads with its edge against the terrain where it was launched, before it has moved: across first, if it is launched across, then up or down if that did not stop it, each the way it will go. Where the game's rules say so (shot at launch tried going right and down), not yet moving it is tried as one going right and down is, whichever way it will go, but for one launched straight left, which is tried going left. Returns whether the terrain stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it was launched into. |

**Gives** boolean: true while it carries on.

#### `meet_terrain_with_edge(self, room, across, backward)`

Tries the edge the projectile leads with against the terrain, where it stands: its hit lands on every tile the edge reached, and the terrain stops it only if every one of them does. Returns whether it was stopped, and so has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room. |
| `across` | boolean | Whether it is going across, and leads with a side; otherwise with its top or bottom. |
| `backward` | boolean | Whether it is going left, or up. |

**Gives** boolean: true while it carries on.

#### `strike_with_edge(self, room, edge_left, edge_top, edge_width, edge_height, across, reached_left, reached_top, reached_width, reached_height)`

Lands the projectile's hit where its front edge, `edge`, met the terrain on a move across or not as `across` says: on the tiles of `reached`, the part of the edge the room's scan reached, where it strikes terrain (strikes terrain now), and on whatever stands as part of the room in their squares, as on the tiles there. For a projectile whose own class reads the blocks its edge reaches some other way, as a game's scan of the blocks may.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain, and what stands as part of it, take the hit. |
| `edge_left` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_top` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_width` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `edge_height` | whole number | The whole strip it leads with, one pixel thick, in the room. |
| `across` | boolean | Whether the move was across; otherwise down. |
| `reached_left` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_top` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_width` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |
| `reached_height` | whole number | The part of `edge` the scan reached; empty where it reached none, and nothing is hit. |

#### `strikes_terrain_now(self)`

Whether its hit lands on the terrain it meets now: it harms now, and its settings have it hit what it meets.

**Gives** boolean.

#### `terrain_stops(self, room)`

Whether the terrain stops the projectile where it stands, for one that meets it by its body or its middle: its body by anything solid in it and by the room's edge; its middle by what is solid at that point or a way out of the room there, and by nothing outside the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it stands in. |

**Gives** boolean: true where it is stopped.

#### `stops_within(self, room, area_left, area_top, area_width, area_height)`

Whether the terrain stops within `area` a projectile that does not meet it by its body: by what is solid there or a way out of the room there, and by nothing outside the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain and ways out may stop it. |
| `area_left` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_top` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_width` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |
| `area_height` | whole number | What of it is tried, in room pixels; one any part of which is outside the room is not stopped. |

**Gives** boolean: true where something there stops it.

#### `meets_standing_things_at_end(self)`

Whether it meets the things that stand as part of the room, a door's cap or a gate, as it meets terrain: where each move ends, by the squares its edge reached or the square its middle lies in, and not at the first pixel its body touches them. One that leads with its edge does, and one tried by its middle: launched from within such a thing it flies on if its first move ends clear of it, as from within a block. One that leads with its side meets them as it moves.

**Gives** boolean.

#### `stands_as_part_of_room(self, target)`

Whether `target` is a thing that stands as part of the room: one with a solid that stands as terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `target` | something of the game's own, to keep and to give back | Anything its hit may land on. |

**Gives** boolean: true for one that stands so.

#### `squares_of(self, room, area_left, area_top, area_width, area_height)`

The whole squares of the room's tiles that `area` lies in.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose terrain gives the size of a tile. |
| `area_left` | whole number | What is widened to whole tiles, in room pixels. |
| `area_top` | whole number | What is widened to whole tiles, in room pixels. |
| `area_width` | whole number | What is widened to whole tiles, in room pixels. |
| `area_height` | whole number | What is widened to whole tiles, in room pixels. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the squares, as one rectangle of the room's pixels.

#### `hit_standing_things(self, room, squares_left, squares_top, squares_width, squares_height)`

Lands the hit of a shot of the player's on the things standing as part of the room that lie in `squares`, each once, but for one that only refused it: a door's cap or a gate's switch is shot so. What such a thing answers does not end the shot; the squares it lies in do, as blocks do. A projectile whose own class reads the squares its edge reaches its own way lands its hit on what stands on them so too (strike with edge).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room they stand in. |
| `squares_left` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_top` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_width` | whole number | The whole tiles the shot reached, in room pixels. |
| `squares_height` | whole number | The whole tiles the shot reached, in room pixels. |

#### `terrain_area(self)`

What of the projectile meets terrain along its way: all it covers, or its middle point alone when its settings say so.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `stop_against(self, room, previous_x, previous_y, next_x, next_y, hits_terrain)`

Stops the projectile against terrain or something solid it has met in moving from `previous` to `next`: it bounces off, or it ends there. Always returns false: it travels no further this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain takes the hit. |
| `previous_x` | number | Where it stood before the step, which it is put back to. Across. |
| `previous_y` | number | Where it stood before the step, which it is put back to. Down. |
| `next_x` | number | Where the step took it, into what stopped it. Across. |
| `next_y` | number | Where the step took it, into what stopped it. Down. |
| `hits_terrain` | boolean | Whether its hit lands on the terrain it met. |

**Gives** boolean: true while it carries on, as one that bounces does.

#### `standing_solid_in(self, room, area_left, area_top, area_width, area_height)`

Whether a solid that stands as part of the room, as a door's cap does, lies in `area`. Such a thing is a wall to a shot as the room's blocks are; the launcher's own is none to its shot.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose solids are looked through. |
| `area_left` | whole number | Where one is looked for, in room pixels. |
| `area_top` | whole number | Where one is looked for, in room pixels. |
| `area_width` | whole number | Where one is looked for, in room pixels. |
| `area_height` | whole number | Where one is looked for, in room pixels. |

**Gives** boolean: true where there is one.

#### `on_met_terrain(self, room)`

Called as the projectile is stopped by terrain or a solid, before it ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `burst_against_terrain_at(self, room, at_x, at_y)`

Has the projectile burst against terrain at `at` while it goes on itself: the room shakes as its settings say terrain met shakes it, and what its ending leaves, its effect, its burst and its sound, is left there, counted with what it leaves as it ends (left on ending). For a projectile whose own class tries a point besides its middle (strike terrain at).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it bursts in. |
| `at_x` | number | The point that met the terrain. Across. |
| `at_y` | number | The point that met the terrain. Down. |

#### `feel_terrain(self, room)`

What meeting terrain does besides the hit, as its settings say: the room shakes as terrain shakes it, and the sound of meeting terrain is asked for. A projectile of its own class that strikes terrain at a point of its own (strike terrain at) feels it so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room that shakes, and whose session the sound is asked of. |

#### `code_file(self)`

The file of a mod's code whose functions take the place of its own, which its kind of shot names; empty for none.

**Gives** text.

#### `direction(self)`

The way it goes, as its data files are named for it ("{direction}"): the way it was launched, until its own class, moving it itself, gives it another.

**Gives** text.

#### `launch(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, at_x, at_y, velocity_x, velocity_y, settings, launcher?)`

Gives a projectile made from a scene, or by a class of its own, what of gives a plain one. Called once, before it is spawned into its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `at_x` | number | Its centre as it is launched. Across. |
| `at_y` | number | Its centre as it is launched. Down. |
| `velocity_x` | number | Its launch speed, which its direction is told by. Across. |
| `velocity_y` | number | Its launch speed, which its direction is told by. Down. |
| `settings` | something of the game's own, to keep and to give back | How it behaves. |
| `launcher` | something of the game's own, to keep and to give back; may be left out | Whatever launched it, which it never hits; null for nothing. |

#### `head(self, heading, speed)`

Sends a projectile just launched (launch) along any heading, not one of the eight ways alone. Its data files are named for the nearest of the eight, its picture is turned the rest of the way, and it meets the terrain as one launched that nearest way does. A motion that gains speed gains it along the heading, so its line stays straight.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | something of the game's own, to keep and to give back | The way it goes. |
| `speed` | number | How far it goes along that in an update. |

#### `set_way(self, velocity_x, velocity_y)`

Has it be named for, and meet the terrain as, one launched at `velocity`.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | A speed across and down, of which only the signs count. Across. |
| `velocity_y` | number | A speed across and down, of which only the signs count. Down. |

#### `launch_anew(self, velocity_x, velocity_y)`

Sends the projectile off anew at `velocity` from where it is: its hit travels that way, and it is of the size, in the picture or timeline and at the start of the weave that its settings give one launched that way. Whose it is, what it delivers and how it otherwise behaves stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `velocity_x` | number | Its new speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its new speed across and down, in pixels an update. Down. |

#### `weapons_own_damage(self)`

The damage its weapon gives a shot of its kind, for one launched with another (`Weapons.LaunchFrom`); null for one that has its weapon's own. Launched anew, by what turned it another way, it does this damage: a turned shot's damage is read from its weapon again.

**Gives** whole number or nil.

#### `position(self)`

Where it is, exactly.

**Gives** x: number, y: number.

#### `velocity(self)`

Its speed.

**Gives** x: number, y: number.

#### `be_sent_at(self, speed_x, speed_y)`

Sends the projectile on at a speed, as what launched it does once it is in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | The speed it goes on at. Across. |
| `speed_y` | number | The speed it goes on at. Down. |

#### `settings(self)`

How it behaves.

**Gives** something of the game's own, to keep and to give back.

#### `side(self)`

Whose it is.

**Gives** one of "player", "enemies", "neutral".

#### `launcher(self)`

Whatever launched it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `id(self)`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `takes_no_place(self)`

Whether it takes none of the room's count of places, as what launched it says (shots take places).

**Gives** boolean.

#### `room(self)`

The room it is in.

**Gives** room.

#### `area(self)`

The pixels it covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `has_ended(self)`

Whether it has ended.

**Gives** boolean.

#### `age(self)`

How many updates it has been in its room.

**Gives** whole number.

#### `ends_within(self, updates)`

Leaves it no more than `updates` updates still to last, as a game's rule that ends it sooner than its settings say does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most updates it may still last; one with fewer left keeps those. |

#### `updates_left(self)`

How many updates it has still to last, the one under way among them, however a game's rule has shortened it (ends within).

**Gives** whole number.

#### `enter_room(self, room)`

Takes its place in a room as it is launched into it: it shows its first picture and meets the terrain it was launched against.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `shown_middle(self)`

The middle of the picture it shows now, in the room, mirrored and turned as the picture is; its own place where it shows none: for a look drawn in its place.

**Gives** x: number, y: number.

#### `named(self, name)`

A picture's or timeline's name with its placeholders filled in: "{direction}" with the way the projectile was launched, and "{side}" with "left" or "right", the way across it is going now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The file's path as its settings write it; one with no placeholder comes back as it is. |

**Gives** text: the name, with nothing left to fill in.

#### `before_launched(self, room)`

Called as it is launched, just before on launched: where a base several kinds share does what all of them need done before any is told it is launched, as reading their values (valued projectile{ t values}).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is launched into. |

#### `on_launched(self, room)`

Called once as the projectile enters its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters. |

#### `take_turn(self)`

Plays one update: the projectile changes speed as its motion says, moves, and meets what is in its way. A size a step of its timeline gave it on this update is its own once it has moved.

#### `play_update(self)`

Plays the update itself: its timeline's step, its move and what it meets.

#### `play_on(self, room)`

Plays the update of one still in play: it ages, leaves its trail, moves and plays its timeline's step.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `step_timeline(self, room)`

Plays one update of its timeline: the step's cues, and the step's picture. A cue that turns it to another timeline leaves the rest of its step's cues behind, and the first update of the timeline it turns to is this one: it goes on from where it was sent at once. Returns false when a cue ended it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, handed on with each cue. |

**Gives** boolean: true while it is still in play after its cues.

#### `resize(self, cue)`

Takes the size a cue gives: "size:<width>:<height>" makes the projectile that many pixels wide and tall, as a shot that swells or spreads as its timeline plays is. On its first update the size is its own at once, as the size it is launched with; on any later one it is its own once that update's move is made ( size to come), since a shot of the player's plays its step before it moves, and the size its step gives is for the next move. Returns whether the cue was one.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | Any cue of its timeline's; one that begins "size:" and gives no usable size is an error. |

**Gives** boolean: true for a cue that gives a size.

#### `take_size(self, width, height)`

Makes the projectile so many pixels wide and tall from now on.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number | Its width, in pixels, half of it to either side of its middle. |
| `height` | whole number | Its height, in pixels, half of it above its middle and half below. |

#### `also_carry(self, kind)`

Has the projectile's hit carry `kind` too, beside the kinds it carries.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | something of the game's own, to keep and to give back | The kind of damage added, which what it meets from now on reacts to as well. |

#### `become_shot_of(self, type)`

Makes the projectile a shot of another type from now on, where it is and going as it goes: its hit's damage and kinds, its size and its timeline or picture become that type's. Its side, whoever launched it and how it otherwise behaves stay. A size its old timeline gave it on this update, still to be taken, is not taken: the new type's is its size from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | The type whose damage, kinds, size, pictures and trail it takes. |

#### `on_cue(self, room, cue)`

Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `takes_any_cue(self)`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's shot's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `is_shot_down(self)`

Whether it was shot down and is playing its end out where it is, or waits to go on its next update.

**Gives** boolean.

#### `is_spent(self)`

Whether an enemy's answer, or a shot of theirs, has spent it, so that it goes on its next update.

**Gives** boolean.

#### `ended_on_enemy(self)`

Whether an enemy's answer ended it. What it leaves then is not its own to be counted with it: whoever counts a projectile as out until what it left is gone too (left on ending) counts this one as gone at once.

**Gives** boolean.

#### `settle_spent(self, room)`

Takes a spent shot away as the answer that spent it has it go.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is taken out of, and in which it leaves its ending where the answer lets it. |

#### `end_on(self, room, target)`

Ends the projectile on the answer of `target`, which its hit landed on as it moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it ends in. |
| `target` | something of the game's own, to keep and to give back | What answered; only an enemy makes what is left not counted with the shot (ended on enemy). |

#### `turn_on_launcher(self, room)`

Turns a shot of a player's on that player: from the next update it meets them as it meets what it is fired at (meet own shots), and goes on meeting everything else as before. For what sends a shot back at whoever fired it, and for a shot of the player's that something else lets loose.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, by whose count of updates the next one is told. |

#### `meets_launcher_at(self, update)`

Whether it meets the player who launched it on the update numbered `update`.

| Given | Written as | What it is |
| --- | --- | --- |
| `update` | whole number | The update, by the session's count. |

**Gives** boolean: true where it does on that update.

#### `go_leaving_nothing(self)`

Has the shot gone on its next update with nothing of its own left behind, unless something has spent it already.

#### `spend(self, how)`

Spends the shot, unless something has spent it already.

| Given | Written as | What it is |
| --- | --- | --- |
| `how` | one of "ends", "leaving_nothing" | How it is to go on its next update. |

#### `meet_targets(self, room, area_left, area_top, area_width, area_height, lands_on?, spends)`

Delivers the projectile's hit to what lies in `area`, of the targets `lands_on` lets it be tried against, and does what each answer calls for. Returns whether it carries on travelling this update. Where `spends` is asked, as it is of the player's shot tried against one enemy in that enemy's turn, an answer that would end it only spends it (is spent).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room its hit is delivered in. |
| `area_left` | whole number | What of the projectile meets them, in room pixels. |
| `area_top` | whole number | What of the projectile meets them, in room pixels. |
| `area_width` | whole number | What of the projectile meets them, in room pixels. |
| `area_height` | whole number | What of the projectile meets them, in room pixels. |
| `lands_on` | something of the game's own, to keep and to give back; may be left out | Which targets are tried; null for every one. |
| `spends` | boolean | Whether an answer that would end it marks it to go on its next update instead. |

**Gives** carries_on: boolean, answered: boolean: whether it carries on travelling this update, and whether anything answered its hit, by ignoring it too.

#### `end(self, room)`

Ends the projectile where it is, leaving its ending effect, burst and sound if it has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is taken out of and its ending left in. |

#### `leave_ending(self, room, at_x, at_y)`

Leaves at `at` what the projectile's settings say its ending leaves: its effect, its burst, its sound and its rumble.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is left in. |
| `at_x` | number | Where the effect and the burst lie. Across. |
| `at_y` | number | Where the effect and the burst lie. Down. |

#### `go_on_into(self, room, next, first?)`

Puts `next` in the room as what this projectile goes on into, as its burst is. Where it is given the very place whose turn is under way, or holds no place at all, as the player's shots do not, the update that ends the one is the first the other plays, in the same turn, as if the place went on with it. Given another place, it plays in that place's turn: later in this update for a place whose turn is still to come, and from the next for one whose turn has passed, as the first free place may be. `first` is told of it once it is in the room and before it plays. Returns whether it was put in the room: with no place free it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is put in. |
| `next` | shot | What the projectile goes on into, launched and in no room yet. |
| `first` | something of the game's own, to keep and to give back; may be left out | What is told of it before it plays; null for nobody. |

**Gives** boolean: true where the room had a place for it.

#### `on_ended(self, room)`

Called as the projectile ends, after it has left what its settings say it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `leave(self, room)`

Takes the projectile out of the room with no ending.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
