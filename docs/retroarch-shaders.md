# RetroArch shader filters

**English** · [Español](retroarch-shaders.es.md)

Rebirth can draw its picture through RetroArch's shader presets: CRT screens, scanlines, handheld LCDs, xBR smoothing
and the rest. The game ships with none. You get them from RetroArch and put them in the game's `filters` folder.

## 1. Get the shaders

Download RetroArch's shader packs. These are the same files RetroArch's Online Updater fetches:

- **Slang shaders** (RetroArch's current format; the larger collection):
  [shaders_slang.zip](https://buildbot.libretro.com/assets/frontend/shaders_slang.zip)
- **GLSL shaders** (the older format):
  [shaders_glsl.zip](https://buildbot.libretro.com/assets/frontend/shaders_glsl.zip)

The same shaders are on GitHub, in [libretro/slang-shaders](https://github.com/libretro/slang-shaders) and
[libretro/glsl-shaders](https://github.com/libretro/glsl-shaders). If RetroArch is installed, its `shaders` folder
already holds `shaders_slang` and `shaders_glsl`, and you can copy those instead.

## 2. Put them in the filters folder

The `filters` folder is in the game's own folder of files, beside `saves` and `options.json`:

| Platform | Folder |
| --- | --- |
| Windows | `%APPDATA%\Godot\app_userdata\Engine\filters` |
| Linux | `~/.local/share/godot/app_userdata/Engine/filters` |
| Started from RecompLauncher | `filters` in the game's data folder |

Opening the FILTER page in the options creates the folder if it is not there yet. On Windows, paste the path into
File Explorer's address bar to go there.

Unzip each pack into a folder of its own inside `filters`, keeping all its subfolders. Presets find their shaders and
pictures by paths relative to themselves, so a preset moved out of its pack will not load:

```
filters/
  shaders_slang/
    crt/
      crt-royale.slangp
      ...
    handheld/
    include/
    ...
  shaders_glsl/
    crt/
    ...
```

You can install one pack or both. With both, folders with the same name (`crt`, for example) appear twice in the menu,
the GLSL one first.

Android is not supported yet: the game's folder there is in the app's private storage, where you cannot copy files.

## 3. Choose a preset

Open **Options → GRAPHICS → FILTER**:

- **FOLDER** steps through every folder that holds presets, shown by its own name (`CRT`, `HANDHELD`, ...).
- **PRESET** steps through that folder's presets. `OFF` comes before the first and turns the filter off.
- **STATUS** shows `ON` when the picture is drawn through the preset, `OFF` with none, and `CAN'T USE` when the preset
  cannot be drawn. The reason is written to the game's log (`logs/godot.log`, beside the `filters` folder on Windows
  and Linux).

The filter covers the whole picture, including the HUD and the menus. The game remembers the choice like any other
option.

## Presets tried

These were installed from the packs above and checked in the game on 2026-12-07:

| Pack | Presets |
| --- | --- |
| Slang | `crt/crt-royale`, `crt/crt-guest-advanced`, `crt/zfast-crt`, `edge-smoothing/xbrz/xbrz-freescale`, `ntsc/ntsc-adaptive`, `handheld/lcd-grid-v2` |
| GLSL | `crt/crt-geom`, `crt/crt-easymode`, `xbr/xbr-lv2`, `scanlines/scanline` |

Most of the other presets load too. A few need features Godot's renderer does not have, and those show `CAN'T USE`.
If a preset loads but looks wrong compared with RetroArch, report it on
[GitHub Issues](https://github.com/MrJackSpade/SuperMetroidDecomp/issues) and name the preset's path inside the pack.
