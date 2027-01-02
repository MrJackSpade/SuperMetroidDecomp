# What the game offers mods' code: crawling_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crawling_state

The low form: a small body that fits low gaps, moving on the ground and through the air. Up changes back to a crouch where there is room, and so does the jump for a player who cannot jump in this form. On the ground it rolls while a direction is held and stops dead when it is let go. Coming down fast it bounces, twice, before it is on the ground again. Where the game allows it, the low form can jump, and one that lands with the jump held jumps again.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crawling_state: what you can call

#### `self:is_airborne()`

Whether the low form is off the ground in this state, by what it is doing: fallen off a floor, jumped, or bouncing. It is the state's own account, kept from one update to the next, and not a look at what lies under the player now: a game whose enemies choose by what the player is doing asks it.

**Gives** boolean.

#### `self:stands_as_on_ground()`

Whether it does what the low form on the ground does: it is on it, or is taken to be.

**Gives** boolean.

#### `self:take_as_on_ground()`

Takes a low form that is in the air to be on the ground from here on, without moving it or changing its speed: for a game that puts the player in the low form's pose of the ground wherever they are, as one may as a pause ends in which what lets the low form jump was switched. Until it lands or jumps it rolls across by the ground's rule, may jump as from the ground, and goes on under gravity; a jump of its own or a bounce it was in is over. The first of its moves that is not up and meets nothing leaves it falling from rest and in the air as any low form is, since its movement then reports no rise and no floor. On the ground it changes nothing.

#### `self:is_rolling()`

Whether it is rolling along the ground, a direction having been held, and not sitting still.

**Gives** boolean.

#### `self:asked_a_change()`

Whether what the input last asked of the low form within the state (asked) changes how it goes: a turn, a jump of its own, or a roll begun from rest as on the ground. Asked only to go on the way it goes, it changes nothing. A game that carries the low form along and gives it up as its input changes it asks this, as a jump by a bomb may.

**Gives** boolean.

#### `self:come_back_off_ground()`

Says the low form is about to be entered again, as it was left, by a player something of the game's threw off the ground in it and kept in the ground's pose meanwhile. Entered so, it counts as on the ground whatever speed it has, rolling if it rolled, and its first move is the one a throw off the ground leaves it: across by the ground's rule, not pressed down, and falling from rest in the air from there.

#### `self:come_back_rising()`

Says the low form is about to be entered again by a player something of the game's threw up off the ground in it, kept in the ground's pose meanwhile, and let go while they still rise. Entered so, it is taken as on the ground in the air (take as on ground): it rolls by the ground's rule and goes on rising under gravity at the speed it has.

#### `self:was_in_the_grounds_pose_as_asked()`

Whether it was in the ground's pose as its input was asked on this update, before it moved: on the ground, or taken to be (take as on ground). A throw begun on this update carries it in that pose, whatever its move on the update found under it, since a low form keeps through a knockback the pose it had as the update began: thrown in the ground's pose, it goes by the ground's move values and answers its input by the ground's poses (throw of low form, on thrown).

**Gives** boolean.

#### `self:set_was_in_the_grounds_pose_as_asked(was_in_the_grounds_pose_as_asked)`

Sets it: whether it was in the ground's pose as its input was asked on this update, before it moved: on the ground, or taken to be (take as on ground). A throw begun on this update carries it in that pose, whatever its move on the update found under it, since a low form keeps through a knockback the pose it had as the update began: thrown in the ground's pose, it goes by the ground's move values and answers its input by the ground's poses (throw of low form, on thrown).

| Given | Written as | What it is |
| --- | --- | --- |
| `was_in_the_grounds_pose_as_asked` | boolean | Whether it was in the ground's pose as its input was asked on this update, before it moved: on the ground, or taken to be (take as on ground). A throw begun on this update carries it in that pose, whatever its move on the update found under it, since a low form keeps through a knockback the pose it had as the update began: thrown in the ground's pose, it goes by the ground's move values and answers its input by the ground's poses (throw of low form, on thrown). |

#### `self:moves_as_jump(owner)`

Whether it goes across in the air as a jump of its own does, by that jump's move values (crawling jumping moves) and stepping its dash: in one, falling or bouncing too; or, where the player's low form falls as in a jump of its own (low form falls as jump), falling or bouncing with that jump to hand, as Redux's falling spring ball has the jump's movement.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form. |

**Gives** boolean: whether it is so.

#### `self:come_to_rest_across(owner)`

Loses everything across and sits still, no longer rolling: what the low form does on the ground asked nothing, and what a state that carries it in the ground's pose has it do for the same once that state has moved it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, whose speed up or down is left alone. |

