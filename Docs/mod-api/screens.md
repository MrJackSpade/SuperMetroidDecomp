# Data: screens

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## CeresDestructionData

The destruction of Ceres: the station's floors, its blast, the flight to Zebes and its titles.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `space_beyond` | text | The space beyond it all. |
| `station_floor` | text | The floor of the station. |
| `explosion_floor` | text | The floor of its explosion. |
| `approach_floor` | text | The floor of the approach to Zebes. |
| `navigation_lights` | a [ColourStepsData](shared.md#colourstepsdata) | The station's navigation lights. |
| `engine_flicker` | a [ColourStepsData](shared.md#colourstepsdata) | The flicker of the gunship's engines. |
| `zebes` | text | Zebes. |
| `zebes_stars_width` | a whole number | The width of the stars Zebes repeats beyond the screen. |
| `blast_sound` | text | The sound of the blast. |
| `blast_ovals` | a list, each a whole number | How wide the blast's oval is on each of its updates. |
| `blast_glows` | a list, each a whole number | The blast's colour on each of its updates. |
| `blast_height_parts` | a whole number | The blast's height, in parts of its width. |
| `blast_width_parts` | a whole number | The parts its width is cut in. |
| `second_title_languages` | a list, each text | The languages the second title shows in. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |
| `title_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over Zebes's name, placed from the name's point. |
| `second_title_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over Zebes's name in Japanese, placed from its point. |

## CeresDestructionStagingData

How the destruction of Ceres is staged: how long its parts last, the points its floors turn about, and its blasts.

| Value | Written as | What it is |
| --- | --- | --- |
| `opening_updates` | a whole number | How many updates pass before the station is set up. |
| `music_wait` | a whole number | How many turns of the music's queue the station's piece of music waits once at its front. |
| `fade_updates` | a whole number | How many updates a fade takes. |
| `fade_levels` | a whole number | How many steps a fade goes in. |
| `title_fade_updates` | a whole number | How many updates the title of Zebes takes to fade in, and again to fade out. |
| `explosion_hold_updates` | a whole number | How long the last blast is watched. |
| `zebes_hold_updates` | a whole number | How long Zebes is held close. |
| `ceres_centre` | a [Point](shared.md#point) | The point of the station's floor that stays put as it turns. |
| `zebes_centre` | a [Point](shared.md#point) | The point of the approach's floor that stays put as it turns. |
| `blast_oval_points` | a whole number | How many points the great blast's oval is drawn with. |
| `blast_drift` | a [FinePoint](shared.md#finepoint) | How far a blast is carried each update, as the gunship flies from it. |
| `first_blasts` | a list, each a [TimedBlastData](shared.md#timedblastdata) | The first blasts over the station, each from the station's middle. |
| `following_blasts` | a list, each a [Point](shared.md#point) | Where each of the blasts that follow, one after another, goes off from the station's middle. |
| `last_blasts` | a list, each a [TimedBlastData](shared.md#timedblastdata) | The last, larger blasts. |

## ClearTimeFiguresData

The figures of the ending's clear time: their lettering, where the first of them lies, what they say and how they are put up.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Their lettering, a cell a figure. |
| `words` | text | The words they say, by name, which write [the figures](names.md#figures) of the time the game was cleared in. |
| `accurate_words` | text | The words they say in their place where the player has the time shown to the second (ACCURATE TIME). |
| `put_up` | a list, each a whole number | How many are put up together at each step, in order, each number one or more; past these, and where there are none, one is put up after another, as the cartridge's are. |

## ConversationSeatData

A place a speaker of a conversation is pictured at, standing on its foot.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across the standard screen the middle of the picture is. |
| `foot` | a whole number | How far down the standard screen the foot of the picture is. |
| `height` | a whole number | How tall the picture is drawn, in the game's pixels, whatever size its file is; it is as wide as its own shape has it. |
| `comes_from` | a whole number | How far across from the place a speaker begins to come in from, in pixels: less than nothing for from the left. |
| `moves_out` | a whole number; may be left out | How much further across it is, at most, on a display wider than the standard screen, in pixels: less than nothing for to the left. It goes no further than the display does; nowhere when not given. |
| `mirrored` | true or false; may be left out | Whether the picture is drawn turned about, left for right. |

## ConversationSeatingData

Who speaks in the game's conversations, and how they are shown as they do: each at a place of their own, under their name.

| Value | Written as | What it is |
| --- | --- | --- |
| `shade_colour` | text | The colour laid over play while a conversation is had, as "#rrggbbaa"; empty for none. |
| `name_font` | text | The data file of the lettering the name of the one speaking is in; empty for no names. |
| `name_x` | a whole number | How far across the standard screen the name of the one speaking begins. |
| `name_y` | a whole number | How far down the standard screen the name of the one speaking begins. |
| `listener_tint` | text | The tint of one seated who is not speaking, as "#rrggbb"; white leaves them as they are. |
| `seated_over` | a whole number | How many updates one seated takes to come in to their place; 0 for at once. |
| `seats` | an object, each name with a [ConversationSeatData](#conversationseatdata) | The places speakers are pictured at, each by its name. |
| `speakers` | an object, each name with a [ConversationSpeakerData](#conversationspeakerdata) | Those who speak in the game's conversations, each by the name a line is said by (`said_by`). |
| `box_across` | true or false; may be left out | Whether the box reaches from side to side of the display, however wide that is; it is as wide as the style says when not given. |
| `more_x` | a whole number | How far across the standard screen the mark is that shows, by going on and off, that a line has all been said. |
| `more_y` | a whole number | How far down the standard screen that mark is. |

## ConversationSpeakerData

One who speaks in the game's conversations: their name, where they are pictured, and their pictures.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Their name as it is shown, by the name of its words in the game's languages; empty for none shown. |
| `seat` | text | The place they are pictured at, by its name among the style's seats. |
| `portraits` | an object, each name with text | Their pictures by name, each a path in the assets tree. A line that names none has them as "neutral". |

## ConversationStyleData

How the game's conversations are shown: the box the words are typed in, where the one speaking is pictured, and how the words are typed.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | The data file of the lettering the words are in. |
| `box_x` | a whole number | How far across the standard screen the box begins. |
| `box_y` | a whole number | How far down the standard screen the box begins. |
| `box_width` | a whole number | How wide the box is. |
| `box_height` | a whole number | How tall the box is. |
| `box_colour` | text | The box's colour, as "#rrggbb" or "#rrggbbaa". |
| `portrait_x` | a whole number | How far across the standard screen the portrait's top left corner is. |
| `portrait_y` | a whole number | How far down the standard screen the portrait's top left corner is. |
| `words_x` | a whole number | How far across the standard screen the words begin. |
| `words_y` | a whole number | How far down the standard screen the words begin. |
| `answers_x` | a whole number; may be left out | How far across the standard screen the answers to choose among begin; none for where the words begin. |
| `answers_y` | a whole number; may be left out | How far down the standard screen the answers to choose among begin; none for where the words begin. |
| `updates_per_letter` | a whole number | How many updates each letter takes, until the words say otherwise. |
| `letter_sound` | text | The sound of typing; empty for none. |
| `letters_per_sound` | a whole number | How many letters each sound of typing is for. |
| `words_width` | a whole number; may be left out | How wide the words may be, in pixels: a line of them that is wider goes on under itself from the last space that fits. None for words parted into lines only where they are written so. |
| `seating` | a [ConversationSeatingData](#conversationseatingdata); may be left out | How those who speak are seated, for conversations whose lines say who says them (`said_by`); none for a game with no such. |

## EndingData

The ending: the escape, the blast, the credits and Samus's reward.

| Value | Written as | What it is |
| --- | --- | --- |
| `cloud_floor` | text | The floor of clouds. |
| `cloud_floor_colours` | an object, each name with an object, each name with text | The colours the floor of clouds is loaded with. |
| `cloud_lava` | a [ColourStepsData](shared.md#colourstepsdata) | The lava's colours over the clouds. |
| `cloud_crust` | a [ColourStepsData](shared.md#colourstepsdata) | The crust's colours over the clouds. |
| `top_and_bottom_cloud_floor` | text | The floor of clouds above and below. |
| `top_and_bottom_cloud_floor_colours` | an object, each name with an object, each name with text | The colours that floor is loaded with. |
| `grey_clouds` | a [ColourStepsData](shared.md#colourstepsdata) | The clouds' greying. |
| `planet_floor` | text | The floor of the planet. |
| `gunship_floor` | text | The floor of the gunship. |
| `gunship_emergence` | a [ColourStepsData](shared.md#colourstepsdata) | The gunship coming out of the light. |
| `gunship_colours` | an object, each name with an object, each name with text | The gunship's colours once it has flown clear. |
| `shot_floor` | text | The floor of the last shot. |
| `planet_explosion` | text | The planet's explosion. |
| `burst_glow` | text | The glow of its burst. |
| `finale_explosion` | text | The finale's explosion. |
| `finale_glow` | text | The finale's glow. |
| `blast_supernova` | a [ColourStepsData](shared.md#colourstepsdata) | The blast flaring. |
| `blast_wide` | a [ColourStepsData](shared.md#colourstepsdata) | The blast widening. |
| `blast_space` | a [ColourStepsData](shared.md#colourstepsdata) | The space behind the planet whitening out. |
| `blast_space_backdrops` | a list, each text | The colour of space at each step of its whitening out. |
| `blast_finale` | a [ColourStepsData](shared.md#colourstepsdata) | The finale's flash. |
| `explosion_afterglow_colours` | an object, each name with an object, each name with text | The colours the afterglow is loaded with. |
| `explosion_afterglow_pulse` | a [ColourStepsData](shared.md#colourstepsdata) | The afterglow's pulse. |
| `clear_time_figures` | a [ClearTimeFiguresData](#cleartimefiguresdata) | The clear time's figures. |
| `credits_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The credits' words, each placed on the roll from its top. |
| `credits_scroll` | a whole number | How far the credits scroll. |
| `waiting_backdrop` | text | The backdrop Samus waits on. |
| `wavy_samus` | text | Samus in the heat's waves. |
| `result_panel_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the panel of the results, placed from the panel's corner. |
| `copyright_panel_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the panel of the copyright, placed from the panel's corner. |
| `logo` | text | The logo. |
| `logo_piece_colours` | an object, each name with an object, each name with text | The colours of the logo's pieces. |
| `logo_crossfade` | a [ColourStepsData](shared.md#colourstepsdata) | The logo's crossfade. |
| `shooting_star` | a list, each text | The pictures of a shooting star. |
| `shooting_star_offset` | a [PlaceData](shared.md#placedata) | How far a shooting star's picture is offset. |
| `shot_sound` | text | The sound of the last shot. |
| `result_texts` | an object, each name with a [PlacedFontData](#placedfontdata) | The words of the results, by their name in the game's text. |
| `last_words` | a [LastWordsData](#lastwordsdata) | Samus's last words. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## EndingStagingData

How the ending is staged: its fades and the gunship's shakes, how long the parts of the result, the credits' end and Samus's reward last, the shooting stars, where she stands, and her leap.

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_updates` | a whole number | How many updates a quick fade of the whole screen takes. |
| `fade_levels` | a whole number | How many steps a quick fade of the whole screen goes in. |
| `wash_levels` | a whole number | How many steps a wash of white over the whole screen clears in. |
| `fast_shake` | a list, each a number | How far the gunship is shaken from side to side each update as it leaves fast, taken round and round. |
| `slow_shake` | a list, each a number | How far the slow shake moves the gunship each update, in pixels of the floor, taken round and round. |
| `letter_updates` | a whole number | How long a letter of the result takes. |
| `last_letter_updates` | a whole number | How long the last letter of a word of the result takes. |
| `figure_updates` | a whole number | How long each figure of the clear time takes to follow the one before. |
| `clear_time_updates` | a whole number | How long the whole clear time is shown. |
| `flyaway_wash_pace` | a whole number | How many updates each step of the white the blast left takes to clear, once it has been held. |
| `blank_updates` | a whole number | How long the screen stays dark after the credits. |
| `post_credits_fade_first_step` | a whole number | The update of its lighting after the credits on which the screen first comes up a level. |
| `post_credits_fade_step_updates` | a whole number | How many updates pass between one level of that lighting and the next. |
| `backdrop_fade_updates` | a whole number | How long the waiting backdrop takes to come in. |
| `backdrop_updates` | a whole number | How long the waiting backdrop is watched. |
| `result_updates` | a whole number | How long the result is shown. |
| `reveal_half_updates` | a whole number | How long each half of Samus's reveal lasts. |
| `copyright_updates` | a whole number | How long the copyright is held between the halves of her reveal. |
| `star_lead_in` | a whole number | How long a shooting star flies unseen before it shows. |
| `shooting_stars` | a list, each a [ShootingStarData](#shootingstardata) | The shooting stars. |
| `suitless_below_hours` | a whole number | The clear time, in hours, below which she shows herself out of her suit. |
| `helmetless_below_hours` | a whole number | The clear time, in hours, below which she takes her helmet off. |
| `suitless_at` | a [Point](shared.md#point) | Where she stands out of her suit. |
| `suited_body_at` | a [Point](shared.md#point) | Where her body stands in her suit. |
| `helmet_at` | a [Point](shared.md#point) | Where her helmet is. |
| `head_at` | a [Point](shared.md#point) | Where her head is. |
| `launch_speed` | a number | How fast she leaves the ground, in pixels an update; upward is below nought. |
| `jump_gravity` | a number | How much faster she falls each update. |
| `fall_start_y` | a whole number | The height on the screen she turns to fall at, above its top, in pixels. |
| `landing_y` | a whole number | The height on the screen she lands at, in pixels. |
| `typing_delay` | a whole number | How long her words wait before they are typed. |
| `typing_letter_updates` | a whole number | How long each letter of her words takes. |
| `percentage_updates` | a whole number | How long the share of items is held. |
| `white_flash_updates` | a whole number | How many updates the white flash after her shot lasts before her emblem begins. |
| `shot_fade_steps` | a whole number | How many steps, an update each, her shot and the stars take to fade out, and she after them. |
| `setup_waits` | a whole number | How many updates the set-up waits out before the update that sets the clouds up. |
| `music_wait` | a whole number | How many turns of the music's queue each of its pieces of music waits once at its front. |
| `skip_held_updates` | a whole number | How many updates in a row shoot or start is held to end the credits' roll. |
| `sprite_loop_width` | a whole number | The width of the loop the cartridge places its sprites round, in pixels. |

## EndingSubtitleData

The Japanese subtitle under Samus's last words, and the languages it shows in.

| Value | Written as | What it is |
| --- | --- | --- |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each placed on the screen. |
| `languages` | a list, each text | The languages it shows in. |

## EquipmentControlData

A control of the equipment page: a piece of equipment it switches.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `side` | text | The side of the page it lies on. |
| `beam` | true or false | Whether it is a beam, which the hyper beam closes. |
| `group` | text | The column it is in. |
| `on` | text | Its picture switched on. |
| `on_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it switched on, placed from its corner. |
| `off` | text | Its picture switched off. |
| `off_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it switched off, placed from its corner. |
| `selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on it. |

## EquipmentSelectorData

The equipment page's selector: how it moves through its looks, and its looks in each column.

| Value | Written as | What it is |
| --- | --- | --- |
| `first_updates` | a whole number | How long its first look lasts as the page is come to. |
| `updates` | a list, each a whole number | How long each look lasts. |
| `looks` | an object, each name with a list, each a [PlacedPictureData](#placedpicturedata) | Its looks in each column, by the column. |

## FileSelectData

The choice of saved game: its pages, headings, fields, places, timelines and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `background` | text | Its background. |
| `background_stars_width` | a whole number | The width of the stars the background repeats beyond the screen. |
| `pages` | an object, each name with a [WordedPictureData](#wordedpicturedata) | Each page's picture, by the page. |
| `borders` | an object, each name with a [PlacedPictureData](#placedpicturedata) | Each heading's border, by the heading. |
| `lettering` | text | The lettering a saved game's figures and the stop of its time are written in. |
| `field_words` | an object, each name with a [PlacedWordsData](shared.md#placedwordsdata) | The words of a saved game's fields, by name ("energy", "no_data", "hard"), each where it lies from its field's place, in its lettering. |
| `slot_names` | a list, each text | The names of the words that name each saved game, in order (A, B, C), which a page's questions write in their placeholders `{source}` and `{destination}`. |
| `tank_filled` | text | A full tank. |
| `tank_empty` | text | An empty tank. |
| `main_slots` | a list, each a [FileSlotData](#fileslotdata) | Each saved game's fields on the main page. |
| `data_slots` | a list, each a [FileSlotData](#fileslotdata) | Each saved game's fields on the pages of copying and clearing. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `arrows` | an object, each name with text | The copy arrow's timeline for each copy, by the copy; its pictures point up, and are flipped top for bottom for a copy to a saved game further down. |
| `glyph_width` | a whole number | The width of a digit. |
| `colon_column` | a whole number | The column of a play time's colon. |
| `largest_time_part` | a whole number | The largest number of hours shown. |
| `tank_size` | a whole number | The size of a tank's picture. |
| `tank_column` | a whole number | The column of the first tank. |
| `tank_row` | a whole number | The row of the first tank. |
| `tanks_per_row` | a whole number | How many tanks a row holds. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `fade_updates_per_level` | a whole number | How many updates each level of the fade takes. |
| `move_sound` | text | The cursor moving. |
| `select_sound` | text | A saved game chosen. |
| `confirm_sound` | text | A choice confirmed. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## FileSelectMarksData

Where the choice of saved game, in the cartridge's look, stands what the cartridge's has not, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `hard_below_time` | a whole number | How far below a saved game's time the mark of a game on Hard stands: a row of the lettering. |

## FileSlotData

Where a saved game's fields lie on a page of the choice of saved game.

| Value | Written as | What it is |
| --- | --- | --- |
| `energy` | a [PlaceData](shared.md#placedata) | The word for energy. |
| `health` | a [PlaceData](shared.md#placedata) | The energy's digits. |
| `no_data` | a [PlaceData](shared.md#placedata) | The mark of an empty saved game. |
| `time` | a [PlaceData](shared.md#placedata) | The play time. |
| `cursor` | a [PlaceData](shared.md#placedata) | Where the cursor rests on it. |
| `helmet` | a [PlaceData](shared.md#placedata); may be left out | Where its helmet stands, on the main page. |

## FlashbackDemoData

A flashback of the opening: a recording, and what Samus has as it plays.

It has all a [DemoRecordingData](shared.md#demorecordingdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `equipment` | a list, each text; may be left out | The equipment she has. |
| `amounts` | an object, each name with a whole number; may be left out | What she holds of each amount, by the amount. |
| `selected` | text; may be left out | What she has selected. |

## GameOverData

The game over screen: its page, places, timelines, music and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `backdrop` | text | The colour behind it. |
| `page` | a [WordedPictureData](#wordedpicturedata) | Its page. |
| `move_sound` | text | The cursor moving. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `answer_hold_updates` | a whole number | How long an answer holds before it is acted on. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `lines` | a [GameOverLinesData](#gameoverlinesdata) | How far its pictures reach among its lines, for the look of a mod's style of the HUD that draws it line by line. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## GameOverLinesData

How far the pictures of the game over page reach among its lines, the larva's egg and the cursor, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `egg_half_width` | a whole number | How far either side of the larva's place its egg reaches. |
| `egg_above` | a whole number | How far above the larva's place its egg begins. |
| `egg_height` | a whole number | How tall its egg is. |
| `cursor` | a whole number | How far the cursor's picture reaches from its place each way. |

## HazeFloorData

A floor a haze lies over.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | Its left end. |
| `right` | a whole number | Its right end. |
| `y` | a whole number | Its height. |

## HudCountdownData

What an escape's countdown takes up about its place.

| Value | Written as | What it is |
| --- | --- | --- |
| `corner` | a [Point](shared.md#point) | Its corner, from its place. |
| `width` | a whole number | How wide it is. |
| `height` | a whole number | How tall it is. |

## HudCounterData

A counter of the HUD.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `digits` | a whole number | How many digits it shows. |
| `most_digits` | a whole number | The most digits it shows. |

## HudIconData

An icon of the HUD.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `picture` | text | Its picture. |
| `selected_picture` | text | Its picture selected. |

## HudNamesData

The names the FLOATING style shows of areas, stations and bosses as Samus comes to them: their words, lettering and sounds, and where they stand.

| Value | Written as | What it is |
| --- | --- | --- |
| `lettering` | text | The lettering of a name, by its data file. |
| `scrambled` | text | The letters of its lettering a name is scrambled in as it comes. |
| `under_lettering` | text | The lettering of the line under a station's name, by its data file. |
| `under_scrambled` | text | The letters of its lettering that line is scrambled in as it comes. |
| `under_colour` | text | The colour of the line under a station's name. |
| `rule_colour` | text | The colour of the rule each side of a name. |
| `sound` | text | The sound heard as an area's or a station's name reads whole. |
| `sound_gain` | a number | How many times as loud as it is that sound is heard. |
| `boss_sound` | text | The sound heard as a boss's name reads whole. |
| `boss_sound_gain` | a number | How many times as loud as it is that sound is heard. |
| `shown_for` | a whole number | How many updates a name shows for. |
| `letters_from` | a whole number | How many updates in a name's first letter begins to settle. |
| `letter_apart` | a whole number | How many updates after a letter the next begins to settle. |
| `letter_scrambled` | a whole number | How many updates each letter is scrambled for. |
| `rules_drawn_by` | a whole number | Over how many updates the rules draw outward. |
| `boss_seen_for` | a whole number | How many updates in all a boss must show itself to be named, so that one dropping in has landed; not in a row, so that one that keeps darting in and out, as Draygon swooping past, is named too. |
| `seen_solid` | a number | How solid a boss must be shown to be seen. |
| `areas` | an object, each name with text | The name of each area that is named, by the words it goes by. |
| `bosses` | an object, each name with text | The name of each boss that is named, by the words it goes by: a boss is known by the name its definition's file has. |
| `layout` | a [HudNamesLayoutData](#hudnameslayoutdata) | Where a name stands. |

## HudNamesLayoutData

Where the names of the FLOATING style stand, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `rule_most` | a whole number | How long a rule is at most. |
| `rule_least` | a whole number | How long a rule is at least: one that would be shorter is not drawn. |
| `rule_gap` | a whole number | How far each rule lies from the words. |
| `clear` | a whole number | The clear space on each side of a name. |
| `apart` | a whole number | How far a name keeps from the energy and from the map beside it, and from an escape's countdown. |
| `line` | a whole number | How high a line is. |
| `line_gap` | a whole number | The gap between two lines. |
| `top` | a whole number | How far down a name stands at the top. |
| `top_in_strip` | a whole number | How far down it stands there with WEAPON SELECT CLASSIC and nothing carried. |
| `under_top` | a whole number | How far down it stands where it does not fit at the top. |
| `under_items` | a whole number | How far down it stands under the icons of what is carried. |

## HudReserveData

The HUD's mark of the reserve tanks' auto refill.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `full` | text | Its picture with energy in reserve. |
| `empty` | text | Its picture with none. |
| `cleared` | text | Its picture cleared. |

## HudSaveMapAreaData

Where an area's map lies among the others' on the planet of the map of a saved game shown in the style of the HUD, in cells: about where the ways between them meet, moved apart so that none lies over another.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | The column the map's first lies in. |
| `y` | a whole number | The row the map's first lies in. |
| `name_x` | a whole number | The column the middle of the area's name lies in. |
| `name_y` | a whole number | The row the top of the area's name lies in. |

## HudSaveMapData

How the map of where a saved game was saved is shown as a page in the style of the HUD, with a mod's style that draws pages.

| Value | Written as | What it is |
| --- | --- | --- |
| `lines` | text | The colour of the planet's lines and the words. |
| `letters` | text | The lettering of the words about the area's map. |
| `gap` | a whole number | How far the light about the words lies from the map, in pixels. |
| `beside_cells` | a whole number | The most cells more of the area's map that show either side of it on a wide display. |
| `below_cells` | a whole number | The most rows more of the area's map that show under it, where her energy leaves room. |
| `ground_far` | a number | How bright the ground is on the planet, 1 being all of it. |
| `ground_near` | a number | How bright the ground is once the view has closed in on the area. |
| `others_far` | a number | How bright the other areas' maps are on the planet, 1 being all of it. |
| `others_near` | a number | How bright the other areas' maps are once the view has closed in on the area. |
| `light_margin` | a whole number | How far past each line of a page a look's light may reach, in pixels, which the words about the map are laid clear of it by. |
| `long_lit` | a whole number | How many updates before the page began a line of it is said to have come on that is there from its first, with nothing of its coming on seen. |
| `sounds` | a [HudSaveMapSoundsData](#hudsavemapsoundsdata) | What is heard as the parts of it come and go. |
| `motion` | a [HudSaveMapMotionData](#hudsavemapmotiondata) | When it moves. |
| `areas` | an object, each name with a [HudSaveMapAreaData](#hudsavemapareadata) | Where each area's map lies on the planet, by the area's name. |

## HudSaveMapMotionData

When the map of where a saved game was saved moves, as a page in the style of the HUD, by the updates it has been shown.

| Value | Written as | What it is |
| --- | --- | --- |
| `title_on` | a whole number | The update the planet's title comes up on. |
| `names_on` | a whole number | The update the name of the area saved in comes up on. |
| `closes_in_from` | a whole number | The update the view begins to close in on. |
| `maps_from` | a whole number | The update the areas' maps begin to light up across the planet's land on, or as the view begins to close in where that is sooner. |
| `maps_for` | a whole number | How many updates the maps take to light up. |
| `area_map_for` | a whole number | How many updates the area's own map then takes to come up over it. |
| `lights_heard_every` | a whole number | How many updates lie between one sound of the maps lighting up and the next. |
| `title_off_for` | a whole number | How many updates the planet's title fades out in as the view begins to close in. |
| `closes_in_for` | a whole number | How many updates the view closes in for. |
| `words_before_closed_in` | a whole number | How many updates before the view has closed in the words come up, and the area's map takes an answer. |
| `answers_after_words` | a whole number | How many updates after the words over the map those under it come up. |
| `words_off_for` | a whole number | How many updates the words fade out in before the game is loaded. |
| `all_off_for` | a whole number | How many updates the whole of it has to go in before it is left: its lines, five at most, power off an update apart, the display's whole last. |
| `closes_onto_for` | a whole number | How many updates the area's map takes to close onto the HUD's, which takes its place on the next: fewer than the room takes to come up in. |
| `fades_for` | a whole number | How many updates each picture fades in or out for with REDUCED MOTION on. |

## HudSaveMapSoundsData

The sound files of the map of where a saved game was saved shown in the style of the HUD, beside those the cartridge's map has.

| Value | Written as | What it is |
| --- | --- | --- |
| `opens` | text | The planet coming up. |
| `words` | text | Words coming up: the planet's title, the name of the area saved in, and those about the area's map. |
| `lights` | text | The areas' maps lighting up across the planet, heard again and again as they do. |
| `closes` | text | The area's map closing onto the HUD's. |
| `lands` | text | The HUD taking its place. |

## HudStylesData

What the HUD styles other than CLASSIC show the HUD by: FLOATING over the room, and the mods' as their looks have it.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | an object, each name with text | Each picture of the strip's, with the copy of it these styles draw: its ground clear and a dark edge about it, a pixel larger each way. |
| `darks` | an object, each name with text | Each lettering of the strip's figures and words, with that of the dark edge these styles write under it, its cells a pixel larger all round. |
| `glows` | an object, each name with a list, each text | The glow maps of what is written in a lettering of the strip's, for a mod's style whose HUD brings its own glow, by the lettering: each figure's, from nought, or its one word's. AUTO has none of its own: its light is in the reserves' sign's. |
| `map_border` | a [PlacedPictureData](#placedpicturedata) | The edges of the map the strip draws, its top and its right, and where they lie. |
| `edge` | text | The colour of the dark edge drawn about what has no picture of its own: a bar, a dot, the map. |
| `countdown` | a [HudCountdownData](#hudcountdowndata) | What an escape's countdown takes up, for a mod's style of the HUD. |
| `names` | a [HudNamesData](#hudnamesdata) | The names the FLOATING style shows of the areas, the stations and the bosses Samus comes to. |
| `save_map` | a [HudSaveMapData](#hudsavemapdata) | How the map of where a saved game was saved is laid out as a page in the style of the HUD, for a mod's style that draws pages. |

## HudTimerData

The HUD's timer.

| Value | Written as | What it is |
| --- | --- | --- |
| `figures` | text | The lettering of its figures. |
| `label` | text | The picture of its label. |
| `label_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over its label, placed from its corner. |
| `label_at` | a [Point](shared.md#point) | Where its label lies. |
| `minutes_at` | a [Point](shared.md#point) | Where its minutes lie. |
| `seconds_at` | a [Point](shared.md#point) | Where its seconds lie. |
| `hundredths_at` | a [Point](shared.md#point) | Where its hundredths lie. |

## HudValues

What the data file of a hud gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `area_folder` | text | The folder, within the assets tree, of the files of the areas' maps: one a file, named for its area. |
| `template` | text | Its template picture. |
| `tank_full` | text | The picture of a full energy tank. |
| `tank_empty` | text | The picture of an empty energy tank. |
| `tank_places` | a list, each a [Point](shared.md#point) | The places of the energy tanks. |
| `energy_at` | a [Point](shared.md#point) | Where the energy lies. |
| `counters` | an object, each name with a [HudCounterData](#hudcounterdata) | The counters of each amount, by the amount. |
| `max_counters` | an object, each name with a [HudCounterData](#hudcounterdata) | The counters of the most of each amount, by the amount. |
| `icons` | an object, each name with a [HudIconData](#hudicondata) | Its icons, by what each selects. |
| `auto_reserve` | a [HudReserveData](#hudreservedata) | Its mark of the reserve tanks' auto refill. |
| `minimap_at` | a [Point](shared.md#point) | Where the minimap lies. |
| `minimap_backing` | text | The picture behind the minimap. |
| `timer` | a [HudTimerData](#hudtimerdata) | Its timer. |

## IntroData

The opening: its narration, its flashbacks and the flight to Ceres.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `first_card` | text | Its first card. |
| `final_line` | text | The narration's last line. |
| `portrait` | text | The portrait the narration is over. |
| `font` | text | The narration's font. |
| `typing_sound` | text | The sound of a letter typed. |
| `pages` | a list, each a [IntroPageData](#intropagedata) | The narration's pages. |
| `subtitled_languages` | a list, each text; may be left out | The languages the narration is subtitled in. |
| `glow_fonts` | a list, each text | The fonts of a letter's glow, step by step. |
| `glow_step_updates` | a whole number | How many updates each step of a glow takes. |
| `flashback_ramp` | a list, each text | The colours a flashback is seen through, from the darkest. |
| `mother_brain_demo` | text | The flashback of the fight with Mother Brain. |
| `discovery_run_demo` | text | The flashback of the run to the egg. |
| `discovery_look_demo` | text | The flashback of the look at the egg. |
| `delivery_picture` | text | The baby's delivery. |
| `examination_picture` | text | The baby's examination. |
| `flight_backdrop` | text | The colour behind the flight. |
| `front_floor` | text | The gunship from the front. |
| `rear_floor` | text | The gunship from the rear. |
| `rear_view` | a list, each a [RearViewData](#rearviewdata) | What is seen out of the rear, from the nearest to the farthest. |
| `space_beyond` | text | The space beyond it all. |
| `engine_flicker` | a [ColourStepsData](shared.md#colourstepsdata) | The flicker of the gunship's engines. |
| `navigation_lights` | a [ColourStepsData](shared.md#colourstepsdata) | The station's navigation lights. |
| `caption` | text | The name of the flight's caption in the game's text. |
| `caption_font` | text | The caption's font. |
| `caption_second_picture` | text | The caption's second line. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |
| `first_card_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over the first card, placed from its corner. |
| `caption_second_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over the caption's second wording, placed from its corner. |

## IntroPageData

A page of the opening's narration.

| Value | Written as | What it is |
| --- | --- | --- |
| `text` | text | The name of its words in the game's text. |
| `scene` | text; may be left out | The scene it leads to; none for the last page. |
| `awaits_second_press` | true or false; may be left out | Whether, subtitled, it waits for a second press. |

## IntroStagingData

How the opening is staged: how long its fades, its holds and its crossfades last, and how its pages are typed and skipped.

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_updates` | a whole number | How many updates a fade of the whole screen takes. |
| `fade_levels` | a whole number | How many steps a fade of the whole screen goes in. |
| `scene_music_wait` | a whole number | How many turns of the music's queue a scene's piece of music waits once at its front. |
| `first_line_updates` | a whole number | How long the card is held before its first piece of music. |
| `captivity_updates` | a whole number | How long the card is held before its second piece of music. |
| `peace_updates` | a whole number | How long the card is held after its second piece of music has come. |
| `crossfade_updates` | a whole number | How long a crossfade lasts. |
| `crossfade_levels` | a whole number | How many steps a crossfade goes in. |
| `crossfade_step_updates` | a whole number | How many updates each step of a crossfade lasts. |
| `letter_updates` | a whole number | How many updates pass between one letter and the next. |
| `final_page_updates` | a whole number | How long the last page is held. |
| `second_press_hold_updates` | a whole number | How long the page must wait, once the second press has come, before it may be turned. |
| `skip_held_updates` | a whole number | How many updates in a row shoot or start is held to skip the opening. |
| `caption_letter_updates` | a whole number | How many updates each letter of the caption of the flight to Ceres shows before the next. |
| `caption_second_updates` | a whole number | How many updates the caption's second wording shows before the hold. |
| `caption_hold_updates` | a whole number | How many updates the whole caption is then held. |
| `flash_levels` | a whole number | How many steps the white flash into the view from behind the gunship goes in, one an update. |
| `flight_centre` | a [PlaceData](shared.md#placedata) | The point of the gunship's picture that stays put as it turns. |
| `drift_loop_width` | a whole number | How wide the loop is that what drifts round one drifts round, in pixels. |
| `discovery_stop_x` | a whole number | How near the egg Samus runs before she stops to look, in pixels across the room. |

## LastWordsData

Samus's last words: the share of items found, her sign-off, the figures and the subtitle.

| Value | Written as | What it is |
| --- | --- | --- |
| `ending_item_percentage` | a [LastWordsLineData](#lastwordslinedata) | The share of items found. |
| `ending_final_message` | a [LastWordsLineData](#lastwordslinedata) | Her sign-off. |
| `percentage` | a [PlacedFontData](#placedfontdata) | The figures of the share. |
| `japanese_subtitle` | a [EndingSubtitleData](#endingsubtitledata) | The Japanese subtitle. |

## LastWordsLineData

A line of Samus's last words: its font and how far down it lies.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Its font. |
| `y` | a whole number | How far down it lies. |

## ListedOptionsLookData

Where the options menu's pages as lists stand what they draw besides their rows, in pixels of the standard screen.

| Value | Written as | What it is |
| --- | --- | --- |
| `subheading_y` | a whole number | Where the line under a heading stands down, between the heading and the rows. |
| `notice_step` | a whole number | How far apart the lines of a page's words above its rows stand. |
| `glyphs_down` | a whole number | How far under a row's slot its glyphs stand. |
| `glyph_gap` | a whole number | How far apart a row's glyphs stand. |
| `value_x` | a whole number | Where the settings of a page's rows stand across, where the page gives no place of its own. |

## MapHighlightData

How a map's highlight moves through its looks.

| Value | Written as | What it is |
| --- | --- | --- |
| `first_updates` | a whole number | How long its first look lasts at the start. |
| `updates` | a list, each a whole number | How long each look lasts. |

## MenuLetteringData

One lettering of the game's own menus: a font's file, the size it is drawn at, and its shadow.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | The font's file, a path within the assets tree. |
| `size` | a whole number | The size it is drawn at, at which a pixel of its letters is a pixel of the game's. |
| `shadow` | text | The colour of its shadow, written as a picture's colour is, "#" and six figures. |
| `shadow_across` | a whole number | How far right of the letters their shadow lies, in pixels. |
| `shadow_down` | a whole number | How far below them it lies. |

## MenuLetteringsData

The two letterings the game's own menus write their words in, and the font both fall back on.

| Value | Written as | What it is |
| --- | --- | --- |
| `flags` | text | The font file of the flags beside the languages' names, a path within the assets tree: both letterings, and the modern menus', fall back on it for the characters they lack. |
| `large` | a [MenuLetteringData](#menuletteringdata) | The large lettering, of a page's main entries. |
| `small` | a [MenuLetteringData](#menuletteringdata) | The small lettering, of an entry's sub-items. |

## MenuRowsData

Where the menus' pages of rows that are the game's own lay what they draw: the saved games' rows of IMPORT's page, the pieces the pause screen's options page is drawn with, that page's own layout, and where the options menu's pages stand what is theirs, as lists and whatever draws them.

| Value | Written as | What it is |
| --- | --- | --- |
| `saved_games` | a [SavedGameRowsData](#savedgamerowsdata) | The saved games' rows of IMPORT's page. |
| `pieces` | a [OptionsPiecesData](#optionspiecesdata) | The pieces the pause screen's options page and the pages under MODS are drawn with. |
| `options` | a [PauseOptionsLookData](#pauseoptionslookdata) | The options menu's pages as a page of the pause screen. |
| `options_menu` | a [OptionsMenuPagesData](#optionsmenupagesdata) | Where the options menu's pages stand their settings and the Filter page its names and search, whatever draws them, and the ending's time's steps. |
| `file_select` | a [FileSelectMarksData](#fileselectmarksdata) | What the choice of saved game, in the cartridge's look, shows that the cartridge's has not. |
| `listed_options` | a [ListedOptionsLookData](#listedoptionslookdata) | The options menu's pages as lists, in the look of the game's own menus. |

## MessageBoxStyleData

How message boxes look and pause play.

| Value | Written as | What it is |
| --- | --- | --- |
| `notices` | an object, each name with a [NoticeData](#noticedata) | The messages it shows whose box and layout are given, by the name of each form: a message by its name, a question by its name and the answer chosen ("save_confirmation_yes"). |
| `centre_y` | a whole number | The height of its middle. |
| `full_radius` | a whole number | The radius of its window open. |
| `radius_step` | a whole number | The step of its window's opening. |
| `before_opening` | a list, each a [MessagePauseUpdateData](#messagepauseupdatedata) | The updates of the pause before it opens. |
| `after_closing` | a list, each a [MessagePauseUpdateData](#messagepauseupdatedata) | The updates of the pause after it closes. |
| `silences_sounds` | true or false | Whether it silences the sounds. |
| `fanfare_silences_sounds` | true or false | Whether a message that comes with a fanfare silences the sounds, whether or not others do. |
| `waiting_turns_only_while_held` | true or false | Whether a message waiting to be put away gives the music and the sounds their turns only on an update on which something is held. |
| `first_read_updates` | a whole number | How many updates pass before the first read of the controls. |
| `updates_between_reads` | a whole number | How many updates pass between reads of the controls. |
| `move_actions` | a list, each text | The actions that move its cursor. |
| `move_sound` | text | The sound of its cursor moving. |
| `written` | a [MessageLetteringData](#messageletteringdata) | How its words are lettered. |

## MessageLetteringData

How a message box's words are lettered.

| Value | Written as | What it is |
| --- | --- | --- |
| `title_font` | text | The font of its title. |
| `text_font` | text | The font of its words. |
| `box` | text | The cell of its box. |
| `width` | a whole number | Its width. |
| `margin` | a whole number | Its margin. |
| `glyphs` | an object, each name with text | The picture of each control, by the control. |
| `icons` | an object, each name with text | The icon of each message, by the message. |

## MessagePauseUpdateData

One update of the pause around a message box.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | true or false | Whether the music plays in it. |
| `sound_turns` | a whole number | How many turns the sounds are given in it. |
| `opens_room` | true or false | Whether the room is open in it. |

## ModernCornerData

How the modern title's prompt and its copyright are written over the lab.

| Value | Written as | What it is |
| --- | --- | --- |
| `prompt_size` | a whole number | The size of the prompt's words. |
| `prompt_letter_size` | a whole number | The size of the letter of the button that begins, in its ring. |
| `prompt_ring` | a number | How large that ring is. |
| `prompt_gap` | a number | The room between the prompt's words and the ring. |
| `copyright_size` | a whole number | The size of the copyright's words. |
| `shade` | text | The colour of one layer of the shade behind words over the lab, before how much of it shows. |
| `shade_shown` | a number | How much of one layer of the shade shows, 1 being all of it: laid over itself half a unit at a time, it is darkest at the letters and has no edge. |
| `shade_reach` | a whole number | How many units past the words the shade reaches. |

## ModernLetteringData

One lettering of the modern menus: a font's file and how heavy it is drawn.

| Value | Written as | What it is |
| --- | --- | --- |
| `file` | text | The font's file, in the assets' fonts folder. |
| `weight` | a whole number | How heavy it is drawn, as the font's own weights are numbered. |

## ModernLiveRoomData

How a scene of the game played within a page of the modern menus comes and stays, in updates, and how its words of a failure stand.

| Value | Written as | What it is |
| --- | --- | --- |
| `rests` | a whole number | The updates the cursor rests before the scene is begun. |
| `rests_behind` | a whole number | How long the cursor rests first where the scene is played behind a page, where it may be only passing. |
| `shows` | a whole number | The updates the scene takes to show or go. |
| `kept` | a whole number | The updates the scene is kept unseen before it is let go. |
| `message_stays` | a whole number | The updates a message of it is up for before it is put away. |
| `filter_rests` | a whole number | For how many updates a filter is asked for before it is made: one passed on the way down a list is not. |
| `told_size` | a whole number | The size of the words that tell of a failure. |
| `told_inset` | a whole number | How far those words stand in from the frame's edge. |

## ModernMapAreaData

An area on the modern menus' map.

| Value | Written as | What it is |
| --- | --- | --- |
| `area` | text | The area's name in the game's files. |
| `paint` | text | The colours, by their name, of a saved game's mark that is in it. |
| `light` | a number | How light it is while another is lit, those deeper down the darker. |
| `cells` | a list, each a [ModernMapCellData](#modernmapcelldata) | Its cells. |

## ModernMapCellData

A cell of an area on the modern menus' map, in the pixels of the cartridge's picture of it.

| Value | Written as | What it is |
| --- | --- | --- |
| `paint` | text | Its colours, by their name. |
| `x` | a whole number | The middle of its top, across. |
| `y` | a whole number | The middle of its top, down. |
| `deep` | a whole number | How far down its sides go. |

## ModernMapData

The modern menus' map of Zebes' areas: its cells, in the pixels of the cartridge's picture of it, and their colours.

| Value | Written as | What it is |
| --- | --- | --- |
| `box` | a [EdgesData](shared.md#edgesdata) | The part of the cartridge's picture the areas fill, in its pixels. |
| `paints` | an object, each name with a [ModernMapPaintData](#modernmappaintdata) | The colours a cell is painted in, by a name the cells and the areas say them by. |
| `unlit_mark` | text | The colours, by their name, of a saved game's mark that is not lit. |
| `nowhere_mark` | text | The colours, by their name, of the mark of a saved game that is in no area. |
| `spread` | a number | How much of an area's lighting goes by before the last of its cells begins, 1 being all of it. |
| `areas` | a list, each a [ModernMapAreaData](#modernmapareadata) | The areas, in the order their cells are drawn in where two stand as far forward. |

## ModernMapPaintData

The colours of a cell of the modern menus' map, each written as a picture's colour is, "#" and six figures.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | text | Its top. |
| `left` | text | Its left side. |
| `front` | text | Its front. |
| `right` | text | Its right side. |
| `unlit` | a number | How many times its area's light a cell of these colours has while it is not lit. |

## ModernMenuData

What the modern menus draw that is theirs alone: their colours and lettering, the map of Zebes' areas beside the saved games, and Zebes as each menu looks at it.

| Value | Written as | What it is |
| --- | --- | --- |
| `theme` | a [ModernThemeData](#modernthemedata) | Every colour and lettering they draw with. |
| `map` | a [ModernMapData](#modernmapdata) | The areas of Zebes as the cartridge's own map of them stands, cell for cell and in its colours. |
| `scene` | a [ModernSceneData](#modernscenedata) | How Zebes is looked at behind the menus. |
| `screen` | a [ModernScreenData](#modernscreendata) | How a screen of theirs comes and goes, and how its sheet over a paused game stands. |
| `saved_games` | a [ModernSavedGamesData](#modernsavedgamesdata) | How long the choice of saved game shows a press and keeps a saved game cleared. |
| `new_game` | a [ModernNewGameData](#modernnewgamedata) | What a new game's page says of the mods it would begin with. |
| `live_room` | a [ModernLiveRoomData](#modernliveroomdata) | How a scene of the game played within a page comes, stays and tells of a failure. |
| `corner` | a [ModernCornerData](#moderncornerdata) | How the title's prompt and its copyright are written over the lab. |
| `mods` | a [ModernModsData](#modernmodsdata) | How long the mods' pages wait before a mod offered is shown. |
| `turn` | a [ModernTurnData](#modernturndata) | How a page turns from one tab to another. |
| `touch_button` | a [ModernTouchButtonData](#moderntouchbuttondata) | A button laid over the touch controls. |

## ModernModsData

How long the modern pages of the mods wait before a mod offered is shown.

| Value | Written as | What it is |
| --- | --- | --- |
| `rests_to_bring` | a whole number | The updates the cursor rests on a mod offered before its clip is brought, so that going down the list brings none. |

## ModernNewGameData

What a new game's page says of the mods the game would begin with.

| Value | Written as | What it is |
| --- | --- | --- |
| `mods_named` | a whole number | How many of the mods the game would begin with are named; one more is named rather than counted. |

## ModernSavedGamesData

How long the modern choice of saved game shows a press and keeps a saved game cleared, in updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `press_shown` | a whole number | How many updates the bar is pressed for before what was chosen is gone to. |
| `undo_stays` | a whole number | The updates a saved game cleared can be brought back for: eight seconds, long enough to read what was done and answer. |

## ModernSceneData

How Zebes is looked at behind the modern menus.

| Value | Written as | What it is |
| --- | --- | --- |
| `views` | a list, each a [ModernSceneViewData](#modernsceneviewdata) | How it is seen from each menu along the top, then where a question is asked, as leaving is chosen, and as the game is left: the saved games stand by their map with it out of sight past the display's right side, and the settings and mods beside it, the mods, of which there is more to read, on its night. |
| `low` | a [ModernSceneViewData](#modernsceneviewdata) | What it is seen as from a menu on a narrow display. |
| `low_night` | a number | How far down the display its night begins on a narrow display. |
| `dusk` | a [ModernSceneViewData](#modernsceneviewdata) | What it is seen as where a question comes up over no menu, its sun then going down behind it. |
| `near_down` | a number | How far down it stands come near, as a saved game is gone into, in ninetieths of the display's height. |
| `near_large` | a number | How large it is come near, its clouds filling the display, in ninetieths of the display's height. |

## ModernSceneViewData

One way Zebes is looked at behind the modern menus.

| Value | Written as | What it is |
| --- | --- | --- |
| `place` | a list, each a number | Where it stands, in from the right edge and down, and how large, each in ninetieths of the display's height. |
| `sun` | a list, each a number | Where its sun is: across, down and toward the player. |
| `lean` | a number | How far it leans. |

## ModernScreenData

How a screen of the modern menus comes and goes, in updates, and how its sheet over a paused game stands.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates a page takes to come up and to go. |
| `end_updates` | a whole number | How many updates it takes to go dark as the game is left. |
| `land_updates` | a whole number | How many updates it takes to go into a saved game, Zebes coming near. |
| `drop_updates` | a whole number | How many updates a sheet takes to drop from the display's top edge. |
| `rise_updates` | a whole number | How many updates a sheet takes to go back up. |
| `sheet_side` | a number | How far a sheet stands in from the display's sides, in pixels: no further than the pause screen's own frame does. |
| `sheet_foot` | a number | How far a sheet stands in from the display's foot, in pixels: no further than the pause screen's own buttons do. |

## ModernThemeData

Every colour and lettering the modern menus draw with, each colour written as a picture's colour is, "#" and six figures.

| Value | Written as | What it is |
| --- | --- | --- |
| `capitals` | a number | The capitals' height, as a share of the lettering's size. |
| `light` | a [ModernLetteringData](#modernletteringdata) | The light lettering. |
| `regular` | a [ModernLetteringData](#modernletteringdata) | The lettering most words are in. |
| `strong` | a [ModernLetteringData](#modernletteringdata) | The strong lettering. |
| `ink` | text | The colour of the words. |
| `muted` | text | The colour of words said more quietly. |
| `dim` | text | The colour of the quietest words. |
| `track` | text | The colour of a slider's track, before how much of it shows. |
| `track_shown` | a number | How much of a slider's track shows, 1 being all of it. |
| `accent` | text | The colour of what is marked: the cursor's bar, and how far a slider is filled. |
| `key` | text | A button's letter, on its ring; and the words the cursor's bar stands under. |
| `warning` | text | A warning's colour, over the look's ground. |
| `edge` | text | The edge of a sheet over a paused game, against the game. |

## ModernTouchButtonData

A button of the modern menus laid over the touch controls.

| Value | Written as | What it is |
| --- | --- | --- |
| `tall` | a whole number | How tall it is. |
| `letters` | a whole number | The size its words are written at. |

## ModernTurnData

How a modern page turns from one tab to another: how long it takes, in updates, and how far its rows move.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates after a turn began the rows turned to are there. |
| `go_updates` | a whole number | How many updates the rows of a tab turned from take to go. |
| `come_after` | a whole number | How many updates after a turn began the rows of the tab turned to begin to come. |
| `go_far` | a number | How far the rows turned from move as they go. |
| `come_far` | a number | How far the rows turned to come from. |

## NewGameData

Where a new game begins, once its difficulty is chosen.

| Value | Written as | What it is |
| --- | --- | --- |
| `opening` | true or false | Whether the opening is played first, as on the cartridge. |
| `room` | text | The room it begins in, by its file's path, as `rooms/ceres/ceres_elevator.room`. |
| `entry_point` | text | The way into that room she begins at, by its name there. |
| `saved_first` | true or false | Whether it is saved there before anything of it is played and the map of where it was saved is shown, from which it is taken up as any game saved there is. The entry point is then one the save map marks. The cartridge's is not: it is saved as she arrives. |

## NoticeData

A message the box shows as it is laid out here: its box, and the words the game writes over it, each line at its own place, in a lettering of the game's.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The box, without its words. |
| `words` | text | The words, by name: a line of them for each line of the box. |
| `lettering` | text | The lettering the words are written in, a font's data file. |
| `lines` | a list, each a [PlaceData](shared.md#placedata) | Where each line of the words begins in the box, in pixels. |
| `answers` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | For a question, its answers, each in the lettering it shows in with this answer chosen. |

## OpeningData

The opening a map shows through.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from the frame's corner. |
| `y` | a whole number | How far down it lies from the frame's corner. |
| `width` | a whole number | Its width. |
| `height` | a whole number | Its height. |

## OptionToggleData

A special setting's toggle, as it shows on and off.

| Value | Written as | What it is |
| --- | --- | --- |
| `on` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words with it on, the choice set lit. |
| `off` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words with it off, the choice set lit. |

## OptionsLabelData

How a label of the options page looks.

| Value | Written as | What it is |
| --- | --- | --- |
| `bullet` | text | Its bullet. |
| `letters` | text | The colour of its letters. |
| `field` | text | The colour of its field. |

## OptionsLabelsData

How the options page's labels look, lit and dim.

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | a [OptionsLabelData](#optionslabeldata) | A label lit. |
| `dim` | a [OptionsLabelData](#optionslabeldata) | A label dim. |

## OptionsMenuData

The options menus: their backdrop, pages, headings, places and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind them. |
| `background` | text | Their background. |
| `background_stars_width` | a whole number | The width of the stars the background repeats beyond the screen. |
| `headings` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The heading of each page, by the page. |
| `heading_frame` | text | The frame of a heading of words. |
| `primary` | a [WordedPictureData](#wordedpicturedata) | The first page. |
| `special` | an object, each name with a [WordedPictureData](#wordedpicturedata) | The special settings' page in each language, by the language. |
| `controller` | an object, each name with a [WordedPictureData](#wordedpicturedata) | The controller's page in each language, by the language. |
| `button_rows` | a list, each a [PlaceData](shared.md#placedata) | Where the cursor rests on each row of the controller's page. |
| `button_names` | a list, each a [PlaceData](shared.md#placedata) | Where each button's name lies on the controller's page. |
| `buttons_scroll` | a whole number | How far the controller's page scrolls. |
| `buttons_scroll_step` | a whole number | How far it scrolls each update. |
| `languages` | an object, each name with a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the first page's rows of languages as each language set shows them, the one set lit, by the language. |
| `toggles` | an object, each name with an object, each name with a [OptionToggleData](#optiontoggledata) | Each special setting's toggle, by the setting, by the language. |
| `special_rows` | a list, each text | The special settings, in their rows' order. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where the cursor rests on each choice, by name. |
| `move_sound` | text | The cursor moving. |
| `select_sound` | text | A choice selected. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## OptionsMenuPagesData

Where the options menu's pages stand what is theirs, whatever draws them, in pixels of the standard screen; and the steps of the ending's time on its debug page.

| Value | Written as | What it is |
| --- | --- | --- |
| `mapping_value_x` | a whole number | Where a list of the Mapping page's rows stands its buttons across, clear of its longest row. |
| `wide_value_x` | a whole number | Where a list of a page with long names and short settings stands its settings across, clear of its longest row. |
| `controls_value_x` | a whole number | Where the Controls page's list stands its settings across: clear of BACKGROUND INPUT, which ends where the other pages' settings begin, with its longest setting, CLASSIC, ending at the screen's edge. |
| `touch_mapping_value_x` | a whole number | Where the Touch Mapping page's list stands its actions across: clear of SELECT, the longest of them, SELECT SUPER, ending within the screen. |
| `filter_name_x` | a whole number | Where the Filter page's rows stand their names across, nearer the screen's left than other pages' for the presets' long names. |
| `search_above_foot` | a whole number | How far above the screen's foot the Filter page's search is typed. |
| `search_height` | a whole number | How tall the strip the search is typed in is. |
| `ending_step` | a whole number | How many minutes one step of the ending's time is. |
| `ending_most` | a whole number | The most the ending's time can be set to, in minutes. |

## OptionsPageData

The pictures and colours the pause screen's options page is cut into.

| Value | Written as | What it is |
| --- | --- | --- |
| `frame` | text | Its frame. |
| `title` | text | Its title. |
| `letters` | text | The colour of its letters. |
| `box` | text | A box of options. |
| `heading` | text | A heading of a box. |
| `label` | a [OptionsLabelsData](#optionslabelsdata) | How its labels look. |
| `knob` | text | A slider's knob. |
| `selector` | text | The selector. |

## OptionsPiecesData

What the pieces the pause screen's options page is drawn with have that is not the pause screen's own: their colours, each written as a picture's colour is, "#" and six figures; the marks of rows hidden; and where a page's heading stands.

| Value | Written as | What it is |
| --- | --- | --- |
| `on` | text | An ON's green. |
| `band` | text | The band behind the row chosen. |
| `group_words` | text | A group's heading, the box's own lilac. |
| `group_line` | text | The line after a group's heading. |
| `rule` | text | The rule under a page's rows, a grey darker than its words. |
| `scroll_up` | a list, each text | The mark saying rows are hidden above, as rows of pixels, 1 its colour. |
| `scroll_down` | a list, each text | The mark saying rows are hidden below, as rows of pixels, 1 its colour. |
| `heading_y` | a whole number | Where a page's heading in the large lettering stands down. |
| `heading_rule_y` | a whole number | Where the short rule under a page's heading stands down. |
| `heading_rule_width` | a whole number | How wide that rule is. |

## PauseButtonData

A button of the pause screen's bar.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | text | Its picture lit. |
| `lit_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it lit, placed from its corner. |
| `dim` | text | Its picture dim. |

## PauseData

The pause screen: its backdrops, its bar, its pages, its fades and its sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `backdrops` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The backdrop of each area, by the area. |
| `frame` | a list, each a [PlacedPictureData](#placedpicturedata) | The pictures of its bar. |
| `buttons` | an object, each name with a [PauseButtonData](#pausebuttondata) | The buttons of its bar, by name. |
| `options_page` | a [OptionsPageData](#optionspagedata) | Its options page. |
| `fade` | a [PauseFadeData](#pausefadedata) | How it fades. |
| `held_repeat_delay` | a whole number | How many updates a held button waits before it repeats. |
| `map` | a [PauseMapData](#pausemapdata) | Its map. |
| `area_folder` | text | The folder of the areas' maps. |
| `switched_areas` | a list, each text | The areas the map page switches between, in turn. |
| `sounds` | a [PauseSoundsData](#pausesoundsdata) | Its sounds. |
| `equipment` | a [PauseEquipmentData](#pauseequipmentdata) | Its equipment page. |

## PauseEquipmentData

The pause screen's equipment page.

| Value | Written as | What it is |
| --- | --- | --- |
| `base` | a [PlacedPictureData](#placedpicturedata) | Its base. |
| `hyper` | a [PlacedPictureData](#placedpicturedata) | The hyper beam, in the place of the beams. |
| `hyper_side` | text | The side of the page the beams the hyper beam closes lie on. |
| `beams_right_enters` | text | The equipment the selector enters on moving right from the beams. |
| `apart` | a list, each a list, each text | The groups of equipment that are not on together: one of a group switched on from the column its control lies in switches the others of the group off. The cartridge keeps the spazer and the plasma beam apart. |
| `controls` | an object, each name with a [EquipmentControlData](#equipmentcontroldata) | Its controls, each by the equipment it switches, in the order the selector moves along those of a column. |
| `selector` | a [EquipmentSelectorData](#equipmentselectordata) | Its selector. |
| `wireframes` | an object, each name with a [PlacedPictureData](#placedpicturedata) | Samus's wireframe for each set of what she wears, by its name. |
| `reserve` | a [ReserveData](#reservedata) | How it shows her reserves. |
| `panels` | an object, each name with a [PlacedPictureData](#placedpicturedata) | What is laid on the page beside what the cartridge's shows, each by a name of its own, so that mods add theirs beside one another: a picture, if it has one, and words, which may write [the figures](names.md#figures) of the game so far. The cartridge's page has none. |

## PauseFadeData

How the pause screen fades.

| Value | Written as | What it is |
| --- | --- | --- |
| `levels` | a whole number | How many levels of darkness it fades through. |
| `wait` | a whole number | How many updates each level lasts. |
| `page_out_wait` | a whole number | How many updates each level lasts as a page fades out. |

## PauseMapData

The pause screen's map: how it scrolls, its highlight and arrows, and the sign of where Samus is.

It has all a [ScrollingMapData](#scrollingmapdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `highlight` | a [MapHighlightData](#maphighlightdata) | How its arrows' highlight moves. |
| `arrows` | an object, each name with a [PlacedPicturesData](#placedpicturesdata) | Its arrow of each way, by the way: where its corner lies as it points that way, and its pictures, which point up and are turned that way. |
| `indicator` | a [TimelineData](shared.md#timelinedata) | The sign of where Samus is. |

## PauseMosaicData

The blocks the pause screen opens out of and closes into.

| Value | Written as | What it is |
| --- | --- | --- |
| `largest_block` | a whole number | How many of the game's pixels the blocks are at their largest, as the screen is darkest. |
| `blocks_darkness` | a number | How much of the screen the darkness takes away at its darkest where it opens out of blocks, none to all (1): it never goes black. |

## PauseObjectivesData

Where the pause screen's page of a randomizer game's objectives lays what it lists, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `name_gap` | a [Box](shared.md#box) | Where the gap of the frame's name lies on the screen, which the page writes its own name in over the area's. |
| `x` | a whole number | How far across the objectives' lines begin. |
| `step` | a whole number | How far each line lies below the one before. |

## PauseOptionsLookData

How the options menu's pages are laid out as a page of the pause screen, in pixels but where it says otherwise.

| Value | Written as | What it is |
| --- | --- | --- |
| `frame_cells` | a whole number | How tall the frame is, in cells, from the screen's top: its last row lies under the bar. |
| `gap` | a whole number | The room between the frame's inside and the tabs and box. |
| `edge` | a whole number | A box's edge, as its picture draws it, to where its black begins. |
| `inside` | a whole number | The room inside a box's edge to the rows. |
| `tab_join` | a whole number | How far down a tab the box's top lies. |
| `tab_gap` | a whole number | The room between tabs. |
| `tab_words` | a whole number | How far down a tab its name is written. |
| `pitch` | a whole number | How far apart rows lie. |
| `group_room` | a whole number | The room a group's heading has above it, but at the top of a column. |
| `about_pitch` | a whole number | How far apart the lines about the row chosen lie, closer than rows. |
| `about_room` | a whole number | How far under their rule the first of the lines about the row chosen stands. |
| `notice_inset` | a whole number | The room around a page's notice within its band. |
| `gutter` | a whole number | The room between the two columns of rows. |
| `name_indent` | a whole number | Where a row's name starts within its band. |
| `foot_room` | a whole number | With no bar, the room between the frame's foot and the corner's words. |
| `setting_room` | a whole number | The least room between a row's name and its setting. |
| `slider_length` | a whole number | How long a slider is. |
| `choice_back` | a list, each text | The arrow before a choice chosen, as rows of pixels, 1 its colour. |
| `choice_next` | a list, each text | The arrow after a choice chosen, as rows of pixels, 1 its colour. |
| `lock` | a list, each text | The lock before why a row is held, as rows of pixels, 1 its colour. |
| `bob_updates` | a whole number | How many updates each bob of the scroll marks holds. |
| `choice_room` | a whole number | The room between a chosen choice's words and its arrows. |

## PauseScreenData

What the pause screen lays out that is the game's own and not the cartridge's (pause data): the plate of the options' button, the quicker fade, the shoulder buttons pressed, the slide of a page turned, the map page as wide as the display, the page of a randomizer game's objectives, and the blocks the screen opens out of.

| Value | Written as | What it is |
| --- | --- | --- |
| `options_button_words` | a [PlaceData](shared.md#placedata) | Where CONFIG's word begins on its plate. |
| `options_button_margins` | a [EdgesData](shared.md#edgesdata) | How much of each edge of the options' button's plate is kept as it is where the plate is drawn wider than its picture. |
| `quick_fade_step` | a whole number | How many levels a step of the quicker fade goes, so that each way takes about eight updates. |
| `pressed_lit` | text | The colour a shoulder button's body lights to as it is pressed, written as a picture's colour is, "#" and six figures: the orange of the bar's lit page names. |
| `pressed_lit_edge` | text | The colour its lower edge lights to, written so: the dark orange of the bar's lit page names. |
| `pressed_body` | text | The colour the bar's picture draws a shoulder button's body in, written so: what lights to pressed lit as the button is pressed. |
| `pressed_edge` | text | The colour the bar's picture draws the part of the button's lower edge that lights in, written so: the well's grey, which lights to pressed lit edge there alone. |
| `pressed_left` | a [PressedShoulderData](#pressedshoulderdata) | The left shoulder button drawn pressed. |
| `pressed_right` | a [PressedShoulderData](#pressedshoulderdata) | The right shoulder button drawn pressed. |
| `slide_updates` | a whole number | How many updates a page takes to slide away and the next to slide in. |
| `wide_end` | a whole number | On the map page as wide as the display, how wide each end of the backdrop kept as it is is: past its edge, into the grid. |
| `objectives` | a [PauseObjectivesData](#pauseobjectivesdata) | The page that lists a randomizer game's objectives. |
| `mosaic` | a [PauseMosaicData](#pausemosaicdata) | The blocks the screen opens out of and closes into. |

## PauseSoundsData

The pause screen's sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `move` | text | The selector moving. |
| `scroll` | text | The map scrolling into an edge. |
| `switch` | text | A piece of equipment switched. |
| `mode` | text | The reserves' mode changed. |
| `page` | text | A page turned to. |
| `leave` | text | The screen left. |
| `highlight` | text | The highlight coming round. |
| `pour` | text | The reserves poured. |
| `pour_every` | a whole number | How much energy is poured between sounds of pouring. |

## PlacedFontData

Words of the ending: their font and where they lie.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Their font. |

## PlacedPictureData

A picture laid at a place.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it, each placed from its corner; none for most pictures. |

## PlacedPicturesData

Pictures laid at a place, one shown at a time.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | The pictures. |

## PressedShoulderData

A shoulder button of the pause screen's bar as it is drawn pressed: the part of the bar that sinks, and the part of its lower edge that lights, each in the screen's pixels as the pause's data places the bar.

| Value | Written as | What it is |
| --- | --- | --- |
| `button` | a [Box](shared.md#box) | The part of the bar that sinks: the button with its outline, and the row of its well above it, which comes down over where its top stood. |
| `edge` | a [Box](shared.md#box) | The part of the button's lower edge that lights, within button. |

## ReadoutBeamData

How the weapon readout shows her beam while she has an ability.

| Value | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability; empty for a beam with none of those before it. |
| `picture` | text | Its picture. |
| `lit_picture` | text | Its picture fully charged. |
| `colour` | text | The colour of its bar and its dot. |

## ReadoutColumnData

How large the weapon readout's column is and where its parts stand in it, in its pixels; how its count and its meter are laid out; and how long each thing the column plays out lasts, in updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `wide` | a whole number | How wide the column is: odd, as every part in it is, so each part centres on the same pixel. |
| `tall` | a whole number | How tall the column is, from the top of the item's picture to the dots' bottom. |
| `figure_pitch` | a whole number | How far the figures' pitch is: five pixels and a gap. |
| `most_shown` | a whole number | The most a count shows: three figures fill the column. |
| `section_holds` | a list, each a whole number | How much one of the meter's sections may hold, from the least, which is what an expansion holds: the first with which there are no more sections than the most is the one used. |
| `most_sections` | a whole number | The most sections the meter has. |
| `put_away_updates` | a whole number | How many updates a count that has just reached nought shows before the beam's readout does. |
| `picture_in` | a whole number | How far in from the column's left the item's picture stands, 11 by 10 within its edge. |
| `picture_tall` | a whole number | How tall the item's picture is within its edge. |
| `shake` | a list, each a whole number | How far right the column stands from its place on each update after its count reaches nought; still once they run out. |
| `charge_light` | a whole number | How many updates the light of a charge let go fades along the meter for. |
| `picture_lit` | a whole number | How many updates the picture is lit for as it is chosen. |
| `kick_updates` | a whole number | How many updates the count is kicked down for by a shot. |
| `pickup_flash` | a whole number | How many updates the meter's last section flashes for as she can carry more. |
| `empty_flash` | a whole number | How many updates the count flashes white to red for as it reaches nought. |
| `release_light` | a whole number | How many updates the sign of an endless thing is bright for after her beam is fired. |

## ReadoutEnergyData

Where her energy in the readout's figures lies at the top left of the HUD, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | How far from the HUD's left edge her tanks and figures begin. |
| `tanks_y` | a whole number | How far down her first row of tanks lies. |
| `more_tanks_y` | a whole number | How far down the row of tanks over the first lies. |
| `tanks_in_a_row` | a whole number | How many tanks a row holds. |
| `figures_y` | a whole number | How far down her figures lie. |
| `reserves_x` | a whole number | How far from the HUD's left edge her reserves' first square lies. |
| `reserves_y` | a whole number | How far down her reserves lie. |
| `square` | a whole number | How large a tank's or a reserve's square is. |
| `pitch` | a whole number | How far each next square lies from the one before. |

## ReadoutItemData

How the weapon readout shows a thing Samus can take in her hand.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its picture. |
| `lit_picture` | text | Its picture as it is taken in hand or used. |
| `colour` | text | The colour of its bar and its dot. |
| `meter` | a [ReadoutMeterData](#readoutmeterdata); may be left out | How its meter shows it in use, for one that needs no count; none where its meter shows nothing of its use. |

## ReadoutMeterData

How the weapon readout's meter shows a thing in use that needs no count: lit from one side or from its middle, over so many updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | text | Where the meter lights from: "left" or "middle". |
| `updates` | a whole number | How many updates of use it takes to light the whole meter. |

## RearViewData

A thing seen out of the gunship's rear on the flight to Ceres.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name, which is that of its timeline and its place. |
| `drift` | a [Pixels](shared.md#pixels) | How far it drifts each update. |
| `loops` | true or false | Whether it loops around as it drifts. |
| `lit` | true or false | Whether the navigation lights show on it. |

## ReserveArrowPulseData

The pulsing arrow of Samus's reserves.

It has all a [PlacedPicturesData](#placedpicturesdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `updates_each` | a whole number | How many updates each picture shows. |

## ReserveBarData

The bar of Samus's reserve tanks.

| Value | Written as | What it is |
| --- | --- | --- |
| `full` | text | A full tank. |
| `end_cap` | text | The cap after the last tank. |
| `fills` | a list, each text | A tank filled by each step. |
| `places` | a list, each a [PlaceData](shared.md#placedata) | The place of each tank. |
| `energy_per_step` | a whole number | The energy of a step of a tank. |
| `flicker_below_steps` | a whole number | The steps below which a part-filled tank flickers. |
| `flicker_updates` | a whole number | How many updates each flicker lasts. |

## ReserveData

How the equipment page shows Samus's reserves.

| Value | Written as | What it is |
| --- | --- | --- |
| `absent` | a [PlacedPictureData](#placedpicturedata) | Their place with none. |
| `arrow_none` | a [PlacedPictureData](#placedpicturedata) | Their arrow with none. |
| `tank` | a [PlacedPictureData](#placedpicturedata) | A tank. |
| `arrow` | a [PlacedPictureData](#placedpicturedata) | Their arrow dim. |
| `arrow_lit` | a [PlacedPictureData](#placedpicturedata) | Their arrow lit. |
| `arrow_pulse` | a [ReserveArrowPulseData](#reservearrowpulsedata) | Their arrow pulsing. |
| `pour_per_update` | a whole number | The energy poured each update. |
| `bar` | a [ReserveBarData](#reservebardata) | The bar of their tanks. |
| `auto` | a [PlacedPictureData](#placedpicturedata) | Their mode when they refill by themselves. |
| `manual` | a [PlacedPictureData](#placedpicturedata) | Their mode when they are poured. |
| `figures` | text | The lettering the figures of how much they hold are written in. |
| `figure_places` | a list, each a [PlaceData](shared.md#placedata) | Where each figure of how much they hold lies, the most significant first. |
| `mode_selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on the line of their mode. |
| `transfer_selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on the pouring line. |

## SaveMapAreaData

An area on the world's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind the planet while it is the area saved in. |
| `lit` | text | Its part of the planet lit, for the area saved in: a picture laid at the screen's corner, clear where the planet is another area's. |
| `dim` | text | Its part of the planet dim, while another area is the one saved in. |
| `glow` | text | The glow laid brightly over the planet while it is the area saved in. |
| `label` | a [SaveMapLabelData](#savemaplabeldata) | Its label. |
| `label_at` | a [PlaceData](shared.md#placedata) | Where the window onto its map opens from. |
| `reveal` | a [SaveMapRevealData](#savemaprevealdata) | How the window onto its map opens. |

## SaveMapData

The map a saved game shows before it starts: the world, then the area saved in.

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `entry` | a [SaveMapEntryData](#savemapentrydata) | How its first reveal opens. |
| `world` | a [SaveMapWorldData](#savemapworlddata) | The world's map. |
| `room` | a [SaveMapRoomData](#savemaproomdata) | The map of the area saved in. |
| `return` | a [SaveMapReturnData](#savemapreturndata) | How it closes back onto the world. |
| `load` | a [SaveMapLoadData](#savemaploaddata) | How the game is loaded from it. |
| `stations` | an object, each name with a [SaveStationData](#savestationdata) | The places the game is saved at, by their way in. |
| `sounds` | a [SaveMapSoundsData](#savemapsoundsdata) | Its sounds. |

## SaveMapEntryData

How the map's first reveal opens from the middle of the screen.

| Value | Written as | What it is |
| --- | --- | --- |
| `black_updates` | a whole number | How many updates the screen is black first. |
| `left` | a whole number | The left edge it opens from. |
| `right` | a whole number | The right edge it opens from. |
| `top` | a whole number | The top edge it opens from. |
| `speed` | a whole number | How far it opens each step. |

## SaveMapLabelData

An area's label on the world's map.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | text | Its picture lit, for the area saved in. |
| `lit_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it lit, placed from its corner. |
| `dim_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it dim, placed from its corner. |
| `dim` | text | Its picture dim. |

## SaveMapLoadData

How the saved game is loaded from the map.

| Value | Written as | What it is |
| --- | --- | --- |
| `prelude_updates` | a whole number | How many updates pass before the fade. |
| `black_updates` | a whole number | How many updates the screen is black after it. |

## SaveMapMarkerData

The sign of the station on the room's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `backing` | a [PlacedPictureData](#placedpicturedata) | What it is laid on. |
| `pulse` | a [TimelineData](shared.md#timelinedata) | Its pulse. |

## SaveMapReturnData

How the window closes back onto the world's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `setup_updates` | a whole number | How many updates pass before it closes. |
| `inset` | a whole number | How far inside the screen it begins to close. |
| `fewer_updates` | a whole number | How many updates fewer it closes for than it opened. |

## SaveMapRevealData

How the window onto an area's map opens from its label, its edges in 65536ths of a pixel.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it opens for. |
| `left` | a whole number | How far its left edge moves. |
| `right` | a whole number | How far its right edge moves. |
| `top` | a whole number | How far its top edge moves. |
| `bottom` | a whole number | How far its bottom edge moves. |

## SaveMapRoomData

The map of the area saved in.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `frames` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The frame of each area, by the area. |
| `map` | a [ScrollingMapData](#scrollingmapdata) | How it scrolls. |
| `area_folder` | text | The folder of the areas' maps. |
| `highlight` | a [MapHighlightData](#maphighlightdata) | How its arrows' highlight moves. |
| `arrows` | an object, each name with a [PlacedPicturesData](#placedpicturesdata) | Its arrow of each way, by the way: where its corner lies as it points that way, and its pictures, which point up and are turned that way. |
| `marker` | a [SaveMapMarkerData](#savemapmarkerdata) | The sign of the station. |

## SaveMapSoundsData

The save map's sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `confirm` | text | A choice confirmed. |
| `expand` | text | The window opening. |
| `return` | text | The window closing. |
| `scroll` | text | The map scrolling into an edge. |
| `highlight` | text | The highlight coming round. |

## SaveMapWorldData

The world's map, the areas on it and their labels.

| Value | Written as | What it is |
| --- | --- | --- |
| `title` | a [PlacedPictureData](#placedpicturedata) | Its title. |
| `order` | a list, each text | The areas, in the order their labels are laid. |
| `areas` | an object, each name with a [SaveMapAreaData](#savemapareadata) | Each area, by name. |

## SaveStationData

A place the game is saved at, and where on its area's map it lies, as the rooms' scenes lay the world.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `anchor` | a [PlaceData](shared.md#placedata) | The place its area's map is first laid about. |

## SavedGameRowsData

Where the saved games' rows of IMPORT's page stand, and what is in each, in pixels of the standard screen.

| Value | Written as | What it is |
| --- | --- | --- |
| `name_width` | a whole number | The room a row's name takes. |
| `row_rest` | a whole number | The rest of a row: the helmet, ENERGY over the tanks, and TIME over the time. |
| `energy_right` | a whole number | How far ENERGY stands past the name. |
| `time_right` | a whole number | How far TIME stands past ENERGY. |
| `rows_y` | a whole number | Where the first row stands down. |
| `row_step` | a whole number | How far apart the rows stand. |
| `rule_gap` | a whole number | How far above what is under the rows the rule over it stands. |
| `under_y` | a whole number | Where the line under that rule stands down. |
| `said_below` | a whole number | On a page that asks whether: how far below the saved game asked about the words under it stand. |
| `incoming_below` | a whole number | On a page that asks whether: how far below the saved game asked about the saved game put over it stands. |
| `rule_below_said` | a whole number | How far below the words the rule stands. |
| `rule_below_incoming` | a whole number | How far below the saved game put over the other the rule stands. |
| `answers_below_rule` | a whole number | How far below the rule YES stands. |
| `answer_step` | a whole number | How far NO stands below YES. |
| `cursor_left` | a whole number | How far left of a row's name the cursor stands. |
| `cursor_down` | a whole number | How far down from a row's name's top the cursor stands. |
| `helmet_middle` | a whole number | In a row: how far across and down from the name's room the helmet's middle stands. |
| `helmet_above` | a whole number | How far the helmet stands above the name's top, taken from how far down its middle is. |
| `tanks_below` | a whole number | How far below the name's top the tanks stand. |
| `time_below` | a whole number | How far below the name's top the time stands. |
| `hard_below` | a whole number | How far below the name's top HARD stands. |

## ScriptedScreenData

A screen of the menus that is a mod's code: a way to play, offered as a new game begins, in `modes/`, or a page of the mod's own, opened from its page among the mods, in `pages/`.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | What the player chooses it by, and its heading. |
| `description` | text; may be left out | What it is, said beneath the choices while the cursor is on it; none for one that does not say. |
| `code` | text | The file of code that plays it, by its path in the mod. |

## ScrollingMapData

How a map scrolls through the opening it shows through.

| Value | Written as | What it is |
| --- | --- | --- |
| `cell` | a whole number | The size of a cell of the map, in pixels. |
| `screen_width` | a whole number | The width of the screen. |
| `screen_height` | a whole number | The height of the screen. |
| `opening` | a [OpeningData](#openingdata) | The opening it shows through. |
| `centre_line` | a whole number | The height it is centred on. |
| `left_edge` | a whole number | How far left what shows of it may lie before it can no longer move left. |
| `right_edge` | a whole number | How far right what shows of it may lie before it can no longer move right. |
| `top_edge` | a whole number | How far up what shows of it may lie before it can no longer move up. |
| `bottom_edge` | a whole number | How far down what shows of it may lie before it can no longer move down. |
| `centre_column` | a whole number | The column it is centred on. |
| `row_middle_above_centre` | a whole number | How far above its centre the middle of its rows lies. |
| `here_leftmost` | a whole number | The leftmost place where the player is may show at. |
| `here_rightmost` | a whole number | The rightmost place where the player is may show at. |
| `here_top` | a whole number | The highest place where the player is may show at. |
| `lowest_map_top` | a whole number | The lowest its top may lie. |
| `unrevealed` | a [EdgesData](shared.md#edgesdata) | The bounds of a map with nothing to show, in cells. |
| `scroll_top_speed` | a whole number | Its top speed of scrolling. |
| `scroll_speed_every` | a whole number | How many updates pass between changes of its speed. |

## SecondWordingData

A warning's second wording: words, shown only in the languages that have one.

| Value | Written as | What it is |
| --- | --- | --- |
| `languages` | a list, each text | The languages it is shown in. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each placed on the screen. |
| `shown_after` | a whole number; may be left out | How many updates of the typing pass before it shows. |

## ShootingStarData

One of the shooting stars Samus waits among, once the credits are over.

| Value | Written as | What it is |
| --- | --- | --- |
| `across` | a whole number | How much speed it gains across every update, in 256ths of a pixel. |
| `down` | a whole number | How much speed it gains down every update, in 256ths of a pixel. |
| `period` | a whole number | How long each of its looks lasts as it brightens; zero for one that stays faint. |
| `delay` | a whole number | How long it waits before it first sets out. |

## TitleBabyData

The baby Metroid in its glass on the title's floor.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `timeline` | a [TimelineData](shared.md#timelinedata) | Its timeline. |

## TitleCardData

A card of the opening: letters typed one after another on the backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `opening_updates` | a whole number | How many updates pass before its first letter. |
| `hold_updates` | a whole number | How long its last letter stays. |
| `words` | a [PlacedWordsData](shared.md#placedwordsdata) | Its words, typed a letter at a time: where the letter just typed lies, the letters typed before it a letter further along each, as the opening's letter scroll moves them. |

## TitleCloseUpsData

The numbers of the lit opening's scenes between its cards, which are not the cartridge's: how long each lasts, what of the lab each looks at and how the capsule's cold lies in them.

| Value | Written as | What it is |
| --- | --- | --- |
| `lastings` | a list, each a whole number | How long each scene but the last lasts, in updates. |
| `shortest_last` | a whole number | The fewest updates the last scene is given, however long the cards are. |
| `entrance_on_the_theme` | a whole number | The update of the opening, from its first, the entrance begins on under the theme. |
| `capsule` | a [PlaceData](shared.md#placedata) | The capsule the first scene looks at, in the floor's own points. |
| `capsule_base_drop` | a number | How far the first scene's look sinks as it draws closer, in the floor's own points. |
| `monitors` | a [PlaceData](shared.md#placedata) | The point of the floor between the two monitors, a little below them, in the floor's own points. |
| `fog_seen` | a number | The faint cold light the fog is seen by in the second and third scenes. |
| `vents_at` | a number | When the capsule vents in the first scene, in seconds into it. |
| `floor_lift` | a number | How far the capsule's cold has lifted off the floor in the monitors' scene and as the dead's begins, a share of its whole lift. |
| `dead_lift` | a number | How far the capsule's cold has lifted by the end of the dead's scene, a share of its whole lift. |
| `dead` | a [PlaceData](shared.md#placedata) | The dead lying before the capsule, in the floor's own points. |
| `card_hold` | a whole number | The longest a card stays once typed in the lit opening, in updates. |
| `first_card_wait` | a whole number | How long the first card waits lit before typing, in updates. |
| `screen_middle` | a [PlaceData](shared.md#placedata) | The middle of the standard screen, in pixels, where each scene's point of the floor is put. |
| `card_glow_reach` | a number | How far a card's glow reaches past its words, in pixels. |
| `card_flicker_least` | a number | The least of a card's words that shows as they flicker, 1 being all of them. |
| `card_flicker_swing` | a number | How much more of a card's words shows at the flicker's brightest. |

## TitleData

The title: its floor, its opening, its haze and screens, and its demos.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `backdrop` | text | The colour behind it. |
| `floor` | text | The floor's picture. |
| `floor_corner` | a [PlaceData](shared.md#placedata) | Where the floor's picture's corner lies. |
| `floor_per_pixel` | a [Pixels](shared.md#pixels) | How much of the floor each pixel shows at rest. |
| `floor_centre` | a [PlaceData](shared.md#placedata) | The floor's centre. |
| `floor_scroll` | a [PlaceData](shared.md#placedata) | How far the floor is moved at rest. |
| `opening` | a [TitleOpeningData](#titleopeningdata) | Its opening. |
| `baby` | a [TitleBabyData](#titlebabydata) | The baby Metroid. |
| `haze` | a [TitleHazeData](#titlehazedata) | The haze over its floors. |
| `screens` | a list, each a [TitleScreenData](#titlescreendata) | The lab's screens. |
| `demo_after_updates` | a whole number | How many idle updates pass before a demo. |
| `demo_sets` | a list, each a list, each text | Its sets of demos, each the files of its demos. |
| `completed_demo_sets` | a list, each a list, each text | The sets shown after a completed game. |

## TitleEntranceData

The numbers of the title's lit entrance, which is not the cartridge's: when each part of it comes, how loud it is heard and how its lights lie. It goes by updates, sixty to a second.

| Value | Written as | What it is |
| --- | --- | --- |
| `rebirth_at` | a number | When REBIRTH strikes in, in seconds: well after the logo has opened, burned and cooled. |
| `logo_opens_on_the_beat` | a number | How long the logo takes to open under the theme, in seconds: one beat of it. |
| `logo_cools_on_the_beat` | a number | How long the logo burns under the theme before it has cooled, in seconds: as long as the first bar's chord rings. |
| `opening_theme_start` | a whole number | The update of the opening the theme starts on. |
| `buzz_update` | a whole number | The update of the entrance the screens' buzz starts on. |
| `theme_gain` | a number | How much louder than its file the theme plays. |
| `cry_sound` | text | The larva's cry as it comes up in the tank by its own glow, by the name of the game's sound. |
| `cry_gain` | a number | How much louder than the game plays it the larva's cry is heard. |
| `theme_dip_down` | a whole number | How many updates the theme takes to dip to half as the larva's showing swells in. |
| `theme_dip_up` | a whole number | How many updates the theme takes to come back from its dip. |
| `theme_dip_back_after` | a whole number | How many updates past the boom the larva shows on the theme starts to come back from its dip. |
| `lamps_update` | a whole number | The update of the entrance the lamps' sound starts on: as they first light. |
| `neon_reach_whole` | a number | How far either side of the column the wall's blue strips are lit once they are all on, in pixels. |
| `fog_lying_for` | a number | How long the capsule's cold has been pouring as the entrance begins, in seconds. |
| `entrance_fog_stir` | a number | How much the capsule's cold moves in the entrance, once it lies. |
| `entrance_fog_thick` | a number | How thick the cold lies under the logo, as a share of the opening's. |
| `entrance_fog_near` | a number | How far round the capsule its light catches the cold under the logo, in pixels. |
| `larva_rises` | a number | When the larva starts to come up in its tank, in seconds into the entrance. |
| `tank_alone` | a number | How strongly the tank is picked out while it stands alone in the dark. |
| `strike_drop` | a number | How long REBIRTH takes to drop onto the logo, in seconds. |
| `strike_growth` | a number | How much bigger than itself REBIRTH starts as it drops onto the logo. |
| `strike_shake` | a list, each a [PlaceData](shared.md#placedata) | How far REBIRTH and the logo are knocked as it lands, in whole pixels, two updates each: down, then shaking out. |
| `theme_loop_begin` | a number | Where the theme's loop begins, in seconds of it. |
| `theme_loop_end` | a number | Where the theme's loop ends, in seconds of it. |
| `first_event_after` | a number | How soon into the rest the first happening may come, in seconds. |
| `first_event_within` | a number | Within how long after that the first happening comes, in seconds. |
| `power_down_updates` | a whole number | How long the lab takes to power down as the title is left, in updates. |
| `power_down_fade_from` | a whole number | The update of the power-down the screen starts to fade on. |
| `power_down_prompt_out` | a whole number | The update of the power-down PRESS START and the corner go out on. |
| `larva_shape_shade` | a number | How dark the larva's unlit shape is drawn, 0 being black. |
| `larva_shape_shown` | a number | How much of the larva's unlit shape shows, the rest being what lies behind it showing through. |
| `larva_rim` | a [TitleRimData](#titlerimdata) | The larva's rim's colour, the tank's cold light, and how much of it shows while the larva is unlit. |
| `logo_middle` | a number | Where the logo opens from, in pixels across the standard screen: its middle. |
| `logo_half_widest` | a number | How far to each side of its middle the logo has opened once it is all but open, in pixels: half the width of a display 320 wide. |
| `logo_far` | a number | How far to each side the logo is open once it is open, in pixels: past the widest display. |

## TitleFadingData

A picture that fades in where it lies.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture. |
| `fade` | a [ColourStepsData](shared.md#colourstepsdata) | The steps of colours it comes up by. |

## TitleHazeData

The haze over the title's floors.

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The data file of its look. |
| `floors` | a list, each a [HazeFloorData](#hazefloordata) | The floors it lies over. |

## TitleOpeningData

The title's opening: its music, its steps, the logo and the copyright.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `letter_updates` | a whole number | How many updates each letter of a card takes. |
| `letter_scroll` | a [PlaceData](shared.md#placedata) | How far each letter moves on as the next is typed. |
| `steps` | a list, each a [TitleStepData](#titlestepdata) | Its steps. |
| `logo` | a [TitleFadingData](#titlefadingdata) | The logo. |
| `logo_hold` | a whole number | How long the logo holds before the copyright. |
| `copyright` | a [TitleFadingData](#titlefadingdata) | The copyright. |
| `copyright_hold` | a whole number | How long the copyright holds before the title rests. |
| `skip_fade_updates` | a whole number | How long the fade of a skip lasts. |
| `leave_fade_levels` | a whole number | How many levels of darkness the title fades through as it is left. |
| `leave_fade_updates` | a whole number | How long that fade lasts. |

## TitlePanData

A move across the floor, which ends where it says.

It has all a [TitleSceneData](#titlescenedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `move_x` | a [Pixels](shared.md#pixels) | How far it moves across each update. |
| `move_y` | a [Pixels](shared.md#pixels) | How far it moves down each update. |
| `ends` | text | How it ends: "x_below" or "y_at_least". |
| `at` | a whole number | Where it ends. |

## TitleRestData

Where the title at rest stands its prompt and the box that asks whether to quit, in pixels of the standard screen, and when the prompt shows, in updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `prompt_y` | a whole number | Where PRESS START stands down: in the quiet dark band between the lab's consoles and its floor, where the cartridge's copyright stood, its letters three pixels clear of each. |
| `press_y` | a number | How far down the modern prompt's middle stands, clear of the foot of the Metroid's capsule. |
| `copyright_up` | a number | How far up from the display's foot the middle of the modern copyright stands. |
| `near_miss` | a whole number | How far round the corner's buttons a press takes none of them and does not begin either: a near miss. |
| `prompt_wait` | a whole number | How long PRESS START, and the corner with it, waits unseen as the title comes to rest. |
| `prompt_fade_in` | a whole number | How long it then takes to fade in. |
| `prompt_shown` | a whole number | How long it shows as it blinks after that. |
| `prompt_hidden` | a whole number | How long it is hidden as it blinks. |
| `box_width` | a whole number | How wide the box that asks whether to quit is. |
| `box_height` | a whole number | How tall the box is. |
| `question_y` | a whole number | Where the box's question stands down within it. |
| `choices_y` | a whole number | Where the box's choices stand down within it. |
| `frame_corner` | a whole number | How far in from its edges the corners of the box's frame reach. |
| `cursor_left` | a whole number | How far left of a choice's words the bullet that marks it chosen stands. |
| `box_fill` | text | The colour the box is filled with, before how much of it shows. |
| `box_fill_shown` | a number | How much of the box's fill shows, 1 being all of it: a little of the title shows through. |

## TitleRimData

The colour of the larva's rim in the lit title, each part from 0 to 1.

| Value | Written as | What it is |
| --- | --- | --- |
| `red` | a number | How red it is. |
| `green` | a number | How green it is. |
| `blue` | a number | How blue it is. |
| `shown` | a number | How much of it shows while the larva is unlit. |

## TitleSceneData

A step of the opening over the floor: how the floor is drawn, and where.

| Value | Written as | What it is |
| --- | --- | --- |
| `floor_per_pixel` | a [Pixels](shared.md#pixels) | How much of the floor each pixel shows. |
| `x` | a whole number | How far across the floor it begins. |
| `y` | a whole number | How far down the floor it begins. |

## TitleScreenData

A screen of the lab on the title's floor, whose light the lighting shows.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | Its width. |
| `height` | a whole number | Its height. |
| `colour` | text | Its colour, as six hexadecimal digits. |

## TitleStepData

A step of the opening: a card, a pan or a zoom.

| Value | Written as | What it is |
| --- | --- | --- |
| `card` | a [TitleCardData](#titlecarddata); may be left out | A card. |
| `pan` | a [TitlePanData](#titlepandata); may be left out | A pan. |
| `zoom` | a [TitleZoomData](#titlezoomdata); may be left out | A zoom. |

## TitleZoomData

The floor drawing back to its own size.

It has all a [TitleSceneData](#titlescenedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `grows_by` | a [Pixels](shared.md#pixels) | How much it grows each time. |
| `every` | a whole number | How many updates pass between growths. |

## TypedWarningData

How a warning is laid out and typed.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | The data file of its font. |
| `x` | a whole number | How far across it is typed. |
| `y` | a whole number | How far down it is typed. |
| `updates_per_letter` | a whole number | How many updates each letter takes. |
| `undelayed_letters` | a whole number | How many letters are typed at once at the start. |
| `letters_per_sound` | a whole number | How many letters each sound of typing is for. |
| `letter_sound` | text | The sound of typing. |
| `second_wordings` | an object, each name with a [SecondWordingData](#secondwordingdata); may be left out | Its second wordings, by the name of each. |

## VisorBandColoursData

The colours of a message's band on the visor: what its words are drawn in, which its glass turns to the visor's, and the visor's own light, each as red, green and blue from nought to one.

| Value | Written as | What it is |
| --- | --- | --- |
| `title` | text | The colour of a title and a notice's words, and of the arrow before an answer: the pause screen's lit labels' amber, which the glass shows brightest. |
| `rule` | text | The colour of the rule over the description: the pause screen's panels' grey, which the glass shows dim. |
| `unchosen` | a list, each a number | The colour of an answer not chosen, as red, green and blue from nought to one. |
| `brightest` | a list, each a number | The visor's brightest light: a title, the cursor, its edge's running light, and its line and dot as it opens and closes. |
| `light` | a list, each a number | The visor's light: the words, their glow, the band's edge, and the room seen frosted through the band. |
| `dim` | a list, each a number | The visor's dim light, the rule, at the grey's level. |
| `ghost` | a list, each a number | The tint of the afterglow the words leave as it closes. |
| `glass` | a list, each a number | The glass behind the words: dark, so that the words stand out on a small screen. |
| `roll` | a list, each a number | The faint bar rolling down behind the words. |
| `orange` | a list, each a number | A notice's orange glass: its light's green, its green again and its red, each taken so much of. |

## VisorBandLayoutData

Where a message's band on the visor lays what it holds, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `pad` | a whole number | How far its edges lie past what it holds, above and below. |
| `frame_size` | a whole number | How large the frame about an item's picture is. |
| `frame_gap` | a whole number | How far the words lie from the frame. |
| `inset` | a whole number | How far it keeps from the HUD above it and the foot of the screen. |
| `title_gap` | a whole number | How far under the title how the item is used begins. |
| `use_gap` | a whole number | How far apart its large letters' lines lie. |
| `rule_above` | a whole number | How far under the last large line the rule lies. |
| `rule_gap` | a whole number | How far under the rule the description begins. |
| `description_gap` | a whole number | How much further apart two of the description's paragraphs lie. |
| `small_space` | a whole number | How wide a space is between the description's small words. |
| `small_line_gap` | a whole number | How far apart the description's lines lie. |
| `reach` | a whole number | How far past its edges its light and its curve reach. |
| `edge_out` | a whole number | How far its edges lie past what it holds, as its shader draws them. |
| `words_width` | a whole number | How wide the words' column is: a column and the item's frame fit on the standard screen with an edge. |

## VisorGlassData

How the glass of a message's band on the visor opens, closes and lives once open. Times are in seconds.

| Value | Written as | What it is |
| --- | --- | --- |
| `focus` | a number | How much of the full focus pull is used: a light touch, so the words never look smeared. |
| `closing_seconds` | a number | How long the closing takes once begun: it must be over within the window's closing. |
| `settled_seconds` | a number | How long the opening takes: from then the band holds still until it closes. |
| `closing_pace` | a number | How much faster than its own timing the closing is played, to end within the closing's time. |
| `long_line` | a number | How wide a line of words is, in pixels, that takes its full typing time. |
| `comes_in` | a number | How long the band takes to come in, and to go out, where nothing of it moves. |
| `breath_seconds` | a number | How long one breath of the glass's light takes, once open. |
| `rim_every` | a number | How often a light runs along the band's edges, once open. |
| `rim_seconds` | a number | How long that light takes to cross. |
| `roll_seconds` | a number | How long the faint bright bar behind the words takes to roll once down the band. |
| `spark_rate` | a number | How many times a second the letters' dots that spark are picked anew. |
| `spark_share` | a number | How large a share of the letters' dots sparks at each turn. |
| `spark_gain` | a number | How much brighter a spark is at its height. |
| `flare_rate` | a number | How many times a second a letter may flare. |
| `flare_share` | a number | How large a share of letters flares. |
| `flare_gain` | a number | How bright a flare is. |
| `flare_fade` | a number | How quickly a flare fades. |

## VisorMessagesData

What the messages shown on Samus's visor are drawn with.

| Value | Written as | What it is |
| --- | --- | --- |
| `keys` | an object, each name with text | The white key each button's glyph is shown as, by the glyph's picture. |
| `frame` | text | The frame about an item's picture. |
| `small_letters` | text | The lettering of an item's description, small. |
| `small_marks` | text | The lettering of the marks that has not. |
| `layout` | a [VisorBandLayoutData](#visorbandlayoutdata) | Where it lays what it holds. |
| `colours` | a [VisorBandColoursData](#visorbandcoloursdata) | Its colours. |
| `glass` | a [VisorGlassData](#visorglassdata) | How its glass opens, closes and lives once open. |
| `script` | a [VisorScriptData](#visorscriptdata) | When an item's words are read out of the Chozo's script. |
| `notices` | a list, each text | The messages that are a station's or the gunship's notices, laid from the left on orange glass. |

## VisorScriptData

When an item's words on the visor's band are read out of the Chozo's script, in updates, and how much of a button's key lies around its letter, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `begins` | a whole number | When the caret begins, in updates since the band first showed: once the title's line is typed. |
| `title_updates` | a whole number | How many updates the caret takes over the lines of the title and the use together, however wide they are. |
| `rest_updates` | a whole number | How many updates the wave takes to cross the description. |
| `lag_per_line` | a whole number | How many updates each line of the description lags the one above. |
| `lag_most` | a whole number | How many updates the lowest line of the description lags the highest at most. |
| `rim_across` | a whole number | How much of a button's key lies around its letter's ink across, both sides together. |
| `rim_down` | a whole number | How much of a button's key lies around its letter's ink down, both sides together. |

## WeaponReadoutData

What the weapon readout and the energy display are drawn with, in the HUD styles other than CLASSIC.

| Value | Written as | What it is |
| --- | --- | --- |
| `items` | an object, each name with a [ReadoutItemData](#readoutitemdata) | How each thing she can take in her hand is shown, by its name. |
| `inset` | a whole number | How far the readout's column lies from the display's right edge and its foot. |
| `column` | a [ReadoutColumnData](#readoutcolumndata) | Where the item's picture stands in the readout's column, and how long each thing the column plays out lasts. |
| `energy` | a [ReadoutEnergyData](#readoutenergydata) | Where her energy lies. |
| `beams` | a list, each a [ReadoutBeamData](#readoutbeamdata) | Her beam's pictures: the first whose ability she has is shown, so the last is for a beam with none. |
| `figure_letters` | text | The lettering of its figures, white. |
| `figure_letters_dark` | text | The lettering of the dark edge under its figures, its cells a pixel larger all round. |
| `figure_glows` | a list, each text | The glow maps of its ten figures, from nought, for a mod's style whose HUD brings its own glow. |
| `figure_glows_large` | a list, each text | The same of its figures at twice their size, as WEAPON LARGE has them. |
| `unlimited` | text | The sign of what needs no count, white. |
| `auto` | text | The lettering of the word beside reserves that refill her by themselves, white. |
| `auto_dark` | text | The lettering of the dark edge under that word, its cells a pixel larger all round. |
| `auto_glow` | text | The glow map of that word. |
| `low` | text | The colour of a count at a quarter or less. |
| `empty` | text | The colour of a count at nought. |
| `dot` | text | The colour of the dot of a thing not selected. |
| `empty_dot` | text | The colour of the dot of one with none left. |
| `tank` | text | The colour of a full energy tank. |
| `empty_tank` | text | The colour of an empty one. |
| `hurt` | text | The colour her energy turns as she is hit. |
| `hurt_updates` | a whole number | How many updates her energy's figures take to come back to white after a hit. |
| `reserve` | text | The colour of what the reserve tanks hold. |
| `empty_reserve` | text | The colour of what they do not. |

## WordedPictureData

A picture with words written over it at the places given for them: a menu's page, say.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture, without its words. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each at its place in the picture. |
