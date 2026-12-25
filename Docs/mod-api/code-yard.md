# What the game offers mods' code: yard

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## yard

A Yard: a snail that crawls round whatever it clings to, stopping at each corner to turn. When Samus looks its way it shuts itself in its shell. She can stand on it; running into it kicks it flying, and a shot knocks it into the air too. Kicked, it bounces to rest and then comes after her in a temper, crawling fast, until it has touched her.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### yard: what you can call

#### `self:starts_on()`

The surface it starts on.

**Gives** one of "below", "right", "above", "left".

#### `self:set_starts_on(starts_on)`

Sets it: the surface it starts on.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_on` | one of "below", "right", "above", "left" | The surface it starts on. |

#### `self:clockwise()`

Whether it crawls clockwise round what it clings to.

**Gives** boolean.

#### `self:set_clockwise(clockwise)`

Sets it: whether it crawls clockwise round what it clings to.

| Given | Written as | What it is |
| --- | --- | --- |
| `clockwise` | boolean | Whether it crawls clockwise round what it clings to. |

#### `self:crawl_speed()`

How far it crawls each update, as a number of pixels.

**Gives** number.

#### `self:set_crawl_speed(crawl_speed)`

Sets it: how far it crawls each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `crawl_speed` | number | How far it crawls each update, as a number of pixels. |

#### `self:way()`

The way it crawls: the surface it is on and the way along it.

**Gives** text.

#### `self:way_of(side, clockwise)`

The name of crawling on a surface one way round.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface is on. |
| `clockwise` | boolean | Whether it goes clockwise round what it clings to. |

**Gives** text: the way's name, as its timelines are named.

#### `self:begun_as(side, clockwise)`

The surface by whose rule a crawl it is turned round into begins, where that is not its own. The original's table of ways gives two of them the other's: going up a wall on its left begins as going leftward under a ceiling, and that as this.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface it is turned round on is on. |
| `clockwise` | boolean | Whether it goes clockwise once turned. |

**Gives** one of "below", "right", "above", "left" or nil: the other surface, or null for a way that begins by its own rule.

#### `self:crawl()`

Crawls one update. At a corner it stops and plays its turn, which leads into the crawl beyond; along a floor or ceiling, soon after a turn, it does not feel ahead and goes round without stopping.

#### `self:still_clings()`

Whether what it clings to is still there, a little beyond a crawling step away: whether a move that far toward it would end in solid ground. It does not move.

**Gives** boolean: true while it is there.

#### `self:watch_samus(samus)`

Shuts it in its shell while Samus is level with it, or below, and looking its way: by the side her pose is on, so that a moonwalk toward it, which looks away from it, is watching it, and one away from it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The room's player, whose place and pose say whether it is watched. |

#### `self:turn_shell_round()`

Turns it to crawl the other way round. The picture showing stays out its time, and the new crawl's timeline begins where the next picture would have. It faces and hides the new way at once. Until that timeline's first cue, one turned into a way the original begins by another's rule (begun as) crawls by that rule: on the other's surface and the way round it went before, which presses just as the way turned to does; so it feels for a ceiling where its wall is, or for a wall where its ceiling is, and finding none turns as from there.

#### `self:let_go()`

Lets it fall off what it clings to.

#### `self:take_off()`

Puts it in the air, shown the way its shell faces.

#### `self:knocked_by_shot()`

Answers a shot: it is knocked into the air, the way Samus faces, unless it is falling or kicked already.

#### `self:reversed(speed)`

A speed turned back, as the original turns it: its whole pixels and its fraction each negated on their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |

**Gives** number: the speed the other way.

#### `self:slowed(speed)`

Its speed across after an update of drag. The original never lets the whole pixels of it reach nought: there the drag changes only the fraction.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed across, in pixels an update; less than nothing for left. |

**Gives** number: the speed after the drag.

#### `self:fallen(speed)`

Its falling speed after an update of gravity. The original never lets the whole pixels of it reach the limit: there gravity changes only the fraction.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed down, in pixels an update; less than nothing for up. |

**Gives** number: the speed after the fall.

#### `self:fly()`

Moves it one update through the air: bouncing off walls, and off the floor until it lands gently enough.

#### `self:land()`

Brings it to rest on the floor in its shut shell: after a plain fall it is calm; after a kick or a shot it is angry, and turns its shell to face Samus. It comes out crawling the way its shell faces.

#### `self:crawl_field()`

What moves it along the surface it clings to, and knows which that is.

**Gives** something of the game's own, to keep and to give back.

#### `self:kicks()`

The speeds down a kick may give it, less than nothing for up, by the whole pixels an update Samus was moving across.

**Gives** table, a list of number.

#### `self:mood()`

What has been done to it.

**Gives** one of "calm", "angry", "hiding", "dropped", "kicked", "launched".

#### `self:set_mood(mood)`

Sets it: what has been done to it.

| Given | Written as | What it is |
| --- | --- | --- |
| `mood` | one of "calm", "angry", "hiding", "dropped", "kicked", "launched" | What has been done to it. |

#### `self:doing()`

What it is doing.

**Gives** one of "still", "hiding", "crawling", "airborne".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "still", "hiding", "crawling", "airborne" | What it is doing. |

#### `self:speed()`

The speed it next takes up crawling at.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: the speed it next takes up crawling at.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed it next takes up crawling at. |

#### `self:flight()`

Its speed through the air.

**Gives** x: number, y: number.

#### `self:set_flight(x, y)`

Sets it: its speed through the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed through the air. Across. |
| `y` | number | Its speed through the air. Down. |

#### `self:faces()`

The way its shell faces: the way it is shown in the air, and the way it sets off on landing.

**Gives** one of "left", "right".

#### `self:set_faces(faces)`

Sets it: the way its shell faces: the way it is shown in the air, and the way it sets off on landing.

| Given | Written as | What it is |
| --- | --- | --- |
| `faces` | one of "left", "right" | The way its shell faces: the way it is shown in the air, and the way it sets off on landing. |

#### `self:hide()`

The timeline it hides with; empty while it cannot hide.

**Gives** text.

#### `self:set_hide(hide)`

Sets it: the timeline it hides with; empty while it cannot hide.

| Given | Written as | What it is |
| --- | --- | --- |
| `hide` | text | The timeline it hides with; empty while it cannot hide. |

#### `self:landing()`

The timeline it lands with.

**Gives** text.

#### `self:set_landing(landing)`

Sets it: the timeline it lands with.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing` | text | The timeline it lands with. |