#### `self:answer_nothing_asked(owner)`

The low form's answer to its input asking nothing: it loses everything across on the ground, and in the air where it can jump, or once it has rolled as on the ground in the air; one that cannot jump keeps falling unsteered while it has speed, its dash added into that speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, already moved on this update. |

#### `self:roll_across(owner)`

Moves across as on the ground: rolling, or sitting still but for a dash. Returns whether it sits still.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form. |

**Gives** boolean: whether it is so.

#### `self:move_on_ground(owner)`

Rolls along the ground, or sits still. Returns whether it rolled off a floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, on the ground as the update began. |

**Gives** boolean: whether it is so.

#### `self:move_in_air(owner)`

Moves through the air: in a jump of its own, falling, or bouncing. Returns whether something stopped it, below or above.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, in the air as the update began. |

**Gives** boolean: whether it is so.

#### `self:rise_or_fall(owner)`

Goes on up or down under gravity, landing where it comes down on something or into what holds it up, and falling from rest where it rises into something.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, already moved across on this update. |

**Gives** stopped: boolean, went_down: boolean: whether something stopped it, and whether the move was down, or of no distance; false for one up.

#### `self:take_back_landing()`

Takes back a landing this update's move made, for what takes the player in its place and keeps the low form as it was in the air, as something that throws the low form up again on the update it lands does: the throw outranks the landing. With no landing made on this update it does nothing.

#### `self:land(owner)`

Comes down: a low form that can jump, with the jump held, jumps again at once, moving as it moved before: a jump of its own again, or a fall, as the cartridge's ball keeps its pose as it jumps again ($91:F25E); one coming down fast enough bounces, and bounces once more, lower; otherwise it is on the ground, at rest across.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, whose speed down is still the one they came down at. |

#### `self:enters_in_air()`

Whether it is entered in the air whatever lies under the player.

**Gives** boolean.

#### `self:airborne()`

Whether the low form is off the ground: fallen off a floor, jumped, or bouncing.

**Gives** boolean.

#### `self:set_airborne(airborne)`

Sets it: whether the low form is off the ground: fallen off a floor, jumped, or bouncing.

| Given | Written as | What it is |
| --- | --- | --- |
| `airborne` | boolean | Whether the low form is off the ground: fallen off a floor, jumped, or bouncing. |

#### `self:as_on_ground()`

Whether, in the air, it is taken to be on the ground (take as on ground): it rolls and may jump as on the ground and goes on rising as it was, until it lands, jumps, or moves other than up.

**Gives** boolean.

#### `self:set_as_on_ground(as_on_ground)`

Sets it: whether, in the air, it is taken to be on the ground (take as on ground): it rolls and may jump as on the ground and goes on rising as it was, until it lands, jumps, or moves other than up.

| Given | Written as | What it is |
| --- | --- | --- |
| `as_on_ground` | boolean | Whether, in the air, it is taken to be on the ground (take as on ground): it rolls and may jump as on the ground and goes on rising as it was, until it lands, jumps, or moves other than up. |

#### `self:jumping()`

Whether it is in a jump of its own.

**Gives** boolean.

#### `self:set_jumping(jumping)`

Sets it: whether it is in a jump of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `jumping` | boolean | Whether it is in a jump of its own. |

#### `self:bounces()`

How many times it has bounced since it last fell.

**Gives** whole number.

#### `self:set_bounces(bounces)`

Sets it: how many times it has bounced since it last fell.

| Given | Written as | What it is |
| --- | --- | --- |
| `bounces` | whole number | How many times it has bounced since it last fell. |

#### `self:rolling()`

Whether it is rolling along the ground, a direction having been held, and not sitting still.

**Gives** boolean.

#### `self:set_rolling(rolling)`

Sets it: whether it is rolling along the ground, a direction having been held, and not sitting still.

| Given | Written as | What it is |
| --- | --- | --- |
| `rolling` | boolean | Whether it is rolling along the ground, a direction having been held, and not sitting still. |

#### `self:jump_asked()`

What this update's input asked for within the state.

**Gives** boolean.

#### `self:set_jump_asked(jump_asked)`

Sets it: what this update's input asked for within the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_asked` | boolean | What this update's input asked for within the state. |

#### `self:turn_asked()`

What this update's input asked for within the state.

**Gives** boolean.

#### `self:set_turn_asked(turn_asked)`

Sets it: what this update's input asked for within the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_asked` | boolean | What this update's input asked for within the state. |

#### `self:roll_asked()`

