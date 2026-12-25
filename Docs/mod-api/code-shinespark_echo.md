# What the game offers mods' code: shinespark_echo

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shinespark_echo

One of the two echoes of Samus thrown off as a shinespark ends. While she is held where she crashed they circle her, out and round and back in, doing no harm; then they are let go, and fly straight out from her, hurting what they pass through, until they have left the screen. One still on the screen when it has flown 256 pixels out is back on her and flies out again, as the cartridge places it by its distance counted within 256. It has no picture of its own: it repeats the whole picture her body last showed, in her colours, and only on the clock's odd updates.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shinespark_echo: what you can call

#### `self:circle(samus, angle, radius)`

Puts the echo at an angle and distance from her, while it circles.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, held where she crashed. |
| `angle` | whole number | The way it lies from her, clockwise from straight up in 256ths of a turn. |
| `radius` | whole number | How far from her it lies, in pixels. |

#### `self:fly(angle, leaves_height_to?)`

Lets the echo go, straight out from her at an angle; the first leaves its height to `leaves_height_to` as it flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The way it flies, clockwise from straight up in 256ths of a turn. |
| `leaves_height_to` | something of the game's own, to keep and to give back; may be left out | What the next crash's echoes count their circling on from; null for the second echo. |

#### `self:dismiss(room)`

Takes the echo away, for a shinespark that ends some other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it leaves; one that has ended already is let be. |

#### `self:place(samus)`

Puts it at its angle and distance from where she is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by the whole pixel she is at. |

#### `self:angle()`

The way it lies from her, clockwise from straight up in 256ths of a turn.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the way it lies from her, clockwise from straight up in 256ths of a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The way it lies from her, clockwise from straight up in 256ths of a turn. |

#### `self:radius()`

How far it lies from her, in pixels; flying, how far it has flown in all.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how far it lies from her, in pixels; flying, how far it has flown in all.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How far it lies from her, in pixels; flying, how far it has flown in all. |

#### `self:flying()`

Whether it has been let go and flies out, and not circles her.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether it has been let go and flies out, and not circles her.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether it has been let go and flies out, and not circles her. |

#### `self:picture()`

What draws it, repeating her body's picture; null before it is launched.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_picture(picture?)`

Sets it: what draws it, repeating her body's picture; null before it is launched.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back; may be left out | What draws it, repeating her body's picture; null before it is launched. |

#### `self:leaves_height_to()`

What the first echo leaves its height to on each update it flies; none for the second.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_leaves_height_to(leaves_height_to?)`

Sets it: what the first echo leaves its height to on each update it flies; none for the second.

| Given | Written as | What it is |
| --- | --- | --- |
| `leaves_height_to` | something of the game's own, to keep and to give back; may be left out | What the first echo leaves its height to on each update it flies; none for the second. |

### shinespark_echo: what your code may give

#### `circle(self, samus, angle, radius)`

Puts the echo at an angle and distance from her, while it circles.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, held where she crashed. |
| `angle` | whole number | The way it lies from her, clockwise from straight up in 256ths of a turn. |
| `radius` | whole number | How far from her it lies, in pixels. |

#### `fly(self, angle, leaves_height_to?)`

Lets the echo go, straight out from her at an angle; the first leaves its height to `leaves_height_to` as it flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The way it flies, clockwise from straight up in 256ths of a turn. |
| `leaves_height_to` | something of the game's own, to keep and to give back; may be left out | What the next crash's echoes count their circling on from; null for the second echo. |

#### `dismiss(self, room)`

Takes the echo away, for a shinespark that ends some other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it leaves; one that has ended already is let be. |

#### `place(self, samus)`

Puts it at its angle and distance from where she is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by the whole pixel she is at. |
