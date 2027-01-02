# What the game offers mods' code: squeept_flame

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## squeept_flame

The flame a Squeept trails as it rises (squeept), a thing of the room in its own right as the cartridge has it: placed right after its Squeept, it takes its turn among the enemies after it, and only within the window enemies take their turns in, by where the flame itself last stood. On a turn it draws a random number nothing uses and then goes to its Squeept: unseen while the Squeept is frozen or not rising, and otherwise shown as far down the room as the Squeept is. Out of the window it stays where it was and draws nothing, though its Squeept leaps on. Nothing hits it and it touches nothing.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### squeept_flame: what you can call

#### `self:group()`

The group of the Squeept it is the flame of (group), which is placed before it.

**Gives** text.

#### `self:set_group(group)`

Sets it: the group of the Squeept it is the flame of (group), which is placed before it.

| Given | Written as | What it is |
| --- | --- | --- |
| `group` | text | The group of the Squeept it is the flame of (group), which is placed before it. |

#### `self:shown_at_rest(content)`

What a picture of its room shows of it: the first picture of the game's own Squeept's flame, seen through, as it is seen only while its Squeept rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library the Squeept's definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the flame.

#### `self:squeept()`

The Squeept it follows, found as it enters its room; null until then.

**Gives** squeept or nil.

#### `self:set_squeept(squeept?)`

Sets it: the Squeept it follows, found as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `squeept` | squeept; may be left out | The Squeept it follows, found as it enters its room; null until then. |

#### `self:playing()`

What steps its timeline, which goes on whether it is seen or not; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_playing(playing?)`

Sets it: what steps its timeline, which goes on whether it is seen or not; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `playing` | something of the game's own, to keep and to give back; may be left out | What steps its timeline, which goes on whether it is seen or not; null until it has entered its room. |

### squeept_flame: what your code may give

#### `group(self)`

The group of the Squeept it is the flame of (group), which is placed before it.

**Gives** text.

#### `shown_at_rest(self, content)`

What a picture of its room shows of it: the first picture of the game's own Squeept's flame, seen through, as it is seen only while its Squeept rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library the Squeept's definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the flame.
