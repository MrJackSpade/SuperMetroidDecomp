# What the game offers mods' code: bomb_jumping_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bomb_jumping_state

A bomb jump: one of her own bombs going off against her throws her upward, and to one side when the bomb was off to the other. The morph ball is thrown as it is; upright, she is thrown in the pose of a jump with her arm level, facing as she did; thrown back by a hurt, she is thrown in the knockback's pose once it has run out. Its first update only sets the rise. Then she rises out of her control: thrown to a side she takes up whatever speed across she had and gains by the throw's own move values; a wall stops that speed and not the rise. The throw is over at the top of the rise, the update after gravity has slowed it past rest, or at a ceiling, and she is her own again: the ball, or in the jump she was thrown in. Ended by a ceiling she is still rising, at the speed the throw had. Near the top her input is asked again, and input that asks her for another pose ends the throw too: nothing moves her on that update, and from the next she is what it asked for.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bomb_jumping_state: what you can call

#### `self:ball()`

The low form the ball was in as it was thrown; none for a throw of her upright.

**Gives** crawling_state or nil.

#### `self:out_of_the_front_view()`

Whether she is thrown upright out of the front view, which faces neither way: the throw's jump faces left only out of a pose that faces left, as the cartridge's does, so out of the front view she is thrown facing right.

**Gives** boolean.

#### `self:pose()`

The pose she is thrown in.

**Gives** one of "ball", "jump", "hurt".

#### `self:goes_on_beneath_a_suit()`

Whether the throw still has her: not once it is over and she is only to be set down after it.

**Gives** boolean.

#### `self:go_on_from_suit(samus)`

The throw goes on beneath the front view the suit left her in (bomb throw beneath a pose), at rest and heading neither up nor down, her input still the throw's where it had not given it back (exit).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `self:upright()`

Whether she is thrown upright, in a jump's pose.

**Gives** boolean.

#### `self:moves_as_airborne()`

Whether she counts as moving through the air while thrown (moves as airborne): upright she does, being in a jump's pose; in the knockback's pose she does not, as a knockback does not; the ball does if it did when it was thrown, so that a ball thrown from the ground counts as on it all the way up, unless an update of its rise begins with it exactly at rest: the cartridge moves a speed that is not upward as a fall, a fall of nothing there, which finds no ground under the ground's pose the ball kept and puts it in the air's.

**Gives** boolean.

#### `self:set_moves_as_airborne(moves_as_airborne)`

Sets it: whether she counts as moving through the air while thrown (moves as airborne): upright she does, being in a jump's pose; in the knockback's pose she does not, as a knockback does not; the ball does if it did when it was thrown, so that a ball thrown from the ground counts as on it all the way up, unless an update of its rise begins with it exactly at rest: the cartridge moves a speed that is not upward as a fall, a fall of nothing there, which finds no ground under the ground's pose the ball kept and puts it in the air's.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves_as_airborne` | boolean | Whether she counts as moving through the air while thrown (moves as airborne): upright she does, being in a jump's pose; in the knockback's pose she does not, as a knockback does not; the ball does if it did when it was thrown, so that a ball thrown from the ground counts as on it all the way up, unless an update of its rise begins with it exactly at rest: the cartridge moves a speed that is not upward as a fall, a fall of nothing there, which finds no ground under the ground's pose the ball kept and puts it in the air's. |

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:asked_upright(owner)`

Thrown upright, she keeps the throw's pose only with the way behind her, up, down and both angle buttons let go, and either the way she faces held or neither the jump nor the attack: as the cartridge's jump pose with the arm level keeps itself. Anything else asks for what that jump pose names for it: the turn in the air, where the input asks the jump for one, and otherwise the jump she was thrown in; null where the pose is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, who takes the aim her input asks where the throw ends in a jump. |

**Gives** player_state or nil: the state; null for none.

#### `self:asked_in_hurt_pose(owner)`

