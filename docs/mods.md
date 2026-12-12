# Mods

**English** · [Español](mods.es.md)

A mod changes what the game shows, plays or uses: its pictures, music, sounds, words, filters, or the values its play
is made of. Mods are found, installed, switched on and off, ordered, updated and uninstalled on the **MODS** page of the
title screen. They are kept in the game's own data, so an update of the game, and the assets being made again from your
ROM, leave them as they are.

## The MODS page

On the title screen, choose **MODS**.

- **INSTALLED** lists the mods you have installed, from the top of the order down, each **ON** or **OFF**. Choose one
  for its details, and:
  - **ENABLED** switches it on or off.
  - Each of its options, if it has any, by the name the mod gives it, switches that part of the mod on or off on its
    own. With the cursor on an option, the page says what it does.
  - **MOVE UP** and **MOVE DOWN** change its place in the order. A mod higher in the list wins over the mods below it.
  - **UPDATE**, for a mod from a repository, installs the newest version there made for your game, if it is newer than
    the one installed.
  - **UNINSTALL** takes it away.
- **BROWSE** lists the mods the repositories offer your game: the game's own repository, always, and those you add.
  Choose one for its details, and **INSTALL** it, **UPDATE** it to a newer version, or **UNINSTALL** it.
  - **SEARCH** narrows the list to the mods whose name, maker or description holds what you type.
  - **REPOSITORIES** lists the repositories. **ADD REPOSITORY** asks for a GitHub repository, as `owner/repository` (a
    `https://github.com/...` address works too); choose one you added to **REMOVE** it. The mods you installed from it
    stay.
- **IMPORT** opens your system's file chooser. Choose a mod's archive (`.zip`), or a SpriteSomething sprite sheet
  (`.png`), which the game makes into a sprite set and installs as a mod of its own.

A mod's details give its version and maker, the game versions it is made for, the repository it is from, whether it
changes play, and what it does.

A mod installed under the same id as one already installed takes its place, keeping its place in the order and whether
it is switched on. If a mod cannot be installed, the page says why, and what was installed stays as it was. Nothing is
downloaded unless you ask: a repository is read when you open **BROWSE**.

## How mods are laid over the game

Every file the game reads is looked for in the mods that are switched on, from the top of the list down, and then in
the game's own assets.

- **A file** (a picture, a sound, a piece of music) is read from the first mod that has it.
- **A data file** (`.json`) is read value by value: each value comes from the first mod whose copy of the file gives
  it, and a value no mod gives comes from the game's own. A mod changes only the values it names, however deep in the
  file they lie. A value a mod gives as `null` is `null`: the mods below it, and the game's own, are not asked for it.

A mod's options that are on are laid over the mod's own files, an option higher in the mod's list over those below
it.

## TAS SYNC

With **TAS SYNC** on, play is held to the original game's, frame for frame. A mod that may change play is set aside
then. A mod's own files, and each of its options, are judged apart: a part is only look or sound when every file in it
is one of these, and only those parts stay on under TAS SYNC:

- pictures (`.png`);
- sounds and music (`.ogg`), and your own music tracks (`.pcm`, `.wav`);
- a sound's list of layers (`.layers.json`);
- languages (`languages/`);
- filters (`filters/`);
- Samus's colours (`samus/colours.json`), which a sprite set gives.

A mod's details say CHANGES PLAY of a mod with any part that holds anything else.

## Game versions

A mod says which game versions it is made for as NuGet writes a range of versions:

| Range | Game versions |
| --- | --- |
| `1.5.0` | 1.5.0 and every later one |
| `[1.5.0, 2.0.0)` | from 1.5.0, up to but not 2.0.0 |
| `[1.5.0, 2.0.0]` | from 1.5.0 to 2.0.0 |
| `(, 2.0.0]` | up to 2.0.0 |
| `[1.5.0]` | 1.5.0 alone |

A square bracket takes its end in, and a round one leaves it out. A test version comes before its release, so
`1.5.0-test.3` is before `1.5.0`: write `1.5.0-test` to take in 1.5.0's test versions too. **BROWSE** offers each mod at
its newest version made for your game, and **IMPORT** installs only a mod made for it. A game you built yourself has no
version, and takes every mod.

## Making a mod

A mod is a folder of files that lie at the same paths as the game's assets do. To change a data file, give only the
values you change. To change a jump's height in water, for one, a mod's `samus/samus.json` gives just that value inside
its `mediums`, and every other value of the file stays the game's.

