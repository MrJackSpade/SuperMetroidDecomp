# What the game offers mods' code: spawner

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spawner

Something that produces enemies by a rule: one every so often, up to so many alive at once. Its first is there as the room is set up, among the room's enemies from its first update, as enemies placed in the room are. It makes them at its own place, or, given several places, at one of them it chooses by its rule and holds while its enemy lives. What it made may come home to it and be made again (take back).

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spawner: what you can call

#### `self:spawns()`

The definition of the enemy it produces, a data file of the assets.

**Gives** text.

#### `self:set_spawns(spawns)`

Sets it: the definition of the enemy it produces, a data file of the assets.

| Given | Written as | What it is |
| --- | --- | --- |
| `spawns` | text | The definition of the enemy it produces, a data file of the assets. |

#### `self:interval_updates()`

How many updates pass between one enemy and the next.

**Gives** whole number.

#### `self:set_interval_updates(interval_updates)`

Sets it: how many updates pass between one enemy and the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval_updates` | whole number | How many updates pass between one enemy and the next. |

#### `self:max_alive()`

How many of its enemies may be alive at once.

**Gives** whole number.

#### `self:set_max_alive(max_alive)`

Sets it: how many of its enemies may be alive at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `max_alive` | whole number | How many of its enemies may be alive at once. |

#### `self:places()`

The places its enemies may be made at, in the room's pixels, in the order they are looked through; none for its own place alone.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_places(places)`

Sets it: the places its enemies may be made at, in the room's pixels, in the order they are looked through; none for its own place alone.

| Given | Written as | What it is |
| --- | --- | --- |
| `places` | something of the game's own, to keep and to give back | The places its enemies may be made at, in the room's pixels, in the order they are looked through; none for its own place alone. |

#### `self:chooses()`

How it chooses among its places.

**Gives** one of "in_turn", "by_chance", "in_view_first", "nearest_view", "out_of_view".

#### `self:set_chooses(chooses)`

Sets it: how it chooses among its places.

| Given | Written as | What it is |
| --- | --- | --- |
| `chooses` | one of "in_turn", "by_chance", "in_view_first", "nearest_view", "out_of_view" | How it chooses among its places. |

#### `self:place_set()`

The name of the set of places it shares with other spawners of the room, which then never hold the same place at once; empty for places of its own.

**Gives** text.

#### `self:set_place_set(place_set)`

Sets it: the name of the set of places it shares with other spawners of the room, which then never hold the same place at once; empty for places of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_set` | text | The name of the set of places it shares with other spawners of the room, which then never hold the same place at once; empty for places of its own. |

#### `self:alive_count()`

How many of its enemies are alive.

**Gives** whole number.

#### `self:held_place()`

The place its enemy was made at and still holds, counted from none; below nothing when it holds none.

**Gives** whole number.

#### `self:set_held_place(held_place)`

Sets it: the place its enemy was made at and still holds, counted from none; below nothing when it holds none.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_place` | whole number | The place its enemy was made at and still holds, counted from none; below nothing when it holds none. |

#### `self:last_place()`

The place it last took; below nothing before it has taken one.

**Gives** whole number.

#### `self:set_last_place(last_place)`

Sets it: the place it last took; below nothing before it has taken one.

| Given | Written as | What it is |
| --- | --- | --- |
| `last_place` | whole number | The place it last took; below nothing before it has taken one. |

#### `self:take_back(enemy)`

Takes back an enemy it made that has come home: the enemy is taken out of the room with no death, the place it held is free, and it is made again after the spawner's interval.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy, one this spawner made. |

#### `self:produce()`

Produces one of its enemies, at its place or the one of its places it takes, and waits its interval before the next.

#### `self:create_enemy()`

Makes one of its enemies.

**Gives** enemy: the enemy, in no room yet.

#### `self:places_itself()`

Whether a kind of spawner takes its place itself as it makes its enemy, and is not given one before.

**Gives** boolean.

#### `self:view_for_places()`

