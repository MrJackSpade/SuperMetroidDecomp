# What the game offers mods' code: pickup

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## pickup

A temporary drop lying in a room. It gives itself to the player when they touch it, and is gone when its time runs out; taken or run out, the place it held is held a pause longer (hold place of). It records nothing in progress; a permanent upgrade is an item, not a pickup.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### pickup: what you can call

#### `self:id()`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `self:lie_as(type, at_x, at_y)`

Makes it a pickup of `type` lying centred on `at`. Called once, before it is spawned into its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | What it gives, how long it lies and how it looks. |
| `at_x` | number | Its middle, in the room. Across. |
| `at_y` | number | Its middle, in the room. Down. |

#### `self:updates_left()`

How many more updates the pickup lies before it is gone.

**Gives** whole number.

#### `self:type()`

The pickup's type.

**Gives** something of the game's own, to keep and to give back.

#### `self:position()`

Where its middle is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where its middle is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its middle is, exactly. Across. |
| `y` | number | Where its middle is, exactly. Down. |

#### `self:area()`

The pixels the pickup covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:enter_room(room)`

Takes its place in a room: it begins to count down its time, and shows its first picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `self:look_name()`

What a look draws it by: the same name, `pickup`, for every drop.

**Gives** text.

#### `self:shows_own_picture()`

Whether its picture is shown, rather than made clear while a look draws in its place: one a look draws so the game's own looks pass over.

**Gives** boolean.

#### `self:show_own(shown)`

Its picture is shown, or made clear, as the look that draws in its place has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it; false to make it clear while the look draws in its place. |

#### `self:seen()`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `self:shown_picture()`

The picture it shows now, by its name as it is shown: one laid from a piece of another thing's picture, turned, by the name of what is laid, so that what draws it by this name draws what is seen. Empty while it shows none: for a look drawn in its place.

**Gives** text.

#### `self:shown_picture_rect()`

Where the picture it shows now lies in the room, in whole pixels, as it is drawn; none while it shows none: for a look drawn in its place.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:shown_seen()`

The picture it shows now, as a look is handed one, fixed as it is now; none while it shows none: for a look drawn in its place.

**Gives** seen_picture or nil.

#### `self:shows_flash()`

Whether the picture it shows now is its flash, a picture with a map to flash by: for a look drawn in its place.

**Gives** boolean.

#### `self:tell_made(room, from?)`

Tells the room's looks that it was left in the room, by `from`, the enemy it came from as they see it, where one did. Asked only where they are told what happens (tells looks).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it was left in, whose looks are told. |
| `from` | seen_enemy; may be left out | The enemy it came from; null for a drop of anything else. |

#### `self:collect()`

Gives the pickup to the player now, as something that reaches out for it does.

#### `self:take_turn()`

Plays one update: the pickup ages first, and is gone on the update its time ends, touched or not; otherwise it is collected if the player touches it.

#### `self:middle()`

The middle of what of the room it takes up, where a look is told it was taken or ran out.

**Gives** x: number, y: number.

#### `self:look_facts()`

It as a look is told of it as it is taken or runs out: what of the room it takes up and the colours of the pictures it shows, as they are now.

**Gives** table, a Thing.

#### `self:show_position()`

Puts its node where it is, so that it is drawn there.

#### `self:type_field()`

What it gives and how it looks, set as it is made (of).

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_type_field(type_field?)`

Sets it: what it gives and how it looks, set as it is made (of).

| Given | Written as | What it is |
| --- | --- | --- |
| `type_field` | something of the game's own, to keep and to give back; may be left out | What it gives and how it looks, set as it is made (of). |

#### `self:room()`

The room it lies in; null until it has entered one.

**Gives** room or nil.

#### `self:set_room(room?)`

Sets it: the room it lies in; null until it has entered one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room; may be left out | The room it lies in; null until it has entered one. |

#### `self:left()`

The updates left before its time runs out.

**Gives** whole number of updates left.

#### `self:set_left(left)`

Sets it: the updates left before its time runs out.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number of updates left | The updates left before its time runs out. |

#### `self:timeline()`

What steps the timeline it is shown by; null for one shown by a lone picture or by none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_timeline(timeline?)`

