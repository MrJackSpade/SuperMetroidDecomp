# What the game offers mods' code: kago

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kago

A Kago: a hive that sits where it is. Every shot or bomb that lands on it shakes the room and brings out a bug; after enough of them the hive dies as an enemy does, in its death and with its drop, as the cartridge's kills it ($A8:ABC0). A power bomb's blast only hurts it, and enough of them destroy it. The bugs are its shots (kago bug), fired by the name "bug". It is solid to Samus, who is stopped by it and can stand on it. Its touch takes no energy and is a touch all the same: a Samus who has sunk into it, as by curling up just above it, is left safe for a while and knocked back if her state lets her be.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kago: what you can call

#### `self:hit_count()`

How many hits it survives; the one after that removes it.

**Gives** whole number.

#### `self:set_hit_count(hit_count)`

Sets it: how many hits it survives; the one after that removes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_count` | whole number | How many hits it survives; the one after that removes it. |

#### `self:struck(dying)`

Answers a hit: the room shakes, a bug comes out, and the hive dies once it has taken enough, in the death no hit decides, as the cartridge's kills it whatever hit it (`$A8:ABBD`). One the hit is killing already dies of it instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying` | boolean | Whether the hit has emptied its health, so that its death takes it away and not this count. |

#### `self:let_out_bug(at_x, at_y)`

Lets out a bug, the last hit's as well: one of its shots, which holds one of the room's places while it lives. With none free no bug comes out.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where it comes out: where the hive is, or where its emptied place puts the last one. Across. |
| `at_y` | number | Where it comes out: where the hive is, or where its emptied place puts the last one. Down. |

#### `self:hits()`

How many hits it has answered so far, each with a bug.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many hits it has answered so far, each with a bug.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many hits it has answered so far, each with a bug. |

### kago: what your code may give

#### `hit_count(self)`

How many hits it survives; the one after that removes it.

**Gives** whole number.

#### `answers_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether the hive answers `hit` by shaking the room and letting out a bug. Shots and bombs it answers; a power bomb's blast only hurts it, as it hurts any enemy, and is not counted among its hits.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true for a hit it answers.

#### `struck(self, dying)`

Answers a hit: the room shakes, a bug comes out, and the hive dies once it has taken enough, in the death no hit decides, as the cartridge's kills it whatever hit it (`$A8:ABBD`). One the hit is killing already dies of it instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying` | boolean | Whether the hit has emptied its health, so that its death takes it away and not this count. |

#### `let_out_bug(self, at_x, at_y)`

Lets out a bug, the last hit's as well: one of its shots, which holds one of the room's places while it lives. With none free no bug comes out.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where it comes out: where the hive is, or where its emptied place puts the last one. Across. |
| `at_y` | number | Where it comes out: where the hive is, or where its emptied place puts the last one. Down. |
