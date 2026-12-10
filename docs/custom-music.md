# Custom music (MSU-1 packs)

**English** · [Español](custom-music.es.md)

Any piece of the game's music can be replaced by a track of your own: an **MSU-1 track** (`.pcm`), as MSU-1 music packs
for Super Metroid supply, or a **WAV file** (`.wav`). The game plays your track in place of its own.

## Where the tracks go

The game's music is in the `music` folder of its assets:

| Platform | Folder |
| --- | --- |
| Windows, Linux | `assets/music/`, beside the game's executable |
| Android | `Android/data/org.supermetroid.rebirth/files/Documents/assets/music/` on the device's storage |

The assets are made from your ROM the first time the game starts, so the folder is there once the game has been run.

## Naming

Name each track exactly as the piece it replaces, with its own ending: to replace `crateria_arrival.ogg`, add
`crateria_arrival.pcm` (or `crateria_arrival.wav`) beside it. Leave the `.ogg` file where it is.

- A piece may have a `.pcm` or a `.wav` beside it, never both: the game refuses to play a piece with two.
- One version of the Samus theme is in a folder of its own: replace it with
  `samus_theme_upper_crateria/samus_theme.pcm`.
- MSU-1 packs number their tracks (`pack-1.pcm`, `pack-2.pcm`, ...). Use your pack's track list to find which number
  is which piece, and rename each copy to the name in the list below.

### The pieces

- `baby_metroid_theme`
- `blue_brinstar_arrival`
- `boss_room_tension`
- `ceres_explosion`
- `ceres_explosion_with_samus_aboard`
- `ceres_flight`
- `ceres_station`
- `crateria_arrival`
- `crateria_arrival_zebes_awake`
- `credits`
- `east_maridia`
- `elevator`
- `escape`
- `galaxy_at_peace`
- `green_brinstar`
- `introduction`
- `item_fanfare`
- `kraid_and_phantoon_battle`
- `last_metroid_in_captivity`
- `lower_crateria`
- `lower_norfair`
- `mini_boss_battle`
- `mother_brain_battle`
- `red_brinstar`
- `ridley_and_draygon_battle`
- `samus_death`
- `samus_fanfare`
- `samus_theme`
- `samus_theme_upper_crateria/samus_theme`
- `silent_song`
- `statue_hall`
- `title_opening`
- `title_screen`
- `torizo_awakening`
- `tourian`
- `tourian_statues`
- `upper_norfair`
- `west_maridia`
- `wrecked_ship_powered_down`
- `wrecked_ship_powered_up`
- `zebes_explosion`

## Looping

The game decides which pieces loop, as the original does; your file does not.

- **MSU-1 track:** a piece that loops goes back to the loop point in the track's header. A piece played once ignores it.
- **WAV file:** a piece that loops goes back to the file's loop marker, or to its start if it has none.

## Formats

- **`.pcm`:** a standard MSU-1 track: `MSU1`, the loop point as a 32-bit little-endian sample number, then 16-bit
  stereo samples at 44,100 Hz. The loop point must lie before the track's end.
- **`.wav`:** 8- or 16-bit PCM WAV.

## After an update

When a new version makes its assets again, the whole `assets` folder is made afresh, and **your tracks in it are
deleted**. Keep your tracks in a folder of their own, and copy them back into `assets/music/` after each update.
