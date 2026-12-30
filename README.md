[![Join the Discord server — releases, playtesting, and project discussion](Docs/images/discord-banner.svg)](https://discord.gg/N2W9pE7qWM)

<p align="center"><strong><a href="https://discord.gg/N2W9pE7qWM">Join the Discord server</a> · <a href="https://github.com/MrJackSpade/SuperMetroidDecomp/releases">Download releases</a></strong></p>

# Super Metroid: Rebirth

<a href="https://recomplauncher.com/game/supermetroiddecomp"><picture><source media="(prefers-color-scheme: dark)" srcset="https://recomplauncher.com/assets/press/launcher/badge-light.svg"><img alt="Get it on RecompLauncher" src="https://recomplauncher.com/assets/press/launcher/badge-dark.svg" height="48"></picture></a>

Super Metroid written new in Godot, for Windows, Linux, macOS and Android. It plays exactly as the cartridge does, from the opening to
the ending, and adds widescreen, dynamic lighting, effects in depth, shader filters and a full options menu.

Nothing of the game itself is shipped: you supply your own ROM, and the game's pictures, sounds and data are made from it
on your machine.

<table>
  <tr>
    <td align="center"><img src="Docs/images/rebirth-landing-site.png" alt="Samus standing on her gunship in the rain at the Landing Site"><br><sub>Landing Site</sub></td>
    <td align="center"><img src="Docs/images/rebirth-kihunters.png" alt="Samus firing up at Kihunters in Brinstar, her visor lighting the way"><br><sub>Kihunters in Brinstar</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Docs/images/rebirth-grapple-norfair.png" alt="Samus swinging on the Grapple Beam over the lava in Norfair"><br><sub>Grapple Beam in Norfair</sub></td>
    <td align="center"><img src="Docs/images/rebirth-below-spazer.png" alt="Samus jumping between spikes in Red Brinstar"><br><sub>Red Brinstar</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Docs/images/rebirth-fireflea.png" alt="Samus in the dark among the Fireflea lights of Green Brinstar"><br><sub>Fireflea in Green Brinstar</sub></td>
    <td align="center"><img src="Docs/images/rebirth-flyway.png" alt="Samus spinning through the Mellas of the Flyway"><br><sub>Flyway</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Docs/images/rebirth-wrecked-ship.png" alt="Samus running through the Wrecked Ship's basement"><br><sub>Wrecked Ship</sub></td>
    <td align="center"><img src="Docs/images/rebirth-power-bomb.png" alt="A Power Bomb going off at the Landing Site"><br><sub>Power Bomb</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Docs/images/rebirth-equipment.png" alt="The pause screen's equipment page with every item"><br><sub>Equipment</sub></td>
    <td></td>
  </tr>
</table>

The gameplay pictures are from the game's own attract demos, drawn by Rebirth at 1920×1080.

## What the project is for

- **The same game as the cartridge.** Every update matches the cartridge: positions, timings, the order things happen
  in, random draws, damage and drops, from power-on through the title, menus, cinematics, doors and pauses. The test
  is recorded movies of real play, a full 100% run among them, played through the game update by update and checked
  against the cartridge as they go.
- **Designed as a Godot game, not ported.** Rebirth is written new, the way a Godot developer would build the game
  today, with none of the original program's structure carried over.
- **Assets anyone can open.** The assets made from your ROM are plain text, images and sound in neutral formats,
  meant to be read and changed.

What the project is and the principles of its design are in [the manifesto](Docs/manifesto.md).

## Features

All optional, except the map tiles.

- Widescreen
- Dynamic lighting and shadows
- 3D effects
- [Mods](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Mods) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Mods-%28Espa%C3%B1ol%29)): music packs, shader filters, sprite sets, languages and physics, installed from the title screen's MODS page
- [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/C%C3%B3mo-se-hacen-los-mods)): where to begin, with a first mod made step by step
- [Making mods](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Making-mods) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Crear-mods)): a guide to making, testing and publishing mods, with options, tags and previews
- [Adding to the game](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Adding-to-the-game) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/A%C3%B1adir-cosas-al-juego)): new enemies, items, rooms, rules, bosses and ways to play, as data or as code, with [the reference](Docs/mod-api/README.md) of everything a mod reaches
- Randomizer, as a mod on the MODS page: items, the doors between areas, or a whole new map (from 2.0.0)
- [RetroArch shader filters](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/RetroArch-shader-filters) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Filtros-de-shaders-de-RetroArch))
- [Custom music (MSU-1 packs)](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Custom-music) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/M%C3%BAsica-personalizada))
- [Samus sprite sets](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Samus-sprite-sets) ([Español](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Conjuntos-de-sprites-de-Samus)): SpriteSomething sheets imported as mods, or sprite sets made by hand
- Hard mode (VARIA)
- Fast doors (VARIA)
- Fast elevators (Super Metroid Redux)
- Save stations: fast saves, no save prompt, no save pause, and asking again after no
- No item fanfare (VARIA)
- Mid-air spin (VARIA's Respin)
- Keep speed (VARIA's Speedkeep)
- Infinite Space Jump (VARIA)
- Turning around in a fall with down held
- Map tiles (VARIA)
- Super Metroid Redux's physics, Heavy Physics and weapon cooldowns, as a mod on the MODS page, each an option of it
- [Classic, Modern, Custom and GBA controls](#control-styles); mods can add more (from 2.1.0)
- Languages: English, Japanese and Brazilian Portuguese, with Spanish, French and Italian from 2.0.0 and German from 2.2.5; mods can add more
- Saved games imported from a cartridge's or an emulator's `.srm` or `.sav` file (from 2.0.0)
- Auto run
- Charge saw: the charge at the arm cannon strikes what it touches
- Clear time to the second

## Control styles

- **Classic:** the original controls. Item select cycles through Missiles, Super Missiles, Power Bombs, Grapple and
  X-Ray.
- **Modern:** no item select. Each item has its own button that uses it at once.
- **Custom:** everything the game can be asked to do has a row of its own on the Mapping page, the menus' controls among
  them. It starts on Classic's default buttons.
- **GBA:** as in Metroid Fusion and Zero Mission. Hold ARM for missiles, or Power Bombs in the Morph Ball, with nothing to select
  first; item select swaps Missiles and Super Missiles. Hold AIM to aim diagonally, and tap up or down to change which way.
  Samus always runs, unless WALK is held. The X-Ray Scope and the Grapple Beam have a button each. From 2.1.0 it is a mod:
  install GBA Controls on the MODS page, then choose it as the STYLE.
- **Others:** from 2.1.0 a mod can give a style of its own, for buttons or for a touch screen
  ([how](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Adding-to-the-game#controls)).

Custom and GBA (1.2.0) have a MORPH input, on no button until you give it one on the Mapping page: a press rolls Samus
up, or out. It does nothing with TAS SYNC on. Once MORPH has a button, down no longer rolls her up: not in a crouch,
aiming down in the air, out of a wall jump or in a quick morph.

A controller that reports its buttons wrongly (L read as R, A and B swapped) can be given a
[custom controller layout](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Custom-controller-layout) (Windows):
the guide shows the way there, with pictures.

## Downloads

Each [release](https://github.com/MrJackSpade/SuperMetroidDecomp/releases) carries:

| File | What it is |
| --- | --- |
| `SuperMetroid-Rebirth-windows-x64.zip` | Windows |
| `SuperMetroid-Rebirth-linux-x86_64.AppImage` | Linux (x86_64), one file to run |
| `SuperMetroid-Rebirth-linux-x86_64.tar.gz` | Linux (x86_64), an archive |
| `SuperMetroid-Rebirth-linux-arm64.AppImage` | Linux (ARM64), one file to run |
| `SuperMetroid-Rebirth-linux-arm64.tar.gz` | Linux (ARM64), an archive |
| `SuperMetroid-Rebirth-macos-arm64.zip` | macOS (Apple Silicon), untested |
| `SuperMetroid-Rebirth-android-arm64.apk` | Android (ARM64), signed |
| `SuperMetroid-Rebirth-android-diagnostic.apk` | Android, the [performance diagnostic](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Reporting-an-issue#performance-the-diagnostic), for reporting slowness |

Releases named `-unstable.N` are test builds for playtesting.

## How to set up and play

You need your own **Super Metroid Japan/USA NTSC v1.0 ROM** (`.smc` or `.sfc`), unheadered or with a 512-byte copier
header, or a ZIP that holds that one ROM. PAL images, other revisions and patched ROMs are not supported.

### Windows

1. Unpack the ZIP into a folder of its own.
2. Start `SuperMetroidRebirth.exe`. The first time, choose your ROM.
3. Wait while the game makes its assets from the ROM; a bar shows the progress. The game then begins.

Keep `SuperMetroidRebirthAssets.exe`, which makes the assets, beside the game.

### Linux

1. Put the AppImage in a folder you can write to, let it run (`chmod +x`, or its properties in your file manager) and
   start it. It makes a folder `SuperMetroidRebirth` beside itself, which holds the game and your saves.
2. The first time, choose your ROM.
3. Wait while the game makes its assets from the ROM; a bar shows the progress. The game then begins.

Or unpack the archive instead (`tar -xzf SuperMetroid-Rebirth-linux-x86_64.tar.gz`), and start
`SuperMetroidRebirth.x86_64`. Keep `SuperMetroidRebirthAssets`, which makes the assets, beside it. On an ARM64 computer
take the files named `arm64`.

### macOS

For Apple Silicon Macs. Nobody has tried this build on a Mac, and it is not signed by an Apple developer account, so
macOS refuses it until you allow it.

1. Unpack the ZIP and move `Super Metroid Rebirth.app` to your Applications folder.
2. Allow it, in Terminal: `xattr -dr com.apple.quarantine "/Applications/Super Metroid Rebirth.app"`.
3. Start it. The first time, choose your ROM.
4. Wait while the game makes its assets from the ROM; a bar shows the progress. The game then begins.

### Android

1. Copy your ROM to the device, `Download` for example.
2. Install the APK and start the game. Choose the ROM in the file chooser that opens.
3. Wait while the game makes its assets on the device. The game then begins.

More detail, and what happens after an update, is in [Rebirth setup](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Setting-up).

## Help and bug reports

For help, release announcements and playtesting, [join Discord](https://discord.gg/N2W9pE7qWM). Report bugs through
[GitHub Issues](https://github.com/MrJackSpade/SuperMetroidDecomp/issues) with the version you
played, your platform, and how to make the problem happen. For a crash or a slow game, attach the files that
[Reporting an issue](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Reporting-an-issue) says how to find.

## Development

- [Setting up the Godot project](Game/README.md): from a fresh clone to the game running in the Godot editor.
- Rebirth lives in [`Game/`](Game/). Start with [the manifesto](Docs/manifesto.md),
  [the architecture guide](Docs/godot-architecture.md) and [the type system](Docs/godot-types.md).
- The asset extractor, which makes the game's assets from the ROM, lives in [`Extractor/`](Extractor/).
- The test fixtures (`glitch-demos/`, `csharp/test-fixtures/`, the Godot glitch fixtures) are kept in Git LFS, and a
  clone leaves them out. To run the checks, fetch them: `git config lfs.fetchexclude ""` then `git lfs pull`.
- [Tagged releases and Discord announcements](Docs/releases.md).

The cartridge's behaviour is cross-checked against:

- [InsaneFirebat's annotated disassembly](https://github.com/InsaneFirebat/sm_disassembly)
- [snesrev's native C reconstruction](https://github.com/snesrev/sm)
- [Patrick Johnston's bank reference](https://patrickjohnston.org/bank/index.html)

## Credits

Rebirth's menus are written in Patrick H. Lauke's FontStruct fonts "Super Metroid (Large) (SNES)" and
"Super Metroid (SNES)", licensed under a [Creative Commons Attribution license](http://creativecommons.org/licenses/by/3.0/).
The languages' flags are Google's [Noto Color Emoji](https://github.com/googlefonts/noto-emoji), licensed under the
SIL Open Font License 1.1. See [Game/CREDITS.md](Game/CREDITS.md).

Rebirth's hard mode, quality-of-life options and maps follow [VARIA Randomizer](https://github.com/theonlydude/RandomMetroidSolver)'s;
its Redux mod follows Super Metroid Redux.