Thrown in the knockback's pose, she is asked as that pose is: the jump and the way behind her held carry her off in a damage boost, the knockback long over, as the cartridge's knockback pose names the boost's; anything else keeps the pose. Null where the pose is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what is held and which way she faces. |

**Gives** player_state or nil: the state; null for none.

#### `self:asked_of_ball(owner)`

The ball is asked as the low form it was thrown in is, in the pose it was thrown in: leaving the low form, a turn, a jump of its own, or a roll begun from rest in the ground's pose is another pose, and going on the way it goes is not. What is asked within the low form the ball does as the throw ends (move). A ball thrown in the air is then a ball in the air; one thrown in the ground's pose goes back into the low form it was in, off the ground as where the top of the rise ends its throw, unless it jumps. Null where nothing asks for another pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose input the low form she was thrown in reads. |

**Gives** player_state or nil: the state; null for none.

#### `self:thrown(owner, pose_kept)`

What she is once the throw is over: the jump she was thrown in, falling, or the ball, in the air where the throw carried it as one in the air, whatever lies under it. A throw her movement ends leaves her in the pose she was thrown in, so the jump goes on steered or unsteered as the throw had her (`pose_kept`), as the cartridge's jump pose keeps its acceleration mode with no setup of its own, and in its stance, aiming ahead with her arm level ($51 or $52), which a landing out of it goes by; one her input ends puts her in the pose it asks for, whose setup steers her afresh. In the knockback's pose she stays as she is, to be set down on her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, thrown. |
| `pose_kept` | boolean | Whether her movement ended the throw, leaving her in its pose, and not her input. |

**Gives** player_state: the state.

#### `self:answer_nothing_asked(owner, in_air)`

The ball's answer to its input asking nothing, once the throw has moved it: in the ground's pose it comes to rest across; in the air's it does what the low form does there when asked nothing, whose change of steering slows the throw's speed across from the next update. The pose is the one it had as the update began.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose speed across it stops or steers. |
| `in_air` | boolean | Whether the ball counted as one in the air as the update began. |

#### `self:rise_ended(owner)`

What she is once the top of the rise or a ceiling has ended the throw. The ball thrown from the ground has kept the ground's pose it was thrown in, rolling if it rolled, so its next update is the ground's: it rolls on by the ground's values, is not pressed down, and only then falls from rest in the air. So it goes back into the low form it was in, off the ground. Anything else is what any throw's end leaves. A throw a bomb asked for on this update, before she moved, is lost with the throw's end (withdraw bomb throw).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, who gives up a throw another bomb asked for on this update. |

**Gives** player_state: the state.

#### `self:throw()`