The view its places are chosen by: the part of the room play goes by, as it stands.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:shares_places_with(other)`

Whether `other` shares its places, so that the two never hold the same one: it names the same set.

| Given | Written as | What it is |
| --- | --- | --- |
| `other` | spawner | Another spawner of the room. |

**Gives** boolean: true where they share them.

#### `self:take_place(view_left, view_top, view_width, view_height)`

Chooses and holds the place its next enemy is made at, by `view` and its rule: the place, in the room's pixels, or null where its rule allows none now.

| Given | Written as | What it is |
| --- | --- | --- |
| `view_left` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_top` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_width` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_height` | whole number | The view the place is chosen by, in the room's pixels. |

**Gives** x: whole number or nil, y: whole number or nil: the place; none where its rule allows none now.

#### `self:choose_place(view_left, view_top, view_width, view_height, taken)`

Which of its places its next enemy is made at, by its rule (chooses): none of those in `taken`, which the spawners it shares them with hold; below nothing for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `view_left` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_top` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_width` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_height` | whole number | The view the place is chosen by, in the room's pixels. |
| `taken` | something of the game's own, to keep and to give back | The places it may not have, by their numbers. |

**Gives** whole number: the place's number among its places, from 0; less than nothing for none.

#### `self:brood()`

What it keeps of the enemies it made: which are alive, and its wait before the next.

**Gives** something of the game's own, to keep and to give back.

### spawner: what your code may give

#### `spawns(self)`

The definition of the enemy it produces, a data file of the assets.

**Gives** text.

#### `interval_updates(self)`

How many updates pass between one enemy and the next.

**Gives** whole number.

#### `max_alive(self)`

How many of its enemies may be alive at once.

**Gives** whole number.

#### `places(self)`

The places its enemies may be made at, in the room's pixels, in the order they are looked through; none for its own place alone.

**Gives** something of the game's own, to keep and to give back.

#### `chooses(self)`

How it chooses among its places.

**Gives** one of "in_turn", "by_chance", "in_view_first", "nearest_view", "out_of_view".

#### `place_set(self)`

The name of the set of places it shares with other spawners of the room, which then never hold the same place at once; empty for places of its own.

**Gives** text.

#### `alive_count(self)`

How many of its enemies are alive.

**Gives** whole number.

#### `held_place(self)`

The place its enemy was made at and still holds, counted from none; below nothing when it holds none.

**Gives** whole number.

#### `last_place(self)`

The place it last took; below nothing before it has taken one.

**Gives** whole number.

#### `take_back(self, enemy)`

Takes back an enemy it made that has come home: the enemy is taken out of the room with no death, the place it held is free, and it is made again after the spawner's interval.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy, one this spawner made. |

#### `produce(self)`

Produces one of its enemies, at its place or the one of its places it takes, and waits its interval before the next.

#### `create_enemy(self)`

Makes one of its enemies.

**Gives** enemy: the enemy, in no room yet.

#### `places_itself(self)`

Whether a kind of spawner takes its place itself as it makes its enemy, and is not given one before.

**Gives** boolean.

#### `view_for_places(self)`

The view its places are chosen by: the part of the room play goes by, as it stands.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `shares_places_with(self, other)`

Whether `other` shares its places, so that the two never hold the same one: it names the same set.

| Given | Written as | What it is |
| --- | --- | --- |
| `other` | spawner | Another spawner of the room. |

**Gives** boolean: true where they share them.

#### `take_place(self, view_left, view_top, view_width, view_height)`

Chooses and holds the place its next enemy is made at, by `view` and its rule: the place, in the room's pixels, or null where its rule allows none now.

| Given | Written as | What it is |
| --- | --- | --- |
| `view_left` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_top` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_width` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_height` | whole number | The view the place is chosen by, in the room's pixels. |

**Gives** x: whole number or nil, y: whole number or nil: the place; none where its rule allows none now.

#### `choose_place(self, view_left, view_top, view_width, view_height, taken)`

Which of its places its next enemy is made at, by its rule (chooses): none of those in `taken`, which the spawners it shares them with hold; below nothing for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `view_left` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_top` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_width` | whole number | The view the place is chosen by, in the room's pixels. |
| `view_height` | whole number | The view the place is chosen by, in the room's pixels. |
| `taken` | something of the game's own, to keep and to give back | The places it may not have, by their numbers. |

**Gives** whole number: the place's number among its places, from 0; less than nothing for none.
