# What the game offers mods' code: baby_metroid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## baby_metroid

The giant Metroid of Tourian. When Samus comes into its room the room closes behind her. It falls on a Sidehopper and drains it, then turns on her: it hovers, then chases, clamps on and drains her nearly to nothing, slowing her as it does. Then it knows her. It lets go, hovers at her shoulders, stays near her a while as she gets up, and flies off. Shots and a spinning Samus only push it about.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### baby_metroid: what you can call

#### `self:victim()`

The Sidehopper it feeds on.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_victim(victim)`

Sets it: the Sidehopper it feeds on.

| Given | Written as | What it is |
| --- | --- | --- |
| `victim` | something of the game's own, to keep and to give back | The Sidehopper it feeds on. |

#### `self:told_of_room()`

What is told "close" as its room closes and "open" as it opens again, in this order: the screens shut to the view, and what walls its arena in.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_room(told_of_room)`

Sets it: what is told "close" as its room closes and "open" as it opens again, in this order: the screens shut to the view, and what walls its arena in.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_room` | something of the game's own, to keep and to give back | What is told "close" as its room closes and "open" as it opens again, in this order: the screens shut to the view, and what walls its arena in. |

#### `self:attack_music()`

The music of its attack, by name.

**Gives** text.

#### `self:set_attack_music(attack_music)`

Sets it: the music of its attack, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `attack_music` | text | The music of its attack, by name. |

#### `self:afterward_music()`

The music once it has let Samus go, by name.

**Gives** text.

#### `self:set_afterward_music(afterward_music)`

Sets it: the music once it has let Samus go, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `afterward_music` | text | The music once it has let Samus go, by name. |

#### `self:told_of_view()`

What is told "arena_reached" as it wakes, before its room is told to close: what puts the view's left edge at its arena's.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_view(told_of_view)`

Sets it: what is told "arena_reached" as it wakes, before its room is told to close: what puts the view's left edge at its arena's.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_view` | something of the game's own, to keep and to give back | What is told "arena_reached" as it wakes, before its room is told to close: what puts the view's left edge at its arena's. |

#### `self:arena_left()`

How far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this, and what it tells of the view (told of view) puts the view's left edge there as it does.

**Gives** whole number.

#### `self:set_arena_left(arena_left)`

Sets it: how far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this, and what it tells of the view (told of view) puts the view's left edge there as it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_left` | whole number | How far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this, and what it tells of the view (told of view) puts the view's left edge there as it does. |

#### `self:on_its_prey()`

Where its middle is from its prey's as it clamps on (on its prey).

**Gives** x: number, y: number.

#### `self:shown_at_rest(content)`

What it shows as its room is entered: the first picture of its hover, at the first beat of its pulse.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `self:step_doing(samus)`

Plays one step of what it is doing. Returns whether the next step is to be played at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it turns on. |

**Gives** boolean: true where the next step is played on this update too.

#### `self:drain_samus(samus, shake_x, shake_y)`

Clamped on Samus it takes her energy every update, slowing her and her fall, until she has almost none.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Its prey, who loses four energy an update, or two with what protects from draining. |
| `shake_x` | number | Where it shakes to on this update, from where it holds on to her. Across. |
| `shake_y` | number | Where it shakes to on this update, from where it holds on to her. Down. |

#### `self:follow_samus(samus)`

Stays by Samus once it has let her go. Returns whether it is time to leave: it has kept right over her long enough, or she has gone far to the left.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it hovers 18 pixels above the middle of. |

**Gives** boolean: true once it is time to leave.

#### `self:build_lock(samus, reach)`

It grows surer of her the longer it is right over her, and less sure when it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by how far across she is; how high she is does not matter. |
| `reach` | whole number | How far across from her, in pixels, no longer counts as right over her. |

#### `self:hover_target(followed_x, followed_y)`

Where it hovers: usually high over the place, and now and then, for a moment, at the place itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `followed_x` | number | The place it follows: Samus's, or just above her. Across. |
| `followed_y` | number | The place it follows: Samus's, or just above her. Down. |

