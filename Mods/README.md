# The project's mods

This folder holds the mods the project makes itself, and this page holds the rules they are made by: for a mod here,
and for anything added to the game so that mods can reach it. [The manifesto](../docs/manifesto.md) (section 6) says
what a mod is and wins over this page. How to make one is in [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made),
[Making mods](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Making-mods) and [Adding to the game](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Adding-to-the-game); every function, file and
name a mod reaches is in [the reference](../docs/mod-api/README.md).

## This folder

- `mods.json` describes every mod here: its name, maker, description, tags and options. Each mod's files are added to it as
  it is published (`files`), and are not written by hand.
- `<id>/Release/` is the mod: its files, each at the path of the asset it is laid over, and `options/<option>/` for
  each option's.
- `clips/<id>.clip` is what the Mods page shows of the mod before it is installed. [Clips](clips/README.md) says what it is and how one is made.
- `<id>/Tools/` and `<id>/Tests/` are what makes and checks it. Neither is installed.
- `<id>/Tests/Game/` is the C# checks of the mod in play, built into the checks' project and run with the game's.
  `<id>/Tests/check.ps1` runs the mod's alone. How to write them is in [the checks' page](../Tests/README.md).
- `<id>/SOUNDS.md`, for a mod with sounds or music of its own, says where each came from. It is not installed either.

Rules of the folder:

1. **A mod has no versions.** It is one folder, changed in place. Never add a folder for a version, or a version to
   `mods.json`.
2. **Its `revision` is not written by hand.** GitHub Actions raises it when a file under `Release/` changes on main,
   and the game offers the mod as an update by it.
3. **`mods.json` is read by games already released**, as it stands on main, and they refuse a key they do not know.
   A fact newer games need goes in the mod's own `mod.json`, its one manifest (#5945), which its `Release` folder holds
   as the mod's creator writes it; the game installs it as it is and writes nothing into it.
4. **A word a mod adds is given in every language the game has.**
5. **A sound or a piece of music a mod holds says where it came from,** in the mod's `SOUNDS.md`: the tool in `Tools/`
   that makes it, or who made it and the licence it is given under. None holds any sound of the cartridge's,
   nor one played on its instruments.
6. **A check of a mod is kept with the mod.** A check that would go if the mod did belongs in the mod's `Tests/`. One of
   the cartridge's play, or of what the game offers every mod, belongs in the repository's `Tests/`, and lays a mod it
   writes itself, never one of the project's. A mod's checks use of the repository's only the harness
   (`Tests/Game/harness`). `ModChecksApartChecks` holds both to this.

## What a mod is held to

1. **A mod is held to less than the game is.** The player chooses to install it, and whoever makes it answers for its
   being whole. That is the reason a thing is put in a mod.
2. **The base game, with no mod on, is as it was.** What a mod needs changed in the game is held to the game's
   standards, and changes nothing and slows nothing until a mod uses it.
3. **What the game has beyond the cartridge is an option or a mod.** A new way for something to look, sound or play
   goes in a mod before it goes in the game.
4. **A feature moves whole.** When something is moved into a mod, all of its family goes with it, and the game's
   settings for it are removed. Parts a player may want apart are the mod's options, not mods of their own.
5. **A saved game holds nothing of mods.** It is played with the mods as the MODS page has them.

## How the game is opened to mods

These are the patterns. Something new for mods is built as one of them, or is a new pattern written here first.

### 1. The game is made of the parts a mod is made of

The definition, the placement, the ability, the decision and the moment, and for what is only looked at, the look. A thing
the game does that a mod should be able to do is built from those parts in the game itself, so that the mod's way and the
game's way are one way. The game's own may be written in its native code for speed, and is then in the same system as a
mod's, taking the same shape: the game's own looks are native looks, which a mod's look replaces by name. A thing
only mods use may be in the engine or the game, and is looked at harder for it, since playing the game does not show
whether it works.

### 2. Data first, then shaders, then code

- What data can say is said in data: it is shorter, and cannot hang or fail in play.
- What is drawn is a shader wherever it can be, for speed. A simulation is a shader pass that reads its own last
  frame, not a loop in code. Nothing is read back from the graphics card.
- Code, which is sandboxed Luau and nothing else, is for what neither can do. In a look it sets a shader's values and
  answers what happens; it does no work pixel by pixel.

### 3. Leave a function out and the game does as it does; give it and yours is done

A file of a mod's code returns a table of functions, and the game calls each by its name. This is the one way a mod
takes the game's place in anything:

