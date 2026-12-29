# What the game offers mods' code: boss

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## boss

A boss: an enemy whose fight has music of its own, and music for when it is won. Each is asked for by the boss at the moment of its fight that is its own (ask fight music, ask victory music); one not named is not asked for, and the music playing goes on.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### boss: what you can call

#### `self:fight_music()`

The music of the fight, by name; none where it is not named.

**Gives** text.

#### `self:set_fight_music(fight_music)`

Sets it: the music of the fight, by name; none where it is not named.

| Given | Written as | What it is |
| --- | --- | --- |
| `fight_music` | text | The music of the fight, by name; none where it is not named. |

#### `self:victory_music()`

The music once the fight is won, by name; none where it is not named.

**Gives** text.

#### `self:set_victory_music(victory_music)`

Sets it: the music once the fight is won, by name; none where it is not named.

| Given | Written as | What it is |
| --- | --- | --- |
| `victory_music` | text | The music once the fight is won, by name; none where it is not named. |

#### `self:is_fought()`

Whether its fight is under way: from when it says the fight begins (begin fight) until it says it is over (end fight) or it dies. What is shown over play reads it, as the bar of its health does (boss fought).

**Gives** boolean.

#### `self:set_is_fought(is_fought)`

Sets it: whether its fight is under way: from when it says the fight begins (begin fight) until it says it is over (end fight) or it dies. What is shown over play reads it, as the bar of its health does (boss fought).

| Given | Written as | What it is |
| --- | --- | --- |
| `is_fought` | boolean | Whether its fight is under way: from when it says the fight begins (begin fight) until it says it is over (end fight) or it dies. What is shown over play reads it, as the bar of its health does (boss fought). |

#### `self:stage_marks()`

The health at which each of its stages begins, for what shows its health to mark; none for a boss of one stage, or whose stages are not by its health.

**Gives** table, a list of whole number.

#### `self:begin_fight()`

Its fight begins: it is the boss being fought from now.

#### `self:end_fight()`

Its fight is over, for a boss that stays where it is after it: one that dies is fought no longer by its death.

#### `self:ask_fight_music()`

Asks for the fight's music, where it is named.

#### `self:record_won()`

Records the fight won, for a boss that stays where it is after it or goes in a way of its own: what its encounter and the room's own things wait on. One that dies (die) is recorded by its death.

#### `self:ask_victory_music()`

Asks for the music of the fight's being won, where it is named.

#### `self:ask_music(music)`

Asks for the music named `music`; nothing for no name.

| Given | Written as | What it is |
| --- | --- | --- |
| `music` | text | The music's name, as the sound files call it; empty for none. |

### boss: what your code may give

#### `fight_music(self)`

The music of the fight, by name; none where it is not named.

**Gives** text.

#### `victory_music(self)`

The music once the fight is won, by name; none where it is not named.

**Gives** text.

#### `is_fought(self)`

Whether its fight is under way: from when it says the fight begins (begin fight) until it says it is over (end fight) or it dies. What is shown over play reads it, as the bar of its health does (boss fought).

**Gives** boolean.

#### `stage_marks(self)`

The health at which each of its stages begins, for what shows its health to mark; none for a boss of one stage, or whose stages are not by its health.

**Gives** table, a list of whole number.

#### `begin_fight(self)`

Its fight begins: it is the boss being fought from now.

#### `end_fight(self)`

Its fight is over, for a boss that stays where it is after it: one that dies is fought no longer by its death.

#### `ask_fight_music(self)`

Asks for the fight's music, where it is named.

#### `record_won(self)`

Records the fight won, for a boss that stays where it is after it or goes in a way of its own: what its encounter and the room's own things wait on. One that dies (die) is recorded by its death.

#### `ask_victory_music(self)`

Asks for the music of the fight's being won, where it is named.

#### `ask_music(self, music)`

Asks for the music named `music`; nothing for no name.

| Given | Written as | What it is |
| --- | --- | --- |
| `music` | text | The music's name, as the sound files call it; empty for none. |