**Gives** x: number, y: number: the place it makes for.

#### `self:stop_following()`

Once it has let Samus go, anything she does to it sends it on its way.

#### `self:step_membrane()`

Its membrane beats, slowly or fast; every few beats it cries.

#### `self:prey()`

The Sidehopper it feeds on.

**Gives** dead_sidehopper: the Sidehopper; a room without it is an error.

#### `self:body_of(enemy)`

The rectangle of an enemy's body, about its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy; one with no body collider throws. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle, in the room's pixels.

#### `self:tell_room(what)`

Tells whatever listens that its room closes or opens.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | What they are told: "close" or "open". |

#### `self:fly_toward(target_x, target_y, divisor)`

Draws it toward a place.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | Where in the room it is drawn: its prey, Samus, a place beside her, or its way out. Across. |
| `target_y` | number | Where in the room it is drawn: its prey, Samus, a place beside her, or its way out. Down. |
| `divisor` | whole number | How gently it is drawn: 1 the hardest, 16 the gentlest. |

#### `self:is_over(place_x, place_y, reach_across, reach_down)`

Whether it is over something at `place` reaching that far from its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The middle of the thing. Across. |
| `place_y` | number | The middle of the thing. Down. |
| `reach_across` | whole number | How far the thing reaches either side of it, in pixels. |
| `reach_down` | whole number | How far it reaches above and below it, in pixels. |

**Gives** boolean: true while it is over it.

#### `self:push_away_from(source_x, source_y, speed)`

Knocks it away from something at `source`. As on the cartridge: the grapple's angle to it between whole pixels, clockwise from up, taken backward, and the speed in 256ths of a pixel along that angle's sine across and along its sine a quarter turn on down.

| Given | Written as | What it is |
| --- | --- | --- |
| `source_x` | number | Where the thing is. Across. |
| `source_y` | number | Where the thing is. Down. |
| `speed` | number | The speed it is given, on top of its own. |

#### `self:stand_over(spot_x, spot_y)`

Puts it at the whole pixels of `spot`, keeping the parts of a pixel it has, as the cartridge sets the place it holds on to: what it holds is followed only to the whole pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `spot_x` | number | The place, whose parts of a pixel are not used. Across. |
| `spot_y` | number | The place, whose parts of a pixel are not used. Down. |

#### `self:close_on(target_x, target_y)`

Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns whether it is there, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place, gone by in whole pixels. Across. |
| `target_y` | number | The place, gone by in whole pixels. Down. |

**Gives** boolean: true once it is there.

#### `self:fade_count()`

The session's count of steps the gradual fades share, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_fade_count(fade_count)`

Sets it: the session's count of steps the gradual fades share, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_count` | something of the game's own, to keep and to give back | The session's count of steps the gradual fades share, handed as this is made. |

#### `self:doing()`

