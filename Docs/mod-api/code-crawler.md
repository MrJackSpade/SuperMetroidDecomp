# What the game offers mods' code: crawler

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crawler

A crawler: it follows the surface it is on, round every corner, and does nothing else. The Zoomers, the Zeela, the Sova, the Sciser, the Zero and the Viola are all this scene with their own data files. One that pursues turns toward Samus when it is free to; a hard enough shake of the room makes any of them let go and fall.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crawler: what you can call

#### `self:starts_on()`

The side the surface it starts on is on.

**Gives** one of "below", "right", "above", "left".

#### `self:set_starts_on(starts_on)`

Sets it: the side the surface it starts on is on.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_on` | one of "below", "right", "above", "left" | The side the surface it starts on is on. |

#### `self:presses_left()`

Whether it starts pressing left, not right: the way it crawls along a floor or ceiling, or the wall it presses into.

**Gives** boolean.

#### `self:set_presses_left(presses_left)`

Sets it: whether it starts pressing left, not right: the way it crawls along a floor or ceiling, or the wall it presses into.

| Given | Written as | What it is |
| --- | --- | --- |
| `presses_left` | boolean | Whether it starts pressing left, not right: the way it crawls along a floor or ceiling, or the wall it presses into. |

#### `self:presses_up()`

Whether it starts pressing up, not down: the way it crawls along a wall, or the ceiling it presses into. One placed pressing away from its surface turns about until it finds something to cling to, as on the cartridge.

**Gives** boolean.

#### `self:set_presses_up(presses_up)`

Sets it: whether it starts pressing up, not down: the way it crawls along a wall, or the ceiling it presses into. One placed pressing away from its surface turns about until it finds something to cling to, as on the cartridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `presses_up` | boolean | Whether it starts pressing up, not down: the way it crawls along a wall, or the ceiling it presses into. One placed pressing away from its surface turns about until it finds something to cling to, as on the cartridge. |

#### `self:crawl_speed()`

How far it crawls each update, as a number of pixels; zero to stay put until it has fallen and landed once.

**Gives** number.

#### `self:set_crawl_speed(crawl_speed)`

Sets it: how far it crawls each update, as a number of pixels; zero to stay put until it has fallen and landed once.

| Given | Written as | What it is |
| --- | --- | --- |
| `crawl_speed` | number | How far it crawls each update, as a number of pixels; zero to stay put until it has fallen and landed once. |

#### `self:crawl_from(side, leftward, upward, settled)`

Puts it on the surface on `side`, pressing the ways given (start). One placed in a room is not yet settled: its first update only settles it. One met already crawling, as play begun where a crawler is under way meets it, is settled, and crawls from its next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface is on. |
| `leftward` | boolean | Whether it presses left, not right. |
| `upward` | boolean | Whether it presses up, not down. |
| `settled` | boolean | Whether it crawls from its next update, not the one after. |

#### `self:show_surface()`

Shows the timeline of the surface it is on.

#### `self:falls_with()`

The shake that makes it let go of its surface, as its data gives it ("falls_with_shake": a super missile striking a wall); none where its data gives none. Only that shake does, and only as it begins.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_falls_with(falls_with?)`

Sets it: the shake that makes it let go of its surface, as its data gives it ("falls_with_shake": a super missile striking a wall); none where its data gives none. Only that shake does, and only as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_with` | something of the game's own, to keep and to give back; may be left out | The shake that makes it let go of its surface, as its data gives it ("falls_with_shake": a super missile striking a wall); none where its data gives none. Only that shake does, and only as it begins. |

#### `self:crawl()`

Its way of following a surface, and of falling when it lets go.

**Gives** something of the game's own, to keep and to give back.

#### `self:settled()`

Whether it has settled on its surface, and so moves on its next update.

**Gives** boolean.

#### `self:set_settled(settled)`

Sets it: whether it has settled on its surface, and so moves on its next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `settled` | boolean | Whether it has settled on its surface, and so moves on its next update. |

#### `self:falls_for_good()`

Whether it lets go again each time it lands.

**Gives** boolean.

#### `self:set_falls_for_good(falls_for_good)`

Sets it: whether it lets go again each time it lands.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_for_good` | boolean | Whether it lets go again each time it lands. |

### crawler: what your code may give

#### `starts_on(self)`

The side the surface it starts on is on.

**Gives** one of "below", "right", "above", "left".

#### `presses_left(self)`

Whether it starts pressing left, not right: the way it crawls along a floor or ceiling, or the wall it presses into.

**Gives** boolean.

#### `presses_up(self)`

Whether it starts pressing up, not down: the way it crawls along a wall, or the ceiling it presses into. One placed pressing away from its surface turns about until it finds something to cling to, as on the cartridge.

**Gives** boolean.

#### `crawl_speed(self)`

How far it crawls each update, as a number of pixels; zero to stay put until it has fallen and landed once.

**Gives** number.

#### `crawl_from(self, side, leftward, upward, settled)`

Puts it on the surface on `side`, pressing the ways given (start). One placed in a room is not yet settled: its first update only settles it. One met already crawling, as play begun where a crawler is under way meets it, is settled, and crawls from its next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface is on. |
| `leftward` | boolean | Whether it presses left, not right. |
| `upward` | boolean | Whether it presses up, not down. |
| `settled` | boolean | Whether it crawls from its next update, not the one after. |

#### `show_surface(self)`

Shows the timeline of the surface it is on.
