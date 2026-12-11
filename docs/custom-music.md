# Custom music (MSU-1 packs)

**English** · [Español](custom-music.es.md)

Any piece of the game's music can be replaced by a track of your own: an **MSU-1 track** (`.pcm`), as MSU-1 music packs
for Super Metroid supply, or a **WAV file** (`.wav`). The game plays your track in place of its own.

## Where the tracks go

Your tracks go in a `music` folder of your own. Make it if it is not there yet:

| Platform | Folder |
| --- | --- |
| Windows | `%APPDATA%\Godot\app_userdata\Engine\music` |
| Linux | `~/.local/share/godot/app_userdata/Engine/music` |
| Started from RecompLauncher | `music` in the game's data folder |
| Android | `Android/data/org.supermetroid.rebirth/files/Documents/music/` on the device's storage, beside `assets` |

Updates never touch it. The game's own music, which your tracks replace, is in the `music` folder of its assets, made
from your ROM: look there for the names. Tracks put in `assets/music/` by an earlier version of this guide are moved
into your `music` folder the next time the game makes its assets.

## Naming

Name each track exactly as the piece it replaces, with its own ending: to replace `crateria_arrival.ogg`, put
`crateria_arrival.pcm` (or `crateria_arrival.wav`) in your `music` folder. Leave the game's `.ogg` file where it is.

- A piece may have a `.pcm` or a `.wav`, never both: the game refuses to play a piece with two.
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