What this update's input asked for within the state.

**Gives** boolean.

#### `self:set_roll_asked(roll_asked)`

Sets it: what this update's input asked for within the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll_asked` | boolean | What this update's input asked for within the state. |

#### `self:had_speed()`

Whether it had any speed of its own across as this update's input was asked.

**Gives** boolean.

#### `self:set_had_speed(had_speed)`

Sets it: whether it had any speed of its own across as this update's input was asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_speed` | boolean | Whether it had any speed of its own across as this update's input was asked. |

#### `self:rolled_in_air()`

Whether this update's move rolled it across as on the ground while it was in the air (take as on ground): asked nothing, it then comes to rest: it rolls once more, by the ground's rule, and gives way to its rest after the move, its speed gone.

**Gives** boolean.

#### `self:set_rolled_in_air(rolled_in_air)`

Sets it: whether this update's move rolled it across as on the ground while it was in the air (take as on ground): asked nothing, it then comes to rest: it rolls once more, by the ground's rule, and gives way to its rest after the move, its speed gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `rolled_in_air` | boolean | Whether this update's move rolled it across as on the ground while it was in the air (take as on ground): asked nothing, it then comes to rest: it rolls once more, by the ground's rule, and gives way to its rest after the move, its speed gone. |

#### `self:comes_back_off_ground()`

Whether it is about to be entered again by a player thrown off the ground in it (come back off ground).

**Gives** boolean.

#### `self:set_comes_back_off_ground(comes_back_off_ground)`

Sets it: whether it is about to be entered again by a player thrown off the ground in it (come back off ground).

| Given | Written as | What it is |
| --- | --- | --- |
| `comes_back_off_ground` | boolean | Whether it is about to be entered again by a player thrown off the ground in it (come back off ground). |

#### `self:comes_back_rising()`

Whether it is about to be entered again by a player still rising in it (come back rising).

**Gives** boolean.

#### `self:set_comes_back_rising(comes_back_rising)`

Sets it: whether it is about to be entered again by a player still rising in it (come back rising).

| Given | Written as | What it is |
| --- | --- | --- |
| `comes_back_rising` | boolean | Whether it is about to be entered again by a player still rising in it (come back rising). |

#### `self:thrown()`

Whether a throw has carried it since it last moved by itself.

**Gives** boolean.

#### `self:set_thrown(thrown)`

Sets it: whether a throw has carried it since it last moved by itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | boolean | Whether a throw has carried it since it last moved by itself. |

#### `self:asked_nothing()`

Whether its input asked nothing of it on this update (asked answered nothing).

**Gives** boolean.

#### `self:set_asked_nothing(asked_nothing)`

Sets it: whether its input asked nothing of it on this update (asked answered nothing).

| Given | Written as | What it is |
| --- | --- | --- |
| `asked_nothing` | boolean | Whether its input asked nothing of it on this update (asked answered nothing). |

#### `self:thrown_in_ground_pose()`

Whether the throw carrying it took it in the ground's pose: it was on the ground as the update it was thrown on began, whatever its move on that update found under it.

**Gives** boolean.

#### `self:set_thrown_in_ground_pose(thrown_in_ground_pose)`

Sets it: whether the throw carrying it took it in the ground's pose: it was on the ground as the update it was thrown on began, whatever its move on that update found under it.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown_in_ground_pose` | boolean | Whether the throw carrying it took it in the ground's pose: it was on the ground as the update it was thrown on began, whatever its move on that update found under it. |

#### `self:before_landing()`

What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise.

**Gives** airborne: boolean or nil, jumping: boolean or nil, bounces: whole number or nil, rolling: boolean or nil, as_on_ground: boolean or nil.

#### `self:set_before_landing(airborne?, jumping?, bounces?, rolling?, as_on_ground?)`

Sets it: what it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `airborne` | boolean; may be left out | What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise. |
| `jumping` | boolean; may be left out | What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise. |
| `bounces` | whole number; may be left out | What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise. |
| `rolling` | boolean; may be left out | What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise. |
| `as_on_ground` | boolean; may be left out | What it was in the air before this update's move came down, while that landing may yet be left untaken; null otherwise. |

### crawling_state: what your code may give

#### `is_airborne(self)`

Whether the low form is off the ground in this state, by what it is doing: fallen off a floor, jumped, or bouncing. It is the state's own account, kept from one update to the next, and not a look at what lies under the player now: a game whose enemies choose by what the player is doing asks it.

**Gives** boolean.

#### `stands_as_on_ground(self)`

Whether it does what the low form on the ground does: it is on it, or is taken to be.

