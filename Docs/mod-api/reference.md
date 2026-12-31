# What the game offers mods' code

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

A place, a speed and a distance are numbers of the game's pixels, held to a 65536th; right and down are more. Times are in updates, sixty to a second.

`option(id)` says whether an option of the mod's own is on: `option("physics")`. Any file of its code may ask; an id the mod has no option of is an error.

| Thing | What it is |
| --- | --- |
| [enemy](code-enemy.md) | What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes. |
| [pickup](code-pickup.md) | A temporary drop lying in a room. It gives itself to the player when they touch it, and is gone when its time runs out; taken or run out, the place it held is held a pause longer (hold place of). It records nothing in progress; a permanent upgrade is an item, not a pickup. |
| [player](code-player.md) | The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own. |
| [shot](code-shot.md) | Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one. |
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
| [seen_pause_map](#seen_pause_map) | The pause screen's map page as a look of it sees it: which area's map it shows, how large a cell is and how far it is zoomed, and where on the page the corner of a cell of an area's own map lies now, as the map is scrolled, so that a look may mark a place on it, as where another player is. A cell is named as the map a look of a room sees names it (`seen_map:player_column`, `player_row`); nothing is changed. |
| [seen_pickup](#seen_pickup) | A drop lying in the room as a look sees it, as one a look draws in place of (`draw_pickup`): what of the room it takes up, the picture it shows now and where, whether that picture is its flash, and how long it has left, and nothing to change. |
| [seen_picture](#seen_picture) | A picture a thing of the game showed, as a look sees it: one of an enemy's as it died, fixed as it was then, since the thing is gone by the time a look is told, or one a thing shows as a look asks. A pen draws it as the game showed it (`pen:picture_seen`), and it says the colour of each of its pixels as shown (`pixels`), both worked out on the computer from the picture's file, its colours changed as the game changed them, and turned and mirrored as it was, never read from the graphics card. |
| [seen_player](#seen_player) | The player as a look sees them: where they are and how they move, and nothing to change. |
| [seen_position](#seen_position) | Where a thing stood as a look of it was made, as a look sees it, for a thing no other view is of: an effect, an enemy's remains or a pickup whose look in depth a look takes the place of. Where it stood, and nothing to change. |
| [seen_remains](#seen_remains) | What an enemy left where it died as a look sees it, as remains a look draws in place of (`draw_` and the name of its death's file): where they lie, where the middle of the picture they show is, and whether something of the game's shows the death another way, and nothing to change. |
| [seen_room](#seen_room) | The room a look is shown in, as the look sees it: it can be asked what is so and changed in nothing. It is the same one each time it is asked for. |
| [seen_shot](#seen_shot) | A shot as a look sees it, as a beam's shot a look loads in place of the game's look of, or a shot a look draws in place of: where it is, where its picture is, the picture itself, and which of its timelines it plays and which step of that it shows, and nothing to change. |
| [job](#job) | Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (i job worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does. |
| [random](#random) | Chance drawn from a seed: the same seed draws the same numbers, in the same order. |
| [scripted_enemy](code-scripted_enemy.md) | An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name. |
| [scripted_object](code-scripted_object.md) | A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is. |
| [state](#state) | A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again. |
| [seen_countdown](#seen_countdown) | A countdown over play as a look of the HUD sees it that draws in its place: what is left of it, and nothing to change. |
| [seen_drips](#seen_drips) | The game's water dripping from a ceiling as a look that takes its place sees it: where its drips hang, as the game drips from them, and nothing to change. |
| [seen_fog](#seen_fog) | The game's fog through a room, or its low haze over the room's floors, as a look that takes its place sees it: whether it is a low haze, how it drifts, as its data file has it, and where the ground lies beneath each tile, as the game works that out for a low haze; and nothing to change. |
| [seen_rain](#seen_rain) | The game's rain as a look that takes its place sees it: whether it falls now, by its own conditions, as the game's rain would fall there, and nothing to change. |
| [creature](code-creature.md) | A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain. |
| [seen_steam_vent](#seen_steam_vent) | A steam vent as a look that draws in its place sees it: where it is, what it is, whether it jets now and which way, as the vent knows it (steam vent), and nothing to change. |
| [room](#room) | One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour. |
| [object](code-object.md) | A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods. |
| [sequence](#sequence) | A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names. |
| [seen_crumble_dust](#seen_crumble_dust) | The dust falling from one of the pictures of an enemy crumbling to dust (dust crumble), as the look that takes its place sees it: the piece it falls from, and nothing to change. |
| [seen_glass_tube](#seen_glass_tube) | Maridia's glass tube as a look that draws in its place sees it: the pictures its shards show now, as the tube shows them, and nothing to change. |
| [samus](code-samus.md) | What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count. |
| [control_rule](#control_rule) | A rule of the controls that is a mod's code, laid over whichever scheme the player uses: it says which presses, as Samus then is, ask for a thing, and gives the intent of it. What you keep in `self` is there on the next update. |
| [scheme](#scheme) | A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update. |
| [seen_energy](#seen_energy) | Her energy as a look of the HUD sees it that draws its tanks in the game's place: the tanks the game would have drawn, the two figures it draws, and nothing to change. |
| [seen_power_bomb](#seen_power_bomb) | A power bomb as a look sees it, as the look that draws its blast in the game's place does (`draw_power_bomb_blast`): where it lies, its fuse, its blast's step and the oval, colour and reach of each step of the blast it plays, and nothing to change. |
| [seen_shinespark](#seen_shinespark) | Samus's shinespark as a look sees it, as the look that shows it in the game's place does (`draw_shinespark`): whether it winds up, flies or has crashed, the way it flies, where she is and the picture she shows; and nothing to change. |
| [worker](#worker) | What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked. |
| [mode](#mode) | A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code. |
| [page](#page) | A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again. |
| [air_turning_state](code-air_turning_state.md) | Turning around in the air. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's move values; each update of the turn ends their momentum. The turn does not land, is not cut short, and does not lose its upward speed against a ceiling; when its time is up the jump or the fall it came from goes on, a jump aiming level in the stance of steering the way the player now faces, and one begun aiming diagonally down aiming straight down. |
| [boss](code-boss.md) | A boss: an enemy whose fight has music of its own, and music for when it is won. Each is asked for by the boss at the moment of its fight that is its own (ask fight music, ask victory music); one not named is not asked for, and the music playing goes on. |
| [changing_posture_state](code-changing_posture_state.md) | Passing from one posture to another: crouching down, standing up, taking the low form or leaving it, where the game gives the change a length. The body takes its new form at once. For as long as the change lasts the input is not asked and the player moves across only as far as a dash carries them. Through a change between crouching and standing they can attack, aiming as they did when it began; through one into or out of the low form they cannot. A change into or out of the low form made in the air goes on falling, unless the player is adrift, who is pressed down as one on the ground is. Then the state it leads to follows. |
| [crawling_state](code-crawling_state.md) | The low form: a small body that fits low gaps, moving on the ground and through the air. Up changes back to a crouch where there is room, and so does the jump for a player who cannot jump in this form. On the ground it rolls while a direction is held and stops dead when it is let go. Coming down fast it bounces, twice, before it is on the ground again. Where the game allows it, the low form can jump, and one that lands with the jump held jumps again. |
| [crouching_state](code-crouching_state.md) | Crouched on the ground: shorter, and keeping no speed across. Down again takes the low form; up stands; a press of the direction behind turns the player round, still crouched; the direction ahead held stands them at once. A stand asked for where there is no room to stand is refused, and the player stays as they are: it was asked all the same, so nothing else is asked that update and their momentum is not ended. |
| [cued_projectile](code-cued_projectile.md) | A projectile its timelines drive. By itself it is a burst that plays out where it is; it is also the base of those that fly their own way. It moves itself, at its own speed, and meets terrain its own way, so its settings let it through terrain. Its timelines' cues turn its harm on and off and move it about. |
| [dodging_state](code-dodging_state.md) | Dodging: a short burst straight ahead, at the speed and for the updates the player's values give (dodge speed, dodge updates), out of their control and with no gravity, during which no hit lands on them (i untouchable). Where their values give it a hit (dodge hit), their body delivers it to each thing it passes through, once. It ends when its time is up or something stops it; then they fall from rest, which on a floor is to stand, and may not dodge again until the wait their values give is over (dodge wait updates). |
| [dying_state](code-dying_state.md) | Dying: the player's energy is gone and nothing saved them. They neither move of themselves nor act, and time stands still for everything else. A throw that was carrying them as they began to die goes on carrying them (throw), and so does the movement of a state that says its movement goes on (moves on while dying), for as long as the game playing the death lets it. The state has no end of its own: the game plays the death, in the mode its definition makes for it (create death mode), which is handed play on the update the player begins to die and says what comes after. |
| [falling_state](code-falling_state.md) | Falling through the air, having walked off a floor or been let go in the air, until landing. Steering against the way the player faces turns them in the air. |
| [gripped_state](code-gripped_state.md) | Held in a grip (grip): the player goes where they are taken and cannot move themselves. Their own speed is at rest while they are held, and they come out of it neither rising nor falling. A knockback waits while they are held. A game whose player does more in a grip, as aiming, gives a state of its own (seized in). |
| [held_state](code-held_state.md) | Held in place by something: the player does not move or act until whatever holds them lets go. |
| [jumping_state](code-jumping_state.md) | A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall. A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise short; steering against the way the player faces turns them in the air. |
| [knocked_back_state](code-knocked_back_state.md) | Knocked back by a hit: an upright player thrown away from it for a moment, out of their control, still facing as they were and aiming level whatever they aimed at. The throw itself (throw) moves them; this is what they are meanwhile. The throw is kept low when the player was holding the way they face as it began. Each update they are steered again and their momentum ends. When the throw's time is up they spend one update more being set down, and then stand or fall. The low form is not put in this state: it is thrown as it is, in its own (admit). |
| [launched_state](code-launched_state.md) | Launched by a dash that was stored (store dash): the player flies in a straight line at the speed their values give (stored dash launch speed), out of their control and with no gravity, until something stops them; then they fall from rest. |
| [player_state](code-player_state.md) | One of the things the player can be doing. The engine provides the standard ones; a game adds its own. |
| [running_state](code-running_state.md) | Running along the ground. Holding the dash action builds a dash on top of the run. A runner whose input asks for nothing goes on running unsteered, slowing, and stands once at rest; one who only aims stands at once. |
| [standing_state](code-standing_state.md) | Standing upright on the ground. Standing keeps none of the player's speed across: on each update a dash's speed alone still carries them, and then everything across is at rest. |
| [swinging_state](code-swinging_state.md) | Swinging: one of the player's blows, as their values give it (swing, swings), struck from where they stand or, for one struck in the air (in air), as they fall. It goes through its poses, each held for its updates, and in each strikes whatever can be hit in that pose's box, which lies ahead of them whichever way they face. A thing is struck once in a swing. What it hurts is pushed back, where the swing pushes (knockback), and play stops for a few updates as it lands, where the swing stops it (stop briefly). The player stands where they are through one struck standing, and stands again when it ends. Through one struck in the air they go on moving as one falling does, are sent upward as it hurts something, where it bounces (bounce), fall on when it ends, and land out of it where they come down before then. |
| [turning_state](code-turning_state.md) | Turning around on the ground, standing or crouched. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's own move values; each update of the turn ends their momentum. When its time is up they stand, or crouch as they were, unless the turn was given something else to lead to. A crouched turn made aiming anywhere but level moves up and down as a turn in the air does (move down): gravity builds on the player's speed down through it, and the ground stops the move but not the speed, which stays with them until something sets it afresh. |
| [using_station_state](code-using_station_state.md) | Standing at a station while it works: the player does not move or act until the station is done. |
| [valued_projectile](code-valued_projectile.md) | A projectile with values of its own kind in a data file: the base of every kind that reads one. It reads them as it is launched, before its kind is told so (on launched), so a kind only says what class its values are and uses them. |
| [wall_jumping_state](code-wall_jumping_state.md) | Jumping off a wall: the player leaves it with no speed of their own across, facing as they did, gains speed by the wall jump's own move values without having to steer, and carries on so for as long as the jump is held. The game's player says when a wall has been found to jump from, and enters it. The jump's taller body is fitted as the state is entered, as any taller form is. |
| [online](code-online.md) | A mod's online code: the file `code/online/` and the mod's id, `.luau`, run because the mod is on, one for each such mod. It is stepped once each update on the game's own clock, in every mode, in the menus, on the pause screen and between rooms as much as in play, so that it may keep a connection alive; it is told what came over its connection as it is stepped, before `step`. Its code takes the place of any member it has a function for. It reaches its host and its store only once the player has allowed the mod them, and it shares text with the mod's looks, which see the game, by key (`share`, `shared`), so that what a look sees may be sent, and what is received drawn. Nothing of play is reached from it, and it is not run while play is held to the game's own, nor while a recording is played. |
| [barrier](code-barrier.md) | A solid object with health that only certain damage wears down, or that opens when told to. It stands wherever something must be got through and knows nothing about exits. Door caps, gates, shutters, breakable walls and the shell around a held item are all barriers with different settings. It can be told to "open" and "close", and can tell others when it opens. |
| [boss_encounter](code-boss_encounter.md) | What is special about a boss fight, kept apart from the boss. When the player enters its region it wakes the boss; when the boss is gone, or has recorded its fight won while it stays (`Boss.RecordWon`), it records the defeat. It asks for no music: the music of a fight and of its end is the boss's own to ask for. It does not touch the room's barriers: they hold themselves shut on a condition about this fight's fact. The boss itself knows nothing of any of this. |
| [carrier](code-carrier.md) | Something that carries the player: a lift, a platform that takes them across, a vehicle. It takes the player when they stand in its area, at once or when they ask, holds them at a place on itself, moves along a line at a pace, and at the line's end lets them go or hands them to a way out. Left at its far end, it carries them back the next time. |
| [condition_region](code-condition_region.md) | A region of the room that keeps the player in a condition (player conditions) for as long as their body is in it, and lets it go as they leave it or the room. |
| [fixture](code-fixture.md) | A thing that stands in a room and is only seen: a statue, a frame, a column, a shaft's lining. It is one thing with a picture of its own, placed in the room as any thing is, and no part of the room's tiles. It shows the timeline of its data file named by look, played from its first step as it enters the room and stepped once an update with the room's objects; a still thing's is one step. Nothing of play reads it: what is solid where it stands is the room's layout's to say. |
| [hazard](code-hazard.md) | A fixture that hits the player on contact and cannot be destroyed. |
| [hidden_area](code-hidden_area.md) | Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the places that reveal it, and shown for good from then on: for a secret hidden on the standard screen only by its edges, which a larger display would show. It covers what it hides with black, or, where black would stand out against what is about it, with a picture of the room's own repeated (cover, #4532), whatever the camera shows: what it hides is to lie where the camera never goes before a place that reveals it is reached. Revealed while the room is played it fades away; found revealed as the room is entered, by progress, by where the player arrives or by what reveals it then (revealed when), it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the room is left and come back to. With nothing that reveals it, it is never revealed: what lies past the room's edges, which the camera never goes near, covered for good, with black over a thing that stands past an edge or with the room's own tiles where the room goes on past them. Presentation alone: nothing of play reads it. |
| [item](code-item.md) | A permanent upgrade lying in a room. It grants its item type once, when the player touches it (reaches: by their body, or by a move of it tried into the item that something beside the item stopped short), records that in progress, and asks for its message. An item is just an item: one held in a shell has a barrier around it, and one hidden in the wall is behind a block, and in both cases it cannot be seen or touched until what covers it is gone. While it lies there the block it lies in is a wall to what a way out of the room is a wall to (hold block): an item's block is solid to every enemy, and only the player passes into it. It is so until the player takes the item. Its pickup ends as its message closes, on the update it was touched: until then it is shown where it lies. Then it tells what it has to tell, shows nothing for one update, and leaves the room on the next, keeping its place in the room until it does. |
| [platform](code-platform.md) | A platform: a solid that moves along a line and takes whoever stands on it along. What sets it off is a setting: nothing at all, a time passing, the player coming near, being stood on, or being told. It goes to the far end of its line at one pace, may rest there, and comes home at that pace or another, and may rest there before it goes again. It has no health and nothing hits it: one that is hit, frozen or destroyed is an enemy. |
| [spawner](code-spawner.md) | Something that produces enemies by a rule: one every so often, up to so many alive at once. Its first is there as the room is set up, among the room's enemies from its first update, as enemies placed in the room are. It makes them at its own place, or, given several places, at one of them it chooses by its rule and holds while its enemy lives. What it made may come home to it and be made again (take back). |
| [station](code-station.md) | A station: it holds the player while it works, then grants or records its result. What it does is a setting: save the game, reveal the area's map, or refill listed inventory amounts. How the player comes to use it is another: standing in it, or running against one of its sides. It may ask first, show itself working, and say when it is done. |
| [steam_vent](code-steam_vent.md) | A steam vent: a hazard whose timeline puffs a jet of steam one way and rests. It is the one owner of whether it jets now and which way (jetting, way), which its steam in depth draws by (steam jet) and a look that draws in its place is handed (seen steam vent, #5311). Whether it jets is its timeline's to say: a step that is its jet (bursting, lengthening, full) has the cue "jet" after the cue of what it covers. The way it points is its scene's to say (points), one for each way. |
| [appearing_state](code-appearing_state.md) | Appearing where a saved game is taken up: she faces out of the screen, still, answering nothing she is asked, while her suit comes to its colours and her fanfare plays, for a set number of her updates. On the last of them she is given back to herself, standing as she is (standing forward state) and still shown as her appearance left her, until she is turned. |
| [armed_station](code-armed_station.md) | A station Samus runs against, with an arm on either side of it: a map station, an energy station or a missile station. The one on the side she uses reaches out to her cannon as the station works, and draws in again. |
| [bomb](code-bomb.md) | One of Samus's bombs: it lies where it was laid until its time runs out, and then bursts. Its settings do all of that. What is its own is the bomb jump, which throws the morph ball lying against it a little before it bursts; what its burst does to the room's blocks, which is to strike the block it lies in and the four beside that one, and whatever stands there as part of the room, a door's cap or a gate, as the cartridge's blocks those are: its blast meets nothing of the room; and being thrown, as the five of a spread are: a thrown bomb falls by the gravity Samus has as it flies, bounces off the floor as high as it was thrown, turns back from walls and stops rising at a ceiling. It meets the room by its middle point alone, as the cartridge's does: the room's edge, a solid tile or block, sloped ground that holds by the middle at or under its surface, and any other slope's whole tile. |
| [bomb_burst](code-bomb_burst.md) | The burst one of Samus's bombs leaves. Its settings do all it does where it burst. What is its own is what becomes of it where a Reflec sends it on: a burst flying to the right as the explosion of her beam, or down as the explosion of her missile. That one flies as a missile does and strikes the room as one, for as long as the explosion plays, and hits as the bomb did. It holds the bomb's place, and leaves nothing. |
| [bomb_jumping_state](code-bomb_jumping_state.md) | A bomb jump: one of her own bombs going off against her throws her upward, and to one side when the bomb was off to the other. The morph ball is thrown as it is; upright, she is thrown in the pose of a jump with her arm level, facing as she did; thrown back by a hurt, she is thrown in the knockback's pose once it has run out. Its first update only sets the rise. Then she rises out of her control: thrown to a side she takes up whatever speed across she had and gains by the throw's own move values; a wall stops that speed and not the rise. The throw is over at the top of the rise, the update after gravity has slowed it past rest, or at a ceiling, and she is her own again: the ball, or in the jump she was thrown in. Ended by a ceiling she is still rising, at the speed the throw had. Near the top her input is asked again, and input that asks her for another pose ends the throw too: nothing moves her on that update, and from the next she is what it asked for. |
| [chainsaw_shot](code-chainsaw_shot.md) | A shot of the Chainsaw (Wave, Spazer and Plasma switched on together, uncharged): still, showing the charge flare's starburst in the Chainsaw's colours, spinning, it meets what it lies in as it is fired, its Wave scan opening a blue door there, and from its next update on it is gone on any update no power bomb is exploding through, as the cartridge's overread callback falls into the power bomb's. While one is, it strikes what it touches, again each time it can be struck, and strikes the blast's border with its own hit after the blast does, as the cartridge's Chainsaw runs the Power Bomb's own step. |
| [intro_egg](code-intro_egg.md) | The Metroid egg Samus finds, in the opening's flashback. When she comes near it rocks and hatches, its shell flying apart; the larva rises out of it, shedding slime, hangs a while above her, and then follows her about, crying. Once the egg's remains have lain long enough it asks for the next page, and it is gone once that has come. |
| [intro_mother_brain](code-intro_mother_brain.md) | Mother Brain as Samus remembers her, in the opening's flashback. She pulses in her tank while rings appear and drift down at Samus, one of them striking her. The fourth missile to reach her sets her blowing up, the room shaking; when that has gone on long enough she asks for the next page, and she is gone once it has come. |
| [collecting_suit_state](code-collecting_suit_state.md) | Collecting a suit: she is put at a fixed place of the screen and held there, bathed in light, while the suit is put on, and then let go from there, still facing the screen (standing forward state). Laid over a state whose movement goes on (i goes on beneath a suit), it lets her go in that movement. It lasts as long as the light (samus suit light), as the cartridge's pickup does, and the suit is first seen on her on the update the light shows it. Nothing can hurt her meanwhile, and everything else in the room waits. |
| [crystal_flash_state](code-crystal_flash_state.md) | A crystal flash: at the edge of death, lying where a power bomb of hers lay as its blast ends, with the right actions held, her ammunition is turned into energy. She is upright from its start, where she is and whatever is around her; she rises a little, through anything; one piece of ammunition at a time, missiles, then super missiles, then power bombs, becomes energy; and it finishes with her standing where it left her, in the air or not. It is no shield: what a hurt left her is ended as it begins, as its rise ends, on every update of the taking and as it lets her go, so whatever touches her while her ammunition is taken hurts her on every update, and nothing knocks her back. |
| [damage_boost_state](code-damage_boost_state.md) | A damage boost: holding the jump and the direction behind her in a knockback turns her that way and carries her off, steered like a jump by the boost's own move values, with whatever speed the knockback had given her. It lasts while the jump and that direction stay held; let go, she faces as she did and is in a plain jump. When the knockback's time runs out her rise ends, and she flies on level and falls. If she has left the boost by then, for a jump or the ground, the knockback still runs out, and ends whatever rise she is then in. |
| [drained_state](code-drained_state.md) | Drained of her strength, as Mother Brain's beam and the giant Metroid leave her. Whatever drains her says how she is: pinned in the beam, fallen to her knees, stood up, or frozen as she takes in the hyper beam. On her knees she tries to rise when Up is pressed: able to, she gets to her feet and is her own again; unable, she sinks back. She cannot move or fire until she is. |
| [elevator](code-elevator.md) | An elevator, update for update as the cartridge's. Samus arms it by standing on the blocks it rests on; a press of its way on its next turn starts the ride. It then moves each turn with Samus held above it until her own step down meets the door of its shaft. In the room the ride reaches, the elevator there starts from where rides arrive, with Samus on it, and comes back to rest before she is let go, still facing forward. One whose door the world's layout leads nowhere, which the room walls up as it comes in, takes no ride: it would carry her into a shaft no door leaves. It lays the door of its shaft and the place play begins at on it (lays), which a room's file does not place. |
| [alcoon](code-alcoon.md) | An Alcoon: a fire-breather that hides below the floor. When Samus comes near, it leaps up out of its hiding place, lands, and paces back and forth, stopping to breathe three fireballs at her when she is in front of it. Once it has paced far enough from where it hides, it hops back down. |
| [alcoon_fireball](code-alcoon_fireball.md) | One of an Alcoon's fireballs: it leaves fast and slows, across only, to a steady speed, keeping whatever rise or fall it was breathed with. Its settings do the rest. |
| [atomic](code-atomic.md) | An Atomic: a spinning ball of energy that closes on Samus a little each update, across and up or down alike. Nothing in the room stops it. |
| [baby_metroid](code-baby_metroid.md) | The giant Metroid of Tourian. When Samus comes into its room the room closes behind her. It falls on a Sidehopper and drains it, then turns on her: it hovers, then chases, clamps on and drains her nearly to nothing, slowing her as it does. Then it knows her. It lets go, hovers at her shoulders, stays near her a while as she gets up, and flies off. Shots and a spinning Samus only push it about. |
| [baby_turtle](code-baby_turtle.md) | A Baby Turtle: it crawls back and forth near where it was placed, over its mother's shell while she sleeps. Samus can stand on it; stood on, it hides in its shell, and stood on again while hiding it spins away across the room. Bumped from the side it turns round, and its mother wakes. |
| [bang](code-bang.md) | A Bang: a floating orb, a red core in a blue shell, that waits a moment, takes aim at Samus and drifts toward where she was, gathering speed; once she is well off its line it stops and aims again. Nothing in the room stops it, and no shot or bomb hurts it: each is spent on it, knocks it away and sets it growing, and once it has grown through its five sizes it bursts. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place. |
| [beetom](code-beetom.md) | A Beetom: a small leech. Far from Samus it idles, crawls and hops about by chance; near her it lunges. One that reaches her clings on and saps her energy, riding with her until she has shaken it off by changing what she holds down often enough, or has frozen it. She keeps full control all the while. |
| [bomb_torizo](code-bomb_torizo.md) | Bomb Torizo, which sits holding the Bombs until its hand crumbles. A shot only strikes it, and a bomb is nothing to it, while it sits, flashes or is in a part of its timeline shots do not break into. |
| [bomb_torizo_hand](code-bomb_torizo_hand.md) | The statue hand that holds an item out to Samus, on the cartridge the Bombs. Once crumbles when holds it crumbles away piece by piece, and when the last piece has gone Bomb Torizo wakes. |
| [botwoon](code-botwoon.md) | Botwoon: a serpent that lives in a wall full of holes. It weaves out of one hole and into another along set paths, its long body following exactly where its head went, and now and then stops with its head out to spit a fan of acid at Samus. Only its head can be hurt. As it weakens it moves and spits faster. Killed, it falls to the floor piece by piece, and the wall it lived in crumbles. |
| [botwoon_segment](code-botwoon_segment.md) | One segment of Botwoon's body: one of his shots, as the cartridge's is, holding one of the room's places for what enemies launch, and one her shots cannot destroy (dud shot). Botwoon puts it where his trail has it, each update he moves, and shows it himself. Out of his wall it touches Samus and stops her shots; inside the wall it meets neither, as it does not while it starts there. |
| [boulder](code-boulder.md) | A Boulder: it hangs out of sight until Samus passes below and ahead of it, then drops, bounces a few times, each lower than the last, and rolls on, gathering speed, until it breaks against a wall. Some break on their first landing, and some roll from the start. |
| [boyon](code-boyon.md) | A Boyon: a blob that rests until Samus comes near across, and then bounces straight up and down on the spot for as long as she stays near, always finishing the bounce it is in. It moves by whole pixels only. |
| [bull](code-bull.md) | A Bull: a floating bag of gas that waits a moment, takes aim at Samus, and drifts toward where she was, gathering speed; once she is well off its line it slows to a stop and starts again. A shot that cannot hurt it knocks it away the way the shot was going. Nothing in the room stops it. |
| [cacatac](code-cacatac.md) | A Cacatac: a cactus that shuffles back and forth along a floor or a ceiling and, now and then by chance, stops to throw its spikes out in five directions. |
| [ceres_ridley](code-ceres_ridley.md) | Ridley's fight aboard Ceres station, the baby Metroid's capsule in its claws. It hovers, then breathes fire, lunges at Samus or swoops across the room, and hovers again. After enough hits it makes as if to leave, drops the capsule, snatches it back up and flies off; if Samus's energy runs low it simply goes. Once it is gone the station's self-destruct begins, which is for others to run: it tells them so. Where play is not held to the cartridge's (cartridge play) hits kill it instead, more of them (hits to end fight): it blows apart, the capsule falls to the floor and stays there, and the self-destruct begins. |
| [choot](code-choot.md) | A Choot: it rests until Samus comes near across, waits a moment, springs straight up, and then floats back down like a leaf, swinging from side to side, to where it started. Nothing in the room stops it. |
| [chozo_statue](code-chozo_statue.md) | A Chozo statue that comes to life. It sits with a hand held out; when Samus comes down onto the hand as a ball, and what it waits for has happened, it wakes. One kind closes its hand on her and carries her off across the room, its feet breaking through what they tread on, and sets her down. The other lowers the room's liquid. Nothing hurts it and it hurts nothing; it is solid. |
| [corpse](code-corpse.md) | The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to dust, row by row, and is gone. |
| [covern](code-covern.md) | A Covern: a ghost of the Wrecked Ship. Unseen, it watches how Samus moves; when she has stood still for a while, or kept one course for a moment, it appears ahead of her, flickering in, bobs there for a time, able to hurt and be hurt, and fades away again. |
| [crawler](code-crawler.md) | A crawler: it follows the surface it is on, round every corner, and does nothing else. The Zoomers, the Zeela, the Sova, the Sciser, the Zero and the Viola are all this scene with their own data files. One that pursues turns toward Samus when it is free to; a hard enough shake of the room makes any of them let go and fall. |
| [crocomire](code-crocomire.md) | Crocomire: a great beast that cannot be hurt, only driven back. It lumbers toward Samus, spitting fire, and she can never get past it. A shot in its open mouth knocks it back a step or more; driven far enough it steps onto a bridge that gives way and drops it into acid, where it thrashes and melts. Its skeleton then comes down the river, bursts through the spike wall behind Samus, and falls apart. |
| [crocomire_fire](code-crocomire_fire.md) | A ball of Crocomire's fire. Its first move is straight across at the speed it is launched at, stopping short of a block but carrying on all the same; from its next update it flies at the speed Crocomire aims it at, across and then down, and is gone without a trace where a block stops it either way. |
| [crocomire_spike_piece](code-crocomire_spike_piece.md) | One piece of the spike wall Crocomire's skeleton breaks through. It is thrown up and falls, gathering speed across faster and faster up to its own limit, and bursts into dust on the floor. It harms nothing. |
| [dead_sidehopper](code-dead_sidehopper.md) | The Sidehopper the giant Metroid feeds on. It is alive when Samus arrives, hopping across the room, and goes on hopping with the Metroid on its back; then the life drains out of it, its colour going a shade at a time, and it is a husk: solid, and crumbling to dust when Samus comes to rest against it, shoots it or touches it. One placed already dead is a husk from the start. |
| [dead_torizo](code-dead_torizo.md) | The husk of the Torizo that lies before Mother Brain. It is solid, and a great one: Samus brushing any part of it is pushed off and sets it crumbling, as a shot or a bomb does, and as her coming to rest against it does after a moment. As it crumbles it sinks, and a heap of sand gathers where it lay. |
| [diver](code-diver.md) | A diver: it hangs still until Samus comes within reach to either side, winds up, and dives straight down, drifting toward her, until it meets the ground. There it burrows in, throws up a burst of debris, and is gone. The Skree and the Metaree are both this scene with their own data files. |
| [dragon](code-dragon.md) | A Dragon: a seahorse that lives in lava. It waits below the surface, rises facing Samus, spits three fireballs that arc toward her side, waits, and sinks again. Its wings beat all the while, drawn as a second visual. |
| [draygon](code-draygon.md) | Draygon: the great crustacean of Maridia. After its brood has danced it swoops down across its chamber from either side, or swims slowly through spitting goop that sticks to Samus and slows her. A slowed Samus it seizes, carries to the middle, and spirals upward with, lashing her with its tail, until she struggles free. Its wall cannons fire all the while. Each hit makes its swoops steeper. If Samus grapples a broken cannon while it holds her, the current runs through them both and it takes far more than she does. Dead, it drifts to the floor, its brood gathers over it, and it sinks away. |
| [draygon_cannon](code-draygon_cannon.md) | One of the cannons in the walls of Draygon's chamber. Behind its shield only what its data lets through harms it: a few missiles, or one super missile. Draygon has it fire at Samus. Broken, it spits sparks: it hurts to touch, and a grapple beam takes hold of it and drains her for as long as she holds on, which is Draygon's undoing. |
| [draygon_cannon_shot](code-draygon_cannon_shot.md) | A shot from one of the cannons in Draygon's walls. It gathers at the muzzle until the cue "fire" of its timeline, and then flies the way it was aimed when it appeared, until it has left the chamber. Its first move is the one after the cue, which comes once the update's move is made. |
| [draygon_goop](code-draygon_goop.md) | A gob of Draygon's goop. It flies straight; coming near Samus it sticks to her, and each one stuck halves her speed across again. A stuck one wears off after a while, or is thrown off by anything her body alone can hurt with. A power bomb's blast clears every one it reaches and frees her of them all. Its settings say what a shot does to it in flight and what it may leave. |
| [drifter](code-drifter.md) | An enemy that drifts after Samus as the cartridge's floating ones do (cartridge drift): it takes a line toward her and goes along it past everything in the room, its speed changing every so many updates by a gain that itself changes. What the drifters share is here: bull, bang and mouth creature each say when it aims, how it gathers speed and how it stops. |
| [dud_shot](code-dud_shot.md) | A still shot of an enemy's that her shots cannot destroy, as the cartridge's indestructible dud is: it does not move itself, the enemy that fired it placing it; it touches Samus; and it stops her beams and missiles with the dud's sound and takes nothing from them, in the room's pass of her shots against the enemies' shots. A plasma shot goes on through it, sounding the dud all the same; a bomb and what she strikes with her body never meet it. An enemy whose shot meets Samus and her shots only some of the time says when (meets). |
| [evir](code-evir.md) | An Evir: a seahorse that bobs up and down in the water, facing Samus, and throws the spine ball it holds at her when she comes near. The ball is an enemy of its own, which grows back in the Evir's grip once it has flown far out of view. The Evir's arms are a second visual. |
| [evir_spit](code-evir_spit.md) | An Evir's spine ball. It sits in the Evir's grip until Samus comes near across, flies straight at where she was, and once far out of view grows back in the grip. |
| [eye_door_eye](code-eye_door_eye.md) | The eye that guards an eye door. It stays shut until Samus comes near, then opens and watches her, spitting at her three times before it blinks; right in front of it, it keeps its lid down. Only missiles hurt it, and only while its lid is up: three, or one super missile, destroy it. Its door's cap is held shut for as long as it lives. |
| [eye_door_spit](code-eye_door_spit.md) | What the eye of an eye door spits. It forms in front of the eye, then flies at where Samus was, gathering speed all the way, and bursts on terrain, its eye destroyed or not. A shot stops it where it is in a cloud of fire, which its settings play as its end. It harms her at a touch from the update it is spat, forming, flying and bursting alike, as the cartridge's does, which is never told to pass her by. |
| [eye_door_sweat](code-eye_door_sweat.md) | A drop of the sweat of an eye door's eye. It is thrown out and falls, gaining speed downward each update. A wall across only stops its way across and a ceiling its rise; it ends where it comes down onto terrain, leaving its splash there. Ending on Samus it is simply gone. |
| [face_block](code-face_block.md) | A face block: a carved face in the rock that does nothing until Samus has the Morph Ball. From then on it glows, each with a glow of its own, and turns its eyes to her the first time she comes near on the side it watches. It is solid to her, a block wide and high; her shots and bombs take no notice of it and fly on, her grapple's line is stopped by it, and nothing harms it. |
| [fake_kraid](code-fake_kraid.md) | The small Kraid that guards the way to the real one. It always faces Samus and shuffles to and fro, turning about at walls and every few steps; now and then it stops to spit two gobs in an arc, and all the while spikes fly from its belly, one row after another. Killed, it scatters what it drops. |
| [falling_spark](code-falling_spark.md) | A falling spark, dripped by a Spark: it falls, drifting a little to one side and leaving a trail, and where it meets the floor it skips up and skitters off sideways, four times as fast, until the timeline it skitters by ends. |
| [fireflea](code-fireflea.md) | A Fireflea: a glowing insect that bobs up and down, or circles, lighting its room. Touching Samus hurts her and kills it; and each one that dies, however it dies, makes the room darker. |
| [fly](code-fly.md) | A fly: it wheels in a figure of eight until Samus comes near across, then dives at where she is, pulls out as it passes her height, climbs away for as long as it dived, and after a short rest may dive again. The Mellow, the Mella and the Maridia fly are all this scene with their own data files. Nothing in the room stops it. |
| [fune](code-fune.md) | A Fune or a Namihe: a stone face in a wall that spits a fireball straight out across the room. A Fune spits on a steady beat; a Namihe spits whenever Samus is level with it. |
| [gamet](code-gamet.md) | A Gamet: a pipe bug that comes out five at a time. When Samus stands near and above their pipe all five rise to her height, spread out above and below one another, and fly off at her one after another. One of the five leads: it watches for Samus and sets the others off. Any that leaves the view is back in the pipe, and the five come out again only once all are back. |
| [geega](code-geega.md) | A Geega: a pipe bug that flies out sideways. When Samus is in front of its pipe it waits a moment and flies out at her; as it nears her it dips and climbs back in one swoop, and flies on. Out of view, it is back in its pipe. |
| [golden_torizo](code-golden_torizo.md) | The Golden Torizo, which drops from above when Samus walks under it. Beyond what any Torizo does, it dodges missiles, catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps jumping, and shows its health in its colours. |
| [growing_shutter](code-growing_shutter.md) | A shutter that grows out of the wall, a section at a time, until it is four sections long. It waits for a set time or for Samus to come near, and then grows up or down. It is solid, and one growing upward lifts Samus when she stands on it; it pushes no one out of its way, up or down. |
| [hibashi](code-hibashi.md) | A Hibashi: a jet of flame that bursts up out of the lava, again and again, with a rest between. Only the flame itself hurts, so the part of it that hurts grows as the jet climbs. |
| [hopper](code-hopper.md) | A hopper: it crouches on a floor or hangs from a ceiling, then hops toward Samus, a small hop or a big one by chance, and settles before the next. The Sidehoppers and the Dessgeegas, large and small, are all this scene with their own data files. |
| [husk](code-husk.md) | A husk the giant Metroid has drained: it lies until something disturbs it, Samus coming to rest against it, after a moment, or at once whatever its kind says, and then crumbles to dust, row by row, and is gone. What the husks share is here: corpse, dead sidehopper and dead torizo each say how they lie and where their dust rises. |
| [kago](code-kago.md) | A Kago: a hive that sits where it is. Every shot or bomb that lands on it shakes the room and brings out a bug; after enough of them the hive dies as an enemy does, in its death and with its drop, as the cartridge's kills it ($A8:ABC0). A power bomb's blast only hurts it, and enough of them destroy it. The bugs are its shots (kago bug), fired by the name "bug". It is solid to Samus, who is stopped by it and can stand on it. Its touch takes no energy and is a touch all the same: a Samus who has sunk into it, as by curling up just above it, is left safe for a while and knocked back if her state lets her be. |
| [kago_bug](code-kago_bug.md) | One of the bugs a Kago lets out, which is one of the enemies' shots, as the cartridge's is: it waits on the ground for a moment, jumps, a random height and usually back toward its hive, falls, and waits again. Until it has got clear of its hive Samus's shots pass it by; after that any shot of hers that comes to stand in its square of the room shoots it down: it bursts where it is, still hurting to the touch, and as the burst ends it leaves its drop and is gone, as its settings have it. Touching Samus hurts her and is the end of it. |
| [ki_hunter](code-ki_hunter.md) | A Ki-Hunter: a wasp. With its wings it patrols back and forth, bobbing, and swoops down in an arc through where Samus stands. Hurt badly enough it loses its wings, which flutter to the ground, and from then on it hops after her and spits acid when she is near. Some are placed without wings. |
| [ki_hunter_acid](code-ki_hunter_acid.md) | A Ki-Hunter's spit of acid: it gathers at the mouth, shoots forward, and falls in an arc. A wall stops it going across; the floor splashes it. |
| [kraid](code-kraid.md) | Kraid. It rises out of the floor in a hail of rocks, and at first shows only its upper half: it thinks, roars and spits rocks, lunges forward and backs off, and swings its arm. Shots at its body do nothing but make its eye glow and its mouth open; only what goes into the open mouth hurts. With an eighth of its health gone it rises to its full height through the ceiling, and from then on walks to and fro, fires the spikes from its belly, which can be ridden, and flicks its nails across the room. Dead, it sinks back into the floor, the platforms crumbling after it. |
| [kraid_lint](code-kraid_lint.md) | One of the three spikes in Kraid's belly. Once Kraid stands at its full height each, in its turn, pushes out of the belly, flashes as it gathers, and fires across the room, to be loaded again after a while. A spike in flight is a platform Samus can ride; its point knocks her back and hurts her, once for each time it comes out. A touch of Kraid's arm sets the lowest one off at once. |
| [kraid_nail](code-kraid_nail.md) | One of the two nails Kraid flicks off. It sets off a while after it is placed, even while Kraid is still rising, and again a while after Kraid has grown to its full height. It drifts across the room on a slant, turning back from the walls, the floor and ceiling, and Kraid's own body. As likely as not one starts from the far left instead, waiting there unseen until the top spike has passed. It can be shot down, and breaks on Samus when it hits her; another follows. |
| [kraid_rock](code-kraid_rock.md) | A rock of Kraid's: one spat from its mouth, one thrown up as it breaks through the floor, or one shaken loose from the ceiling. It falls faster and faster, drifting across as it goes, and is gone when it meets terrain. Its settings say whether a shot breaks it and what it may leave. |
| [kzan](code-kzan.md) | A Kzan: a spiked crusher that hangs from the ceiling. It waits, drops faster and faster to the bottom of its run, rests there, and climbs slowly back. Its top can be stood on, and carries whoever stands there; its underside hurts. |
| [magdollite](code-magdollite.md) | A Magdollite: a creature of lava. Its head watches Samus from the surface; when she comes within range it sinks, and a pillar of lava with a hand on top rises as high as she stands and flings blobs of lava at her, then sinks back, and the head comes up again. |
| [mama_turtle](code-mama_turtle.md) | The Mama Turtle: asleep in her shell, a rounded hill that Samus and the babies can walk over. Bother one of her babies and she wakes, comes out, and spins about the room, bouncing off the walls. Samus can ride the spinning shell, which then climbs high into the room before falling back. |
| [metroid](code-metroid.md) | A Metroid: it homes in on Samus, clamps onto her head, and drains her energy for as long as it holds. Shots only knock it back; ice freezes it once enough has landed, and only missiles hurt it while it is frozen. A power bomb's blast hurts it frozen or not. A bomb set off while it holds her shakes it loose. |
| [mochtroid](code-mochtroid.md) | A Mochtroid: a failed copy of a Metroid. It homes in on Samus and, while it touches her, creeps along with her and takes a bite of her energy every so often. It never clamps on, and shots hurt it as they would anything. |
| [mother_brain](code-mother_brain.md) | Mother Brain. At first she is a brain in a glass tank, behind the Zebetites, with her turrets and Rinkas firing; only missiles hurt her, and they must break the tank too. Beaten there, she seems to die: the room goes grey, her tank's pipes fall away, and she drops to the floor, where a body rises under her. Then she walks, and attacks with rings from her mouth, bombs, a beam from her eye and a beam from her hand, until what happens next is told in the rest of her fight. |
| [mother_brain_baby](code-mother_brain_baby.md) | The giant Metroid that comes to Samus's aid against Mother Brain. It swoops in as her last beam fires, latches onto her head and drains her until she stands lifeless; then it flies to Samus and gives her energy back. When Mother Brain wakes and fires on them it shields Samus until it can take no more, lets go, and charges; her last volley kills it. As it falls Samus takes in what it leaves her, the hyper beam. |
| [mother_brain_bomb](code-mother_brain_bomb.md) | One of the bombs Mother Brain spits. It drops to the floor and bounces along it, each bounce lower than the last, turning back at the far wall; after its last bounce it bursts, and fire races away along the floor both ways. Samus's shots pass it by; only the burst of one of her bombs destroys it, which it looks for itself at the start of each of its turns ($86:C564), and then it may leave something behind. |
| [mother_brain_ceiling_pipe](code-mother_brain_ceiling_pipe.md) | A pipe from above Mother Brain's tank, let go as her seeming death brings the tank down: one of her shots, as the cartridge's is. It falls itself through everything, faster each update, and ends in its smoke at the floor it falls to. Its touch knocks Samus back for no damage, and it goes on. |
| [mother_brain_drool](code-mother_brain_drool.md) | Something that hangs from Mother Brain's head and goes where it goes: a drop of her drool, which lets go, falls and splashes on the floor, or one of the sparks of the beam she is gathering, which stays with her until it ends. |
| [mother_brain_glass](code-mother_brain_glass.md) | The glass of Mother Brain's tank. Missiles and super missiles that strike it count against it, and so do shots that land on Mother Brain's head inside it. As the count rises it cracks, and at some counts a pane bursts and throws shards; with the last burst it is gone for good, and Mother Brain is open to the room. |
| [mother_brain_glass_shard](code-mother_brain_glass_shard.md) | A shard thrown as a pane of Mother Brain's glass bursts. It flies up and falls back through everything, and is gone once it has fallen out of the room's top screen. Each update it may shed a sparkle somewhere about it. It shows its looks the cue "mother_brain_glass_shard_thrown" where it is thrown, and a look may draw it in its place by its data file's name. |
| [mother_brain_hand_beam](code-mother_brain_hand_beam.md) | The glow at Mother Brain's hand as she fires its beam, and each piece of the beam. Each "piece" cue of its timeline has her lay down the next piece of the beam; "end" takes it away. |
| [mother_brain_ring](code-mother_brain_ring.md) | One of the rings Mother Brain breathes. It sits at her mouth a moment, harmless, and then flies straight. It bursts on Samus, on the giant Metroid that shields her, and, with a jolt, where it leaves the fighting floor. |
| [mother_brain_turret](code-mother_brain_turret.md) | One of the turrets in the ceiling of Mother Brain's room. While it is in view it turns, a step at a time, to and fro between the two ways it is allowed to point, and every so often fires the way it points. Nothing harms it; when Mother Brain's tank breaks she has them all put out. |
| [mother_brain_turret_bullet](code-mother_brain_turret_bullet.md) | A bullet from one of the turrets in Mother Brain's room. It flies straight and is gone without a trace once its middle is in a block. It stops Samus's shots only on every other update, from its first. Shot, it becomes its smoke where it is: the smoke holds still, stops no more shots, and harms Samus until it touches her or plays out. Touching Samus unshot, it becomes its smoke too but lives on: it moves once more, then holds still, harms her again whenever she can be hurt, starting its smoke over each time, and stops shots or not as it did on its last move. |
| [mouth_creature](code-mouth_creature.md) | A mouth creature: a mottled, floating ball that is mostly mouth. It waits a moment, takes aim at Samus and drifts toward where she was, gathering speed, and once she is well off its line it stops and aims again. Its mouth opens as it nears her; wide open, it bites her by touching her, draws back a little way and comes on again. Nothing in the room stops it, and shots hurt it as they do an ordinary enemy. The cartridge has its pictures alone, and no room of this game places it: it is here for mods to place. |
| [multiviola](code-multiviola.md) | A Multiviola: a ball of fire that travels in a straight line and bounces off whatever it meets. It keeps a heading and takes its speed afresh from it on every update; a wall or a floor turns the heading, and meeting a wall it does not move up or down in that update. |
| [ninja_pirate](code-ninja_pirate.md) | A ninja Space Pirate: it holds one of two posts at either end of a room. Roused, it throws its claws at Samus, kicks her if she comes close, somersaults to its other post when she stands between them, and from there dives at her with a kick and runs back. A shot coming near makes it flinch out of the way. |
| [norfair_ridley](code-norfair_ridley.md) | Ridley's fight in its lair in Norfair. Once it has shown itself and the lava has risen it picks its attacks by what Samus is doing: a long swoop across the room; bouncing on its tail like a pogo stick, breathing fire every other bounce; sweeping from wall to wall when she spin jumps; or lunging to seize her, carry her up and drop her. A power bomb sends it lunging at once, or out of the blast's way. The more it is hurt the harder it flies. With its health gone it fights on until a lunge takes hold of her or ten have missed; then it roars, blows apart, and the lava drains away. |
| [nuclear_waffle](code-nuclear_waffle.md) | A Nuclear Waffle: a chain of fire that leaps out of the lava, sweeps over in a great arc and plunges back in on the far side, then waits and does it again. Nothing harms it. Shots pass its head by and stop dead on the four links that burn, which are its shots "link" (nuclear waffle link), as the cartridge's are; the links between those are only seen. |
| [nuclear_waffle_link](code-nuclear_waffle_link.md) | One of the four burning links of a Nuclear Waffle's chain: one of its shots, as the cartridge's is, holding one of the room's places for what enemies launch, and one her shots cannot destroy (dud shot). The Waffle puts it where its sweep has it, each update, and shows it itself. |
| [oum](code-oum.md) | An Oum: a great snail in a boulder of a shell. Dropped into the room it bounces to rest, and when Samus comes close it rolls, back and forth between walls. She can stand on it and ride its bounces, lean on it to stop it, or be pushed along ahead of it. Now and then, when she is near, it turns to her and lunges out of its shell on a jet, which is the only time its touch hurts. |
| [owtch](code-owtch.md) | An Owtch: a spiny shellfish that crawls back and forth along the sand, and now and then, by chance, burrows under it for a while and comes up again heading either way. Its shell turns shots and bombs away except while it walks left. |
| [phantoon](code-phantoon.md) | Phantoon: the ghost that haunts the Wrecked Ship. It fades in among a ring of flames, then drifts in a figure of eight dropping flames, unseen to shots, until it opens its eye; only then can it be hurt. Hurt, it turns solid and swoops at Samus; left alone, it shuts its eye and comes back with a rain of flames. A Super Missile in the eye enrages it into throwing rings of flame from the top of the room. Dead, it bursts and fades, and the ship's power comes back. |
| [phantoon_flame](code-phantoon_flame.md) | One of Phantoon's flames. Phantoon tells each what to do: ring it at the start of the fight and close in; fall from its mouth, bounce and burn out; spiral or fan out from it; or hang in a row and rain down. Its settings say whether shots put it out and what it may leave. |
| [pipe_bug](code-pipe_bug.md) | A Zeb or a Zebbo: a bug that lives in a pipe. When Samus stands near and above its pipe it rises out, up to her height, and shoots off across the room at her. Once it has flown out of view it is back in its pipe, and after a pause is ready again. |
| [pirate_claw](code-pirate_claw.md) | A claw thrown by a ninja Space Pirate: it flies out, slowing to a stop, and comes back the way it went, gathering speed, sinking a pixel each update all the while. Its settings let it through terrain. Its flight begins with the move after the cue "throw" of its timeline, which comes once it has moved; and it is gone once a move of its flight leaves it outside the enemies' view, which only its flight asks, so one thrown from outside the view lasts the turn after it is thrown. |
| [polyp](code-polyp.md) | A Polyp: a vent in the floor of a lava cave that lobs glowing rocks up into the air while Samus is near, each a random height and drift, with a random wait between. The vent is the room's own; nothing of the Polyp is drawn, as the cartridge places it hidden. |
| [polyp_rock](code-polyp_rock.md) | A rock lobbed by a Polyp: it rises, slowing, from the place on the speed curve the Polyp gave it, and falls back faster and faster, drifting across all the while. Its settings carry it across and let it through terrain. |
| [powamp](code-powamp.md) | A Powamp: a little creature under a balloon. It rests, puffs its balloon up, drifts up a way, wobbling, lets the air out and sinks back. The grapple beam can latch onto it, and while it is held it climbs further and stays up. When it dies its balloon swells and it bursts into eight spikes. |
| [puyo](code-puyo.md) | A Puyo: a blob that hops toward Samus, resting between hops. Near her it hops higher, and chance makes its next hop small, big or long. A hop that meets a wall or a ceiling drops straight down, bounces once, and is followed by one giant hop before it goes back to its ordinary ones. |
| [reflec](code-reflec.md) | A Reflec: a mirror that hangs where it is placed, facing one of eight ways, and turns Samus's shots another way. A beam, a missile or a super missile goes on as a mirror along its face sends it, launched anew from where it met the Reflec. One that flies along its face is spent on it as a dud. The burst of a bomb is a dud on it too, or is sent flying to the right or straight down. Nothing harms it, and it does not harm her. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place. |
| [ridley](code-ridley.md) | Ridley. It fights twice, aboard Ceres station and in its lair in Norfair, and is one enemy set up for one or the other. Both fights share what is here: a body that flies with a weight of its own, wings that beat faster the faster it goes, a tail that sways and lashes, fireballs from its mouth, the way it first shows itself, eyes in the dark and then the rest, and the way it dies, which has a file of its own. What it does with them in each fight is told beside this, a file for each. |
| [ridley_fire](code-ridley_fire.md) | A piece of Ridley's fire: a fireball (ridley fireball), the flare it leaves where it strikes (ridley flare), or a flame racing along the surface (ridley flame). What the three share is here: each moves itself, is brought to rest and taken away by its timeline, and carries what its flames do. |
| [ridley_fireball](code-ridley_fireball.md) | One of Ridley's fireballs. It flies straight until it meets terrain. The first of a burst then leaves a flare where it struck (ridley flare), which sends a flame racing away each way along the surface. |
| [ridley_flame](code-ridley_flame.md) | A flame of Ridley's fire. It leaps one step along its surface as it appears and burns there; its timeline's cue "next" leaves another behind it, a few times over, and it dies where it runs into terrain. |
| [ridley_flare](code-ridley_flare.md) | The flare a fireball of Ridley's leaves where it strikes, or a bomb of Mother Brain's as it bursts: it stays where it is, and its timeline's cue "flames" sends a flame racing away each way along the surface (ridley flame). |
| [rinka](code-rinka.md) | A Rinka: a ring of fire that swells out of its source, hangs a moment, and then flies straight at where Samus was, until it has left the view. Its source makes another. |
| [rinka_spawner](code-rinka_spawner.md) | A source of Rinkas that shares a set of places with the other sources in its room, as those in Mother Brain's room do. Each Rinka forms at one of the places: the source's own if it is in view and no other source is using it, otherwise the first in view that is free, otherwise the first that is free at all; the place it takes is its own from then on. Its first is chosen by the view as the room was set up, as the cartridge's door loader reserves it, and a Rinka of its that leaves its window is placed anew at once, by the view then (place anew). Told to "stop", it puts its Rinka out and makes no more. The view is the part of the room play goes by: the cartridge's, and the display too without TAS SYNC (play view, #4568). |
| [rio](code-rio.md) | A Rio: it hovers until Samus comes within reach across, then swoops down at her in an arc. If the swoop bottoms out above her it drifts on toward her until it is level with her. Then, or on meeting anything solid, it climbs back up until it meets the ceiling, and settles again. |
| [ripper](code-ripper.md) | A Ripper: it flies straight across at a steady speed and turns back at walls. The plain Ripper, the Jet Ripper and the Grapple Ripper are all this scene with their own data files. One placed with patrol bounds turns back at them too, and one whose data says so can be latched onto by the grapple beam, which holds it still and flashing. |
| [sbug](code-sbug.md) | An Sbug: a tiny harmless bug that sits still until Samus comes near and then scurries off through everything, straight, or zigzagging, or in short dashes with a wait after each. |
| [shaktool](code-shaktool.md) | Shaktool: a digging machine, a chain of seven parts with a saw at each end and its head in the middle. One saw stays put while the rest of the chain curls round it and straightens out ahead; when the far saw meets a wall the chain pauses, each part nodding in its turn, and either turns end for end or curls back the other way. Its far saw cuts through what it is made to cut as it moves, and so it digs its way along. Only its saws can be shot, each with health of its own: its arms and its head take no notice of Samus or her shots, as the cartridge's do. The first saw destroyed takes the whole machine with it. It has an attack, which the cartridge holds and cut off from ever beginning ($AA:DAE4, $AA:D99F), and which it makes only where attacks says so, for mods: now and then as it curls, the chain stops, its head recoils and fires three orbs the way it points, and its arms recoil after it, before it goes on. |
| [shaktool_orb](code-shaktool_orb.md) | One of the three orbs of Shaktool's attack. The first flies the way it was fired until it meets the room's blocks or Samus, and is gone. The other two, which hurt nobody, wait where they were fired until their timeline's cue "set_off", fly after it, and are gone once it is. |
| [shutter](code-shutter.md) | A shutter: a solid slab that slides up or down a set way and stops, and Samus can ride. What sets it off is a setting: time passing, Samus coming near, nothing at all, or being struck, once or every time. It may rest at each end and go back. The shootable shutter, the Kamer and the shutter that can be destroyed are all this, with their own settings and data; the one that can be destroyed has health like any enemy. A power bomb's blast strikes any of them and harms none. |
| [skultera](code-skultera.md) | A Skultera: a fish that swims across the room, bobbing up and down in a wave, and turns round, taking a moment over it, whenever anything is in its way. |
| [space_pirate](code-space_pirate.md) | A Space Pirate of any kind. What Samus and her shots meet of one is not one box about its middle but the boxes of the picture it shows: a narrow one down its body and a small one where its claw is, or one box in a somersault. |
| [spark](code-spark.md) | A Spark: a crackle of electricity on broken machinery. It hurts to touch and cannot be destroyed. One kind is always live; one flickers on and off; one only drips falling sparks from where it sits. |
| [spore_spawn](code-spore_spawn.md) | Spore Spawn: a great pod hanging on a stalk from the ceiling of its chamber. It lowers itself, then swings in a figure of eight, shut tight, while the ceiling rains spores; every so often it stops and opens, and only then can its core be hurt. Each hurt sends it swinging the other way, faster once it is weak, and shows how hurt it is in its colours. Killed, it drifts back to the middle, hardens into a husk Samus can climb, and the ceiling above it crumbles. |
| [spore_spawn_spore](code-spore_spawn_spore.md) | One of Spore Spawn's spores: it drifts down from the ceiling along a set, wavering path, to one side or the other, and is gone when it reaches the floor. Shot, it bursts where it is and drifts no further: harmless from the burst's second update, and leaving what its settings say it may drop as the burst ends. |
| [squeept](code-squeept.md) | A Squeept: it leaps straight up out of the lava, trailing flame, flips over at the top, and falls back in, again and again, each leap one of four heights picked by chance. Nothing in the room stops it. |
| [squeept_flame](code-squeept_flame.md) | The flame a Squeept trails as it rises (squeept), a thing of the room in its own right as the cartridge has it: placed right after its Squeept, it takes its turn among the enemies after it, and only within the window enemies take their turns in, by where the flame itself last stood. On a turn it draws a random number nothing uses and then goes to its Squeept: unseen while the Squeept is frozen or not rising, and otherwise shown as far down the room as the Squeept is. Out of the window it stays where it was and draws nothing, though its Squeept leaps on. Nothing hits it and it touches nothing. |
| [stoke](code-stoke.md) | A Stoke: a miniature Crocomire that walks back and forth, turning at walls and where the floor ends, and now and then, by chance, stops to spit a fireball the way it faces. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place. |
| [swooper](code-swooper.md) | A swooper with a tail of flame: it perches until Samus comes within reach across and chance lets it go, then swoops down at her in an arc, and climbs back up until it meets the ceiling. The Geruta and the Holtz are both this scene with their own data files. Its flames are a thing of the room in their own right, placed after it (swooper flames): it only says which flames it shows and how far below it they lie. |
| [swooper_flames](code-swooper_flames.md) | The flames of a swooper's tail (swooper), an enemy of their own as the cartridge has them: placed right after their swooper, they take their turn after it, and only within the window enemies take their turns in, by where the flames themselves last stood, unless the room lists them to act out of it. On a turn they draw a random number nothing uses and then go to their swooper: unseen while it shows no flames, and otherwise put as far below it as it says, playing the flames it says. Out of the window they stay where they were and draw nothing, though their swooper flies on. No shot meets them and they touch nothing; a power bomb's blast reaches them as it reaches any enemy, by where they stand, and hurts them: the hurt holds their turns off as it would their swooper's, and they act out of the window from then on. Emptied of energy so, they die as their swooper would. |
| [torizo](code-torizo.md) | A Torizo: a Chozo statue that comes to life, of which there are two, each a class of its own that says what is its alone (bomb torizo, golden torizo). Bomb Torizo sits holding the Bombs until its hand crumbles; Golden Torizo drops from above when Samus walks under it. Both walk at her, turning when she gets behind them, and from their timelines spew orbs, throw sonic booms and jump back when she comes close. Bomb Torizo swipes at her when she is behind it, and loses its gut and then its face as its health runs down. Golden Torizo dodges missiles, catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps jumping, fires beams from its eyes, staggers when stunned, and near death lets eggs out of its chest. |
| [torizo_drool](code-torizo_drool.md) | A drop that falls from a hurt Torizo, or a gob thrown from its broken gut. It hangs where it forms until the cue "fall" of its timeline, then falls, slowing across as it goes, and splashes on what it meets. |
| [torizo_egg](code-torizo_egg.md) | An egg from Golden Torizo's chest. It bounces about, turning at walls, until it hatches; the hatchling charges level, faster and faster, the way the egg was last going, drops where a wall stops it, and breaks on the floor. |
| [torizo_eye_beam](code-torizo_eye_beam.md) | A beam from Golden Torizo's eyes: it flies straight and bursts on what it meets. Where one bursts on the floor, flames follow if the Torizo is letting them burn when the cue "floor_flames" of its timeline comes. |
| [torizo_fragment](code-torizo_fragment.md) | A piece of the statue hand that held the Bombs: it hangs where it broke off until the cue "fall" of its timeline, then falls at the speed it was let go with and lies where it lands. |
| [torizo_orb](code-torizo_orb.md) | An orb a Torizo spews. Bomb Torizo's arcs down and bursts on the first wall or floor it meets. Golden Torizo's bounces off walls and along the floor, each bounce half the last, and bursts when it has all but stopped. Shot down, it may leave a pickup, as its settings say. |
| [torizo_sonic_boom](code-torizo_sonic_boom.md) | A sonic boom a Torizo throws: it flies level, faster and faster, and breaks on the first wall. |
| [torizo_super_missile](code-torizo_super_missile.md) | A super missile Golden Torizo has caught. It stays in the Torizo's raised hand until its timeline has it thrown: the cue "aim:right" or "aim:left" points it at Samus, or straight away from her if she is not on that side, and "throw" lets it go. It arcs down and blows up on the first wall or floor it meets. |
| [tripper](code-tripper.md) | A Tripper, or one of the plain platforms that behave like it: it glides back and forth between walls, and Samus can ride it. Under her weight it sinks, faster and faster; when she steps off it climbs back to where it rides. |
| [walking_pirate](code-walking_pirate.md) | A walking Space Pirate: it patrols a stretch of floor, turning at walls, ledges and the ends of its beat. When Samus is level with it, it stops and fires three lasers at her, high, middle and low. Some flinch when a shot comes near. |
| [wall_pirate](code-wall_pirate.md) | A wall Space Pirate: it clings to one wall of a shaft, climbing up and down by chance. When Samus is level with it, it fires a laser across at her and leaps in an arc to the wall opposite. |
| [waver](code-waver.md) | A Waver: it flies across the room rising and falling in a wave, turns round at walls, and rolls over once in every half wave. A floor or ceiling in its way turns the wave back on itself. |
| [work_robot](code-work_robot.md) | A Work Robot of the Wrecked Ship. With the power off it stands dead, a solid thing to climb on. With the power on it tramps back and forth, turning at walls and ledges, and fires lasers level, up and down as it goes. It cannot be destroyed, but a shot makes it flinch and holds its fire for a while, and Samus can ride on its head. |
| [yapping_maw](code-yapping_maw.md) | A Yapping Maw: a mouth on a long neck, rooted in the floor or the ceiling. When Samus comes within reach it darts out at her; if it catches her it holds her, helpless, while it draws back and chews, and then lets her go, at the end of the update, once she has been held through her move of it, as the cartridge's Maw acts after Samus. Frozen or killed, it lets go at once. |
| [yard](code-yard.md) | A Yard: a snail that crawls round whatever it clings to, stopping at each corner to turn. When Samus looks its way it shuts itself in its shell. She can stand on it; running into it kicks it flying, and a shot knocks it into the air too. Kicked, it bounces to rest and then comes after her in a temper, crawling fast, until it has touched her. |
| [zebetite](code-zebetite.md) | The Zebetites: the living barriers before Mother Brain. Only one stands at a time. It mends itself a little every update, so it falls only to a quick run of missiles. A hit that empties its health fells it, and it falls on its next turn of its own, which the hit's hurt holds off, standing as it is until then; then the next one along takes its place, and how many have fallen is remembered for good. Some are a single column, some a pair of stubs, one above and one below: the upper is the Zebetite, and it makes the lower on its first turn, as an enemy of its own, as the cartridge's makes its linked half. The two share their health: a hit on either leaves both at what it left the one struck, and both mend; the lower, emptied, simply falls, and the upper's fall brings on the next. |
| [zoa](code-zoa.md) | A Zoa: it lies hidden until Samus comes near across, rises until it is level with her, and then shoots across the room the way she was, faster and faster. Once its middle has left the enemies' view it is back where it started, hidden again. Nothing in the room stops it. |
| [facing_forward_state](code-facing_forward_state.md) | Facing forward and still, in the hands of something else: in her gunship or on her way into or out of it, or on the pad that sets her down in Ceres. She does nothing and goes where she is put until she is let go. |
| [grabbed_state](code-grabbed_state.md) | Seized and carried by something, as Draygon carries her: she goes where she is taken and cannot move, but can still aim and fire. Her struggle against what holds her is the grip's, which goes on whatever she does in it (grip). |
| [grapple_locked_state](code-grapple_locked_state.md) | Held in place by the grapple beam, as the cartridge holds her when the line takes hold fired level or downward from a body that is not moving up or down: she does not swing. She is put where the line's end is, less where a line fired so leaves a standing body, and stays there, standing or crouched as she was, for as long as the attack is held and the line holds. Then, on the update after, the line ends and she stands or crouches again with her speeds cleared; she does not move meanwhile. |
| [grapple_released_state](code-grapple_released_state.md) | Her flight after letting go of a swing on the grapple beam, as the cartridge flies her: it is not a jump. It begins on the update the swing lets go, with the speeds the swing gave her, and moves her on that update too. Her speed across only slows, by the release's own move values, whatever is held; her speed up wears away under gravity. It is over, and she is in an ordinary jump from the next update, once her rise has passed its top, on any update she moves down, or at a ceiling, and at once when she fires her grapple's line again. A flight over on the update it begins leaves her where she is on the next, and she is in the jump from the one after. On the update it begins she is still shown as she swung, and the view still follows her as it followed the swing's last update: slowly, if the swing was turning fast. A knockback waits through its first two updates, as it waits through the swing, and through those two her body is still the swing's. She faces as she swung until its first update has moved her, so the speed across the swing gave her carries her that way on it, and then the way the swing let her go: the cartridge's swing pose is hers until it changes her pose on the next ($9B:CB8B). |
| [grapple_wall_grab_state](code-grapple_wall_grab_state.md) | Holding onto a wall with the grapple beam, as the cartridge has it: a swing stopped by her hand at one of the angles its data names leaves her against the wall, in the wall's own pose. She stays while the attack is held and the line holds. Let go, the pose and the line stay for a window of updates more, in each of which a fresh press of the jump with a wall within the probe's reach on the side she faces is a wall jump, away from it. The update that finds the window run out drops her, and feels for no wall. A wall jump or a drop is made on the update after it is decided, as the line ends; she does not move meanwhile. Dropped, she is crouched aiming diagonally down, as the wall's pose is. |
| [grappling_state](code-grappling_state.md) | Swinging on the grapple beam in her swinging pose: she is nothing but the end of the line, which the line's swing puts where it turns to (grapple swing); nothing moves her body through the room. Letting go of the attack, or losing what the line held, lets go: hanging still and straight down she drops, standing, on the update after, and otherwise she flies off at twice the swing's speed along the line's own direction, facing the way it turned. Stopped by her hand at one of the exact angles the swing's data names, she is left in that angle's pose: held crouched, or against a wall. |
| [ice_special_attack](code-ice_special_attack.md) | A light of the ice beam's special attack: the four circle her for their lifetime, then fly outward until they leave the view. |
| [missile](code-missile.md) | One of Samus's missiles. Its settings do all it does as she fires it. What is its own is how it sets off where something turns it another way, a Reflec or a gold ninja pirate: faster than one she fires, and gaining speed from there as any missile does. |
| [moonwalking_state](code-moonwalking_state.md) | Moonwalking: walking slowly backwards while the attack is held, still facing and firing the way she was. A jump turns her round, and the turn becomes a spin jump while the jump and the way she walked stay held; a turn made with the jump that runs out leaves her adrift in a spin with no jump begun. |
| [murder_shot](code-murder_shot.md) | The charged shot of the Murder Beam (every beam switched on together): a shot as any other, whose look (murder beam look, #4622) is made as it is launched. |
| [ceres_elevator_door](code-ceres_elevator_door.md) | The blocked way to Ceres's elevator. It stands shut until the station's self-destruct has begun; then it is blown apart, blast after blast, and once it is gone the shaft is free to tilt and the elevator to take Samus. While it is whole, and again once it is gone, it keeps the elevator's platform and the room's glow flickering. |
| [dachora](code-dachora.md) | The Dachora, the bird that shows Samus the shinespark. It stands until she comes near, blinks at her, and then runs: back and forth along its corridor, faster and faster until it glows; at the foot of the shaft it crouches, gathers itself and shoots straight up to the ceiling, then falls and runs again. |
| [escape_dachora](code-escape_dachora.md) | The Dachora trapped in the escape. It runs laps of its cell, faster once the acid has risen, and when Samus has blown the wall open it finishes its lap and runs out. Everything it does is in its timelines. |
| [escape_etecoon](code-escape_etecoon.md) | One of the Etecoons trapped in the escape. Two run back and forth across their cell, more wildly once the acid has risen; the third waits by the wall. When Samus has blown the wall open they show their thanks and run out. None stands in her way: the cartridge's escaping animals ignore her, solid as they are set up. |
| [etecoon](code-etecoon.md) | One of the three Etecoons that show Samus the wall jump. It sleeps until she comes level with it, flexes, hops, and when she is near runs to the shaft and climbs it, kicking off one wall and then the other. At the top it hops in place to show how it is done; by its route, it may hop on for ever, run off on a long leap across the gap when Samus comes close, or come back down and climb again. Asleep or flexing, it does nothing while a door's passage lasts. |
| [gate](code-gate.md) | The downward gate: a barrier its switches open and shut, which holds one of the room's places for what its enemies launch while its column stands, as the cartridge's column is one of its enemies' shots. Shut as the room is set up, it takes a place, unless the player holds still what enemies launch then, as in indirect G-Mode, when the cartridge drops the column's shot; opening, it gives it back once its column has risen out of sight; shutting, it takes one as its column starts down after the open gate's wait. With no place free it holds none, and goes on as it would. It shows itself on its first turn (shown on first turn). It lays its switch beside itself (lays), which a room's file does not place. |
| [gate_switch](code-gate_switch.md) | The switch of a downward gate, which the gate lays beside itself (lays): a barrier that never opens and tells its gate each time the right shot lands. What sets it off, and the sound of a shot it turns away, are its data's to say for each colour, and for each side where they differ (colours). |
| [glass_tube](code-glass_tube.md) | The glass tube of Maridia. It shows its glass, one picture, until it bursts; what is solid of it is the room's layout's to say. The mouths of the pipe it joins, whole and then torn, are things of their own, which the room shows by the change to its layout that opens the tube. Only a power bomb harms it. Once one has gone off against it, the next thing Samus does starts it cracking: she is held where she is, the crack spreads, and the tube bursts into shards and bubbles, shaking the room. From then on it is broken for good and the water is in. The shards and bubbles are its own, and it stays until the last of them is gone: a shard flies out and then sinks, swaying along an arc; a bubble rises, and sways as it goes. Each draws a random number for where its sway starts as it begins to sway. A shard is shown on every update, and one the cartridge shows by turns at its own column and mirrored across the tube is shown at both at once. A shard is taken away once it is far enough below the view. |
| [gunship](code-gunship.md) | Samus's gunship. It hovers where it landed, bobbing. When she stands on its hatch and presses down it takes her in, refills everything she carries, asks whether to save, and lets her out again. Told to "land", it comes down out of the sky with her aboard. Once the escape has begun, taking her in is the end: it fires its engines and leaves the planet. |
| [morph_ball_eye](code-morph_ball_eye.md) | The eye set in the wall near the Morph Ball. Once the world has given Samus the Morph Ball (not one she carried over from another, the Spacetime Beam's reset) it opens when she comes near, turns to follow her and plays a beam of light on her, and closes again when she goes. It does nothing else. |
| [placed_item](code-placed_item.md) | An item of this game as a room places it: one that may lie in a Chozo ball. The ball is a barrier around it, which it lays in the room beside itself (lays), and is there until the item has been taken. |
| [plasma_special_attack](code-plasma_special_attack.md) | A light of the plasma beam's special attack: the ring of four turns about her as it swells out, draws in and bursts away out of the view. |
| [power_bomb](code-power_bomb.md) | One of Samus's power bombs: it lies where it was laid until its fuse runs out, and then its blast spreads out from it as an oval wider than it is tall. On every update of the blast its hit lands on everything the blast reaches that it has not hit lately, and on the blocks along the border of its reach; so what stays inside a blast long enough is hit twice. An enemy is reached by its middle, as the cartridge's sweep of the enemies reaches it; a door or gate only as the border of the reach passes over it, as the cartridge's react to the blocks the blast bombs; anything else by the rectangle of the reach, but that what the enemies have launched is passed by: the few of those the cartridge's blast catches ask it themselves (catches). |
| [refilling_from_reserves_state](code-refilling_from_reserves_state.md) | Being refilled from the reserve tanks after her energy ran out: energy comes back a little each update until she is full, which empties the tanks of what is left, or the tanks are empty. Where her reserves keep the rest (reserves keep the rest), being full leaves in them what she did not need, and the refill ends on the update after its last, the first that gives her nothing. She neither moves nor can be hit meanwhile, and everything else in the room waits. Her safety from a hurt runs down beneath it, unless the refill holds it (refill holds safety): then every update of it, its last too, keeps what is left of it. What she was doing is kept beneath it, neither left nor played, and she goes on in it once the refill is over. The energy is given as each update begins: on the update that leaves the tanks empty she is her own again before anything of it is decided, and that whole update is played, she and the enemies moving, as the cartridge's refill lets time run again before its last update's play. |
| [riding_elevator_state](code-riding_elevator_state.md) | Riding an elevator: facing forward, out of the player's hands, held above the elevator as it takes its turn. Her own movement is a step down of one pixel on each update the ride moves her, which the terrain under her feet stops. While the ride is leaving, that step is what meets the door of the shaft and the blocks the elevator rests on; otherwise she is carried past both. She meets no exit by overlapping it. |
| [tiles_beside](code-tiles_beside.md) | What lies beside a room past its edges, shown on a display wider than the camera's view: another room's look, its backdrop and then its tiles, drawn where that room lies beside this one, within the areas it shows. For a room the cartridge draws as running through others, narrower than the display, whose sides would otherwise be black: The Toilet, a tube through the rooms of Maridia, shows the rock of the rooms it passes on either side. It reads the other room's layout and set of graphics, and draws its tiles as they lie in it, still, whatever that room's state in play. Presentation alone: nothing of play reads it. |
| [save_station](code-save_station.md) | A save station: a station that saves the game. Its data may give amounts it fills before it asks to save (fills before asking, save refill); in hard mode, given none, it fills what VARIA's refill does. Otherwise it asks at once, as the cartridge's does. Its data is a station's, but a refill station's keys (`refills`, `works_when_full`) are refused in it: a save station fills only what it fills before it asks. Through the escape of a randomizer game it does not work, as Map Rando has it: a game saved then would be taken up with no countdown. It is set in the room's rock (i set in rock), which it was drawn as a part of, and shakes with it. It lays the place a game saved at it resumes at (lays), which a room's file does not place. |
| [shinespark_echo](code-shinespark_echo.md) | One of the two echoes of Samus thrown off as a shinespark ends. While she is held where she crashed they circle her, out and round and back in, doing no harm; then they are let go, and fly straight out from her, hurting what they pass through, until they have left the screen. One still on the screen when it has flown 256 pixels out is back on her and flies out again, as the cartridge places it by its distance counted within 256. It has no picture of its own: it repeats the whole picture her body last showed, in her colours, and only on the clock's odd updates. |
| [shinespark_state](code-shinespark_state.md) | A shinespark: with a shine stored, a jump taken up aiming level with her arm at rest, up or diagonally up winds her up and then launches her in a straight line, across, up or diagonally, faster and faster, hurting what she passes through and costing her energy as she goes. It ends against something solid, or when her energy runs low. There she is held while two echoes of her circle out, round and back in; then, after a moment, the echoes are let go and fly off, and she is free. How long they circle is counted on from what the last crash left (crash orbit travel). The circling echoes are no shots of hers; let go, each takes one of her shots' places, the second while one is free and the first only while two are, and one with no place is gone. As it ends it shows her looks the cue "shinespark_crashed" at the middle of her body. |
| [shoved_state](code-shoved_state.md) | Samus thrown aside by Ridley as he leaves Ceres, in the knockback's look: she is carried toward the nearer side of the screen as a knockback carries her, falling fast, until a wall stops her, and is then set down as a knockback sets her down. Only her movement is taken: she is still in control, and chooses what she has selected as ever. |
| [spacetime_shot](code-spacetime_shot.md) | A shot of the Spacetime Beam (Ice, Spazer and Plasma switched on together): as it is launched, on the press, it asks for the beam's travel (spacetime travel), whose gathering tears space about Samus (spacetime fold, #4623). |
| [spazer_special_attack](code-spazer_special_attack.md) | A light of the spazer beam's special attack: the four wheel half-way round her, meet overhead, wheel out and rain down; one that comes near the view's top falls at once. |
| [special_attack](code-special_attack.md) | One of the four lights of a special attack: what a full charge lets loose when power bombs are selected and Samus carries just one of the wave, ice, spazer and plasma beams. Each kind is a class of its own, which moves its lights its own way about her (wave special attack, ice special attack, spazer special attack, plasma special attack); what all four share is here. While any is out she can neither fire nor charge. |
| [spin_jumping_state](code-spin_jumping_state.md) | A spin jump: the somersault a jump from a run is. It keeps its speed across only while its top speed caps it, while she is reversing, or while the way she faces is held; a dash still carries her whatever is held. It can jump off walls, jumps again in mid-air with the space jump, and hurts what it touches with the screw attack, or with a fully charged beam. Aiming or firing straightens her out of it into a jump; steering the other way turns the spin. |
| [standing_forward_state](code-standing_forward_state.md) | Standing in the front view in her own hands, as an elevator leaves her: she stays so, moving nothing and firing nothing, until right or left is held, which turns her to face that way, right before left. Nothing else she presses changes it. She makes no step down in it, so she does not stand at an elevator's door. |
| [super_missile](code-super_missile.md) | One of Samus's super missiles. Its settings fly it and try its middle against the terrain where each move ends, and turned another way it sets off as a turned missile does. What is its own is a second point. A super missile gains speed on every update, until one move carries its middle over a whole block; so once it moves fast from whole pixels or more along an axis, it also tries, after its middle, the point lead pixels on from where that move began (the cartridge's unseen link, SuperMissileDefinitions.FastLinkSpeed and FastLinkShortfall). A block there is struck as its middle strikes one, on the move that ended the missile too, and felt as terrain then a second time. Where the block stops a missile and the missile itself flies on, it bursts there, and from then on has no second point. |
| [var_beam_shot](code-var_beam_shot.md) | A shot of the VAR Beam (Spazer and Plasma switched on together): a shot as any other, whose look (var beam look, #4624) is made as it is launched. |
| [wall_stopped_state](code-wall_stopped_state.md) | Stopped against a wall she ran into, as the cartridge's wall-stop pose: she moves as she does standing, and her input is asked in an order of its own. A jump from it is always a plain one, whatever is held. Forward with up or down runs again aiming that way; down pressed crouches; back with an angle action walks her backwards aiming that way, or turns her where walking backwards is switched off; up or an angle action alone stands her aiming; back turns her; forward runs, aiming ahead. Anything else leaves her as she is. |
| [wave_shot](code-wave_shot.md) | A shot of the beams that pass through walls and strike what they pass, the Wave Beam's and the Hyper Beam's. It moves and strikes as any such shot does, but the blocks it strikes as it moves up or down are the ones the cartridge's Wave scan reads (its $94:A3E4): those its leading strip spans, taken in the room's reading order from the strip's first block. A strip past the room's right edge runs on into the next row's first blocks; one starting left of the room starts at the last column of the cartridge's count of columns, rows below. So a shot by a side edge strikes blocks along the far side of the room that it never comes near, and what stands on them, as a door's cap: the cartridge's scan reaches a door cap's block as it reaches any other. |
| [wave_special_attack](code-wave_special_attack.md) | A light of the wave beam's special attack: the four swing to and fro through her like weights on springs, for their lifetime. |
| [xray_state](code-xray_state.md) | Looking through the X-ray scope: taken up with the scope selected, while the run action is held she stands, or crouches, still; up and down swing the scope's cone, and what the cone passes over is shown for what it is. Everything else in the room waits. The way behind her held turns her round in it, as she turns standing or crouched, and the cone keeps its swing the other way. |

## look

A mod's look shown in a room, with the HUD or with a message: its pens, at their depths among the room's pictures, and its code, where it has any, which is asked to `step` once for each update of the look clock, after the update has been played and never within it, and to `draw` once for each frame shown, however many updates the frame played. It sees the game, and cannot touch it: all it is given is a look's, its chance is its own, and its clock is the look clock.

### look: what you can call

#### `self:draw_base()`

Within a function `draw_<name>` or `load_<name>`, has the next one down do its part: a lower mod's look of the same function, or the game's own, and under them all the thing's own picture, or the game's own thing only looked at made in its place.

#### `self:base_draws()`

Within a function `draw_<name>`, whether `draw_base` would have a look beneath draw the thing in the game's place, a lower mod's look of the same function or the game's own, rather than the thing draw its own picture; nothing is drawn in asking.

**Gives** boolean: whether a look beneath draws it.

#### `self:picture_of(key, x, y)`

The picture a seen picture's key names, drawn again from this game's assets with its top left pixel at `x`, `y` in the room, as a picture another player's game showed is: a pen draws it as it draws any seen picture (`pen:picture_seen`).

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The seen picture's key. |
| `x` | whole number | How far across the room its left edge is drawn. |
| `y` | whole number | How far down the room its top edge is drawn. |

**Gives** seen_picture: the picture.

#### `self:shared(key)`

What the mod's online code or one of its looks shares under `key`; none for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |

**Gives** text or nil: what is shared.

#### `self:share(key, value?)`

Shares `value` under `key` with the mod's online code and its other looks, as what the look sees is shared for the online code to send.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |
| `value` | text; may be left out | What is shared; none to share nothing under it. |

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

**Gives** any value.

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

#### `draw_map(self, map)`

For a look of the pause screen's map page, a frame of the page is about to be shown, and it draws over the map, as marks of places on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `map` | seen_pause_map | The map, as it lies now. |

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

#### `self:id()`

Its id: the same in every game played with the same mods, so that one game can name it to another; -1 for one in no world's room.

**Gives** whole number.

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

#### `self:id()`

Its id: the same in every game played with the same mods, so that one game can name it to another; -1 for one in no world's room.

**Gives** whole number.

#### `self:position()`

Where the thing is in the room.

**Gives** x: number, y: number.

#### `self:definition()`

The thing's definition, by its file's path, as `objects/ceres_steam_up.json`.

**Gives** text.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

## seen_pause_map

The pause screen's map page as a look of it sees it: which area's map it shows, how large a cell is and how far it is zoomed, and where on the page the corner of a cell of an area's own map lies now, as the map is scrolled, so that a look may mark a place on it, as where another player is. A cell is named as the map a look of a room sees names it (`seen_map:player_column`, `player_row`); nothing is changed.

### seen_pause_map: what you can call

#### `self:area()`

The area whose map the page shows, by its name.

**Gives** text.

#### `self:cell()`

How many of the page's pixels a cell takes across and down, at a zoom of one.

**Gives** whole number.

#### `self:zoom()`

How far the map is zoomed: 1 as it begins.

**Gives** number.

#### `self:across_of(of_area, column, row)`

How far across the page the corner of a cell of an area's own map lies now.

| Given | Written as | What it is |
| --- | --- | --- |
| `of_area` | text | The area, by its name. |
| `column` | whole number | The cell's column on that area's own map, as a look of a room is given it. |
| `row` | whole number | The cell's row there. |

**Gives** number: how far across, in the page's pixels.

#### `self:down_of(of_area, column, row)`

How far down the page the corner of a cell of an area's own map lies now.

| Given | Written as | What it is |
| --- | --- | --- |
| `of_area` | text | The area, by its name. |
| `column` | whole number | The cell's column on that area's own map, as a look of a room is given it. |
| `row` | whole number | The cell's row there. |

**Gives** number: how far down, in the page's pixels.

## seen_pickup

A drop lying in the room as a look sees it, as one a look draws in place of (`draw_pickup`): what of the room it takes up, the picture it shows now and where, whether that picture is its flash, and how long it has left, and nothing to change.

### seen_pickup: what you can call

#### `self:id()`

Its id: the same in every game played with the same mods, so that one game can name it to another; -1 for one in no world's room.

**Gives** whole number.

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

#### `self:key()`

What the picture is and how it was shown, as text, and not its pixels: its file, how its colours were changed, its mirroring and turn and the limb of it bent. A look draws it again from this, where `x` and `y` say (`look:picture_of`), from the assets of whatever game it is drawn in, as a picture of another player's game is.

**Gives** text.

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

#### `self:block_id(x, y)`

The id of the block at the pixel `x`, `y` of the room, as a block a look is told broke is named to another game; -1 in a room of no world.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far across the room the pixel is. |
| `y` | number | How far down the room it is. |

**Gives** whole number: the id.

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

#### `self:id()`

Its id: the same in every game played with the same mods, so that one game can name it to another; -1 for one in no world's room.

**Gives** whole number.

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

## state

A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.

It has all a [player_state](code-player_state.md) has.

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

Where the ground lies beneath a tile of the room, as the game lays a low haze over it: the top of the first solid tile below it in its column, or for a solid tile the top of the rock it is part of, a slope's top as its surface falls across it; worked out for the whole room the first time it is asked, as the room stands then. Nil where there is none, as over a pit, and where the game lays no haze on it, as in a passage one tile high or behind the front of its tiles.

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

#### `self:enemy_with_id(id)`

The enemy of the room whose id is `id`, while it is in play; nil where none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The enemy's id, as `enemy:id` gives it in this game or another played with the same mods. |

**Gives** enemy or nil: the enemy.

#### `self:object_with_id(id)`

The thing of the room that is no enemy whose id is `id`, as a door; nil where none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The thing's id. |

**Gives** object or nil: the thing.

#### `self:pickup_with_id(id)`

The drop lying in the room whose id is `id`; nil where none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The drop's id. |

**Gives** pickup or nil: the drop.

#### `self:block_id(x, y)`

The id of the block at the pixel `x`, `y` of the room: its terrain's and its tile's; -1 in a room of no world.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across the room the pixel is. |
| `y` | whole number | How far down the room it is. |

**Gives** whole number: the id.

#### `self:break_block(id)`

Breaks every intact block of the tile whose id is `id`, whatever breaks it, as one broken in another game played online with this one; nothing where the id is of another room's tile. Gives how many were broken.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The block's id, as `block_id` gives it. |

**Gives** whole number: how many blocks broke.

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

#### `self:shake(strength, updates, way, reach)`

Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.

| Given | Written as | What it is |
| --- | --- | --- |
| `strength` | whole number | How hard, in pixels it is thrown. |
| `updates` | whole number | For how many updates, sixty to a second. |
| `way` | one of "across", "down", "both" | Which way it is thrown. |
| `reach` | one of "tiles", "tiles_and_backdrops", "everything", "backdrops_and_things" | What of the room is thrown. |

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

#### `self:show_backdrops(shown)`

Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, what it reveals shown in their place. A floor (turning floor) is the picture of the room's rock, not its background: it stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show them, false to hide them. |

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

## seen_glass_tube

Maridia's glass tube as a look that draws in its place sees it: the pictures its shards show now, as the tube shows them, and nothing to change.

### seen_glass_tube: what you can call

#### `self:shards()`

The picture each of its shards shows now where it is drawn, and the mirror image across the tube of each shard shown at both, as the tube shows them; none before it bursts, or once the last is gone.

**Gives** table, a list of seen_picture: the pictures, each as a look is handed a picture the game showed.

#### `self:gone()`

Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.

**Gives** boolean.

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
export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, arm: string, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean, owns: { [string]: boolean }, may_take: { [string]: boolean } }

-- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

-- What the code of a control scheme gives.
export type SchemeCode = {
    -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
    -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless the rules its data lists say otherwise.
    step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
    -- What the scheme has chosen of the items, by name, for one whose data plays by shows_its_choice: the HUD shows it whether or not it is armed. Nil or "" for nothing.
    shown: ((self: Scheme) -> string?)?,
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

#### `self:add_choice(row, value, says)`

Gives the row `row` a choice, for a look that lists what a row can be set to; the row is still stepped by the code, and shows what `set_value` gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | The choice, as `set_value` shows it. |
| `says` | text | What the choice does. |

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

#### `self:language()`

The language the game's words are shown in: the name of its file of words, as `spanish`, one of the languages folder's; none for English, the game's own.

**Gives** text or nil.

#### `self:ask_text(row, typed?)`

Asks the player to type words in the row `row`, as a login's name or a room's code: the keys or a touch screen's keyboard go to them, shown beside the row as they are typed, in the case they are typed in, until they are entered, which tells `on_typed`, or put away by cancel, which leaves the row as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `typed` | text; may be left out | The words there to begin with; none for none. |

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

#### `on_typed(self, row, text)`

The player entered the words asked for in the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |
| `text` | text | The words, in the case they were typed in. |
