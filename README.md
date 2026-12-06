[![Join the Discord server — releases, playtesting, and project discussion](docs/images/discord-banner.svg)](https://discord.gg/N2W9pE7qWM)

<p align="center"><strong><a href="https://discord.gg/N2W9pE7qWM">Join the Discord server</a> · <a href="https://github.com/MrJackSpade/SuperMetroidDecomp/releases">Download releases</a></strong></p>

# Super Metroid: Rebirth and Classic

Super Metroid, rebuilt twice from the original cartridge:

- **Rebirth** is the game written new in Godot, for Windows and Android. It plays exactly as the cartridge does, and adds
  widescreen, dynamic lighting, effects in depth, shader filters and a full options menu.
- **Classic** is the original program translated into readable C#, for Windows. It is kept as the reference for what
  the cartridge does, and is still released.

Both are fully playable from the opening to the ending. Neither ships anything of the game itself: you supply your own
ROM, and the game's pictures, sounds and data are made from it on your machine.

## Rebirth

<table>
  <tr>
    <td align="center"><img src="docs/images/rebirth-landing-site.png" alt="Samus in the rain at the Landing Site, her visor lighting the way"><br><sub>Landing Site</sub></td>
    <td align="center"><img src="docs/images/rebirth-green-hill-zone.png" alt="Samus firing up at a gate in Brinstar"><br><sub>Brinstar</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/rebirth-frog-speedway.png" alt="Samus running with the Speed Booster in Norfair"><br><sub>Speed Booster in Norfair</sub></td>
    <td align="center"><img src="docs/images/rebirth-lava-dive.png" alt="Samus in the lava of Lava Dive"><br><sub>Lava Dive</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/rebirth-mt-everest.png" alt="Samus swinging on the Grapple Beam in Maridia"><br><sub>Grapple Beam in Maridia</sub></td>
    <td align="center"><img src="docs/images/rebirth-wrecked-ship.png" alt="Samus in the Wrecked Ship's basement"><br><sub>Wrecked Ship</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/rebirth-below-spazer.png" alt="Samus jumping between spikes in Red Brinstar"><br><sub>Red Brinstar</sub></td>
    <td align="center"><img src="docs/images/rebirth-statues.png" alt="Samus before the statues guarding Tourian"><br><sub>Tourian's statues</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/rebirth-title-menu.png" alt="The title screen with PLAY, OPTIONS and QUIT"><br><sub>Title</sub></td>
    <td align="center"><img src="docs/images/rebirth-file-select.png" alt="The file select"><br><sub>File select</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/rebirth-equipment.png" alt="The pause screen's equipment page with every item"><br><sub>Equipment</sub></td>
    <td></td>
  </tr>
</table>

The gameplay pictures are from the game's own attract demos, drawn by Rebirth at 1920×1080.

### What the project is for

- **The same game as the cartridge.** Every update matches the cartridge: positions, timings, the order things happen
  in, random draws, damage and drops, from power-on through the title, menus, cinematics, doors and pauses. The test
  is recorded movies of real play, a full 100% run among them, played through the game update by update and checked
  against the cartridge as they go.
- **Designed as a Godot game, not ported.** The C# translation documents what the game does; Rebirth is written new,
  the way a Godot developer would build the game today, with none of the old code's structure carried over.
- **An engine of its own.** Rebirth is built in three layers: a game engine with nothing of Super Metroid in it
  (rooms, collision, the player, enemies, projectiles, items), Super Metroid on top of it as thin classes, and the
  game's assets.
- **Assets anyone can open.** The assets made from your ROM are plain text, images and sound in neutral formats,
  meant to be read and changed.

The goals and rules in full are in [the v1.0.0 manifesto](docs/v1.0.0-manifesto.md); how the project is built is in
[the architecture guide](docs/godot-architecture.md) and [the type system](docs/godot-types.md).

### Features

- **Widescreen.** 16:9 shows more of each room past the original screen's edges; 4:3 shows the cartridge's own
  shape. Resolutions from 720p to 2160p, windowed or full screen.
- **Lighting.** Rooms are lit by what is in them: lava, glowing rock, items, enemies, save stations, elevators and
  Samus's visor and shots, with soft shadows. The darkness of the rooms can be set, or the lighting turned off.
- **Effects in depth.** Beam shots, blasts, liquids and particles drawn in 3D over the pixel art, or off.
- **RetroArch filters.** The whole picture, HUD and menus too, can be drawn through any of your RetroArch shader
  presets.
- **Hard mode.** A new game can be started on Hard, which plays as VARIA's hard mode.
- **Quality-of-life options from VARIA and Redux,** each off by default: fast doors and elevators, no item fanfare,
  respin, speedkeep, infinite Space Jump, and Super Metroid Redux's physics.
- **Control styles.** Classic (the cartridge's controls), GBA (an ARM button readies the chosen item) or Modern (each
  item on a button of its own), auto run, and every button mappable.
- **Maps** drawn in VARIA's map tiles, with Zero Mission's doors and icons.
- **Item messages** that explain what each item does and how to use it, with your own buttons.
- **English or Japanese** text.
- **TAS SYNC,** which holds play to the cartridge frame for frame and sets aside every option that would change it,
  for playing back recorded movies.

### Options

The options menu opens from the title (OPTIONS) and from the pause screen.

| Page | Settings |
| --- | --- |
| Graphics | ENABLE LIGHTS, DARKNESS, 3D EFFECTS, FILTER (RetroArch presets), ASPECT RATIO (16:9 or 4:3), RESOLUTION, FULL SCREEN |
| Controls | STYLE (Classic, GBA, Modern), MAPPING, AUTO RUN |
| Gameplay | ICON CANCEL, MOONWALK, TAS SYNC, ACCURATE TIME, FAST DOORS, FAST ELEVATORS, NO ITEM FANFARE, RESPIN, SPEEDKEEP, INFINITE SPACE JUMP, REDUX PHYSICS |
| Audio | MUSIC and SOUND EFFECTS volume |
| Language | TEXT (English or Japanese) |
| Debug | Testers' tools: invincibility, infinite ammo, all equipment, unlock Tourian, reset bosses, hold the escape countdown, reveal the map, set the ending's clear time, and the glitched beams |

- ICON CANCEL and MOONWALK are the cartridge's own special settings.
- ACCURATE TIME shows the ending's clear time to the second, counting doors, pauses and messages.
- RESPIN starts a spin with a fresh press of jump in mid-air. SPEEDKEEP keeps a running speed through a landing.
  INFINITE SPACE JUMP removes the Space Jump's timing window.

## Downloads

Each [release](https://github.com/MrJackSpade/SuperMetroidDecomp/releases) carries three builds:

| File | What it is |
| --- | --- |
| `SuperMetroid-Rebirth-windows-x64.zip` | Rebirth for Windows |
| `SuperMetroid-Rebirth-android-arm64.apk` | Rebirth for Android (ARM64), signed |
| `SuperMetroid-Classic-windows-x64.zip` | Classic for Windows |

Releases named `-test.N` are test builds for playtesting.

## How to set up and play

You need your own **Super Metroid Japan/USA NTSC v1.0 ROM** (`.smc` or `.sfc`), unheadered or with a 512-byte copier
header. ZIP archives, PAL images, other revisions and patched ROMs are not supported. Your ROM is read, never changed.

### Rebirth on Windows

1. Unpack the ZIP into a folder of its own.
2. Start `SuperMetroidRebirth.exe`. The first time, choose your ROM.
3. Wait while the game makes its assets from the ROM; a bar shows the progress. The game then begins.

Keep `SuperMetroidRebirthAssets.exe`, which makes the assets, beside the game.

### Rebirth on Android

1. Copy your ROM to the device, `Download` for example.
2. Install the APK and start the game. Choose the ROM in the file chooser that opens.
3. Wait while the game makes its assets on the device. The game then begins.

More detail, and what happens after an update, is in [Rebirth setup](godot/REBIRTH-SETUP.md).

### Classic on Windows

1. Unpack the ZIP into a folder.
2. Run `SuperMetroid.Game.exe`. The download includes the .NET runtime.
3. Click **Choose ROM** and select your ROM. Once setup finishes, the game starts.

Classic keeps its data, settings and saves under `%LOCALAPPDATA%\SuperMetroid`. See
[ROM setup and storage](csharp/ROM-SETUP.md) for the expected ROM hash and recovery details.

### Rebirth's controls

A controller works as the cartridge's: its A, B, X and Y where they lie on the SNES pad. The keyboard defaults, all
changeable on the Controls page:

| Action | Key |
| --- | --- |
| Move / aim | Arrow keys |
| Jump (A) | `X` |
| Run (B) | `C` |
| Fire (X) | `Z` |
| Item cancel (Y) | `S` |
| Item select (Select) | `A` |
| Aim up (R) | `D` |
| Aim down (L) | `F` |
| Start / pause | `Enter` |
| ARM (GBA style) | `E` |

In menus, `X` confirms and `Z` goes back.

## Help and bug reports

For help, release announcements and playtesting, [join Discord](https://discord.gg/N2W9pE7qWM). Report bugs through
[GitHub Issues](https://github.com/MrJackSpade/SuperMetroidDecomp/issues) with the build (Rebirth or Classic, and its
version), your platform, and how to make the problem happen.

## Development

- Rebirth lives in [`godot/`](godot/). Start with [the v1.0.0 manifesto](docs/v1.0.0-manifesto.md),
  [the architecture guide](docs/godot-architecture.md) and [the type system](docs/godot-types.md).
- Classic and the asset extractor live in [`csharp/`](csharp/). Start with [the developer guide](csharp/README.md).
- [Tagged releases and Discord announcements](docs/releases.md).

The cartridge's behaviour is cross-checked against:

- [InsaneFirebat's annotated disassembly](https://github.com/InsaneFirebat/sm_disassembly)
- [snesrev's native C reconstruction](https://github.com/snesrev/sm)
- [Patrick Johnston's bank reference](https://patrickjohnston.org/bank/index.html)

## Credits

Rebirth's menus are written in Patrick H. Lauke's FontStruct fonts "Super Metroid (Large) (SNES)" and
"Super Metroid (SNES)", licensed under a [Creative Commons Attribution license](http://creativecommons.org/licenses/by/3.0/).
See [godot/CREDITS.md](godot/CREDITS.md).

Rebirth's hard mode, quality-of-life options and maps follow [VARIA Randomizer](https://github.com/theonlydude/RandomMetroidSolver)'s;
its Redux physics follow Super Metroid Redux.
