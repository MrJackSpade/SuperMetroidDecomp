# What the game offers mods' code: shinespark_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shinespark_state

A shinespark: with a shine stored, a jump taken up aiming level with her arm at rest, up or diagonally up winds her up and then launches her in a straight line, across, up or diagonally, faster and faster, hurting what she passes through and costing her energy as she goes. It ends against something solid, or when her energy runs low. There she is held while two echoes of her circle out, round and back in; then, after a moment, the echoes are let go and fly off, and she is free. How long they circle is counted on from what the last crash left (crash orbit travel). The circling echoes are no shots of hers; let go, each takes one of her shots' places, the second while one is free and the first only while two are, and one with no place is gone. As it ends it shows her looks the cue "shinespark_crashed" at the middle of her body.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shinespark_state: what you can call

#### `self:crash()`

The stage of the crash, by its name: "expanding" as the echoes go out, "circling" as they go round her, "contracting" as they are drawn in, and "holding" once they are in. Set, the crash goes on from the start of that stage.

**Gives** text.

#### `self:set_crash(crash)`

Sets it: the stage of the crash, by its name: "expanding" as the echoes go out, "circling" as they go round her, "contracting" as they are drawn in, and "holding" once they are in. Set, the crash goes on from the start of that stage.

| Given | Written as | What it is |
| --- | --- | --- |
| `crash` | text | The stage of the crash, by its name: "expanding" as the echoes go out, "circling" as they go round her, "contracting" as they are drawn in, and "holding" once they are in. Set, the crash goes on from the start of that stage. |

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:is_winding_up()`

Whether she is still winding up.

**Gives** boolean.

#### `self:way()`

The way it flies or flew: 1 right, -1 left or 0 across, and -1 up or 0 down; straight up as it winds up, the way it goes with none asked for.

**Gives** across: whole number, down: whole number.

#### `self:goes_on_beneath_a_suit()`

Its windup goes on beneath a suit.

**Gives** boolean.

#### `self:go_on_from_suit(samus)`

The windup goes on beneath the poses her input gives her (windup beneath a pose), as the cartridge's suit leaves the windup's movement in place and her input free. She is let go in the front view's body she was put in, nothing of her place changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `self:is_crashing()`

Whether it has crashed and its crash is playing out.

**Gives** boolean.

#### `self:let_fall_drained(updates)`

Lets her fall drained while the crash plays out, as the giant Metroid does as its drain ends: she kneels, and the crash goes on carrying her. Should the crash end within `updates` it stands her up, hers to steer again, as the cartridge's crash takes back the pose its drained fall had not yet taken over; otherwise, once they have passed, she falls drained.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many of her updates pass until she falls, the one she falls on counted; one at least. |

#### `self:sends_echoes_off()`

Whether her speed echoes have been sent off as she winds up: from the first update of the windup that launches nothing, as the cartridge lets her run's momentum go on each such update.

**Gives** boolean.

#### `self:set_sends_echoes_off(sends_echoes_off)`

Sets it: whether her speed echoes have been sent off as she winds up: from the first update of the windup that launches nothing, as the cartridge lets her run's momentum go on each such update.

| Given | Written as | What it is |
| --- | --- | --- |
| `sends_echoes_off` | boolean | Whether her speed echoes have been sent off as she winds up: from the first update of the windup that launches nothing, as the cartridge lets her run's momentum go on each such update. |

#### `self:flown_from()`

Where she stood before she moved this update, while she flies; none on the update she launches and once she has crashed. Her speed echoes are left from here.

**Gives** x: number or nil, y: number or nil.

#### `self:set_flown_from(x?, y?)`

Sets it: where she stood before she moved this update, while she flies; none on the update she launches and once she has crashed. Her speed echoes are left from here.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number; may be left out | Where she stood before she moved this update, while she flies; none on the update she launches and once she has crashed. Her speed echoes are left from here. Across. |
| `y` | number; may be left out | Where she stood before she moved this update, while she flies; none on the update she launches and once she has crashed. Her speed echoes are left from here. Down. |

#### `self:wind_up(samus)`

Waits for a direction, which launches her only with the jump held, the first of these that holds, as the cartridge has it: up launches her straight up, the angle-up action diagonally the way she faces, and the way she faces across. The way behind her does nothing. The windup running out launches her straight up, whatever is held on that update: the cartridge's launch then takes the place of what the input asked for. An update that launches nothing lets her run's momentum go. A windup left standing ( left standing) never runs out: only a direction launches her from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by what she holds and which way she faces. |

#### `self:launch_as_held(samus, input, forward)`

Launches her as her input asks in the windup, with the jump held: with up, straight up; with an aim up, diagonally the way she faces; and with the way she faces, across.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, winding up. |
| `input` | something of the game's own, to keep and to give back | What she holds and has pressed on this update. |
| `forward` | whole number | The way she faces: 1 for right, -1 for left. |

**Gives** boolean: whether she was launched.

#### `self:launch(samus, across, down)`

Launches her the given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose game the launch is heard in; she first moves on her next update. |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way she flies down: -1 up, 0 neither. |

#### `self:fly(samus)`

Flies one update: she moves, hurts what she touches, pays energy, and crashes if stopped or spent. Her body is an attack from an update she has flown until her next move, and only then: wound up and crashed she is hit as in any other state, as the cartridge makes her body an attack in the spark's flight alone. A flight across that a slope lifts her onto may become something else (lifted onto slope), which is what it answers; otherwise null.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, moved, charged an energy, and left held where she is if the flight ends. |

**Gives** player_state or nil: the state; null for none.

#### `self:let_go(samus, first_angle, second_angle)`

Lets the echoes go as far as her shots' places leave room: the second while a place is free, and the first only while two are. One let go takes a place until it has left the screen; one with no place is gone. The first, let go, leaves her height as what the next crash's echoes count their circling on from.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, among whose shots they take their places. |
| `first_angle` | whole number | The way the first flies, clockwise from straight up in 256ths of a turn. |
| `second_angle` | whole number | The way the second flies, opposite the first's. |

#### `self:echo(samus, shot, angle)`

Puts an echo in the room on her, to circle out from there; it takes none of her shots' places yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose echo it is. |
| `shot` | something of the game's own, to keep and to give back | The shot her data names for echoes; one that makes anything else throws. |
| `angle` | whole number | The way it moves out, clockwise from straight up in 256ths of a turn. |

**Gives** shinespark_echo: the echo.

#### `self:lifted_onto_slope(samus)`

What becomes of a flight straight across as the ground lifts her onto a slope: it goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, moved. |

**Gives** player_state or nil: the state she is in instead; null to fly on.

#### `self:pay_for_flight(samus)`

Takes from her what an update of the flight costs: one of her energy, which she has.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, flying. |

#### `self:circle_echoes(samus)`

Has the crash's echoes go round her by an update, until they are to be drawn in: facing left they turn toward greater angles, facing right toward lesser ones.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whom they circle. |

#### `self:step_crash(samus)`

Plays one update of the crash and returns whether it is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whom the echoes circle by the way she faces. |

**Gives** boolean: whether it is so.

#### `self:lifted()`

Whether the windup starts lifted, as one begun out of a jump does.

**Gives** boolean.

#### `self:launched()`

The way it is launched as it begins, with no wait for a direction; null for one that winds up first.

**Gives** across: whole number or nil, down: whole number or nil.

#### `self:gain_lost()`

Whether a suit's light took the gain its flight rises by.

**Gives** boolean.

#### `self:left_standing()`

Whether its windup is left standing: begun on the very update a knockback ran out, the throw that carried her (throw ran out) or what she carried of one out of a damage boost, it is never counted down, and she stands wound up until a direction launches her. The cartridge's knockback, ending, gives her movement back to her pose, and takes it from the windup that had just been set up.

**Gives** boolean.

#### `self:set_left_standing(left_standing)`

Sets it: whether its windup is left standing: begun on the very update a knockback ran out, the throw that carried her (throw ran out) or what she carried of one out of a damage boost, it is never counted down, and she stands wound up until a direction launches her. The cartridge's knockback, ending, gives her movement back to her pose, and takes it from the windup that had just been set up.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_standing` | boolean | Whether its windup is left standing: begun on the very update a knockback ran out, the throw that carried her (throw ran out) or what she carried of one out of a damage boost, it is never counted down, and she stands wound up until a direction launches her. The cartridge's knockback, ending, gives her movement back to her pose, and takes it from the windup that had just been set up. |

