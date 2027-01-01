# What the game offers mods' code: page

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## page

A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again. Its code takes the place of any member it has a function for; it is made by of, as the class whose members its code answers.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### page: what you can call

#### `self:configuration()`

What the settings it reads are read from (configuration attribute): the configuration of its session.

**Gives** something of the game's own, to keep and to give back.

#### `self:language()`

The language the game's words are shown in: the name of its file of words, as `spanish`, one of the languages folder's; none for English, the game's own.

**Gives** text or nil.

#### `self:enter()`

The page is opened: its rows are added here.

#### `self:on_chosen(row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `self:on_moved_to(row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `self:on_typed(row, text)`

The player entered the words asked for in the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |
| `text` | text | The words, in the case they were typed in. |

#### `self:add_row(name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `self:set_value(row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `self:say(words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:close()`

Closes the page.

#### `self:ask_text(row, typed?)`

Asks the player to type words in the row `row`, as a login's name or a room's code: the keys or a touch screen's keyboard go to them, shown beside the row as they are typed, in the case they are typed in, until they are entered, which tells `on_typed`, or put away by cancel, which leaves the row as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `typed` | text; may be left out | The words there to begin with; none for none. |

### page: what your code may give

#### `configuration(self)`

What the settings it reads are read from (configuration attribute): the configuration of its session.

**Gives** something of the game's own, to keep and to give back.

#### `language(self)`

The language the game's words are shown in: the name of its file of words, as `spanish`, one of the languages folder's; none for English, the game's own.

**Gives** text or nil.

#### `enter(self)`

The page is opened: its rows are added here.

#### `on_chosen(self, row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_moved_to(self, row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_typed(self, row, text)`

The player entered the words asked for in the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |
| `text` | text | The words, in the case they were typed in. |

#### `add_row(self, name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `set_value(self, row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `say(self, words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `play_sound(self, name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `close(self)`

Closes the page.

#### `ask_text(self, row, typed?)`

Asks the player to type words in the row `row`, as a login's name or a room's code: the keys or a touch screen's keyboard go to them, shown beside the row as they are typed, in the case they are typed in, until they are entered, which tells `on_typed`, or put away by cancel, which leaves the row as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `typed` | text; may be left out | The words there to begin with; none for none. |