- A function left out changes nothing.
- A function given is called in place of the game's own.
- An empty function is how a mod switches the game's own off.
- The function can have the game's own done, where it wants that and something more (`self:draw_base()`).
- Where two mods give the same function, the higher mod's is called. What answers a moment is the exception (6).
- The game finds each function once, as the code is loaded, not each time it would call it.

**There is no second system of flags** that says what a mod takes over. If a mod should be able to replace something,
the game gives that thing a function by name; it does not add a setting, a list in data, or a switch.

Where the game asks depends on what its own node is:

- A node play needs (a liquid, which holds its level; a pickup; an enemy) is always there, and asks within its own
  drawing: `draw_<name>`.
- A node that is only looked at is never made when a mod gives its function, and the mod makes its own: `load_<name>`.

### 4. Things are replaced through their functions, not by their pictures

A mod may replace a picture's file, and that is all a picture's name is for. Nothing finds a thing by its picture's
folder or name to change how it is drawn. A thing that a mod should be able to draw anew knows what it is, by its
definition or data file, and offers a function.

### 5. Look and play are kept apart

- **A look sees, and cannot touch.** Everything it is handed is read-only. It runs after the update, never within
  one but for its `load_<name>`, called as the thing it takes the place of is being made. It goes by a clock of its own
  that holds when play holds, and its chance is its own, never the game's. So it cannot change a recording, and stays on
  under TAS SYNC.
- **What changes play is a decision or a moment**, answered in data or code, and is set aside under TAS SYNC.
- **A mod that does both keeps them in separate options**, so that its look stays on when its play is set aside.
- **Sound, timing and the thing itself stay the game's** when a look draws the thing anew.

### 6. What only the game knows, it says by name

Where something happens that a mod could not work out by watching, the game says so: a moment, for what play may
follow; a signal or a cue, for what only a look follows. A mod does not find it out by reading positions or pictures
each update, and the game adds no event of one class for one effect.

A mod answers the moments of every room in its `code/events.luau`, which is run because the mod is on: a function for each
moment it wants, `on_` and the moment's name. **Every mod's function is called**, unlike in pattern 3, where the higher mod's
takes the place of the lower's: a moment is told, not taken over, and one mod must not silence another. Each mod tells by the
names it is given whether the moment is about something of its own. An area of a room is marked out by a trigger with no
target, and the player's coming into it is a moment, `trigger_entered`.

### 7. A mod's code is kept apart

It reaches no files, no network, no clock, no other mod, and none of Godot's own nodes: only what the game offers it.
An error says which mod, file and line. Nothing stops code that never ends but the player, who is told which mod it
is.

## Graphics are mods