Sets it: what steps the timeline it is shown by; null for one shown by a lone picture or by none.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back; may be left out | What steps the timeline it is shown by; null for one shown by a lone picture or by none. |

#### `self:visual()`

What draws it; null until it is in a room, and for a type that shows nothing.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_visual(visual?)`

Sets it: what draws it; null until it is in a room, and for a type that shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back; may be left out | What draws it; null until it is in a room, and for a type that shows nothing. |

#### `self:shows_own()`

Whether its picture is shown, not made clear for a look drawn in its place.

**Gives** boolean.

#### `self:set_shows_own(shows_own)`

Sets it: whether its picture is shown, not made clear for a look drawn in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_own` | boolean | Whether its picture is shown, not made clear for a look drawn in its place. |

#### `self:seen_field()`

What a look sees of it, once asked.

**Gives** seen_pickup or nil.

#### `self:set_seen_field(seen_field?)`

Sets it: what a look sees of it, once asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `seen_field` | seen_pickup; may be left out | What a look sees of it, once asked. |

### pickup: what your code may give

#### `id(self)`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `lie_as(self, type, at_x, at_y)`

Makes it a pickup of `type` lying centred on `at`. Called once, before it is spawned into its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | What it gives, how long it lies and how it looks. |
| `at_x` | number | Its middle, in the room. Across. |
| `at_y` | number | Its middle, in the room. Down. |

#### `updates_left(self)`

How many more updates the pickup lies before it is gone.

**Gives** whole number.

#### `type(self)`

The pickup's type.

**Gives** something of the game's own, to keep and to give back.

#### `position(self)`

Where its middle is, exactly.

**Gives** x: number, y: number.

#### `area(self)`

The pixels the pickup covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `enter_room(self, room)`

Takes its place in a room: it begins to count down its time, and shows its first picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `look_name(self)`

What a look draws it by: the same name, `pickup`, for every drop.

**Gives** text.

#### `shows_own_picture(self)`

Whether its picture is shown, rather than made clear while a look draws in its place: one a look draws so the game's own looks pass over.

**Gives** boolean.

#### `show_own(self, shown)`

Its picture is shown, or made clear, as the look that draws in its place has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it; false to make it clear while the look draws in its place. |

#### `seen(self)`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `shown_picture(self)`

The picture it shows now, by its name as it is shown: one laid from a piece of another thing's picture, turned, by the name of what is laid, so that what draws it by this name draws what is seen. Empty while it shows none: for a look drawn in its place.

**Gives** text.

#### `shown_picture_rect(self)`

Where the picture it shows now lies in the room, in whole pixels, as it is drawn; none while it shows none: for a look drawn in its place.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `shown_seen(self)`

The picture it shows now, as a look is handed one, fixed as it is now; none while it shows none: for a look drawn in its place.

**Gives** seen_picture or nil.

#### `shows_flash(self)`

Whether the picture it shows now is its flash, a picture with a map to flash by: for a look drawn in its place.

**Gives** boolean.

#### `tell_made(self, room, from?)`

Tells the room's looks that it was left in the room, by `from`, the enemy it came from as they see it, where one did. Asked only where they are told what happens (tells looks).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it was left in, whose looks are told. |
| `from` | seen_enemy; may be left out | The enemy it came from; null for a drop of anything else. |

#### `collect(self)`

Gives the pickup to the player now, as something that reaches out for it does.

#### `take_turn(self)`

Plays one update: the pickup ages first, and is gone on the update its time ends, touched or not; otherwise it is collected if the player touches it.

#### `middle(self)`

The middle of what of the room it takes up, where a look is told it was taken or ran out.

**Gives** x: number, y: number.

#### `look_facts(self)`

It as a look is told of it as it is taken or runs out: what of the room it takes up and the colours of the pictures it shows, as they are now.

**Gives** table, a Thing.

#### `show_position(self)`

Puts its node where it is, so that it is drawn there.