#### `self:flies_falling()`

Whether she flies as one falling: the knockback that ended as the windup began left her falling from rest ( left standing), and the flight, which moves her by speeds of its own, does not make a rise of it. The view follows such a flight as it follows a fall.

**Gives** boolean.

#### `self:set_flies_falling(flies_falling)`

Sets it: whether she flies as one falling: the knockback that ended as the windup began left her falling from rest ( left standing), and the flight, which moves her by speeds of its own, does not make a rise of it. The view follows such a flight as it follows a fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `flies_falling` | boolean | Whether she flies as one falling: the knockback that ended as the windup began left her falling from rest ( left standing), and the flight, which moves her by speeds of its own, does not make a rise of it. The view follows such a flight as it follows a fall. |

#### `self:stage()`

How far the spark has got, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:sparking()`

Samus, as the step of its stage is given her this update.

**Gives** player.

#### `self:set_sparking(sparking)`

Sets it: samus, as the step of its stage is given her this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `sparking` | player | Samus, as the step of its stage is given her this update. |

#### `self:next()`

The state the step of its stage answered this update; none where the shinespark goes on.

**Gives** player_state or nil.

#### `self:set_next(next?)`

Sets it: the state the step of its stage answered this update; none where the shinespark goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `next` | player_state; may be left out | The state the step of its stage answered this update; none where the shinespark goes on. |

#### `self:crash_field()`

What the crash's echoes are doing, once it has crashed, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:crashing()`

