# What the game offers mods' code: ki_hunter

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ki_hunter

A Ki-Hunter: a wasp. With its wings it patrols back and forth, bobbing, and swoops down in an arc through where Samus stands. Hurt badly enough it loses its wings, which flutter to the ground, and from then on it hops after her and spits acid when she is near. Some are placed without wings.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ki_hunter: what you can call

#### `self:wingless()`

Whether it is placed already without its wings.

**Gives** boolean.

#### `self:set_wingless(wingless)`

Sets it: whether it is placed already without its wings.

| Given | Written as | What it is |
| --- | --- | --- |
| `wingless` | boolean | Whether it is placed already without its wings. |

#### `self:wings_lost_at_health()`

The health at or below which it loses its wings.

**Gives** whole number.

#### `self:set_wings_lost_at_health(wings_lost_at_health)`

Sets it: the health at or below which it loses its wings.

| Given | Written as | What it is |
| --- | --- | --- |
| `wings_lost_at_health` | whole number | The health at or below which it loses its wings. |

#### `self:flies()`

Whether it is doing one of the things it does on the wing.

**Gives** boolean.

#### `self:patrol()`

Flies one update of its patrol, and begins a swoop when Samus is near enough below.

#### `self:swoop()`

Flies one update of its swoop: the turn quickens, and it moves to the next place on the oval.

#### `self:recover()`

Breaks off a swoop that met something: it climbs back toward its patrol.

#### `self:hop()`

Moves one update of a hop.

#### `self:align()`

Puts it where sloped ground has it under its middle: a move across of no distance, which meets nothing.

#### `self:face_along()`

Shows it and its wings flying the way it is heading.

#### `self:lose_wings()`

Lets its wings go: they begin to flutter down from where it is.

#### `self:begin_wing_circle()`

Starts its loose wings on an arc that swings them out and down.

#### `self:step_wings()`

Moves its wings on by one update: with it while they are on, and fluttering down once they are loose.

#### `self:slow_wings()`

Slows its loose wings along the curve, never quite to a stop.

#### `self:is_in_middle_half_turn(angle)`

Whether an angle lies in the half turn from a quarter turn to three quarters.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | Where on their arc its loose wings are, in 256ths of a turn. |

**Gives** boolean: true for an angle in it.

#### `self:floor_steps(parts)`

The whole angle steps in a turn counted in 256ths of a step, rounded down.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | whole number | How far it turns, in 256ths of a step; a backward turn, less than nothing, rounds to the further step. |

**Gives** whole number: the whole steps.

#### `self:circle_across(angle, radius)`

How far across a point at `angle` on a circle of `radius` lies, in whole pixels, by the cartridge's short product.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn, none pointing right. |
| `radius` | whole number | How far from the middle the point is, in pixels. |

**Gives** whole number: how far across, less than nothing for left.

#### `self:circle_down(angle, radius)`

How far down a point at `angle` on a circle of `radius` lies, in whole pixels, by the cartridge's short product; angles turn upward.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn, none pointing right and a quarter turn up. |
| `radius` | whole number | How far from the middle the point is, in pixels. |

**Gives** whole number: how far down, less than nothing for up.

#### `self:wings_visual()`

The visual of its wings.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:curve()`

The speed curve its loose wings turn by.

**Gives** something of the game's own, to keep and to give back.

#### `self:doing()`

What it is doing.

**Gives** one of "patrolling", "swooping", "striking", "recovering", "falling", "start_hop", "posed", "hopping", "thinking", "choosing_spit".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "patrolling", "swooping", "striking", "recovering", "falling", "start_hop", "posed", "hopping", "thinking", "choosing_spit" | What it is doing. |

#### `self:heading()`

The way it flies, swoops or hops across, which its pictures show.

**Gives** one of "left", "right".

#### `self:set_heading(heading)`

Sets it: the way it flies, swoops or hops across, which its pictures show.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right" | The way it flies, swoops or hops across, which its pictures show. |

#### `self:across_speed()`

How fast it flies or hops across, in whole pixels an update, the way it heads.

**Gives** whole number.

#### `self:set_across_speed(across_speed)`

Sets it: how fast it flies or hops across, in whole pixels an update, the way it heads.

| Given | Written as | What it is |
| --- | --- | --- |
| `across_speed` | whole number | How fast it flies or hops across, in whole pixels an update, the way it heads. |

#### `self:down_speed()`

Its speed down in its patrol, its climb back, its fall and its hops; less than nothing for up.

**Gives** number.

#### `self:set_down_speed(down_speed)`

Sets it: its speed down in its patrol, its climb back, its fall and its hops; less than nothing for up.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_speed` | number | Its speed down in its patrol, its climb back, its fall and its hops; less than nothing for up. |

#### `self:upper_y()`