The step of its scene it is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:again()`

Whether the step of its stage asked for the next to be played on this update too.

**Gives** boolean.

#### `self:set_again(again)`

Sets it: whether the step of its stage asked for the next to be played on this update too.

| Given | Written as | What it is |
| --- | --- | --- |
| `again` | boolean | Whether the step of its stage asked for the next to be played on this update too. |

#### `self:timer()`

How many more updates the step lasts, for those that last a set time.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many more updates the step lasts, for those that last a set time.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many more updates the step lasts, for those that last a set time. |

#### `self:reacts_to_samus()`

Whether Samus's touch and her shots do anything to it.

**Gives** boolean.

#### `self:set_reacts_to_samus(reacts_to_samus)`

Sets it: whether Samus's touch and her shots do anything to it.

| Given | Written as | What it is |
| --- | --- | --- |
| `reacts_to_samus` | boolean | Whether Samus's touch and her shots do anything to it. |

#### `self:cries()`

Whether its membrane's beats have it cry: from its waking until it has drained her.

**Gives** boolean.

#### `self:set_cries(cries)`

Sets it: whether its membrane's beats have it cry: from its waking until it has drained her.

| Given | Written as | What it is |
| --- | --- | --- |
| `cries` | boolean | Whether its membrane's beats have it cry: from its waking until it has drained her. |

#### `self:feeding()`

Whether it is clamped on something and draining it, its membrane beating the faster.

**Gives** boolean.

#### `self:set_feeding(feeding)`

Sets it: whether it is clamped on something and draining it, its membrane beating the faster.

| Given | Written as | What it is |
| --- | --- | --- |
| `feeding` | boolean | Whether it is clamped on something and draining it, its membrane beating the faster. |

#### `self:pulse_wait()`

How many more updates until its membrane's next beat.

**Gives** whole number.

#### `self:set_pulse_wait(pulse_wait)`

Sets it: how many more updates until its membrane's next beat.

| Given | Written as | What it is |
| --- | --- | --- |
| `pulse_wait` | whole number | How many more updates until its membrane's next beat. |

#### `self:pulse_beat()`

The number of the beat its membrane shows, from nought.

**Gives** whole number.

#### `self:set_pulse_beat(pulse_beat)`

Sets it: the number of the beat its membrane shows, from nought.

| Given | Written as | What it is |
| --- | --- | --- |
| `pulse_beat` | whole number | The number of the beat its membrane shows, from nought. |

#### `self:cries_wait()`

How many more times the beat it cries on comes round before it cries.

**Gives** whole number.

#### `self:set_cries_wait(cries_wait)`

Sets it: how many more times the beat it cries on comes round before it cries.

| Given | Written as | What it is |
| --- | --- | --- |
| `cries_wait` | whole number | How many more times the beat it cries on comes round before it cries. |

#### `self:lock()`

How sure of Samus it has grown: more for each update it is right over her, less for each it is not.

**Gives** whole number.

#### `self:set_lock(lock)`

Sets it: how sure of Samus it has grown: more for each update it is right over her, less for each it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `lock` | whole number | How sure of Samus it has grown: more for each update it is right over her, less for each it is not. |

#### `self:hover()`

How many more updates it makes for the place it follows itself, and not for high over it.

**Gives** whole number.

#### `self:set_hover(hover)`

Sets it: how many more updates it makes for the place it follows itself, and not for high over it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hover` | whole number | How many more updates it makes for the place it follows itself, and not for high over it. |

#### `self:beside_left()`

Whether it flies at her left shoulder, or her right.

**Gives** boolean.

#### `self:set_beside_left(beside_left)`

Sets it: whether it flies at her left shoulder, or her right.

| Given | Written as | What it is |
| --- | --- | --- |
| `beside_left` | boolean | Whether it flies at her left shoulder, or her right. |

#### `self:sidehopper_drain()`

How many more updates it drains the Sidehopper.

**Gives** whole number.

#### `self:set_sidehopper_drain(sidehopper_drain)`

Sets it: how many more updates it drains the Sidehopper.

| Given | Written as | What it is |
| --- | --- | --- |
| `sidehopper_drain` | whole number | How many more updates it drains the Sidehopper. |

### baby_metroid: what your code may give

#### `victim(self)`