**Gives** boolean.

#### `take_as_on_ground(self)`

Takes a low form that is in the air to be on the ground from here on, without moving it or changing its speed: for a game that puts the player in the low form's pose of the ground wherever they are, as one may as a pause ends in which what lets the low form jump was switched. Until it lands or jumps it rolls across by the ground's rule, may jump as from the ground, and goes on under gravity; a jump of its own or a bounce it was in is over. The first of its moves that is not up and meets nothing leaves it falling from rest and in the air as any low form is, since its movement then reports no rise and no floor. On the ground it changes nothing.

#### `is_rolling(self)`

Whether it is rolling along the ground, a direction having been held, and not sitting still.

**Gives** boolean.

#### `asked_a_change(self)`

Whether what the input last asked of the low form within the state (asked) changes how it goes: a turn, a jump of its own, or a roll begun from rest as on the ground. Asked only to go on the way it goes, it changes nothing. A game that carries the low form along and gives it up as its input changes it asks this, as a jump by a bomb may.

**Gives** boolean.

#### `come_back_off_ground(self)`

Says the low form is about to be entered again, as it was left, by a player something of the game's threw off the ground in it and kept in the ground's pose meanwhile. Entered so, it counts as on the ground whatever speed it has, rolling if it rolled, and its first move is the one a throw off the ground leaves it: across by the ground's rule, not pressed down, and falling from rest in the air from there.

#### `come_back_rising(self)`

Says the low form is about to be entered again by a player something of the game's threw up off the ground in it, kept in the ground's pose meanwhile, and let go while they still rise. Entered so, it is taken as on the ground in the air (take as on ground): it rolls by the ground's rule and goes on rising under gravity at the speed it has.

#### `was_in_the_grounds_pose_as_asked(self)`

Whether it was in the ground's pose as its input was asked on this update, before it moved: on the ground, or taken to be (take as on ground). A throw begun on this update carries it in that pose, whatever its move on the update found under it, since a low form keeps through a knockback the pose it had as the update began: thrown in the ground's pose, it goes by the ground's move values and answers its input by the ground's poses (throw of low form, on thrown).

**Gives** boolean.

#### `moves_as_jump(self, owner)`

Whether it goes across in the air as a jump of its own does, by that jump's move values (crawling jumping moves) and stepping its dash: in one, falling or bouncing too; or, where the player's low form falls as in a jump of its own (low form falls as jump), falling or bouncing with that jump to hand, as Redux's falling spring ball has the jump's movement.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form. |

**Gives** boolean: whether it is so.

#### `come_to_rest_across(self, owner)`

Loses everything across and sits still, no longer rolling: what the low form does on the ground asked nothing, and what a state that carries it in the ground's pose has it do for the same once that state has moved it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, whose speed up or down is left alone. |

#### `answer_nothing_asked(self, owner)`

The low form's answer to its input asking nothing: it loses everything across on the ground, and in the air where it can jump, or once it has rolled as on the ground in the air; one that cannot jump keeps falling unsteered while it has speed, its dash added into that speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, already moved on this update. |

#### `roll_across(self, owner)`

Moves across as on the ground: rolling, or sitting still but for a dash. Returns whether it sits still.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form. |

**Gives** boolean: whether it is so.

#### `move_on_ground(self, owner)`

Rolls along the ground, or sits still. Returns whether it rolled off a floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, on the ground as the update began. |

**Gives** boolean: whether it is so.

#### `move_in_air(self, owner)`

Moves through the air: in a jump of its own, falling, or bouncing. Returns whether something stopped it, below or above.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, in the air as the update began. |

**Gives** boolean: whether it is so.

#### `rise_or_fall(self, owner)`

Goes on up or down under gravity, landing where it comes down on something or into what holds it up, and falling from rest where it rises into something.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, already moved across on this update. |

**Gives** stopped: boolean, went_down: boolean: whether something stopped it, and whether the move was down, or of no distance; false for one up.

#### `take_back_landing(self)`

Takes back a landing this update's move made, for what takes the player in its place and keeps the low form as it was in the air, as something that throws the low form up again on the update it lands does: the throw outranks the landing. With no landing made on this update it does nothing.

#### `land(self, owner)`

Comes down: a low form that can jump, with the jump held, jumps again at once, moving as it moved before: a jump of its own again, or a fall, as the cartridge's ball keeps its pose as it jumps again ($91:F25E); one coming down fast enough bounces, and bounces once more, lower; otherwise it is on the ground, at rest across.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, whose speed down is still the one they came down at. |