#### `self:feels_across()`

Whether, hiding, it feels across for what it clings to rather than down. Until its first crawl has begun it feels across whatever it is on, as the original does, so one hidden as its room is set up may fall.

**Gives** boolean.

#### `self:set_feels_across(feels_across)`

Sets it: whether, hiding, it feels across for what it clings to rather than down. Until its first crawl has begun it feels across whatever it is on, as the original does, so one hidden as its room is set up may fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `feels_across` | boolean | Whether, hiding, it feels across for what it clings to rather than down. Until its first crawl has begun it feels across whatever it is on, as the original does, so one hidden as its room is set up may fall. |

#### `self:turn_rest()`

The updates left after a turn for which, along a floor or a ceiling, it goes round a corner without stopping to turn.

**Gives** whole number of updates left.

#### `self:set_turn_rest(turn_rest)`

Sets it: the updates left after a turn for which, along a floor or a ceiling, it goes round a corner without stopping to turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_rest` | whole number of updates left | The updates left after a turn for which, along a floor or a ceiling, it goes round a corner without stopping to turn. |

#### `self:settles_as()`

The crawl it takes up at its next "crawl" cue: the surface and the way round of a way it was turned round into and has begun by another's rule (turn round). Null when it crawls by its own.

**Gives** side: one of "below", "right", "above", "left" or nil, clockwise: boolean or nil.

#### `self:set_settles_as(side?, clockwise?)`

Sets it: the crawl it takes up at its next "crawl" cue: the surface and the way round of a way it was turned round into and has begun by another's rule (turn round). Null when it crawls by its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left"; may be left out | The crawl it takes up at its next "crawl" cue: the surface and the way round of a way it was turned round into and has begun by another's rule (turn round). Null when it crawls by its own. |
| `clockwise` | boolean; may be left out | The crawl it takes up at its next "crawl" cue: the surface and the way round of a way it was turned round into and has begun by another's rule (turn round). Null when it crawls by its own. |

#### `self:crawled_clockwise()`

The way round its crawl last went, as a crawl's cue or a turn set it: what a turn as it lands turns from. Until its first crawl it is counter-clockwise, up a wall to its left, as the cartridge's Yard's direction is before its crawl first names one, wherever it was placed.

**Gives** boolean.

#### `self:set_crawled_clockwise(crawled_clockwise)`

Sets it: the way round its crawl last went, as a crawl's cue or a turn set it: what a turn as it lands turns from. Until its first crawl it is counter-clockwise, up a wall to its left, as the cartridge's Yard's direction is before its crawl first names one, wherever it was placed.

| Given | Written as | What it is |
| --- | --- | --- |
| `crawled_clockwise` | boolean | The way round its crawl last went, as a crawl's cue or a turn set it: what a turn as it lands turns from. Until its first crawl it is counter-clockwise, up a wall to its left, as the cartridge's Yard's direction is before its crawl first names one, wherever it was placed. |

#### `self:falls_with()`

The shake that shakes it off what it clings to, as its data gives it ("falls_with_shake": a super missile striking a wall). Only that shake does, and only as it begins.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_falls_with(falls_with?)`