The Sidehopper it feeds on.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_room(self)`

What is told "close" as its room closes and "open" as it opens again, in this order: the screens shut to the view, and what walls its arena in.

**Gives** something of the game's own, to keep and to give back.

#### `attack_music(self)`

The music of its attack, by name.

**Gives** text.

#### `afterward_music(self)`

The music once it has let Samus go, by name.

**Gives** text.

#### `told_of_view(self)`

What is told "arena_reached" as it wakes, before its room is told to close: what puts the view's left edge at its arena's.

**Gives** something of the game's own, to keep and to give back.

#### `arena_left(self)`

How far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this, and what it tells of the view (told of view) puts the view's left edge there as it does.

**Gives** whole number.

#### `on_its_prey(self)`

Where its middle is from its prey's as it clamps on (on its prey).

**Gives** x: number, y: number.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: the first picture of its hover, at the first beat of its pulse.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `step_doing(self, samus)`

Plays one step of what it is doing. Returns whether the next step is to be played at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it turns on. |

**Gives** boolean: true where the next step is played on this update too.

#### `drain_samus(self, samus, shake_x, shake_y)`

Clamped on Samus it takes her energy every update, slowing her and her fall, until she has almost none.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Its prey, who loses four energy an update, or two with what protects from draining. |
| `shake_x` | number | Where it shakes to on this update, from where it holds on to her. Across. |
| `shake_y` | number | Where it shakes to on this update, from where it holds on to her. Down. |

#### `follow_samus(self, samus)`

Stays by Samus once it has let her go. Returns whether it is time to leave: it has kept right over her long enough, or she has gone far to the left.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it hovers 18 pixels above the middle of. |

**Gives** boolean: true once it is time to leave.

#### `build_lock(self, samus, reach)`

It grows surer of her the longer it is right over her, and less sure when it is not.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, by how far across she is; how high she is does not matter. |
| `reach` | whole number | How far across from her, in pixels, no longer counts as right over her. |

#### `hover_target(self, followed_x, followed_y)`

Where it hovers: usually high over the place, and now and then, for a moment, at the place itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `followed_x` | number | The place it follows: Samus's, or just above her. Across. |
| `followed_y` | number | The place it follows: Samus's, or just above her. Down. |

**Gives** x: number, y: number: the place it makes for.

#### `stop_following(self)`

Once it has let Samus go, anything she does to it sends it on its way.

#### `step_membrane(self)`

Its membrane beats, slowly or fast; every few beats it cries.

#### `prey(self)`

The Sidehopper it feeds on.

**Gives** dead_sidehopper: the Sidehopper; a room without it is an error.

#### `body_of(self, enemy)`

The rectangle of an enemy's body, about its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | The enemy; one with no body collider throws. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle, in the room's pixels.

#### `tell_room(self, what)`

Tells whatever listens that its room closes or opens.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | What they are told: "close" or "open". |

#### `fly_toward(self, target_x, target_y, divisor)`

Draws it toward a place.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | Where in the room it is drawn: its prey, Samus, a place beside her, or its way out. Across. |
| `target_y` | number | Where in the room it is drawn: its prey, Samus, a place beside her, or its way out. Down. |
| `divisor` | whole number | How gently it is drawn: 1 the hardest, 16 the gentlest. |

#### `is_over(self, place_x, place_y, reach_across, reach_down)`

Whether it is over something at `place` reaching that far from its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The middle of the thing. Across. |
| `place_y` | number | The middle of the thing. Down. |
| `reach_across` | whole number | How far the thing reaches either side of it, in pixels. |
| `reach_down` | whole number | How far it reaches above and below it, in pixels. |

**Gives** boolean: true while it is over it.

#### `push_away_from(self, source_x, source_y, speed)`

Knocks it away from something at `source`. As on the cartridge: the grapple's angle to it between whole pixels, clockwise from up, taken backward, and the speed in 256ths of a pixel along that angle's sine across and along its sine a quarter turn on down.

| Given | Written as | What it is |
| --- | --- | --- |
| `source_x` | number | Where the thing is. Across. |
| `source_y` | number | Where the thing is. Down. |
| `speed` | number | The speed it is given, on top of its own. |

#### `stand_over(self, spot_x, spot_y)`

Puts it at the whole pixels of `spot`, keeping the parts of a pixel it has, as the cartridge sets the place it holds on to: what it holds is followed only to the whole pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `spot_x` | number | The place, whose parts of a pixel are not used. Across. |
| `spot_y` | number | The place, whose parts of a pixel are not used. Down. |

#### `close_on(self, target_x, target_y)`

Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns whether it is there, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place, gone by in whole pixels. Across. |
| `target_y` | number | The place, gone by in whole pixels. Down. |

**Gives** boolean: true once it is there.