### Options

A mod may have options: parts of it the player switches on and off on their own, on the mod's page. Each option's files
lie in the mod's folder `options/<id>/`, laid out as the mod's own files are, and are laid over the game only while the
mod and the option are both on. The mod lists its options, in the order its page shows them, with **options** in its
manifest (or, for a repository's mod, in its entry in `mods.json`):

```json
"options": [
  { "id": "heavy", "name": "Heavy", "description": "Samus falls harder.", "on": false },
  { "id": "floaty", "name": "Floaty", "description": "Samus jumps higher.", "on": true }
]
```

- **id**: lower-case letters, figures, `-` and `_`, beginning with a letter or figure; it names the option's folder.
- **name**, **description** (optional): as the mod's page shows them.
- **on**: whether the option is on when the mod is installed, until the player switches it.

Each option the mod lists has its folder, and `options/` holds nothing else. An option higher in the list is laid over
those below it where both give a value. The player's choices are kept when the mod is updated, for the options it still
has.

### Publishing it in a repository

Every GitHub repository holds its mods as the game's own does, in a folder `Mods` at its top:

```
Mods/
├── mods.json
└── my-mod/
    ├── 1.0.0/
    │   └── music/
    │       └── crateria_arrival.pcm
    └── 1.1.0/
        └── music/
            └── crateria_arrival.pcm
```

`Mods/mods.json`, the repository's version manifest, names each mod by its id, and each version of it with the game
versions it is made for. A version's files are in `Mods/<id>/<version>/`.

```json
{
  "mods": {
    "my-mod": {
      "name": "My Mod",
      "author": "Me",
      "description": "Crateria's arrival, played by an orchestra.",
      "versions": {
        "1.0.0": "[1.5.0, 1.6.0)",
        "1.1.0": "1.6.0"
      }
    }
  }
}
```

- **id**: lower-case letters, figures, `-` and `_`, beginning with a letter or figure.
- **name**, **author**, **description** (optional): as the MODS page shows them.
- **versions**: each version, written as NuGet writes one, to the range of game versions it is made for.
- **options** (optional): the mod's [options](#options).

The game reads the repository at its newest commit, and checks every file it downloads against the hash GitHub gives of
it. A version's folder holds no `mod.json` (the game writes one from the version manifest), no submodules and no files
kept by Git LFS. The game's own repository's [`Mods`](../Mods) folder holds an example.

### Sharing it as a file

To share a mod as a file for **IMPORT**, zip its folder with a manifest, `mod.json`, at the top of the zip, or at the
top of its one folder:

```
my-mod.zip
├── mod.json
└── music/
    └── crateria_arrival.pcm
```

```json
{
  "id": "my-mod",
  "name": "My Mod",
  "version": "1.0.0",
  "author": "Me",
  "description": "Crateria's arrival, played by an orchestra.",
  "game_versions": "[1.5.0, 1.6.0)",
  "source": "me/my-mods",
  "options": []
}
```

- **version**: written as NuGet writes one.
- **game_versions**: the range of game versions it is made for.
- **source** (optional): the GitHub repository whose `Mods` folder holds the mod, so that **UPDATE** can find newer
  versions there.
- **options** (optional): the mod's [options](#options).

## Kinds of mods

- [Custom music (MSU-1 packs)](custom-music.md)
- [RetroArch shader filters](retroarch-shaders.md)
- Samus sprite sets: **IMPORT** a SpriteSomething sheet, or make a mod of the pictures it would give.
- Languages: a file in `languages/`, named for the language, holding every name of the English file.
- Physics profiles: a mod's `samus/samus.json` gives the values of how Samus moves that it changes, and switches on, in
  its `rules`, any of the rules the game has that the original does not: `landing_holds_still`, `respin`, `quick_morph`,
  `backflip` and the rest of the game's list. A physics profile changes play, so TAS SYNC sets it aside.
- Weapons: a mod's `samus/weapons/<weapon>.json` gives the values of a weapon it changes, its waits between shots among
  them. A weapon's forms with each set of equipment, its `variants`, are named, so a mod changes one by its name.
- The game's own repository offers **Super Metroid Redux**, whose options are its **Physics**, its **Heavy Physics**
  (laid over the physics where both are on) and its **Weapon Cooldown**.