Sets it: the shake that shakes it off what it clings to, as its data gives it ("falls_with_shake": a super missile striking a wall). Only that shake does, and only as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_with` | something of the game's own, to keep and to give back; may be left out | The shake that shakes it off what it clings to, as its data gives it ("falls_with_shake": a super missile striking a wall). Only that shake does, and only as it begins. |

### yard: what your code may give

#### `starts_on(self)`

The surface it starts on.

**Gives** one of "below", "right", "above", "left".

#### `clockwise(self)`

Whether it crawls clockwise round what it clings to.

**Gives** boolean.

#### `crawl_speed(self)`

How far it crawls each update, as a number of pixels.

**Gives** number.

#### `way(self)`

The way it crawls: the surface it is on and the way along it.

**Gives** text.

#### `way_of(self, side, clockwise)`

The name of crawling on a surface one way round.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface is on. |
| `clockwise` | boolean | Whether it goes clockwise round what it clings to. |

**Gives** text: the way's name, as its timelines are named.

#### `begun_as(self, side, clockwise)`

The surface by whose rule a crawl it is turned round into begins, where that is not its own. The original's table of ways gives two of them the other's: going up a wall on its left begins as going leftward under a ceiling, and that as this.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "below", "right", "above", "left" | The side of it the surface it is turned round on is on. |
| `clockwise` | boolean | Whether it goes clockwise once turned. |

**Gives** one of "below", "right", "above", "left" or nil: the other surface, or null for a way that begins by its own rule.

#### `knocks_shell(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether a hit is a shot, which only knocks its shell into the air, striking it without an impact as the cartridge does, so that a plasma beam flies on: bombs alone do it harm.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true for a hit that does.

#### `crawl(self)`

Crawls one update. At a corner it stops and plays its turn, which leads into the crawl beyond; along a floor or ceiling, soon after a turn, it does not feel ahead and goes round without stopping.

#### `still_clings(self)`

Whether what it clings to is still there, a little beyond a crawling step away: whether a move that far toward it would end in solid ground. It does not move.

**Gives** boolean: true while it is there.

#### `watch_samus(self, samus)`

Shuts it in its shell while Samus is level with it, or below, and looking its way: by the side her pose is on, so that a moonwalk toward it, which looks away from it, is watching it, and one away from it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The room's player, whose place and pose say whether it is watched. |

#### `turn_shell_round(self)`

Turns it to crawl the other way round. The picture showing stays out its time, and the new crawl's timeline begins where the next picture would have. It faces and hides the new way at once. Until that timeline's first cue, one turned into a way the original begins by another's rule (begun as) crawls by that rule: on the other's surface and the way round it went before, which presses just as the way turned to does; so it feels for a ceiling where its wall is, or for a wall where its ceiling is, and finding none turns as from there.

#### `let_go(self)`

Lets it fall off what it clings to.

#### `take_off(self)`

Puts it in the air, shown the way its shell faces.

#### `knocked_by_shot(self)`

Answers a shot: it is knocked into the air, the way Samus faces, unless it is falling or kicked already.

#### `reversed(self, speed)`

A speed turned back, as the original turns it: its whole pixels and its fraction each negated on their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |

**Gives** number: the speed the other way.

#### `slowed(self, speed)`

Its speed across after an update of drag. The original never lets the whole pixels of it reach nought: there the drag changes only the fraction.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed across, in pixels an update; less than nothing for left. |

**Gives** number: the speed after the drag.

#### `fallen(self, speed)`

Its falling speed after an update of gravity. The original never lets the whole pixels of it reach the limit: there gravity changes only the fraction.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed down, in pixels an update; less than nothing for up. |

**Gives** number: the speed after the fall.

#### `fly(self)`

Moves it one update through the air: bouncing off walls, and off the floor until it lands gently enough.

#### `land(self)`

Brings it to rest on the floor in its shut shell: after a plain fall it is calm; after a kick or a shot it is angry, and turns its shell to face Samus. It comes out crawling the way its shell faces.