The height in the room it bobs up past before it turns down, in pixels.

**Gives** whole number.

#### `self:set_upper_y(upper_y)`

Sets it: the height in the room it bobs up past before it turns down, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `upper_y` | whole number | The height in the room it bobs up past before it turns down, in pixels. |

#### `self:lower_y()`

The height in the room at which its bobbing turns up again, in pixels.

**Gives** whole number.

#### `self:set_lower_y(lower_y)`

Sets it: the height in the room at which its bobbing turns up again, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `lower_y` | whole number | The height in the room at which its bobbing turns up again, in pixels. |

#### `self:placed_y()`

The height in the room it was placed at, in pixels, above which a climb out of a broken-off swoop ends.

**Gives** whole number.

#### `self:set_placed_y(placed_y)`

Sets it: the height in the room it was placed at, in pixels, above which a climb out of a broken-off swoop ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `placed_y` | whole number | The height in the room it was placed at, in pixels, above which a climb out of a broken-off swoop ends. |

#### `self:swoop_angle()`

Where on its swoop's half oval it is, in 256ths of a turn: the lower half turn, which it goes through downward from either end; out of it, the swoop is over.

**Gives** whole number.

#### `self:set_swoop_angle(swoop_angle)`

Sets it: where on its swoop's half oval it is, in 256ths of a turn: the lower half turn, which it goes through downward from either end; out of it, the swoop is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_angle` | whole number | Where on its swoop's half oval it is, in 256ths of a turn: the lower half turn, which it goes through downward from either end; out of it, the swoop is over. |

#### `self:swoop_turn()`

How far its swoop turns an update, in 256ths of an angle step, less than nothing heading left; it quickens as it goes.

**Gives** whole number.

#### `self:set_swoop_turn(swoop_turn)`

Sets it: how far its swoop turns an update, in 256ths of an angle step, less than nothing heading left; it quickens as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_turn` | whole number | How far its swoop turns an update, in 256ths of an angle step, less than nothing heading left; it quickens as it goes. |

#### `self:swoop_across()`

Half the width of its swoop's oval, in pixels: how far off Samus was across as it began.

**Gives** whole number.

#### `self:set_swoop_across(swoop_across)`

Sets it: half the width of its swoop's oval, in pixels: how far off Samus was across as it began.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_across` | whole number | Half the width of its swoop's oval, in pixels: how far off Samus was across as it began. |

#### `self:swoop_down()`

The depth of its swoop's oval, in pixels: how far below it Samus was as it began.

**Gives** whole number.

#### `self:set_swoop_down(swoop_down)`

Sets it: the depth of its swoop's oval, in pixels: how far below it Samus was as it began.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_down` | whole number | The depth of its swoop's oval, in pixels: how far below it Samus was as it began. |

#### `self:swoop_target_x()`

Where Samus was across the room as its swoop began, in pixels: the middle of the oval.

**Gives** whole number.

#### `self:set_swoop_target_x(swoop_target_x)`

Sets it: where Samus was across the room as its swoop began, in pixels: the middle of the oval.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_target_x` | whole number | Where Samus was across the room as its swoop began, in pixels: the middle of the oval. |

#### `self:swoop_origin_y()`

The height in the room its swoop began at, in pixels, which its depth is measured from.

**Gives** whole number.

#### `self:set_swoop_origin_y(swoop_origin_y)`

Sets it: the height in the room its swoop began at, in pixels, which its depth is measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_origin_y` | whole number | The height in the room its swoop began at, in pixels, which its depth is measured from. |

#### `self:wait()`

The updates left of its wait to choose what to do next, after a landing or a spit.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of its wait to choose what to do next, after a landing or a spit.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of its wait to choose what to do next, after a landing or a spit. |

#### `self:spits()`

The way it spits, settled as it starts to.

**Gives** one of "left", "right".

#### `self:set_spits(spits)`

Sets it: the way it spits, settled as it starts to.

| Given | Written as | What it is |
| --- | --- | --- |
| `spits` | one of "left", "right" | The way it spits, settled as it starts to. |

#### `self:curve_field()`

The curve its loose wings turn by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve_field(curve_field?)`

Sets it: the curve its loose wings turn by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve_field` | something of the game's own, to keep and to give back; may be left out | The curve its loose wings turn by, read as it enters its room; null until then. |

#### `self:wings_player()`

What steps its wings' timeline; null for one placed without wings.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_wings_player(wings_player?)`

Sets it: what steps its wings' timeline; null for one placed without wings.

| Given | Written as | What it is |
| --- | --- | --- |
| `wings_player` | something of the game's own, to keep and to give back; may be left out | What steps its wings' timeline; null for one placed without wings. |

#### `self:wings()`

What has become of its wings.

**Gives** one of "attached", "circling", "sinking", "gone".