Samus, as the step of the crash's stage is given her this update.

**Gives** samus.

#### `self:set_crashing(crashing)`

Sets it: samus, as the step of the crash's stage is given her this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `crashing` | samus | Samus, as the step of the crash's stage is given her this update. |

#### `self:crash_over()`

Whether the step of the crash's stage said the crash is over.

**Gives** boolean.

#### `self:set_crash_over(crash_over)`

Sets it: whether the step of the crash's stage said the crash is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `crash_over` | boolean | Whether the step of the crash's stage said the crash is over. |

#### `self:crash_radius()`

How far the echoes lie from her in the crash, in pixels.

**Gives** whole number.

#### `self:set_crash_radius(crash_radius)`

Sets it: how far the echoes lie from her in the crash, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `crash_radius` | whole number | How far the echoes lie from her in the crash, in pixels. |

#### `self:first_angle()`

The ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn.

**Gives** whole number.

#### `self:set_first_angle(first_angle)`

Sets it: the ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_angle` | whole number | The ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn. |

#### `self:second_angle()`

The ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn.

**Gives** whole number.

#### `self:set_second_angle(second_angle)`

Sets it: the ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `second_angle` | whole number | The ways the two echoes lie from her in the crash, clockwise from straight up in 256ths of a turn. |

#### `self:first_echo()`

The crash's two echoes; null before it, once they have been let go, and where her data names no shot for them.

**Gives** shinespark_echo or nil.

#### `self:set_first_echo(first_echo?)`

Sets it: the crash's two echoes; null before it, once they have been let go, and where her data names no shot for them.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_echo` | shinespark_echo; may be left out | The crash's two echoes; null before it, once they have been let go, and where her data names no shot for them. |

#### `self:second_echo()`

The crash's two echoes; null before it, once they have been let go, and where her data names no shot for them.

**Gives** shinespark_echo or nil.

#### `self:set_second_echo(second_echo?)`

Sets it: the crash's two echoes; null before it, once they have been let go, and where her data names no shot for them.

| Given | Written as | What it is |
| --- | --- | --- |
| `second_echo` | shinespark_echo; may be left out | The crash's two echoes; null before it, once they have been let go, and where her data names no shot for them. |

#### `self:left()`

The updates left of the windup, or of the crash's hold once the echoes are drawn in.

**Gives** whole number of updates left.

#### `self:set_left(left)`

Sets it: the updates left of the windup, or of the crash's hold once the echoes are drawn in.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number of updates left | The updates left of the windup, or of the crash's hold once the echoes are drawn in. |

#### `self:across()`

The way she flies across: 1 right, -1 left, 0 neither.

**Gives** whole number.

#### `self:set_across(across)`

Sets it: the way she flies across: 1 right, -1 left, 0 neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |

#### `self:down()`

The way she flies down: -1 up, 0 neither.

**Gives** whole number.

#### `self:set_down(down)`

Sets it: the way she flies down: -1 up, 0 neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `down` | whole number | The way she flies down: -1 up, 0 neither. |

#### `self:rise_gain()`

How much faster a flight upward rises each update, which itself grows by gravity.

**Gives** number.

#### `self:set_rise_gain(rise_gain)`

Sets it: how much faster a flight upward rises each update, which itself grows by gravity.

| Given | Written as | What it is |
| --- | --- | --- |
| `rise_gain` | number | How much faster a flight upward rises each update, which itself grows by gravity. |

#### `self:falls_drained_in()`

The updates left before she falls drained out of the crash, when she has been let fall in it; none otherwise.

**Gives** whole number or nil.

#### `self:set_falls_drained_in(falls_drained_in?)`