The throw, which moves her.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_rise()`

Whether this update's move set the rise, and so moved her nowhere.

**Gives** boolean.

#### `self:set_set_rise(set_rise)`

Sets it: whether this update's move set the rise, and so moved her nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `set_rise` | boolean | Whether this update's move set the rise, and so moved her nowhere. |

#### `self:input_back()`

Whether her input is asked again: from the update after the one on which her rise, as it stood before that update's move, was slower than a pixel an update, and once the throw is over.

**Gives** boolean.

#### `self:set_input_back(input_back)`

Sets it: whether her input is asked again: from the update after the one on which her rise, as it stood before that update's move, was slower than a pixel an update, and once the throw is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `input_back` | boolean | Whether her input is asked again: from the update after the one on which her rise, as it stood before that update's move, was slower than a pixel an update, and once the throw is over. |

#### `self:ended_by_input()`

Whether this update's input has ended the throw: its move moves her nowhere.

**Gives** boolean.

#### `self:set_ended_by_input(ended_by_input)`

Sets it: whether this update's input has ended the throw: its move moves her nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `ended_by_input` | boolean | Whether this update's input has ended the throw: its move moves her nowhere. |

#### `self:unasked_field()`

Whether this update's input asked nothing of the ball: it takes its pose's own pose for no input once the throw has moved it, as the cartridge sets a pose after the update's movement. In the ground's pose it comes to rest across; in the air's it does what the low form does there when asked nothing, whose change of steering slows the throw's speed across from the next update.

**Gives** boolean.

#### `self:set_unasked_field(unasked_field)`

Sets it: whether this update's input asked nothing of the ball: it takes its pose's own pose for no input once the throw has moved it, as the cartridge sets a pose after the update's movement. In the ground's pose it comes to rest across; in the air's it does what the low form does there when asked nothing, whose change of steering slows the throw's speed across from the next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `unasked_field` | boolean | Whether this update's input asked nothing of the ball: it takes its pose's own pose for no input once the throw has moved it, as the cartridge sets a pose after the update's movement. In the ground's pose it comes to rest across; in the air's it does what the low form does there when asked nothing, whose change of steering slows the throw's speed across from the next update. |

#### `self:upright_unasked()`

Whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved.

**Gives** boolean.

#### `self:set_upright_unasked(upright_unasked)`

Sets it: whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `upright_unasked` | boolean | Whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved. |

#### `self:had_speed_across()`

Whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved.

**Gives** boolean.

#### `self:set_had_speed_across(had_speed_across)`

Sets it: whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_speed_across` | boolean | Whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began: the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved. |

#### `self:hurt_unasked()`

Whether, thrown in the knockback's pose, she was asked nothing on this update: that pose's own pose for no input is itself, and once she has moved she is steered again and her momentum ends, as the cartridge's does.

**Gives** boolean.

#### `self:set_hurt_unasked(hurt_unasked)`

Sets it: whether, thrown in the knockback's pose, she was asked nothing on this update: that pose's own pose for no input is itself, and once she has moved she is steered again and her momentum ends, as the cartridge's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_unasked` | boolean | Whether, thrown in the knockback's pose, she was asked nothing on this update: that pose's own pose for no input is itself, and once she has moved she is steered again and her momentum ends, as the cartridge's does. |

#### `self:setting_down()`

Whether the throw in the knockback's pose is over and she is still in that pose: on this update she is set down as a knockback that has run out sets her down (move once over).

**Gives** boolean.

#### `self:set_setting_down(setting_down)`

Sets it: whether the throw in the knockback's pose is over and she is still in that pose: on this update she is set down as a knockback that has run out sets her down (move once over).

| Given | Written as | What it is |
| --- | --- | --- |
| `setting_down` | boolean | Whether the throw in the knockback's pose is over and she is still in that pose: on this update she is set down as a knockback that has run out sets her down (move once over). |

#### `self:ball_carries_on()`

Whether the input that ended the throw asked something of the ball within the low form, which the ball then does.

**Gives** boolean.

#### `self:set_ball_carries_on(ball_carries_on)`

Sets it: whether the input that ended the throw asked something of the ball within the low form, which the ball then does.

| Given | Written as | What it is |
| --- | --- | --- |
| `ball_carries_on` | boolean | Whether the input that ended the throw asked something of the ball within the low form, which the ball then does. |

### bomb_jumping_state: what your code may give

#### `ball(self)`

The low form the ball was in as it was thrown; none for a throw of her upright.

**Gives** crawling_state or nil.

#### `out_of_the_front_view(self)`

Whether she is thrown upright out of the front view, which faces neither way: the throw's jump faces left only out of a pose that faces left, as the cartridge's does, so out of the front view she is thrown facing right.

**Gives** boolean.

#### `pose(self)`

The pose she is thrown in.

**Gives** one of "ball", "jump", "hurt".

#### `goes_on_beneath_a_suit(self)`

Whether the throw still has her: not once it is over and she is only to be set down after it.

**Gives** boolean.

#### `go_on_from_suit(self, samus)`

