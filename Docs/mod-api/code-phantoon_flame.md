# What the game offers mods' code: phantoon_flame

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## phantoon_flame

One of Phantoon's flames. Phantoon tells each what to do: ring it at the start of the fight and close in; fall from its mouth, bounce and burn out; spiral or fan out from it; or hang in a row and rain down. Its settings say whether shots put it out and what it may leave.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### phantoon_flame: what you can call

#### `self:orbit_at_start(phantoon, angle)`

Sets it in the ring about Phantoon at the start of the fight, at an angle round it.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon whose ring it is of, who says when the ring closes. |
| `angle` | whole number | Where on the ring it is, in 256ths of a turn clockwise from straight up. |

#### `self:spiral(phantoon, angle)`

Sets it spiralling out from Phantoon, starting at an angle round it.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon it spirals about, going with him as he moves. |
| `angle` | whole number | The way it sets off, in 256ths of a turn clockwise from straight up. |

#### `self:rage(phantoon, angle, turn)`

Sets it flying out from Phantoon in its rage, starting at an angle and turning as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon it flies out from. |
| `angle` | whole number | The way it sets off, in 256ths of a turn clockwise from straight up. |
| `turn` | whole number | How far round it goes each update, in 256ths of a turn clockwise; the other way, where less than nothing. |

#### `self:fall()`

Lets it fall from Phantoon's mouth; it cannot hurt until it has landed.

#### `self:rain(hang_updates)`

Hangs it in the air for some updates, and then lets it fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `hang_updates` | whole number | How many updates it hangs. |

#### `self:rest()`

Leaves it burning out where it lies.

#### `self:place_on_ring()`

Puts it on its circle about Phantoon: straight up at nothing, turning clockwise. As on the cartridge, each way is the radius counted within 256 times the sine in 256ths, cut off toward nothing.

#### `self:reach_along(angle)`

How far along an angle's sine its radius reaches, in whole pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn. |

**Gives** whole number: how far, in whole pixels.

#### `self:doing()`

What it is doing.

**Gives** one of "nothing", "ring_waiting", "ring_closing", "falling", "landed", "bouncing", "raging", "spiralling", "hanging", "raining", "still".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "nothing", "ring_waiting", "ring_closing", "falling", "landed", "bouncing", "raging", "spiralling", "hanging", "raining", "still" | What it is doing. |

#### `self:phantoon()`

The Phantoon it circles; null for one that falls or rains.

**Gives** phantoon or nil.

#### `self:set_phantoon(phantoon?)`

Sets it: the Phantoon it circles; null for one that falls or rains.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon; may be left out | The Phantoon it circles; null for one that falls or rains. |

#### `self:angle()`

Where it is on its circle, in 256ths of a turn clockwise from straight up, counted on without end.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: where it is on its circle, in 256ths of a turn clockwise from straight up, counted on without end.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | Where it is on its circle, in 256ths of a turn clockwise from straight up, counted on without end. |

#### `self:turn()`

How far round its circle it goes each update as it flies out, in 256ths of a turn; the other way, where less than nothing.

**Gives** whole number.

#### `self:set_turn(turn)`

Sets it: how far round its circle it goes each update as it flies out, in 256ths of a turn; the other way, where less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far round its circle it goes each update as it flies out, in 256ths of a turn; the other way, where less than nothing. |

#### `self:radius()`

How far from the circle's middle it is, in pixels.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how far from the circle's middle it is, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How far from the circle's middle it is, in pixels. |

#### `self:wait()`

How many more updates it holds, lies or hangs before it goes on.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates it holds, lies or hangs before it goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates it holds, lies or hangs before it goes on. |

#### `self:bounces()`

How many times it has bounced.

**Gives** whole number.

#### `self:set_bounces(bounces)`

Sets it: how many times it has bounced.

| Given | Written as | What it is |
| --- | --- | --- |
| `bounces` | whole number | How many times it has bounced. |

### phantoon_flame: what your code may give

#### `orbit_at_start(self, phantoon, angle)`

Sets it in the ring about Phantoon at the start of the fight, at an angle round it.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon whose ring it is of, who says when the ring closes. |
| `angle` | whole number | Where on the ring it is, in 256ths of a turn clockwise from straight up. |

#### `spiral(self, phantoon, angle)`

Sets it spiralling out from Phantoon, starting at an angle round it.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon it spirals about, going with him as he moves. |
| `angle` | whole number | The way it sets off, in 256ths of a turn clockwise from straight up. |

#### `rage(self, phantoon, angle, turn)`

Sets it flying out from Phantoon in its rage, starting at an angle and turning as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `phantoon` | phantoon | The Phantoon it flies out from. |
| `angle` | whole number | The way it sets off, in 256ths of a turn clockwise from straight up. |
| `turn` | whole number | How far round it goes each update, in 256ths of a turn clockwise; the other way, where less than nothing. |

#### `fall(self)`

Lets it fall from Phantoon's mouth; it cannot hurt until it has landed.

#### `rain(self, hang_updates)`

Hangs it in the air for some updates, and then lets it fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `hang_updates` | whole number | How many updates it hangs. |

#### `rest(self)`

Leaves it burning out where it lies.

#### `place_on_ring(self)`

Puts it on its circle about Phantoon: straight up at nothing, turning clockwise. As on the cartridge, each way is the radius counted within 256 times the sine in 256ths, cut off toward nothing.

#### `reach_along(self, angle)`

How far along an angle's sine its radius reaches, in whole pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn. |

**Gives** whole number: how far, in whole pixels.
