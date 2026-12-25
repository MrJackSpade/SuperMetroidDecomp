# What the game offers mods' code: valued_projectile

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## valued_projectile

A projectile with values of its own kind in a data file: the base of every kind that reads one. It reads them as it is launched, before its kind is told so (on launched), so a kind only says what class its values are and uses them.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### valued_projectile: what you can call

#### `self:data_file()`

The data file its values are read from (values).

**Gives** text.

#### `self:set_data_file(data_file)`

Sets it: the data file its values are read from (values).

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from (values). |

#### `self:values()`

The values its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `self:new_values()`

A set of values of the class its kind reads its data file as: a kind whose values derive from `t_values` makes its own.

**Gives** something of the game's own, to keep and to give back: the values, all as they are where the data file gives none.

#### `self:may_name_no_data_file()`

Whether one of its kind may name no data file, and then keeps the values its class starts with and reads nothing. Plainly it may not: naming none is an error.

**Gives** boolean.

#### `self:on_values_read()`

Called once its values are read from its data file, before its kind is told it is launched; not for one that names no file.

#### `self:values_field()`

The values its data file gives it; null until it is launched.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_values_field(values_field?)`

Sets it: the values its data file gives it; null until it is launched.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_field` | something of the game's own, to keep and to give back; may be left out | The values its data file gives it; null until it is launched. |

### valued_projectile: what your code may give

#### `data_file(self)`

The data file its values are read from (values).

**Gives** text.

#### `values(self)`

The values its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `new_values(self)`

A set of values of the class its kind reads its data file as: a kind whose values derive from `t_values` makes its own.

**Gives** something of the game's own, to keep and to give back: the values, all as they are where the data file gives none.

#### `may_name_no_data_file(self)`

Whether one of its kind may name no data file, and then keeps the values its class starts with and reads nothing. Plainly it may not: naming none is an error.

**Gives** boolean.

#### `on_values_read(self)`

Called once its values are read from its data file, before its kind is told it is launched; not for one that names no file.