The throw goes on beneath the front view the suit left her in (bomb throw beneath a pose), at rest and heading neither up nor down, her input still the throw's where it had not given it back (exit).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus. |

**Gives** player_state or nil: the state; null for none.

#### `upright(self)`

Whether she is thrown upright, in a jump's pose.

**Gives** boolean.

#### `moves_as_airborne(self)`

Whether she counts as moving through the air while thrown (moves as airborne): upright she does, being in a jump's pose; in the knockback's pose she does not, as a knockback does not; the ball does if it did when it was thrown, so that a ball thrown from the ground counts as on it all the way up, unless an update of its rise begins with it exactly at rest: the cartridge moves a speed that is not upward as a fall, a fall of nothing there, which finds no ground under the ground's pose the ball kept and puts it in the air's.

**Gives** boolean.

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `asked_upright(self, owner)`

Thrown upright, she keeps the throw's pose only with the way behind her, up, down and both angle buttons let go, and either the way she faces held or neither the jump nor the attack: as the cartridge's jump pose with the arm level keeps itself. Anything else asks for what that jump pose names for it: the turn in the air, where the input asks the jump for one, and otherwise the jump she was thrown in; null where the pose is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, who takes the aim her input asks where the throw ends in a jump. |

**Gives** player_state or nil: the state; null for none.

#### `asked_in_hurt_pose(self, owner)`

Thrown in the knockback's pose, she is asked as that pose is: the jump and the way behind her held carry her off in a damage boost, the knockback long over, as the cartridge's knockback pose names the boost's; anything else keeps the pose. Null where the pose is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what is held and which way she faces. |

**Gives** player_state or nil: the state; null for none.

#### `asked_of_ball(self, owner)`

The ball is asked as the low form it was thrown in is, in the pose it was thrown in: leaving the low form, a turn, a jump of its own, or a roll begun from rest in the ground's pose is another pose, and going on the way it goes is not. What is asked within the low form the ball does as the throw ends (move). A ball thrown in the air is then a ball in the air; one thrown in the ground's pose goes back into the low form it was in, off the ground as where the top of the rise ends its throw, unless it jumps. Null where nothing asks for another pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose input the low form she was thrown in reads. |

**Gives** player_state or nil: the state; null for none.

#### `thrown(self, owner, pose_kept)`

What she is once the throw is over: the jump she was thrown in, falling, or the ball, in the air where the throw carried it as one in the air, whatever lies under it. A throw her movement ends leaves her in the pose she was thrown in, so the jump goes on steered or unsteered as the throw had her (`pose_kept`), as the cartridge's jump pose keeps its acceleration mode with no setup of its own, and in its stance, aiming ahead with her arm level ($51 or $52), which a landing out of it goes by; one her input ends puts her in the pose it asks for, whose setup steers her afresh. In the knockback's pose she stays as she is, to be set down on her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, thrown. |
| `pose_kept` | boolean | Whether her movement ended the throw, leaving her in its pose, and not her input. |

**Gives** player_state: the state.

#### `answer_nothing_asked(self, owner, in_air)`

The ball's answer to its input asking nothing, once the throw has moved it: in the ground's pose it comes to rest across; in the air's it does what the low form does there when asked nothing, whose change of steering slows the throw's speed across from the next update. The pose is the one it had as the update began.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose speed across it stops or steers. |
| `in_air` | boolean | Whether the ball counted as one in the air as the update began. |

#### `rise_ended(self, owner)`

What she is once the top of the rise or a ceiling has ended the throw. The ball thrown from the ground has kept the ground's pose it was thrown in, rolling if it rolled, so its next update is the ground's: it rolls on by the ground's values, is not pressed down, and only then falls from rest in the air. So it goes back into the low form it was in, off the ground. Anything else is what any throw's end leaves. A throw a bomb asked for on this update, before she moved, is lost with the throw's end (withdraw bomb throw).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, who gives up a throw another bomb asked for on this update. |

**Gives** player_state: the state.