Sets it: the updates left before she falls drained out of the crash, when she has been let fall in it; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_drained_in` | whole number; may be left out | The updates left before she falls drained out of the crash, when she has been let fall in it; none otherwise. |

#### `self:momentum_to_let_go()`

Whether she had her run's momentum as the windup began, which the first update of it that launches nothing lets go.

**Gives** boolean.

#### `self:set_momentum_to_let_go(momentum_to_let_go)`

Sets it: whether she had her run's momentum as the windup began, which the first update of it that launches nothing lets go.

| Given | Written as | What it is |
| --- | --- | --- |
| `momentum_to_let_go` | boolean | Whether she had her run's momentum as the windup began, which the first update of it that launches nothing lets go. |

### shinespark_state: what your code may give

#### `crash(self)`

The stage of the crash, by its name: "expanding" as the echoes go out, "circling" as they go round her, "contracting" as they are drawn in, and "holding" once they are in. Set, the crash goes on from the start of that stage.

**Gives** text.

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `is_winding_up(self)`

Whether she is still winding up.

**Gives** boolean.

#### `way(self)`

The way it flies or flew: 1 right, -1 left or 0 across, and -1 up or 0 down; straight up as it winds up, the way it goes with none asked for.

**Gives** across: whole number, down: whole number.

#### `goes_on_beneath_a_suit(self)`

Its windup goes on beneath a suit.

**Gives** boolean.

#### `go_on_from_suit(self, samus)`

The windup goes on beneath the poses her input gives her (windup beneath a pose), as the cartridge's suit leaves the windup's movement in place and her input free. She is let go in the front view's body she was put in, nothing of her place changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `is_crashing(self)`

Whether it has crashed and its crash is playing out.

**Gives** boolean.

#### `let_fall_drained(self, updates)`

Lets her fall drained while the crash plays out, as the giant Metroid does as its drain ends: she kneels, and the crash goes on carrying her. Should the crash end within `updates` it stands her up, hers to steer again, as the cartridge's crash takes back the pose its drained fall had not yet taken over; otherwise, once they have passed, she falls drained.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many of her updates pass until she falls, the one she falls on counted; one at least. |

#### `sends_echoes_off(self)`

Whether her speed echoes have been sent off as she winds up: from the first update of the windup that launches nothing, as the cartridge lets her run's momentum go on each such update.

**Gives** boolean.

#### `flown_from(self)`

Where she stood before she moved this update, while she flies; none on the update she launches and once she has crashed. Her speed echoes are left from here.

**Gives** x: number or nil, y: number or nil.

#### `wind_up(self, samus)`

Waits for a direction, which launches her only with the jump held, the first of these that holds, as the cartridge has it: up launches her straight up, the angle-up action diagonally the way she faces, and the way she faces across. The way behind her does nothing. The windup running out launches her straight up, whatever is held on that update: the cartridge's launch then takes the place of what the input asked for. An update that launches nothing lets her run's momentum go. A windup left standing ( left standing) never runs out: only a direction launches her from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by what she holds and which way she faces. |

#### `launch_as_held(self, samus, input, forward)`

Launches her as her input asks in the windup, with the jump held: with up, straight up; with an aim up, diagonally the way she faces; and with the way she faces, across.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, winding up. |
| `input` | something of the game's own, to keep and to give back | What she holds and has pressed on this update. |
| `forward` | whole number | The way she faces: 1 for right, -1 for left. |

**Gives** boolean: whether she was launched.

#### `launch(self, samus, across, down)`

Launches her the given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose game the launch is heard in; she first moves on her next update. |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way she flies down: -1 up, 0 neither. |

#### `fly(self, samus)`

Flies one update: she moves, hurts what she touches, pays energy, and crashes if stopped or spent. Her body is an attack from an update she has flown until her next move, and only then: wound up and crashed she is hit as in any other state, as the cartridge makes her body an attack in the spark's flight alone. A flight across that a slope lifts her onto may become something else (lifted onto slope), which is what it answers; otherwise null.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, moved, charged an energy, and left held where she is if the flight ends. |

**Gives** player_state or nil: the state; null for none.

#### `let_go(self, samus, first_angle, second_angle)`

Lets the echoes go as far as her shots' places leave room: the second while a place is free, and the first only while two are. One let go takes a place until it has left the screen; one with no place is gone. The first, let go, leaves her height as what the next crash's echoes count their circling on from.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, among whose shots they take their places. |
| `first_angle` | whole number | The way the first flies, clockwise from straight up in 256ths of a turn. |
| `second_angle` | whole number | The way the second flies, opposite the first's. |

#### `echo(self, samus, shot, angle)`

Puts an echo in the room on her, to circle out from there; it takes none of her shots' places yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose echo it is. |
| `shot` | something of the game's own, to keep and to give back | The shot her data names for echoes; one that makes anything else throws. |
| `angle` | whole number | The way it moves out, clockwise from straight up in 256ths of a turn. |

**Gives** shinespark_echo: the echo.

#### `lifted_onto_slope(self, samus)`

What becomes of a flight straight across as the ground lifts her onto a slope: it goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, moved. |

**Gives** player_state or nil: the state she is in instead; null to fly on.

#### `pay_for_flight(self, samus)`

Takes from her what an update of the flight costs: one of her energy, which she has.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, flying. |

#### `circle_echoes(self, samus)`

Has the crash's echoes go round her by an update, until they are to be drawn in: facing left they turn toward greater angles, facing right toward lesser ones.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whom they circle. |

#### `step_crash(self, samus)`

Plays one update of the crash and returns whether it is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whom the echoes circle by the way she faces. |

**Gives** boolean: whether it is so.