New graphics are made as mods, by the patterns above, and are not added to the core game. The part of the mod API they are
made with is the **look**: a folder of a mod, `looks/<name>/`, holding data, shaders and, where needed, code. Its data says
what it is a look of: rooms, by their files or their areas, the HUD, or a message.
[Adding to the game](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Adding-to-the-game#looks-graphics-of-your-own) says how one is made.

The game's own effects in depth are looks of the same system, the water among them, written in its C# for speed and not in
Luau. A mod's look of the same function takes the place of one, and can have it drawn under its own (`self:draw_base()`). The
VISOR HUD is a mod's (`visor`).

What a look of rooms draws with:

- **The look clock**, which holds while play is held. A look of a message steps by the message instead (below).
- **Pens**, each at one of the room's depths, from just in front of the picture behind the room to over all the room draws, its
  fog and covers too. A pen draws rectangles, pictures and words, and each drawing may carry values of its own to the pen's
  shader. The pen's data names the kinds of the game's light that fall on what it draws.
- **Shaders**, in Godot's shading language. One may read the picture beneath its pen, at the pen's own depth or as it was at an
  earlier one: just behind the tiles in front, that is the room without them. Play stops where a pen shown would copy the picture
  between. One may also be given where the room is solid. It may take in parts by name (`#include "look:time"`): the engine's, and
  those the game offers, which are the code its own water, lava, acid and splashes are drawn by (`look:water_body`,
  `look:hot_liquid`, `look:liquid_splash`, `look:liquid`).
- **Passes**, pictures drawn anew from their own last frame, so many rounds an update where they ask. A pass that works out what
  shows only at times rests between them (`at_rest`, `pass:set_resting`), and is not drawn at rest. A pass may read the look's
  other passes and the room's tiles as they are drawn, be handed a picture the look made, and be made only in the rooms it names.
- **Pictures of its own**, made once from colours its code works out, which pens draw and shaders read.
- **Bits**, which the game moves: sparks, dust, drops, with tails of whole pixels where their kind has them, taken back by a tag they
  were thrown with.
- **Lights** its pens make, steadied by SOFT FLASHES.

It may have sounds heard (`self:play_sound`), on a channel of its own apart from the game's.

What its code sees, and cannot touch. It may ask of anything it sees whether it is gone:

- of the room, where it is solid and where light meets its rock, the colour of its tiles at a pixel and the picture a tile is drawn
  with now, how it pulls down at a pixel as sand does, and how bright a colour effect of it shows, as its lightning flashes;
- of the player, what they are doing, as running, spinning in a jump or boosting, and the picture of the charge at their weapon;
- of an enemy, the pictures it shows and how solid each is shown, whether a shot can hit it, and which boss it is while its fight goes on;
- of the room's liquid, what goes through it, as the game works it out for its own look: the splashes, where what they threw up lands,
  the player and the enemies at its surface, and the player's way under water.

What it is told after the update, by signals and cues, among them:

- a block's tile breaking, with the picture it stood in and the kinds of the hit that broke it;
- an enemy's death, with the pictures it showed, which a pen draws as the game showed them;
- a drop as it is left, with the enemy it came from, and as it is taken or runs out;
- Maridia's glass tube as it bursts (`glass_tube_shattered`).

What it takes the place of, by a `load_` or `draw_` function, handed the thing as a look sees it:

- the rain, with whether it falls (`load_particle_rain`); the fog, with how it drifts and where the ground lies beneath a low haze
  (`load_real_fog`); dripping water, with where its drips hang (`load_dripping_water`); and the lamps over the game's lava or acid
  alone (`load_liquid_lamps`);
- a steam vent, with whether it jets and which way (`draw_ceres_steam_up`), and Maridia's glass tube, with the pictures its shards show
  (`draw_glass_tube`);
- an effect, with the picture it shows, and a shot, by the data file of its kind (`draw_bomb_burst`) or its own
  (`draw_eye_door_spit`), with which of its timelines it plays and the picture it shows;
- a drop, with the picture it shows (`draw_pickup`), and an enemy's remains, by the file of its death (`draw_enemy_death_small`);
- the oval of a power bomb's blast, with the bomb's fuse and each step of its blast (`draw_power_bomb_blast`);
- Samus's shinespark, its flashing and its echoes, with how far it has got, the way it goes and the picture she shows
  (`draw_shinespark`).

A look of the HUD (`"of": "hud"`) is a style the player chooses beside the game's own:

- Its pens draw under the HUD, where one may read the room beneath it, over the game's covers, as a death's, on the HUD, and over it. One
  may be handed the HUD as a picture to show.
- It sees what the HUD shows (`self:hud()`), what the player carries, her energy and reserves where they are drawn among it, the map of the area, the stations of the room, how far the player's death or a pause has come, and
  whether rain falls on the room.
- Its data says how the game's own HUD and the band of its messages are laid out for it: whether that band is curved and darkens the
  display's corners.
- It is told what the game works out of how the HUD answers play: the value her energy shows, which the game draws as it rolls; and, for
  it to draw, how bright the countdown flashes, how far each part of the HUD has moved with her, and the name of the area, station or
  boss she has come to.
- It takes the place of an escape's countdown (`draw_countdown`) and of the energy's tanks (`draw_energy`), and draws the
  pages of words shown in the HUD's style, the game over page, the warning at Ceres and the
  map of a saved game (`draw_page`).

A look of a message (`"of": "message"`) is shown with each message on the band of MODERN BANNERS, whatever the HUD:

- Its pens draw in the picture of the band's words, which the band lights, curves and types as its own.
- It sees the message (`self:message()`): whether it is an item's, its lines, letters and buttons' keys and where each lies, how far they
  are typed, how long it is held and has been shown, and whether it is closing.
- It takes the place of the band's words (`draw_message_words`), an item's in the Chozo's script among them,
  drawn as the message is first shown and again only as they change or it asks (`self:redraw()`). A line it draws longer than the band's own is shown as far as it says it reaches (`self:reaches()`).
- It steps once for each update of the message, though play and the look clock are held under it.

Any look writes in the game's letterings, in a font file of its own a character at a time, each as wide as the font has it
(`pen:glyph_width()`), and in words of the mod's own.

What stays in the game: what every look needs (the look's clock, the settings of the display such as SOFT FLASHES and
REDUCED MOTION, the lighting itself), whatever changes play, and the menus and the title.
