# What the game offers mods' code: crouching_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crouching_state

Crouched on the ground: shorter, and keeping no speed across. Down again takes the low form; up stands; a press of the direction behind turns the player round, still crouched; the direction ahead held stands them at once. A stand asked for where there is no room to stand is refused, and the player stays as they are: it was asked all the same, so nothing else is asked that update and their momentum is not ended.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crouching_state: what you can call

#### `self:plain_crouch(owner, form, around_middle)`

What a taller form asked for that has no room leaves: the plain crouch. The player stays crouched with their aim level for the update, whatever aim the input asked for: the taller pose was picked, and what is fallen back to is the plain crouching one. The room felt for the taller form leaves its mark, as the cartridge's test of a taller pose does (feel for form).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The crouched player. |
| `form` | text | The taller form asked for. |
| `around_middle` | boolean | Whether it was felt for about the middle. |

**Gives** player_state: this state, to carry on in.

#### `self:refused_taller()`

Whether the input last asked of the crouch asked for a taller form, a stand or a jump, that had no room: the player stayed crouched, and was asked for another posture all the same.

**Gives** boolean.

#### `self:set_refused_taller(refused_taller)`

Sets it: whether the input last asked of the crouch asked for a taller form, a stand or a jump, that had no room: the player stayed crouched, and was asked for another posture all the same.

| Given | Written as | What it is |
| --- | --- | --- |
| `refused_taller` | boolean | Whether the input last asked of the crouch asked for a taller form, a stand or a jump, that had no room: the player stayed crouched, and was asked for another posture all the same. |

#### `self:taken_where_they_are()`

Whether the crouch's form is taken where the player is, with no feeling for room.

**Gives** boolean.

### crouching_state: what your code may give

#### `plain_crouch(self, owner, form, around_middle)`

What a taller form asked for that has no room leaves: the plain crouch. The player stays crouched with their aim level for the update, whatever aim the input asked for: the taller pose was picked, and what is fallen back to is the plain crouching one. The room felt for the taller form leaves its mark, as the cartridge's test of a taller pose does (feel for form).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The crouched player. |
| `form` | text | The taller form asked for. |
| `around_middle` | boolean | Whether it was felt for about the middle. |

**Gives** player_state: this state, to carry on in.

#### `refused_taller(self)`

Whether the input last asked of the crouch asked for a taller form, a stand or a jump, that had no room: the player stayed crouched, and was asked for another posture all the same.

**Gives** boolean.
