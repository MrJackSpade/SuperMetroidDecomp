# What the game offers mods' code: held_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## held_state

Held in place by something: the player does not move or act until whatever holds them lets go.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### held_state: what you can call

#### `self:was()`

What the player was doing as they were taken hold of, for a game that goes on showing them so while they are held. It is not stepped.

**Gives** player_state.

#### `self:shown_still()`

Whether the player is shown still while held, as they were taken hold of, nothing of their pictures played: a hold that stops them outright, as a boss's grip or a scene that takes them over does, plays none of their pictures. Otherwise their pictures go on as they would, as under an enemy whose hold only locks the player out.

**Gives** boolean.

#### `self:keeps_speed()`

Whether the speed the player had stays theirs through the hold.

**Gives** boolean.

### held_state: what your code may give

#### `was(self)`

What the player was doing as they were taken hold of, for a game that goes on showing them so while they are held. It is not stepped.

**Gives** player_state.

#### `shown_still(self)`

Whether the player is shown still while held, as they were taken hold of, nothing of their pictures played: a hold that stops them outright, as a boss's grip or a scene that takes them over does, plays none of their pictures. Otherwise their pictures go on as they would, as under an enemy whose hold only locks the player out.

**Gives** boolean.
