# What the game offers mods' code

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

A place, a speed and a distance are numbers of the game's pixels, held to a 65536th; right and down are more. Times are in updates, sixty to a second.

| Thing | What it is |
| --- | --- |
| [enemy](#enemy) | What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes. |
| [pickup](#pickup) | A temporary drop lying in a room. It gives itself to the player when they touch it, and is gone when its time runs out; taken or run out, the place it held is held a pause longer (hold place of). It records nothing in progress; a permanent upgrade is an item, not a pickup. |
| [player](#player) | The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own. |
| [shot](#shot) | Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one. |
| [look](#look) | A mod's look shown in a room, with the HUD or with a message: its pens, at their depths among the room's pictures, and its code, where it has any, which is asked to `step` once for each update of the look clock, after the update has been played and never within it, and to `draw` once for each frame shown, however many updates the frame played. It sees the game, and cannot touch it: all it is given is a look's, its chance is its own, and its clock is the look clock. |
| [pass](#pass) | A pass of a look's: a picture of its own, so many cells across and down, that its shader draws anew from what it drew before, each frame in which play has moved on, as a surface's waves or a trail are worked out. It is two pictures taken in turn, the one drawn last read as `last` while the other is drawn; nothing of it is read back from the graphics card. Its shader is given what every look's is (inputs), `steps`, the updates of the look clock since it was last drawn, `pass_area`, the part of the room it lies over now (x, y, width, height), and `last_area`, the part it lay over as it was last drawn, so that what moves with the view is carried with it; and the pictures of the other passes of its look its data says it reads, as a pen's shader is. |
| [pen](#pen) | A pen of a look's: what it draws with at one depth among the room's pictures, in the room's pixels. It covers what its data says with its shader each frame, and draws what the look's code tells it to as the look draws, all of it again each time: rectangles, pictures, whole or cut and tinted, words, and characters of a font file; and it makes lights, which have no depth, each frame they are to shine. Its shader is given what every look's is (inputs) and what the look sets, and a drawing may carry values of its own to it, for that drawing alone (`carry`). |
| [look_picture](#look_picture) | A picture a look made of its own, from colours its code worked out on the computer (`self:make_picture`): a pen draws it as it draws any picture, and its shader reads it as it reads any picture it draws, a texel a pixel. It is written once, as it is made, and goes with the look. A look's shader may read it as data, so many numbers worked out once that it works from. |
| [seen_effect](#seen_effect) | An effect as a look sees it, as a dust cloud a look draws in place of: where its picture is, the picture itself, what colours it is drawn in and which step of its timeline it shows, and nothing to change. |
| [seen_enemy](#seen_enemy) | An enemy as a look sees it: where it is, what it is, how it shows and whether it can be shot, and nothing to change. |
| [seen_liquid](#seen_liquid) | A room's liquid as a look sees it: what it is and where it lies, and nothing to change. |
| [seen_map](#seen_map) | The map of the area the player is in as a look sees it: its cells as the game's own map has them, where the room lies on it and where the player is, and nothing to change. It is read of the map the game shows and of what the player has explored as it is asked, so it follows a world laid out anew; `map` gives that map. |
| [seen_message](#seen_message) | A message on a band, as a look of a message sees it: each thing asked of it is worked out as it is asked, and there is nothing to change. The game that shows its messages so says what its band holds. |
| [seen_object](#seen_object) | A thing a room places as a look sees it, as a vent a look draws in place of: where it is and what it is, and nothing to change. |
| [seen_pickup](#seen_pickup) | A drop lying in the room as a look sees it, as one a look draws in place of (`draw_pickup`): what of the room it takes up, the picture it shows now and where, whether that picture is its flash, and how long it has left, and nothing to change. |
| [seen_picture](#seen_picture) | A picture a thing of the game showed, as a look sees it: one of an enemy's as it died, fixed as it was then, since the thing is gone by the time a look is told, or one a thing shows as a look asks. A pen draws it as the game showed it (`pen:picture_seen`), and it says the colour of each of its pixels as shown (`pixels`), both worked out on the computer from the picture's file, its colours changed as the game changed them, and turned and mirrored as it was, never read from the graphics card. |
| [seen_player](#seen_player) | The player as a look sees them: where they are and how they move, and nothing to change. |
| [seen_position](#seen_position) | Where a thing stood as a look of it was made, as a look sees it, for a thing no other view is of: an effect, an enemy's remains or a pickup whose look in depth a look takes the place of. Where it stood, and nothing to change. |
| [seen_remains](#seen_remains) | What an enemy left where it died as a look sees it, as remains a look draws in place of (`draw_` and the name of its death's file): where they lie, where the middle of the picture they show is, and whether something of the game's shows the death another way, and nothing to change. |
| [seen_room](#seen_room) | The room a look is shown in, as the look sees it: it can be asked what is so and changed in nothing. It is the same one each time it is asked for. |
| [seen_shot](#seen_shot) | A shot as a look sees it, as a beam's shot a look loads in place of the game's look of, or a shot a look draws in place of: where it is, where its picture is, the picture itself, and which of its timelines it plays and which step of that it shows, and nothing to change. |
| [job](#job) | Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (i job worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does. |
| [random](#random) | Chance drawn from a seed: the same seed draws the same numbers, in the same order. |
| [scripted_enemy](#scripted_enemy) | An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name. |
| [scripted_object](#scripted_object) | A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is. |
| [state](#state) | A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again. |
| [seen_countdown](#seen_countdown) | A countdown over play as a look of the HUD sees it that draws in its place: what is left of it, and nothing to change. |
| [seen_drips](#seen_drips) | The game's water dripping from a ceiling as a look that takes its place sees it: where its drips hang, as the game drips from them, and nothing to change. |
| [seen_fog](#seen_fog) | The game's fog through a room, or its low haze over the room's floors, as a look that takes its place sees it: whether it is a low haze, how it drifts, as its data file has it, and where the ground lies beneath each tile, as the game works that out for a low haze; and nothing to change. |
| [seen_rain](#seen_rain) | The game's rain as a look that takes its place sees it: whether it falls now, by its own conditions, as the game's rain would fall there, and nothing to change. |
| [creature](#creature) | A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain. |
| [seen_steam_vent](#seen_steam_vent) | A steam vent as a look that draws in its place sees it: where it is, what it is, whether it jets now and which way, as the vent knows it (steam vent), and nothing to change. |
| [room](#room) | One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour. |
| [object](#object) | A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods. |
| [sequence](#sequence) | A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names. |
| [seen_crumble_dust](#seen_crumble_dust) | The dust falling from one of the pictures of an enemy crumbling to dust (dust crumble), as the look that takes its place sees it: the piece it falls from, and nothing to change. |
| [worker](#worker) | What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked. |
| [mode](#mode) | A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code. |
| [page](#page) | A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again. |
| [seen_glass_tube](#seen_glass_tube) | Maridia's glass tube as a look that draws in its place sees it: the pictures its shards show now, as the tube shows them, and nothing to change. |
| [samus](#samus) | What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count. |
| [control_rule](#control_rule) | A rule of the controls that is a mod's code, laid over whichever scheme the player uses: it says which presses, as Samus then is, ask for a thing, and gives the intent of it. What you keep in `self` is there on the next update. |
| [scheme](#scheme) | A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update. |
| [seen_energy](#seen_energy) | Her energy as a look of the HUD sees it that draws its tanks in the game's place: the tanks the game would have drawn, the two figures it draws, and nothing to change. |
| [seen_power_bomb](#seen_power_bomb) | A power bomb as a look sees it, as the look that draws its blast in the game's place does (`draw_power_bomb_blast`): where it lies, its fuse, its blast's step and the oval, colour and reach of each step of the blast it plays, and nothing to change. |
| [seen_shinespark](#seen_shinespark) | Samus's shinespark as a look sees it, as the look that shows it in the game's place does (`draw_shinespark`): whether it winds up, flies or has crashed, the way it flies, where she is and the picture she shows; and nothing to change. |

## enemy

What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.

### enemy: what you can call

#### `self:energy()`

The energy it has left.

**Gives** whole number.

#### `self:most_energy()`

The energy it began with.

**Gives** whole number.

#### `self:player_position()`

Where the player is.

**Gives** x: number, y: number.

#### `self:turn_round()`

Turns it to face the other way.

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:walk(distance)`

Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:is_on_ground()`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `self:set_shown(shown)`

Shows or hides it, as one that blinks is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `self:restore_energy(amount)`

Gives it `amount` of its energy back, up to what it began with.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | whole number | How much energy, a whole number from 0 up. |

#### `self:leave_effect(file, at_x, at_y)`

Leaves an effect, the timeline `file`, at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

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

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:status()`

The status it is in, by name; empty for none.

**Gives** text.

#### `self:status_updates_left()`

How many more updates the enemy's status lasts; none when it is in no status.

**Gives** whole number.

#### `self:is_dead()`

Whether it has been destroyed.

**Gives** boolean.

#### `self:updates()`

How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.

**Gives** whole number.

#### `self:playing()`

The name of the timeline it is showing; empty for none.

**Gives** text.

#### `self:animation_is_over()`

Whether the timeline it is showing, one that does not loop, has played through.

**Gives** boolean.

#### `self:toward_player()`

The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.

**Gives** one of "left", "right".

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `self:fire(shot, at_x, at_y, velocity_x, velocity_y, keeps_part_pixel?)`

Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, which keeps a shot's path the same wherever the enemy stands within its pixel; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, for a kind that asks it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `velocity_x` | number | Its speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its speed across and down, in pixels an update. Down. |
| `keeps_part_pixel` | boolean; may be left out | Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given. |

**Gives** shot: the shot launched. One the room had no place for is in no room: it has ended.

#### `self:sound(sound, priority?)`

Asks for a sound, with a priority for a name that does not say its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `priority` | one of "when_idle", "low", "normal", "high", "essential"; may be left out | How readily it gives way where many of the game's own sounds wait; normal when not given. |

#### `self:flash_for(updates)`

Makes the enemy flash for `updates` updates, as a hit that hurt it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:be_unhittable_for(updates)`

Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:die()`

Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.

#### `self:begin_status(status, updates)`

Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name, as "frozen". |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:shake_for(shows)`

Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows` | whole number | For how many updates, sixty to a second. |

#### `self:strike_player(damage)`

Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

## pickup

A temporary drop lying in a room. It gives itself to the player when they touch it, and is gone when its time runs out; taken or run out, the place it held is held a pause longer (hold place of). It records nothing in progress; a permanent upgrade is an item, not a pickup.

### pickup: what you can call

#### `self:position()`

Where its middle is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where its middle is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its middle is, exactly. Across. |
| `y` | number | Where its middle is, exactly. Down. |

## player

The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.

### player: what you can call

#### `self:can(ability)`

Whether the equipment the player has on lets them do `ability`.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name, as "high_jump". |

**Gives** boolean: whether they can.

#### `self:owns(equipment)`

Whether the player owns `equipment`.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

**Gives** boolean: whether they own it, switched on or not.

#### `self:grant(equipment)`

Gives the player `equipment`, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

#### `self:amount(what)`

How much of `what` the player has: "energy", "rockets" and the others their data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: how much of it they have now.

#### `self:capacity(what)`

The most of `what` the player can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: the most of it they can hold.

#### `self:add(what, quantity)`

Gives the player `quantity` of `what`, up to the most they can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is given. |

#### `self:expand(what, by)`

Makes the most of `what` the player can hold `by` more, and gives them as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `by` | whole number | How many more can be held, and are given. |

#### `self:spend(what, quantity)`

Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is taken. |

**Gives** boolean: whether they had it, and it was taken.

#### `self:holds(action)`

Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it is held on this update.

#### `self:pressed(action)`

Whether the player began to hold `action` on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `self:speed()`

The player's speed across and down, an update.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the player's speed across and down, an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The player's speed across and down, an update. Across. |
| `y` | number | The player's speed across and down, an update. Down. |

#### `self:move_across(distance)`

Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:move_down(distance)`

Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:is_in_control()`

Whether the player is in control of themselves, one thrown up by their own bomb among them: not while a hit throws them, they are dying, or a move of theirs runs its course whatever they press. Held by something, whether they were as it took hold; a hit's throw is stopped by the hold, and does not count.

**Gives** boolean.

#### `self:enter_state(file)`

Puts the player in the state that is the code `file`, a path in the mod, until it finishes.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The file of code, by its path in the mod, as "code/lifted.luau". |

#### `self:position()`

Where the player is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where the player is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the player is, exactly. Across. |
| `y` | number | Where the player is, exactly. Down. |

#### `self:rise(speed)`

Starts the player rising at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed upward, in pixels an update. |

#### `self:facing()`

The way the player faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way the player faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way the player faces. |

#### `self:form()`

The form the player's body is in, by name.

**Gives** text.

#### `self:room()`

The room the player is in.

**Gives** room.

#### `self:is_dying()`

Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.

**Gives** boolean.

#### `self:is_invincible()`

Whether the player cannot be hurt just now, having just been hurt.

**Gives** boolean.

#### `self:is_on_ground()`

Whether the player stands on terrain or a solid.

**Gives** boolean.

#### `self:be_invincible_for(updates)`

Makes the player unable to be hurt for `updates` updates, as after a hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:come_to_rest()`

Brings the player's own speed across to rest and makes them steered. A dash is left as it is.

## shot

Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.

### shot: what you can call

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

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:has_ended()`

Whether it has ended.

**Gives** boolean.

#### `self:age()`

How many updates it has been in its room.

**Gives** whole number.

#### `self:play_timeline(file)`

Starts the projectile on another timeline, by its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |

### shot: what your code may give

#### `on_launched(self, room)`

Called once as the projectile enters its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters. |

#### `on_cue(self, room, cue)`

Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `before_travel(self, room)`

Called each update before the projectile changes speed and travels. A projectile of its own class acts here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `moves_itself(self)`

Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.

**Gives** boolean.

#### `on_met_terrain(self, room)`

Called as the projectile is stopped by terrain or a solid, before it ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `on_ended(self, room)`

Called as the projectile ends, after it has left what its settings say it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

## look

A mod's look shown in a room, with the HUD or with a message: its pens, at their depths among the room's pictures, and its code, where it has any, which is asked to `step` once for each update of the look clock, after the update has been played and never within it, and to `draw` once for each frame shown, however many updates the frame played. It sees the game, and cannot touch it: all it is given is a look's, its chance is its own, and its clock is the look clock.

### look: what you can call

#### `self:draw_base()`

Within a function `draw_<name>` or `load_<name>`, has the next one down do its part: a lower mod's look of the same function, or the game's own, and under them all the thing's own picture, or the game's own thing only looked at made in its place.

#### `self:base_draws()`

Within a function `draw_<name>`, whether `draw_base` would have a look beneath draw the thing in the game's place, a lower mod's look of the same function or the game's own, rather than the thing draw its own picture; nothing is drawn in asking.

**Gives** boolean: whether a look beneath draws it.

#### `self:pass(name)`

The look's pass of the name its data gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pass's name in the look's data. |

**Gives** pass: the pass.

#### `self:throw(kind, x, y, speed_x?, speed_y?, own?)`

Throws a bit of one of the look's kinds of bit, `bits/<kind>.json` in its folder, which the engine moves from then on.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | text | The kind, by its file's name in the look's `bits` folder, without ".json". |
| `x` | number | How far across the room it is thrown from. |
| `y` | number | How far down the room it is thrown from. |
| `speed_x` | number; may be left out | How fast it moves across, in pixels an update; right is more. |
| `speed_y` | number; may be left out | How fast it moves down, in pixels an update; down is more. |
| `own` | table, a Throw; may be left out | What this bit has of its own in place of its kind's: its colours, size, life, wait and sway, and a tag to take it back by; nil for all as its kind has them. |

#### `self:take_back(tag)`

Takes back every bit the look threw with a tag that has been thrown and is not gone, of whatever kind, resting or flying: they are gone from the engine's bits from now, for the look to draw on as something else.

| Given | Written as | What it is |
| --- | --- | --- |
| `tag` | text | The tag they were thrown with (`throw`'s `tag`). |

**Gives** table, a list of table, a BitTaken: where each lay and its colour, kind by kind in the order each kind was first thrown, and each kind's in the order they were thrown; none where none is left.

#### `self:make_picture(width, height, pixels)`

Makes a picture of the look's own from colours its code worked out, which its pens draw (`pen:picture_made`) and their shaders read as any picture they draw, a texel a pixel: so many numbers a shader works from, put once into its channels. It is written once, now, and goes with the look.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number | How many pixels across it is. |
| `height` | whole number | How many pixels down it is. |
| `pixels` | table, a list of table, a Colour | The colour of each of its pixels, row by row from its top, each wholly drawn; each channel is held as one of a picture's 256 steps. |

**Gives** look_picture: the picture.

#### `self:play_sound(sound, gain?)`

Has a sound heard from its start, in place of any the look played before it that still sounds, at the volume the player set for sounds: on a channel of the look's own, apart from every sound the game asks for. Nothing of play waits on it or is changed by it, and it stays on while play is held to the game's own. What still sounds of it stops as the look goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, one of the game's or of the mod's own, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `gain` | number; may be left out | How many times as loud as it is it is heard. |

#### `self:pen(name)`

The look's pen of the name its data gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pen's name in the look's data. |

**Gives** pen: the pen.

#### `self:room()`

The room it is shown in.

**Gives** seen_room.

#### `self:hud()`

What the HUD shows, for a look of the HUD.

**Gives** table, a Hud.

#### `self:message()`

The message it is shown with, for a look of a message.

**Gives** seen_message.

#### `self:redraw()`

For a look of a message, has the message's words drawn again once this update's `step` is over: they are drawn anew only as this asks, and as the answer chosen moves.

#### `self:reaches(line, right)`

For a look of a message, within `draw_message_words`, says how far across what it draws of one of the message's lines reaches, where that is past the line's own end: the band, which shows each line no further than it reaches, shows it so far, as it is typed and after, and is dark under it. It holds until the words are drawn again. How long the line takes to be typed is as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `line` | whole number | The line, by its place among the message's lines, the first being 1. |
| `right` | number | How far across the standard screen it reaches, as the line's own place is told. |

#### `self:play_music(music, gain?)`

Has a piece of music heard once from its start, over play's own, which goes on much quieter and comes back as the piece ends, at the volume the player set for music. One is heard at a time: it is in place of any a look played before it. Nothing of play waits on it or is changed by it, and TAS SYNC leaves it on. It stops as the look goes, and where play's music changes, as for a boss or an item's fanfare.

| Given | Written as | What it is |
| --- | --- | --- |
| `music` | text | The piece, [one of the game's](names.md#music) or of the mod's own, by its name: its file is `music/`, the name, and `.ogg`, or [`.notes.json`](world.md#musicnotesdata) for one written as its notes, or a player's own track of it. |
| `gain` | number; may be left out | How many times as loud as it is it is heard. |

#### `self:words(name)`

Some of the game's words, or of the mod's own from its `languages` folder, in the player's language.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words, by their name. |

**Gives** text: the words.

#### `self:width_of(text, lettering)`

How wide words are in one of the game's letterings, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words, as they are to be written. |
| `lettering` | text | The lettering, by its data file, as `pen:words` takes it. |

**Gives** whole number: their width.

#### `self:time()`

The look clock, in seconds: what the shaders are given as `game_time`. It holds while play is held.

**Gives** number.

#### `self:updates()`

The look clock, in the updates of play counted since the game began, which never comes round to nought.

**Gives** whole number.

#### `self:random()`

A number of the look's own chance, which is never play's, from 0 to just under 1.

**Gives** number: the number.

#### `self:random_below(bound)`

A whole number of the look's own chance, which is never play's, from 0 to just under `bound`.

| Given | Written as | What it is |
| --- | --- | --- |
| `bound` | whole number | One more than the most it may be. |

**Gives** whole number: the number.

#### `self:shows(condition)`

Whether the display is as one of [the display's conditions](names.md#display-conditions) says.

| Given | Written as | What it is |
| --- | --- | --- |
| `condition` | text | The condition, by its name. |

**Gives** boolean: whether it holds.

### look: what your code may give

#### `on_cue(self, cue, x, y, thing?)`

A cue the game, or a mod's code that plays, has shown (shows), told after the update it was shown in.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue's name. |
| `x` | number | How far across the room it was shown. |
| `y` | number | How far down the room it was shown. |
| `thing` | table, a Thing; may be left out | The thing it was shown of, as it was then; nil for a cue shown of nothing. |

#### `on_player_landed(self, x, y, landing)`

The player came down onto the ground, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room their feet are. |
| `y` | number | How far down the room their feet are. |
| `landing` | table, a Landing | How fast they came down. |

#### `on_player_wall_jumped(self, x, y, jump)`

The player jumped off a wall, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the side of their body against the wall is. |
| `y` | number | How far down the room their feet are. |
| `jump` | table, a WallJump | Their body as they jumped. |

#### `on_player_entered_liquid(self, x, y, liquid)`

The player's feet went into the room's liquid, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room they crossed its surface. |
| `y` | number | How far down the room its surface is. |
| `liquid` | table, a LiquidCrossing | The liquid's kind. |

#### `on_player_left_liquid(self, x, y, liquid)`

The player's feet came out of the room's liquid, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room they crossed its surface. |
| `y` | number | How far down the room its surface is. |
| `liquid` | table, a LiquidCrossing | The liquid's kind. |

#### `on_player_burned(self, x, y, burn)`

The room hurt the player by its heat or its liquid, told after each update it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of their body is. |
| `y` | number | How far down the room the middle of their body is. |
| `burn` | table, a Burn | What of the room hurt them. |

#### `on_block_broke(self, x, y, breaking)`

A block of the room's terrain broke, told after the update it broke in, once for each of its tiles.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of the tile is. |
| `y` | number | How far down the room the middle of the tile is. |
| `breaking` | table, a Breaking | The picture the tile stood in and its colours, and the kinds of the hit that broke it. |

#### `on_enemy_died(self, x, y, death)`

An enemy died, told after the update it died in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room it stood. |
| `y` | number | How far down the room it stood. |
| `death` | table, a Death | Its body, its definition and the death its remains play. |

#### `on_enemy_frozen(self, x, y, enemy)`

An enemy was frozen, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room it stands. |
| `y` | number | How far down the room it stands. |
| `enemy` | table, a Thing | Its body and colours as it was frozen. |

#### `on_enemy_thawed(self, x, y, enemy)`

An enemy thawed and lives on, told after the update it happened in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room it stands. |
| `y` | number | How far down the room it stands. |
| `enemy` | table, a Thing | Its body and colours as it thawed. |

#### `on_item_taken(self, x, y, item)`

An item the player took has left the room, its message closed, told after the update it left in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of it lay. |
| `y` | number | How far down the room the middle of it lay. |
| `item` | table, a Thing | What of the room it took up, and its colours, as it lay. |

#### `on_drop_made(self, x, y, made)`

A drop was left in the room, told after the update it was left in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of what it takes up is. |
| `y` | number | How far down the room the middle of what it takes up is. |
| `made` | table, a DropMade | The drop, and the enemy it came from. |

#### `on_drop_taken(self, x, y, drop)`

The player took a drop, told after the update they took it in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of it lay. |
| `y` | number | How far down the room the middle of it lay. |
| `drop` | table, a Thing | What of the room it took up, and its colours, as it lay. |

#### `on_drop_ran_out(self, x, y, drop)`

A drop's time ran out, untaken, told after the update it ran out in.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the middle of it lay. |
| `y` | number | How far down the room the middle of it lay. |
| `drop` | table, a Thing | What of the room it took up, and its colours, as it lay. |

#### `step(self)`

One update of the look clock has been played: what moves, moves. Called once for each, after the update. For a look of a message, one update of the message has passed, from the band's first showing until it is gone, the look clock standing while play is held under it.

#### `draw(self)`

A frame is about to be shown: what the look's pens draw is drawn, once for the frame. Each pen has begun again by now, holding nothing but what it covers. For a look of a message, its words are about to be drawn, which is not each frame.

#### `draw_page(self, page)`

For a look of the HUD, a frame is about to be shown of a page of words the game shows in the style of the HUD, and it draws it, on pens of its own for the page; the HUD's `step` and `draw` are not called for it. Left out, the game shows its pages as with its own styles.

| Given | Written as | What it is |
| --- | --- | --- |
| `page` | table, a HudPage | The page, as it is now. |

## pass

A pass of a look's: a picture of its own, so many cells across and down, that its shader draws anew from what it drew before, each frame in which play has moved on, as a surface's waves or a trail are worked out. It is two pictures taken in turn, the one drawn last read as `last` while the other is drawn; nothing of it is read back from the graphics card. Its shader is given what every look's is (inputs), `steps`, the updates of the look clock since it was last drawn, `pass_area`, the part of the room it lies over now (x, y, width, height), and `last_area`, the part it lay over as it was last drawn, so that what moves with the view is carried with it; and the pictures of the other passes of its look its data says it reads, as a pen's shader is.

### pass: what you can call

#### `self:resting()`

Whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`).

**Gives** boolean.

#### `self:set_resting(resting)`

Sets it: whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`).

| Given | Written as | What it is |
| --- | --- | --- |
| `resting` | boolean | Whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`). |

#### `self:set(name, first, second?, third?, fourth?)`

Gives the pass's shader a value, until it is given another.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of the shader's uniform. |
| `first` | number | The value, or its first number. |
| `second` | number; may be left out | Its second number, for a `vec2`, `vec3` or `vec4`. |
| `third` | number; may be left out | Its third number, for a `vec3` or `vec4`. |
| `fourth` | number; may be left out | Its fourth number, for a `vec4`. |

#### `self:set_picture(name, picture)`

Gives the pass's shader a picture the look made of its own (`self:make_picture`) to read, until it is given another: so many numbers worked out once on the computer that it works from, read a texel a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of the shader's `sampler2D` uniform. |
| `picture` | look_picture | The picture, as the look made it. |

## pen

A pen of a look's: what it draws with at one depth among the room's pictures, in the room's pixels. It covers what its data says with its shader each frame, and draws what the look's code tells it to as the look draws, all of it again each time: rectangles, pictures, whole or cut and tinted, words, and characters of a font file; and it makes lights, which have no depth, each frame they are to shine. Its shader is given what every look's is (inputs) and what the look sets, and a drawing may carry values of its own to it, for that drawing alone (`carry`).

### pen: what you can call

#### `self:rect(x, y, width, height, red?, green?, blue?, alpha?)`

Draws a rectangle in one colour, this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room its left edge is. |
| `y` | number | How far down the room its top edge is. |
| `width` | number | How wide it is. |
| `height` | number | How high it is. |
| `red` | number; may be left out | Its red, from 0 to 1. |
| `green` | number; may be left out | Its green, from 0 to 1. |
| `blue` | number; may be left out | Its blue, from 0 to 1. |
| `alpha` | number; may be left out | How much of it is drawn over what lies beneath, from 0 to 1. |

#### `self:picture(path, x, y)`

Draws a picture whole, in the tint set (`tint`), this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The picture, by its path: one of the game's, or of the mod's. |
| `x` | number | How far across the room its left edge is. |
| `y` | number | How far down the room its top edge is. |

#### `self:picture_part(path, x, y, from_x, from_y, width, height)`

Draws a part of a picture, in the tint set (`tint`), this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The picture, by its path: one of the game's, or of the mod's. |
| `x` | number | How far across the room the part's left edge is drawn. |
| `y` | number | How far down the room its top edge is drawn. |
| `from_x` | number | How far across the picture the part begins. |
| `from_y` | number | How far down the picture it begins. |
| `width` | number | How wide it is. |
| `height` | number | How high it is. |

#### `self:picture_seen(picture)`

Draws a picture a thing of the game showed where it was drawn, as the game showed it: its colours changed as the game changed them and mirrored as it was, in the tint set (`tint`), this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | seen_picture | The picture, as a look is handed it, as one of an enemy's as it died. |

#### `self:picture_seen_part(picture, from_x, from_y, width, height)`

Draws a part of a picture a thing of the game showed where that part was drawn, as the game showed it (`picture_seen`), in the tint set (`tint`), this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | seen_picture | The picture, as a look is handed it. |
| `from_x` | number | How far across the picture, as it was drawn, the part begins. |
| `from_y` | number | How far down it the part begins. |
| `width` | number | How wide the part is. |
| `height` | number | How high it is. |

#### `self:picture_made(picture, x, y)`

Draws a picture the look made of its own (`self:make_picture`) whole, in the tint set (`tint`), this frame: its shader reads it as it reads any picture it draws, a texel a pixel, and may stretch it over as much of the room as it needs.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | look_picture | The picture, as the look made it. |
| `x` | number | How far across the room its left edge is. |
| `y` | number | How far down the room its top edge is. |

#### `self:words(text, x, y, lettering?)`

Draws words in the game's font, or another of its letterings, in the tint set (`tint`), this frame.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words, as they are to be written. |
| `x` | number | How far across the room they begin. |
| `y` | number | How far down the room their top lies. |
| `lettering` | text; may be left out | The lettering they are written in, by its data file, as `messages/lettering/text_font.json`; nil for the game's font. |

#### `self:glyph(character, font, x, y, size, scale?)`

Draws one character in a font file, in the tint set (`tint`), this frame, so that a line can be written in part in a lettering of the mod's own, letter by letter. It is drawn with hard edges, so a font drawn on a grid of pixels stays on it at the size that makes a pixel of the grid one.

| Given | Written as | What it is |
| --- | --- | --- |
| `character` | text | The character. |
| `font` | text | The font, by its path: a TrueType or OpenType file of the mod's, a `.ttf` or an `.otf`. |
| `x` | number | How far across it begins. |
| `y` | number | How far down the line it stands on lies. |
| `size` | whole number | The size the font is drawn at. |
| `scale` | number; may be left out | How many times as large what is drawn at that size is then shown. |

**Gives** boolean: whether the font has the character: where it has not, nothing is drawn.

#### `self:glyph_width(character, font, size)`

How wide one character of a font file stands, drawn at a size (`glyph`): how far on the font has the next begin, so that a line can be laid as the font lays it, a space among it.

| Given | Written as | What it is |
| --- | --- | --- |
| `character` | text | The character. |
| `font` | text | The font, by its path, as `glyph` takes it. |
| `size` | whole number | The size the font is drawn at. |

**Gives** number or nil: its width; nil where the font has not the character.

#### `self:light(x, y, reach, strength, red?, green?, blue?, options?)`

Has a light shine this frame, lighting the room as the game's own lamps do, at the share every light is given and only while LIGHTING is on; it has no depth among the room's pictures. With SOFT FLASHES on it moves by a fifth of its strongest an update, the first light asked for in a frame being the first of the frame before, and one no longer asked for fades out.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room its middle is. |
| `y` | number | How far down the room its middle is. |
| `reach` | number | How far it reaches from its middle, in pixels: across, for a flat oval. |
| `strength` | number | How strong it is, as the game's own lights are: the player's body glowing is 1.5, a lamp over lava 0.62. |
| `red` | number; may be left out | Its red, from 0 to 1. |
| `green` | number; may be left out | Its green, from 0 to 1. |
| `blue` | number; may be left out | Its blue, from 0 to 1. |
| `options` | table, a LightOptions; may be left out | Whether it is a flat oval, how far it reaches down, whether the room casts shadows in it and whether it shows in the room's air; nil for a round light with none of these. |

#### `self:tint(red, green, blue, alpha?)`

Sets the tint pictures and words are drawn in from here on this frame; white, which leaves them as they are, as each frame begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `red` | number | How much of their red is drawn, from 0 to 1. |
| `green` | number | How much of their green, from 0 to 1. |
| `blue` | number | How much of their blue, from 0 to 1. |
| `alpha` | number; may be left out | How much of them is drawn over what lies beneath, from 0 to 1. |

#### `self:carry(name, first, second?, third?, fourth?)`

Gives the next thing drawn with the pen a value of its own for its shader, for that drawing alone: the shader's `instance uniform` of the name. Each value given before the next drawing is carried by it; a drawing given none is drawn with every instance uniform as the shader sets it.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of the shader's instance uniform. |
| `first` | number | The value, or its first number. |
| `second` | number; may be left out | Its second number, for a `vec2`, `vec3` or `vec4`. |
| `third` | number; may be left out | Its third number, for a `vec3` or `vec4`. |
| `fourth` | number; may be left out | Its fourth number, for a `vec4`. |

#### `self:set(name, first, second?, third?, fourth?)`

Gives the pen's shader a value, until it is given another.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of the shader's uniform. |
| `first` | number | The value, or its first number. |
| `second` | number; may be left out | Its second number, for a `vec2`, `vec3` or `vec4`. |
| `third` | number; may be left out | Its third number, for a `vec3` or `vec4`. |
| `fourth` | number; may be left out | Its fourth number, for a `vec4`. |

#### `self:value(name)`

A number the pen's shader has now: as the look's data gives it, what an option of the mod's lays over that among it, until it is given another (`set`). So an option that gives a pen a value says it to the look's code too.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of the shader's uniform. |

**Gives** number: the number.

#### `self:shown()`

Whether it is shown: what it draws is not while it is not.

**Gives** boolean.

#### `self:set_shown(shown)`

Sets it: whether it is shown: what it draws is not while it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | Whether it is shown: what it draws is not while it is not. |

## look_picture

A picture a look made of its own, from colours its code worked out on the computer (`self:make_picture`): a pen draws it as it draws any picture, and its shader reads it as it reads any picture it draws, a texel a pixel. It is written once, as it is made, and goes with the look. A look's shader may read it as data, so many numbers worked out once that it works from.

## seen_effect

An effect as a look sees it, as a dust cloud a look draws in place of: where its picture is, the picture itself, what colours it is drawn in and which step of its timeline it shows, and nothing to change.

### seen_effect: what you can call

#### `self:middle()`

Where the middle of the picture the effect shows now is in the room, mirrored as the picture is.

**Gives** x: number, y: number.

#### `self:colours()`

The colours of the picture the effect shows now, the most used first; none where it shows none.

**Gives** table, a list of table, a Colour.

#### `self:picture_seen()`

The picture the effect shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.

**Gives** seen_picture or nil.

#### `self:step()`

Which step of its timeline the effect shows now, counted from nought, as its data file lists them.

**Gives** whole number.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_enemy

An enemy as a look sees it: where it is, what it is, how it shows and whether it can be shot, and nothing to change.

### seen_enemy: what you can call

#### `self:position()`

Where the enemy is in the room.

**Gives** x: number, y: number.

#### `self:body()`

The rectangle of the enemy's own body in the room; nil for one with none.

**Gives** table, a Rect or nil.

#### `self:definition()`

The enemy's definition, by its file's path, as `enemies/crawler.json`.

**Gives** text.

#### `self:boss()`

The boss it is, by the name its definition's file has, as `giant`, while the room's fight with it goes on and it has risen to it: one that sits or lies as the fight starts once it is on its feet, any other from the fight's start. Nil for any other enemy, and for a boss before that and once it is beaten.

**Gives** text or nil.

#### `self:pictures()`

The pictures it shows now, in the order it draws them, wherever they lie in the room; none while it shows none.

**Gives** table, a list of seen_picture.

#### `self:hittable()`

Whether a shot of the player's can hit it now, on a part of it the display shows. Nil while it has no part to be hit or to touch with at all, as a boss still fading in may.

**Gives** boolean or nil.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_liquid

A room's liquid as a look sees it: what it is and where it lies, and nothing to change.

### seen_liquid: what you can call

#### `self:name()`

Its name in the room, as "Liquid2".

**Gives** text.

#### `self:kind()`

Its kind, by its file's path, as `liquids/water.json`.

**Gives** text.

#### `self:surface()`

How far down the room its surface lies, moving with its tide.

**Gives** number.

#### `self:level()`

How far down the room its surface rests, its tide left out: what a rise or fall moves.

**Gives** number.

#### `self:lies_below_room()`

Whether it lies below the room, out of sight.

**Gives** boolean.

#### `self:colours()`

The colours of the first picture of its body, the most used first; none for a liquid with no body.

**Gives** table, a list of table, a Colour.

#### `self:average_colour()`

The colour the first picture of its body is drawn in on average, each pixel counted by how much of it is drawn; none for a liquid with no body, or whose picture has nothing drawn.

**Gives** table, a Colour or nil.

#### `self:splashing()`

How it is thrown up, for the shader part of its splashes (`look:liquid_splash`); nil where the game has no look of its own for it.

**Gives** table, a LiquidSplashing or nil.

#### `self:splashes()`

The last splashes thrown up of it by the player and the enemies: sixteen, each in the place the shader part of the splashes takes it (`look:liquid_splash`, the first as `splash0` and `crossing0`), the first four plunges and the rest spray. None where the game has no look of its own for it. None are thrown with the 3D effects off or with REDUCED MOTION, and the player throws none while the liquid is held back from them, as behind glass.

**Gives** table, a list of table, a LiquidSplash.

#### `self:splashes_until()`

When the last of its splashes is over, by the look clock in seconds, for that shader part (`rings_until`); -1 where none has been thrown.

**Gives** number.

#### `self:drops()`

What its splashes threw up that has yet to land back on it, or has landed within the last four updates.

**Gives** table, a list of table, a LiquidDrop.

#### `self:bodies()`

The bodies at it, the player's first and then the enemies' near its surface: where each lies in it now, and lay as the frame before was drawn. One that was not there then is not among them until the next frame, and the player is not while the liquid is held back from them, as behind glass.

**Gives** table, a list of table, a LiquidBody.

#### `self:way()`

The last points of the player's way under it, where it is water: thirty-two, each in the place the shader part of the water takes it (`look:water_body`, the first as `trail0`). None for any other liquid, and none is laid while the water is held back from the player, as behind glass.

**Gives** table, a list of table, a LiquidWayPoint.

#### `self:way_until()`

When the last of what the player left along that way is over, by the look clock in seconds, for that shader part (`trail_until`); -1 where no point has been laid.

**Gives** number.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_map

The map of the area the player is in as a look sees it: its cells as the game's own map has them, where the room lies on it and where the player is, and nothing to change. It is read of the map the game shows and of what the player has explored as it is asked, so it follows a world laid out anew; `map` gives that map.

### seen_map: what you can call

#### `self:cell_width()`

How much of a room a cell takes across, in the room's pixels.

**Gives** whole number.

#### `self:cell_height()`

How much of a room a cell takes down, in the room's pixels.

**Gives** whole number.

#### `self:tile_size()`

How many pixels across and down a cell's picture is.

**Gives** whole number.

#### `self:room_column()`

The column of the cell the room's top left corner lies at.

**Gives** whole number.

#### `self:room_row()`

The row of the cell the room's top left corner lies at.

**Gives** whole number.

#### `self:player_column()`

The column of the cell the player is in.

**Gives** whole number.

#### `self:player_row()`

The row of the cell the player is in.

**Gives** whole number.

#### `self:cells()`

The cells of the map, those the player has not found among them, as each is now. The whole list is made each time it is asked for: ask once, as what you show begins, and keep it.

**Gives** table, a list of table, a MapCell.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_message

A message on a band, as a look of a message sees it: each thing asked of it is worked out as it is asked, and there is nothing to change. The game that shows its messages so says what its band holds.

### seen_message: what you can call

#### `self:is_item()`

Whether it is an item's message, shown as one is taken, and not a notice, as a station's.

**Gives** boolean.

#### `self:lines()`

Its lines of words, from its top, each where it lies on the standard screen: they stay as they are while it shows, but for the colours of a question's answers.

**Gives** table, a list of table, a MessageLine.

#### `self:typed()`

How much of each of its lines the band has typed now, from the left, from 0 to 1, in the order of its lines.

**Gives** table, a list of number.

#### `self:holds_for()`

How many updates it stays up, once open, before it can go; 0 for one that can go at once.

**Gives** whole number.

#### `self:shown_for()`

How many updates have passed since the band first showed, play being held under it or not.

**Gives** whole number.

#### `self:closing()`

Whether it has begun to close.

**Gives** boolean.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_object

A thing a room places as a look sees it, as a vent a look draws in place of: where it is and what it is, and nothing to change.

### seen_object: what you can call

#### `self:position()`

Where the thing is in the room.

**Gives** x: number, y: number.

#### `self:definition()`

The thing's definition, by its file's path, as `objects/ceres_steam_up.json`.

**Gives** text.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_pickup

A drop lying in the room as a look sees it, as one a look draws in place of (`draw_pickup`): what of the room it takes up, the picture it shows now and where, whether that picture is its flash, and how long it has left, and nothing to change.

### seen_pickup: what you can call

#### `self:body()`

The rectangle of the room the drop takes up, as a look is told it as the drop is taken or runs out (body).

**Gives** table, a Rect.

#### `self:picture()`

The picture the drop shows now, by its path, which a pen draws as it is (`pen:picture`); empty while it shows none.

**Gives** text.

#### `self:picture_seen()`

The picture the drop shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.

**Gives** seen_picture or nil.

#### `self:picture_rect()`

Where the picture the drop shows now lies in the room, in whole pixels, and its size; nil while it shows none.

**Gives** table, a Rect or nil.

#### `self:flashes()`

Whether the picture the drop shows now is its flash: a picture with a map to flash by.

**Gives** boolean.

#### `self:updates_left()`

How many more updates the drop lies before it is gone, untaken.

**Gives** whole number.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_picture

A picture a thing of the game showed, as a look sees it: one of an enemy's as it died, fixed as it was then, since the thing is gone by the time a look is told, or one a thing shows as a look asks. A pen draws it as the game showed it (`pen:picture_seen`), and it says the colour of each of its pixels as shown (`pixels`), both worked out on the computer from the picture's file, its colours changed as the game changed them, and turned and mirrored as it was, never read from the graphics card.

### seen_picture: what you can call

#### `self:picture()`

The picture, by its path, as `enemies/crawler/crawling_1.png`.

**Gives** text.

#### `self:x()`

How far across the room its left edge was drawn.

**Gives** whole number.

#### `self:y()`

How far down the room its top edge was drawn.

**Gives** whole number.

#### `self:width()`

How wide it is.

**Gives** whole number.

#### `self:height()`

How high it is.

**Gives** whole number.

#### `self:solidity()`

How solid it was shown, from 0, not at all, to 1, wholly, as those of a boss fading in rise from one to the other.

**Gives** number.

#### `self:mirrored()`

Whether it was drawn mirrored left to right.

**Gives** boolean.

#### `self:pixels()`

Each of its pixels drawn, where it was drawn in the room and its colour as shown, in one list: row by row from its top, and along each row as its own file has them, from its right where it was drawn mirrored. A pixel is drawn where its file has it at least half opaque.

**Gives** table, a list of table, a SeenPixel: the pixels.

## seen_player

The player as a look sees them: where they are and how they move, and nothing to change.

### seen_player: what you can call

#### `self:position()`

Where the player is in the room.

**Gives** x: number, y: number.

#### `self:body()`

The rectangle of the player's body in the room.

**Gives** table, a Rect.

#### `self:speed()`

How fast the player is moving, in pixels an update.

**Gives** x: number, y: number.

#### `self:on_ground()`

Whether the player is on the ground.

**Gives** boolean.

#### `self:facing()`

Which way the player faces.

**Gives** one of "left", "right".

#### `self:does(doing)`

Whether the player is doing what one of [the game's names](names.md#what-the-player-is-doing) says, as running or boosting.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | text | What they may be doing, by its name. |

**Gives** boolean: whether they are.

#### `self:charge_shown()`

The picture of the charge the player's weapon gathers, as it shows at the weapon's muzzle now, the one in front of those it shows, as a picture a look is handed (`seen_picture`), fixed as it is now; nil while no charge shows.

**Gives** seen_picture or nil.

#### `self:pictures()`

The pictures of the player's body and of the charge at the weapon's muzzle shown now, in the order they are drawn; none while none shows.

**Gives** table, a list of seen_picture.

#### `self:feet_in_liquid()`

Whether the player's feet are in the room's liquid.

**Gives** boolean.

#### `self:pulling_block()`

The rectangle of a block about the player's feet that pulls them down, as quicksand does; nil where none is.

**Gives** table, a Rect or nil.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_position

Where a thing stood as a look of it was made, as a look sees it, for a thing no other view is of: an effect, an enemy's remains or a pickup whose look in depth a look takes the place of. Where it stood, and nothing to change.

### seen_position: what you can call

#### `self:position()`

Where the thing stood in the room as its look was made.

**Gives** x: number, y: number.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_remains

What an enemy left where it died as a look sees it, as remains a look draws in place of (`draw_` and the name of its death's file): where they lie, where the middle of the picture they show is, and whether something of the game's shows the death another way, and nothing to change.

### seen_remains: what you can call

#### `self:position()`

Where the remains lie in the room: where the enemy stood as it died, as its death is told.

**Gives** x: number, y: number.

#### `self:middle()`

Where the middle of the picture the remains show now is in the room; where they lie while they show none.

**Gives** x: number, y: number.

#### `self:crumbles()`

Whether the death is shown crumbling to dust in place of the remains' pictures, as the game shows the death of an enemy a great blast kills while its effects in depth are shown: settled within the update the enemy died in, before a look draws.

**Gives** boolean.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_room

The room a look is shown in, as the look sees it: it can be asked what is so and changed in nothing. It is the same one each time it is asked for.

### seen_room: what you can call

#### `self:name()`

The room's file, by its path, as `rooms/surface/first_room.room`.

**Gives** text.

#### `self:area()`

The area the room is in, by its name.

**Gives** text.

#### `self:width()`

How wide the room is, in pixels.

**Gives** whole number.

#### `self:height()`

How high the room is, in pixels.

**Gives** whole number.

#### `self:view()`

The part of the room the display shows.

**Gives** table, a Rect.

#### `self:player()`

The player.

**Gives** seen_player.

#### `self:enemies()`

The enemies in the room, as they stand in it.

**Gives** table, a list of seen_enemy.

#### `self:liquid_surface()`

How far down the room the surface of its liquid lies; nil for a room with no liquid, or one whose liquid lies below it.

**Gives** number or nil.

#### `self:colours_at(x, y)`

The colours of the tile drawn at a pixel of the room, the most used first, worked out once for each of the room's pictures: what to throw dust or chips of the ground there in. None outside the room, or where no tile is drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** table, a list of table, a Colour: the colours.

#### `self:colour_at(x, y)`

The colour of a pixel of the room's tiles as they are drawn, as their pictures are kept and never read from the graphics card: what to throw a chip of the ground there in. Nil outside the room, where no tile is drawn, or where its pixel is less than half drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** table, a Colour or nil: the colour.

#### `self:tile_picture_at(x, y)`

The picture the room's tile at a pixel is drawn with now, by its path, a tile's size, which a pen draws as it is (`pen:picture_part`): a tile whose pictures turn, as falling sand's do, the one it shows now. Empty outside the room or where no picture is drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** text: the picture's path.

#### `self:pull_at(x, y)`

How the room's terrain pulls down at a pixel, as its sand does, by the block there: falling sand, sand that sinks, and sand that holds up what stands in it. Nil where nothing pulls down, or outside the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** table, a Pull or nil: how it pulls there.

#### `self:colour_effect_brightness(name)`

How bright the room's colour effect of a name shows now, as its lightning's flash rises and falls: from its dimmest step's colours (nought) to its brightest's (one), each step's colours taken together. Nil where the room has no colour effect of the name running.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The colour effect's name, as the room's file gives it (`effect_name`), as `surface_lightning`. |

**Gives** number or nil: how bright it shows.

#### `self:shake()`

How hard the room shakes now; none while it is still.

**Gives** whole number.

#### `self:items_lying()`

The items lying in the room in the open, neither covered nor taken: for each, the rectangle of the room it takes up and the colours of the picture it shows now, the most used first, worked out as they are asked for.

**Gives** table, a list of table, a Thing.

#### `self:ceiling_below(x, top, bottom)`

The underside of the room's solid terrain above a pixel's column, between two heights: the first open pixel down the column below `top`, and above `bottom`, with solid terrain just above it (as solid at asks); nil where there is none, as under open sky.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the column is. |
| `top` | number | How far down the room to look from, the first pixel looked at being the one below it. |
| `bottom` | number | How far down the room to look to, that pixel not looked at. |

**Gives** number or nil: how far down the room that pixel is.

#### `self:solid_at(x, y)`

Whether the room's terrain is solid at a pixel: a wall, a block, or a slope at that pixel of its surface.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** boolean: whether it is solid.

#### `self:stops_light_at(x, y)`

Whether light meets rock at a pixel of the room, as the room's lights and shadows have it: whatever stops the player there, whole, but for glass light passes and a secret ledge drawn as nothing, and the rock drawn where the player passes, an open tile drawn as rock or a slope's rock drawn past its line; past the room's edges is rock. It is what the game's own lamps stand clear of, which is not always where the terrain is solid (as `solid_at` asks).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** boolean: whether light meets rock there.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_shot

A shot as a look sees it, as a beam's shot a look loads in place of the game's look of, or a shot a look draws in place of: where it is, where its picture is, the picture itself, and which of its timelines it plays and which step of that it shows, and nothing to change.

### seen_shot: what you can call

#### `self:position()`

Where the shot is in the room.

**Gives** x: number, y: number.

#### `self:middle()`

Where the middle of the picture the shot shows now is in the room, mirrored as the picture is.

**Gives** x: number, y: number.

#### `self:step()`

Which step of its timeline the shot shows now, counted from nought, as its data file lists them; nil for one that plays no timeline.

**Gives** whole number or nil.

#### `self:timeline()`

The timeline the shot plays now, by its data file's path, as `enemies/plant_spit/burst.json`: a shot goes from one to another as it bursts or is shot down. Empty for one that plays none.

**Gives** text.

#### `self:picture_seen()`

The picture the shot shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.

**Gives** seen_picture or nil.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## job

Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (i job worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does.

### job: what you can call

#### `self:is_done()`

Whether it is done: its function has given its result, or failed.

**Gives** boolean: whether it is done.

#### `self:result()`

What its function gave, once it is done; where it failed, it fails here as it did.

**Gives** any value: the first value its function gave; nil for none.

## random

Chance drawn from a seed: the same seed draws the same numbers, in the same order.

### random: what you can call

#### `self:below(count)`

A whole number from 0 up to, and not, `count`.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.

## scripted_enemy

An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.

It has all a [enemy](#enemy) has.

### scripted_enemy: what you can call

#### `self:take_pose(name)`

Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pose, by its name among the definition's `poses`. |

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

### scripted_enemy: what your code may give

#### `on_enter_room(self)`

Called once as the enemy enters its room, after its values are loaded.

#### `behave(self)`

This enemy's own behaviour for one update.

#### `while_hurt(self)`

Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.

#### `on_cue(self, cue)`

Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that. For an enemy whose colliders have poses (pose colliders) it acts on a fourth: "pose:" and a pose's name puts them in that pose. And two let a timeline react: "branch:" with a condition and a timeline goes to that timeline where the condition holds, and "interrupt:" with the same breaks off for it and comes back (condition holds, interrupt).

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `stops(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

**Gives** boolean: true to stop the shot there, false to let it go on.

#### `dies_at_once(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true to die now, false to be dead only once `die` is called.

#### `on_hurt(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Called when a hit hurt the enemy without destroying it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

#### `on_died(self)`

Called as the enemy is destroyed, before it leaves its room.

#### `on_status_began(self, status)`

Called as the enemy is put in a status.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `on_status_ended(self, status)`

Called as a status the enemy was in ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `while_frozen(self)`

Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.

#### `on_touching_player(self, part)`

Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's that touches the player, by its name. |

#### `on_touched_player(self)`

Called when the enemy's touch has hurt the player.

## scripted_object

A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.

It has all a [creature](#creature) has.

### scripted_object: what you can call

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

### scripted_object: what your code may give

#### `on_enter_room(self)`

Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.

#### `on_meet_player(self)`

What this object finds of the player on this update (meet player): nothing, unless a kind says so.

#### `behave(self)`

This creature's own behaviour for one update.

#### `on_cue(self, cue)`

Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `on_told(self, what)`

It is told `what` by a trigger of the room, a rule, or other code.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

## state

A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.

### state: what you can call

#### `self:player()`

The player.

**Gives** player.

#### `self:look()`

The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise. |

#### `self:finish()`

Ends the state as the update ends: the player is at rest, standing or falling, from the next.

### state: what your code may give

#### `enter(self)`

The player has come into the state.

#### `move(self)`

One update of the state: what moves the player in it.

#### `exit(self)`

The player is leaving the state, finished with or thrown out of it by a hurt.

## seen_countdown

A countdown over play as a look of the HUD sees it that draws in its place: what is left of it, and nothing to change.

### seen_countdown: what you can call

#### `self:left()`

What is left of it, in hundredths of a second.

**Gives** whole number.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_drips

The game's water dripping from a ceiling as a look that takes its place sees it: where its drips hang, as the game drips from them, and nothing to change.

### seen_drips: what you can call

#### `self:drips()`

Where water drips from, in the room's pixels: the ceiling's tile edge each drip hangs from, of the places the room's drip blocks hung every other one, as the game's own water drips.

**Gives** table, a list of table, a DripPlace.

## seen_fog

The game's fog through a room, or its low haze over the room's floors, as a look that takes its place sees it: whether it is a low haze, how it drifts, as its data file has it, and where the ground lies beneath each tile, as the game works that out for a low haze; and nothing to change.

### seen_fog: what you can call

#### `self:low()`

Whether it is a low haze lying over the room's floors, thick over the ground and gone a little way up, not fog through the whole room.

**Gives** boolean.

#### `self:drift_x()`

How far it drifts across each second, in the room's pixels: the drift of the fog's own picture, as its data file gives it.

**Gives** number.

#### `self:drift_y()`

How far it drifts down each second, in the room's pixels.

**Gives** number.

#### `self:tile_size()`

How many of the room's pixels a tile is across.

**Gives** whole number.

#### `self:ground_at(column, row)`

Where the ground lies beneath a tile of the room, as the game lays a low haze over it: the top of the first solid tile below it in its column, or for a solid tile the top of the rock it is part of, a slope's top as its surface falls across it; worked out for the whole room the first time it is asked, as the room stands then. Nil where there is none, as over a pit.

| Given | Written as | What it is |
| --- | --- | --- |
| `column` | whole number | The tile's column, from nought at the room's left. |
| `row` | whole number | The tile's row, from nought at the room's top. |

**Gives** table, a FogGround or nil: where the ground lies.

## seen_rain

The game's rain as a look that takes its place sees it: whether it falls now, by its own conditions, as the game's rain would fall there, and nothing to change.

### seen_rain: what you can call

#### `self:falls()`

Whether it falls now: always where the room's file says it always falls then (the beginning of the game, say), and otherwise while the session's weather rains.

**Gives** boolean.

## creature

A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.

It has all a [object](#object) has.

### creature: what you can call

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:velocity()`

The speed it is moving at, an update.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: the speed it is moving at, an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it is moving at, an update. Across. |
| `y` | number | The speed it is moving at, an update. Down. |

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:playing()`

The name of the timeline it is showing.

**Gives** text.

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

## seen_steam_vent

A steam vent as a look that draws in its place sees it: where it is, what it is, whether it jets now and which way, as the vent knows it (steam vent), and nothing to change.

### seen_steam_vent: what you can call

#### `self:position()`

Where the vent is in the room: the middle of its mouth, where its jet leaves from.

**Gives** x: number, y: number.

#### `self:definition()`

The vent's definition, by its file's path, as `objects/ceres_steam_up.json`.

**Gives** text.

#### `self:jets()`

Whether it jets now: its timeline shows its jet, bursting, lengthening or full, and not its plume drifting off or its rest.

**Gives** boolean.

#### `self:way_x()`

How far across a step its jet points: -1 left, 1 right, nought up or down; nil while it shows nothing.

**Gives** number or nil.

#### `self:way_y()`

How far down a step its jet points: -1 up, 1 down, nought left or right; nil while it shows nothing.

**Gives** number or nil.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## room

One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.

### room: what you can call

#### `self:shows(cue, at_x, at_y)`

Shows the cue `cue` at `at` to the room's looks, which answer it with `on_cue` after this update: for a look alone, as nothing of play follows it. With no look in the room it does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue's name: begin your own with your mod's name, so that no other mod's is the same. |
| `at_x` | number | Where in the room it is shown. Across. |
| `at_y` | number | Where in the room it is shown. Down. |

#### `self:has_fact(fact)`

Whether `fact` is recorded in the game's progress.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name: the game's own or one of your own. |

**Gives** boolean: whether it is recorded.

#### `self:record_fact(fact)`

Records `fact` in the game's progress, which the saved game keeps.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name. Begin your own with your mod's name, so that no other mod's is the same. |

#### `self:random_below(count)`

A whole number from 0 up to, and not, `count`, by the game's own chance: a recording played again draws the same.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.

#### `self:spawn(definition, name, at_x, at_y)`

Brings in an enemy made from `definition` at `at`, named `name` in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `definition` | text | The enemy's definition, by its path, as "enemies/flyer.json". |
| `name` | text | What the room knows it by; no other thing in the room has it. |
| `at_x` | number | Where in the room it comes in. Across. |
| `at_y` | number | Where in the room it comes in. Down. |

**Gives** enemy: the enemy.

#### `self:enemy(name)`

The enemy named `name` in the room; nil where none is there any more.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file, or the one it was brought in by. |

**Gives** enemy or nil: the enemy, or nil.

#### `self:enemies()`

The enemies alive in the room now, in the order they take their turns: a list of your own, made as you ask for it.

**Gives** table, a list of enemy.

#### `self:shots()`

The shots in the room now, the player's and the enemies', in the order they were launched: a list of your own, made as you ask for it.

**Gives** table, a list of shot.

#### `self:objects()`

The room's objects there now, as a gate or an item, in the order they came into it: a list of your own, made as you ask for it.

**Gives** table, a list of object.

#### `self:pickups()`

The drops lying in the room now, in the order they were left: a list of your own, made as you ask for it.

**Gives** table, a list of pickup.

#### `self:object(name)`

The thing named `name` in the room that is no enemy; nil where none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file. |

**Gives** object or nil: the thing, or nil.

#### `self:sequence(name)`

The sequence named `name` of the room; nil where it has none.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file. |

**Gives** sequence or nil: the sequence, or nil.

#### `self:tell(name, what)`

Tells the thing named `name` in the room `what`, as a trigger does: a gate to "open", a sequence to "start".

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of what is told, in the room's file. It is an error where the room has no such thing that can be told. |
| `what` | text | The word it is told. |

#### `self:apply_patch(name)`

Puts the patch `name` of the room's layout in place.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The patch, by its name in the room's layout. |

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:show_message(name)`

Has the message `name`, one of the game's words, shown as soon as none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The message, by its name among the words of `languages/`. |

#### `self:size()`

The width and height of the room.

**Gives** x: number, y: number.

#### `self:view()`

The corner of the view at the top left, and what of the room is seen is right of it and below.

**Gives** x: number, y: number.

#### `self:path()`

The name the world knows the room by: its scene, or for a room made by code, its node's name.

**Gives** text.

#### `self:player()`

The player.

**Gives** player.

#### `self:enemies_killed()`

How many enemies have been killed in the room since it was set up, counting each time one that comes back is killed.

**Gives** whole number.

#### `self:has_live_enemies()`

Whether any enemy in the room is alive.

**Gives** boolean.

#### `self:shake(strength, updates, way, reach)`

Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.

| Given | Written as | What it is |
| --- | --- | --- |
| `strength` | whole number | How hard, in pixels it is thrown. |
| `updates` | whole number | For how many updates, sixty to a second. |
| `way` | one of "across", "down", "both" | Which way it is thrown. |
| `reach` | one of "tiles", "tiles_and_backdrops", "everything", "backdrops_and_things" | What of the room is thrown. |

#### `self:show_backdrops(shown)`

Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, what it reveals shown in their place. A floor (turning floor) is the picture of the room's rock, not its background: it stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show them, false to hide them. |

## object

A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.

### object: what you can call

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:is_remembered()`

Whether progress remembers this thing's fact.

**Gives** boolean.

#### `self:sound(sound, channel?)`

Asks for a sound from where it stands; nothing for no name.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `channel` | text; may be left out | The channel it is heard on; the room objects' own when not given. |

## sequence

A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.

### sequence: what you can call

#### `self:elapsed()`

How many updates the sequence has played since it started.

**Gives** whole number.

#### `self:room()`

The room the sequence is of, from the room's setting up on.

**Gives** room.

#### `self:start()`

Starts the sequence from the beginning. Starting one that is playing changes nothing.

### sequence: what your code may give

#### `on_started(self)`

Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.

#### `play(self, room, elapsed)`

Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |
| `elapsed` | whole number | How many updates have gone by since it started: none on its first. |

**Gives** boolean: true once it is over.

#### `while_room_held(self, room)`

Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |

#### `on_told(self, what)`

Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

## seen_crumble_dust

The dust falling from one of the pictures of an enemy crumbling to dust (dust crumble), as the look that takes its place sees it: the piece it falls from, and nothing to change.

### seen_crumble_dust: what you can call

#### `self:piece()`

The picture it falls from, as it comes apart: where the foot of what is drawn of it is, how far either side its dust falls from, and until when it crumbles, worked out the first time it is asked.

**Gives** table, a CrumblePiece.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## worker

What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked.

### worker: what you can call

#### `self:read_data(path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `self:world()`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `self:random(seed)`

Chance drawn from `seed`: the same seed draws the same numbers.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `self:seconds_spent()`

How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.

**Gives** number: the seconds.

## mode

A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code.

### mode: what you can call

#### `self:write(name, text, x, y)`

Writes `text` in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as `name`; no text takes it away.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | What this writing is known by, to write over it or take it away later. |
| `text` | text | What is written; empty to take it away. |
| `x` | whole number | Where its left edge is, in pixels from the screen's left. |
| `y` | whole number | Where its top edge is, in pixels from the screen's top. |

#### `self:add_row(name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the way to play has the screen, and BACK is put beneath them.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `self:set_value(row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `self:say(words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `self:words(name)`

The game's words named `name`, in the player's language: the game's own, or a mod's (its `languages` folder).

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words' name, as "menu_back". |

**Gives** text: the words.

#### `self:pressed(action)`

Whether `action` was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "confirm". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:read_data(path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `self:world()`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `self:random(seed?)`

Chance drawn from `seed`: the same seed draws the same numbers. With none, from a seed of the game's own, another each time.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number; may be left out | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `self:run_job(function, given)`

Runs `function` off the game's own thread, in a state of the code of its own, given the worker (what it reaches of the game: data files, the world and chance) and then `given`. It goes on while this does, and the game answers meanwhile; leaving this way to play stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `function` | any value | The function, one its file returns: that state finds it there. |
| `given` | any values, as many as are given | What it is given after the worker: numbers, booleans, text and tables of them. |

**Gives** job: the job, which says when it is done and what it gave.

#### `self:record_fact(fact)`

Has the game it begins record `fact` as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name: the game's own or one of your own. |

#### `self:grant(equipment)`

Has the game it begins begin with `equipment` hers, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "morph_ball". |

#### `self:expand(what, by)`

Has the game it begins begin with `by` more of `what`, and room for as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |
| `by` | whole number | How many more can be held, and are given. |

#### `self:begin_game(room, entry_point, layout?)`

Begins its game, in `room` at the entry point `entry_point`, and saves it there: in the world as authored, or as `layout` lays it out, which must say where every exit of the world leads, what lies at every place an item does and where every room lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's file, by its path, as "rooms/crateria/landing_site.room". |
| `entry_point` | text | The way in, by its name in that room. |
| `layout` | table, a Layout; may be left out | The world laid out anew; nil for the world as authored. |

#### `self:begin_new_game()`

Begins the game itself, in the world as authored, as a new game of it begins: with its opening, unless its data has it begin elsewhere; with the facts recorded so far.

#### `self:go_to_title()`

Goes to the title, no game begun.

### mode: what your code may give

#### `enter(self)`

It has the screen: what it shows is put there, and its rows added.

#### `step(self)`

One update of it.

#### `on_chosen(self, row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_moved_to(self, row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

## page

A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again.

### page: what you can call

#### `self:add_row(name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `self:set_value(row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `self:say(words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:close()`

Closes the page.

### page: what your code may give

#### `enter(self)`

The page is opened: its rows are added here.

#### `on_chosen(self, row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_moved_to(self, row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

## seen_glass_tube

Maridia's glass tube as a look that draws in its place sees it: the pictures its shards show now, as the tube shows them, and nothing to change.

### seen_glass_tube: what you can call

#### `self:shards()`

The picture each of its shards shows now where it is drawn, and the mirror image across the tube of each shard shown at both, as the tube shows them; none before it bursts, or once the last is gone.

**Gives** table, a list of seen_picture: the pictures, each as a look is handed a picture the game showed.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## samus

What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count.

It has all a [player](#player) has.

### samus: what you can call

#### `self:charged_for()`

How many updates the shot has been held toward a charged shot; 0 while she charges none.

**Gives** whole number.

#### `self:shinespark()`

How far a shinespark of Samus's has got: "winding_up" as she waits to be launched, "flying", or "crashing" as she is held where the flight ended; nil while she is in none.

**Gives** text or nil.

#### `self:launch_shinespark(across, down)`

Launches Samus in a shinespark at once, whatever she is doing, with no shine stored needed and no windup: she first moves in it on her next update. A shine she has stored is spent. The way she faces is left as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way she flies up or down: -1 up, 0 neither. |

#### `self:shine_left()`

How many updates are left before the shine Samus has stored is lost; 0 while she has none.

**Gives** whole number.

#### `self:set_spark_glow(updates)`

Has the glow of a shinespark go on for so many updates more, begun where it is not going, whatever she is doing: counted each time her colours are chosen, as the game counts it, her suit is back in its own colours on the last of them. With 0 it ends at once, and her suit is back as her colours are next chosen. A shinespark sets the time its glow has left itself, on each update it flies or crashes; one whose glow is ended with 0 as it flies or crashes goes on setting it with none of it seen, and what is left of it reads as a shine held, as the cartridge has it of a glow that ran out in a windup.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates it has left, in place of what it had; 0 to end it. |

## control_rule

A rule of the controls that is a mod's code, laid over whichever scheme the player uses: it says which presses, as Samus then is, ask for a thing, and gives the intent of it. What you keep in `self` is there on the next update.

### control_rule: what your code gives

```lua
-- What the code of a rule of the controls gives.
export type ControlRuleCode = {
    -- Once each played update: the intents to add to what the player asks for, by every intent there is and whether it is held and pressed, Samus as her update begins, and which of the scheme's inputs have a button, each by its name.
    -- What the player asks for is the schemes' own answer, before the game settles anything of it: the player's AUTO RUN is not in it. It adds, and takes nothing away. It is not asked while play is held to the cartridge's.
    settle: (self: ControlRule, intents: { [string]: SchemeInput }, situation: SchemeSituation, scheme: { [string]: boolean }) -> SchemeIntents,
    [string]: any,
}
```

## scheme

A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update.

### scheme: what your code gives

```lua
-- What an input of the scheme is doing: whether it is down, whether it went down on this update, and for a stick how far it is pulled each way, from -1 to 1, right and down being more.
export type SchemeInput = { held: boolean, pressed: boolean, x: number, y: number }

-- What the player wants, by the names of the intents, the game's and those the mods declare: an input passed on as it is, or true or false. One left out is not asked for.
export type SchemeIntents = { [string]: SchemeInput | boolean }

-- Samus as she stands as the update's input is read (#5254): her state ("standing", "crouching", "spin_jumping" and the rest, "" with no one in play), her form, her aim ("forward", "up", "down", "diagonal_up" or "diagonal_down"), the way she faces ("left" or "right"), whether she is on the ground, in another's hands or boosting, whether she may crawl, which she needs to roll up, how her arm is held in a jump or a fall ("at_rest", "out" or "forward"), what the controls have armed ("" for the beam alone), whether she spins toward a wall within reach, and whether play is held to the cartridge's.
export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, arm: string, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean }

-- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

-- What the code of a control scheme gives.
export type SchemeCode = {
    -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
    -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless the rules its data lists say otherwise.
    step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
    [string]: any,
}
```

## seen_energy

Her energy as a look of the HUD sees it that draws its tanks in the game's place: the tanks the game would have drawn, the two figures it draws, and nothing to change.

### seen_energy: what you can call

#### `self:amount()`

How much energy there is; while the figures roll to it, the tanks and the figures are those of the value they have got to.

**Gives** whole number.

#### `self:tanks()`

The tanks as the game would draw them now, the first to fill first; none while there are none.

**Gives** table, a list of table, a HudTank.

#### `self:full_tank()`

What a full tank is drawn with.

**Gives** table, a HudTankLook.

#### `self:empty_tank()`

What an empty tank is drawn with.

**Gives** table, a HudTankLook.

#### `self:figures()`

The two figures as the game draws them now, the tens first; one turning into another is the one going.

**Gives** table, a list of table, a HudFigure.

#### `self:leading_nought_colour()`

The colour a leading nought is drawn in: dimmed in the weapon readout's figures, and the second figure's own in the strip's.

**Gives** table, a Colour.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_power_bomb

A power bomb as a look sees it, as the look that draws its blast in the game's place does (`draw_power_bomb_blast`): where it lies, its fuse, its blast's step and the oval, colour and reach of each step of the blast it plays, and nothing to change.

### seen_power_bomb: what you can call

#### `self:position()`

Where the bomb lies in the room, and where its blast spreads out from.

**Gives** x: number, y: number.

#### `self:fuse_left()`

How many updates are left of its fuse; nought once it is out.

**Gives** whole number.

#### `self:fuse_updates()`

How many updates its fuse is in all, from the update it was laid.

**Gives** whole number.

#### `self:exploding()`

Whether its blast, or the blast of the crystal flash it started, is under way: from the update its fuse runs out until the last step of the blast is done. Not while it waits through a crystal flash's rise.

**Gives** boolean.

#### `self:step()`

The step of the blast it plays that is shown now, counted from nought; nil while none is: before its fuse is out, through a crystal flash's rise and once its blast is over.

**Gives** whole number or nil.

#### `self:crystal_flash()`

Whether the blast it plays is that of the crystal flash it started, not its own.

**Gives** boolean.

#### `self:steps()`

How many steps the blast it plays shows an oval and a colour for.

**Gives** whole number.

#### `self:oval_at(step)`

How far across the oval the game shows at a step of the blast it plays reaches from its middle, in pixels; nought for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step, counted from nought. |

**Gives** whole number: how far across it reaches.

#### `self:glow_at(step)`

The colour the game's oval adds to everything inside it at a step of the blast it plays.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step, counted from nought. |

**Gives** table, a Colour: the colour.

#### `self:reach_steps()`

How many steps the blast it plays reaches for, one an update.

**Gives** whole number.

#### `self:reach_at(step)`

How far across the blast it plays reaches at a step, in pixels, which its hit lands within; nought for a step on which it reaches only the terrain where it lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step, counted from nought. |

**Gives** whole number: how far across it reaches.

#### `self:down_of(across)`

How far down the blast, or an oval of it, reaches for how far it reaches across, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | How far across it reaches. |

**Gives** number: how far down it reaches.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_shinespark

Samus's shinespark as a look sees it, as the look that shows it in the game's place does (`draw_shinespark`): whether it winds up, flies or has crashed, the way it flies, where she is and the picture she shows; and nothing to change.

### seen_shinespark: what you can call

#### `self:position()`

Where she is in the room.

**Gives** x: number, y: number.

#### `self:body()`

The rectangle of her body in the room.

**Gives** table, a Rect.

#### `self:winding_up()`

Whether a shinespark of hers is winding up, waiting to be launched.

**Gives** boolean.

#### `self:flying()`

Whether she is flying in one.

**Gives** boolean.

#### `self:crashing()`

Whether one has ended and its crash plays out.

**Gives** boolean.

#### `self:across()`

The way it flies across, or flew before it crashed: 1 right, -1 left, 0 for straight up, as it winds up, and while she is in none.

**Gives** whole number.

#### `self:down()`

The way it flies up or down, or flew before it crashed: -1 up, and as it winds up; 0 for level and while she is in none.

**Gives** whole number.

#### `self:picture()`

The picture her body shows, as a picture a look is handed (`seen_picture`), fixed as it is now; nil while she shows none.

**Gives** seen_picture or nil.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.
