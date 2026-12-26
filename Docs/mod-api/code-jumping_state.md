# What the game offers mods' code: jumping_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## jumping_state

A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall. A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise short; steering against the way the player faces turns them in the air.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### jumping_state: what you can call

#### `self:from_ground()`

Whether this is a jump from the ground.

**Gives** boolean.

#### `self:is_gathering()`

Whether the jump is still gathering itself, and has not risen.

**Gives** boolean.

#### `self:stance()`

The stance the player holds in this jump.

**Gives** something of the game's own, to keep and to give back.

#### `self:stance_asked()`

The stance this update's input asks of the jump, which it takes up once it has moved if the body has room. As a gathering ends by its own count it is the stance the jump gathered in; ended early by what is held, it is the stance that was held for.

**Gives** something of the game's own, to keep and to give back.

#### `self:arm()`

How the arm is held in the stance the jump is in: at rest before it has one.

**Gives** one of "at_rest", "forward", "out".

#### `self:took_up_stance()`

Whether the player took up another stance within the jump on this update.

**Gives** boolean.

#### `self:set_took_up_stance(took_up_stance)`

Sets it: whether the player took up another stance within the jump on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `took_up_stance` | boolean | Whether the player took up another stance within the jump on this update. |

#### `self:gathering_listens()`

Whether the jump is on an update of its gathering before the last: what is held on those can end the gathering, and a game whose player listens for more there says so as it is asked (choose state).

**Gives** boolean.

#### `self:move_gathering_by_given(owner)`

Moves the gathering player by what they are given up or down, and answers what that move meets, the gathering acting on that move alone: stopped going down they land, as from any fall; stopped going up, a ceiling keeps them as they are, outranking what the input asked on this update. Null when it met nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The gathering player. |

**Gives** player_state or nil: the state; null for none.

#### `self:count_gathering(owner)`

Counts one update of the gathering, and has it over once its pictures have been held.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The gathering player, whose medium holds the jump's pictures. |

#### `self:answer_speed_of_nothing_asked(owner)`

What a jump whose input asked nothing does with its speed across: one who had speed as the update began, and has it still, becomes unsteered, the dash added into that speed and lost; one with none is steered; and the momentum ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The jumping player, already moved on this update. |

#### `self:keeps_speed()`

Whether the jump keeps the upward speed the player already has, as one carried on from a wall jump does.

**Gives** boolean.

#### `self:gathering()`

The updates left in which a jump from the ground gathers itself, and whether the gathering ended on this update.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_gathering(gathering)`

Sets it: the updates left in which a jump from the ground gathers itself, and whether the gathering ended on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `gathering` | something of the game's own, to keep and to give back | The updates left in which a jump from the ground gathers itself, and whether the gathering ended on this update. |

#### `self:gathered()`

Whether the gathering ended on this update, which the game's player has yet to be told.

**Gives** boolean.

#### `self:set_gathered(gathered)`

Sets it: whether the gathering ended on this update, which the game's player has yet to be told.

| Given | Written as | What it is |
| --- | --- | --- |
| `gathered` | boolean | Whether the gathering ended on this update, which the game's player has yet to be told. |

#### `self:had_speed()`

Whether the player had any speed of their own across as this update's input was asked.

**Gives** boolean.

#### `self:set_had_speed(had_speed)`

Sets it: whether the player had any speed of their own across as this update's input was asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_speed` | boolean | Whether the player had any speed of their own across as this update's input was asked. |

#### `self:asked_nothing()`

Whether its input asked nothing of it on this update (asked answered nothing).

**Gives** boolean.

#### `self:set_asked_nothing(asked_nothing)`

Sets it: whether its input asked nothing of it on this update (asked answered nothing).

| Given | Written as | What it is |
| --- | --- | --- |
| `asked_nothing` | boolean | Whether its input asked nothing of it on this update (asked answered nothing). |

#### `self:stance_field()`

The stance the player holds in this jump, once it has one, and the one this update's input asks for.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_stance_field(stance_field?)`

Sets it: the stance the player holds in this jump, once it has one, and the one this update's input asks for.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance_field` | something of the game's own, to keep and to give back; may be left out | The stance the player holds in this jump, once it has one, and the one this update's input asks for. |

#### `self:stance_asked_field()`

What stance asked says.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_stance_asked_field(stance_asked_field)`

Sets it: what stance asked says.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance_asked_field` | something of the game's own, to keep and to give back | What stance asked says. |

#### `self:keeps_steering()`

Whether the jump begins with the steering the player has, and does not set it afresh.

**Gives** boolean.

#### `self:launches_in_air()`

Whether the jump launches the player as it begins, from where they are in the air.

**Gives** boolean.

#### `self:moved_gathering()`

Whether this update's movement was the jump's gathering. A gathering is not interrupted, its last update included: what would interrupt the player waits for the jump to have risen once.

**Gives** boolean.

#### `self:set_moved_gathering(moved_gathering)`

Sets it: whether this update's movement was the jump's gathering. A gathering is not interrupted, its last update included: what would interrupt the player waits for the jump to have risen once.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_gathering` | boolean | Whether this update's movement was the jump's gathering. A gathering is not interrupted, its last update included: what would interrupt the player waits for the jump to have risen once. |

#### `self:ended_by_input()`

Whether what was held ended the gathering on this update, whose movement is still the gathering's.

**Gives** boolean.

#### `self:set_ended_by_input(ended_by_input)`

Sets it: whether what was held ended the gathering on this update, whose movement is still the gathering's.

| Given | Written as | What it is |
| --- | --- | --- |
| `ended_by_input` | boolean | Whether what was held ended the gathering on this update, whose movement is still the gathering's. |

### jumping_state: what your code may give

#### `from_ground(self)`

Whether this is a jump from the ground.

**Gives** boolean.

#### `is_gathering(self)`

Whether the jump is still gathering itself, and has not risen.

**Gives** boolean.

#### `stance(self)`

The stance the player holds in this jump.

**Gives** something of the game's own, to keep and to give back.

#### `stance_asked(self)`

The stance this update's input asks of the jump, which it takes up once it has moved if the body has room. As a gathering ends by its own count it is the stance the jump gathered in; ended early by what is held, it is the stance that was held for.

**Gives** something of the game's own, to keep and to give back.

#### `arm(self)`

How the arm is held in the stance the jump is in: at rest before it has one.

**Gives** one of "at_rest", "forward", "out".

#### `took_up_stance(self)`

Whether the player took up another stance within the jump on this update.

**Gives** boolean.

#### `gathering_listens(self)`

Whether the jump is on an update of its gathering before the last: what is held on those can end the gathering, and a game whose player listens for more there says so as it is asked (choose state).

**Gives** boolean.

#### `move_gathering_by_given(self, owner)`

Moves the gathering player by what they are given up or down, and answers what that move meets, the gathering acting on that move alone: stopped going down they land, as from any fall; stopped going up, a ceiling keeps them as they are, outranking what the input asked on this update. Null when it met nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The gathering player. |

**Gives** player_state or nil: the state; null for none.

#### `count_gathering(self, owner)`

Counts one update of the gathering, and has it over once its pictures have been held.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The gathering player, whose medium holds the jump's pictures. |

#### `answer_speed_of_nothing_asked(self, owner)`

What a jump whose input asked nothing does with its speed across: one who had speed as the update began, and has it still, becomes unsteered, the dash added into that speed and lost; one with none is steered; and the momentum ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The jumping player, already moved on this update. |