#### `self:set_wings(wings)`

Sets it: what has become of its wings.

| Given | Written as | What it is |
| --- | --- | --- |
| `wings` | one of "attached", "circling", "sinking", "gone" | What has become of its wings. |

#### `self:wing_angle()`

Where on their arc its loose wings are, in 256ths of a turn.

**Gives** whole number.

#### `self:set_wing_angle(wing_angle)`

Sets it: where on their arc its loose wings are, in 256ths of a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_angle` | whole number | Where on their arc its loose wings are, in 256ths of a turn. |

#### `self:wing_angle_parts()`

How far its loose wings have turned since their arc began, in 256ths of an angle step, less than nothing on the outward arc.

**Gives** whole number.

#### `self:set_wing_angle_parts(wing_angle_parts)`

Sets it: how far its loose wings have turned since their arc began, in 256ths of an angle step, less than nothing on the outward arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_angle_parts` | whole number | How far its loose wings have turned since their arc began, in 256ths of an angle step, less than nothing on the outward arc. |

#### `self:wing_place()`

Where on their speed curve its loose wings are, in 256ths of a mark: the speed there is how far they next turn.

**Gives** whole number.

#### `self:set_wing_place(wing_place)`

Sets it: where on their speed curve its loose wings are, in 256ths of a mark: the speed there is how far they next turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_place` | whole number | Where on their speed curve its loose wings are, in 256ths of a mark: the speed there is how far they next turn. |

#### `self:wing_at()`

Where in the room its loose wings are, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_wing_at(x, y)`

Sets it: where in the room its loose wings are, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where in the room its loose wings are, in pixels. Across. |
| `y` | whole number | Where in the room its loose wings are, in pixels. Down. |

#### `self:wing_centre()`

Where in the room the arc its loose wings are on began, in pixels, which the arc is measured from.

**Gives** x: whole number, y: whole number.

#### `self:set_wing_centre(x, y)`

Sets it: where in the room the arc its loose wings are on began, in pixels, which the arc is measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where in the room the arc its loose wings are on began, in pixels, which the arc is measured from. Across. |
| `y` | whole number | Where in the room the arc its loose wings are on began, in pixels, which the arc is measured from. Down. |

### ki_hunter: what your code may give

#### `wingless(self)`

Whether it is placed already without its wings.

**Gives** boolean.

#### `wings_lost_at_health(self)`

The health at or below which it loses its wings.

**Gives** whole number.

#### `flies(self)`

Whether it is doing one of the things it does on the wing.

**Gives** boolean.

#### `patrol(self)`

Flies one update of its patrol, and begins a swoop when Samus is near enough below.

#### `swoop(self)`

Flies one update of its swoop: the turn quickens, and it moves to the next place on the oval.

#### `recover(self)`

Breaks off a swoop that met something: it climbs back toward its patrol.

#### `hop(self)`

Moves one update of a hop.

#### `align(self)`

Puts it where sloped ground has it under its middle: a move across of no distance, which meets nothing.

#### `face_along(self)`

Shows it and its wings flying the way it is heading.

#### `lose_wings(self)`

Lets its wings go: they begin to flutter down from where it is.

#### `begin_wing_circle(self)`

Starts its loose wings on an arc that swings them out and down.

#### `step_wings(self)`

Moves its wings on by one update: with it while they are on, and fluttering down once they are loose.

#### `slow_wings(self)`

Slows its loose wings along the curve, never quite to a stop.

#### `is_in_middle_half_turn(self, angle)`

Whether an angle lies in the half turn from a quarter turn to three quarters.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | Where on their arc its loose wings are, in 256ths of a turn. |

**Gives** boolean: true for an angle in it.

#### `floor_steps(self, parts)`

The whole angle steps in a turn counted in 256ths of a step, rounded down.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | whole number | How far it turns, in 256ths of a step; a backward turn, less than nothing, rounds to the further step. |

**Gives** whole number: the whole steps.

#### `circle_across(self, angle, radius)`

How far across a point at `angle` on a circle of `radius` lies, in whole pixels, by the cartridge's short product.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn, none pointing right. |
| `radius` | whole number | How far from the middle the point is, in pixels. |

**Gives** whole number: how far across, less than nothing for left.

#### `circle_down(self, angle, radius)`

How far down a point at `angle` on a circle of `radius` lies, in whole pixels, by the cartridge's short product; angles turn upward.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of a turn, none pointing right and a quarter turn up. |
| `radius` | whole number | How far from the middle the point is, in pixels. |

**Gives** whole number: how far down, less than nothing for up.

#### `wings_visual(self)`

The visual of its wings.

**Gives** something of the game's own, to keep and to give back or nil.

#### `curve(self)`

The speed curve its loose wings turn by.

**Gives** something of the game's own, to keep and to give back.
