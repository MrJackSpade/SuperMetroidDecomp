# What the game offers mods' code: save_station

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## save_station

A save station: a station that saves the game. Its data may give amounts it fills before it asks to save (fills before asking, save refill); in hard mode, given none, it fills what VARIA's refill does. Otherwise it asks at once, as the cartridge's does. Its data is a station's, but a refill station's keys (`refills`, `works_when_full`) are refused in it: a save station fills only what it fills before it asks. Through the escape of a randomizer game it does not work, as Map Rando has it: a game saved then would be taken up with no countdown. It is set in the room's rock (i set in rock), which it was drawn as a part of, and shakes with it. It lays the place a game saved at it resumes at (lays), which a room's file does not place.

It has all a [station](code-station.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### save_station: what you can call

#### `self:lays(content)`

The entry point it names (resumes at), at its own middle, with the view put at the room's top left: there whether or not the station is, as a saved game may resume in a room whose station is not there now.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Not needed: an entry point has no definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.

### save_station: what your code may give

#### `lays(self, content)`

The entry point it names (resumes at), at its own middle, with the view put at the room's top left: there whether or not the station is, as a saved game may resume in a room whose station is not there now.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Not needed: an entry point has no definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.
