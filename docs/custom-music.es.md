# Música personalizada (packs MSU-1)

[English](custom-music.md) · **Español**

Cualquier pieza de la música del juego se puede sustituir por una pista propia: una **pista MSU-1** (`.pcm`), como las
que traen los packs de música MSU-1 para Super Metroid, o un **archivo WAV** (`.wav`). El juego reproduce tu pista en
lugar de la suya.

## Dónde van las pistas

Tus pistas van en una carpeta `music` propia. Créala si todavía no existe:

| Plataforma | Carpeta |
| --- | --- |
| Windows | `%APPDATA%\Godot\app_userdata\Engine\music` |
| Linux | `~/.local/share/godot/app_userdata/Engine/music` |
| Iniciado desde RecompLauncher | `music` en la carpeta de datos del juego |
| Android | `Android/data/org.supermetroid.rebirth/files/Documents/music/` en el almacenamiento del dispositivo, junto a `assets` |

Las actualizaciones nunca la tocan. La música propia del juego, que tus pistas sustituyen, está en la carpeta `music`
de sus recursos (`assets`), creados a partir de tu ROM: mira ahí los nombres. Las pistas que una versión anterior de
esta guía hacía poner en `assets/music/` se mueven a tu carpeta `music` la próxima vez que el juego crea sus recursos.

## Nombres

Pon a cada pista exactamente el mismo nombre que la pieza que sustituye, con su propia extensión: para sustituir
`crateria_arrival.ogg`, pon `crateria_arrival.pcm` (o `crateria_arrival.wav`) en tu carpeta `music`. Deja el archivo
`.ogg` del juego donde está.

- Una pieza puede tener un `.pcm` o un `.wav`, nunca los dos: el juego se niega a reproducir una pieza que tenga
  ambos.
- Una versión del tema de Samus está en una carpeta propia: para sustituirla, usa
  `samus_theme_upper_crateria/samus_theme.pcm`.
- Los packs MSU-1 numeran sus pistas (`pack-1.pcm`, `pack-2.pcm`, ...). Usa la lista de pistas de tu pack para saber
  qué número corresponde a cada pieza, y renombra cada copia con el nombre de la lista de abajo.

### Las piezas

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

## Bucles

El juego decide qué piezas se repiten en bucle, como en el original; tu archivo no lo decide.

- **Pista MSU-1:** una pieza que se repite vuelve al punto de bucle que indica la cabecera de la pista. Una pieza que
  suena una sola vez lo ignora.
- **Archivo WAV:** una pieza que se repite vuelve a la marca de bucle del archivo, o a su inicio si no tiene ninguna.

## Formatos

- **`.pcm`:** una pista MSU-1 estándar: `MSU1`, el punto de bucle como número de muestra de 32 bits en little-endian, y
  después muestras estéreo de 16 bits a 44.100 Hz. El punto de bucle debe estar antes del final de la pista.
- **`.wav`:** WAV PCM de 8 o 16 bits.
