# Mods

**English** · [Español](mods.es.md)

A mod changes what the game shows, plays or uses: its pictures, music, sounds, words, filters, or the values its play
is made of. Mods are installed, switched on and off, ordered and uninstalled on the **MODS** page of the title screen.
They are kept in the game's own data, so an update of the game, and the assets being made again from your ROM, leave
them as they are.

## Installing a mod

On the title screen, choose **MODS**.

- **IMPORT** opens your system's file chooser. Choose a mod's archive (`.zip`), or a SpriteSomething sprite sheet
  (`.png`), which the game makes into a sprite set and installs as a mod of its own.
- **FROM GITHUB** asks for a GitHub repository, as `owner/repository` (a `https://github.com/...` address works too),
  and installs the mod its newest release carries.

A mod installed under the same id as one already installed takes its place, keeping its place in the order and whether
it is switched on. If a mod cannot be installed, the page says why, and what was installed stays as it was.

Choose a mod in the list for its own rows:

- **ENABLED** switches it on or off.
- **MOVE UP** and **MOVE DOWN** change its place in the order. A mod higher in the list wins over the mods below it.
- **UPDATE**, for a mod whose manifest names its repository, installs the newest release there if it is newer than
  the one installed.
- **UNINSTALL** takes it away.

Nothing is downloaded unless you ask.

## How mods are laid over the game

Every file the game reads is looked for in the mods that are switched on, from the top of the list down, and then in
the game's own assets.

- **A file** (a picture, a sound, a piece of music) is read from the first mod that has it.
- **A data file** (`.json`) is read value by value: each value comes from the first mod whose copy of the file gives
  it, and a value no mod gives comes from the game's own. A mod changes only the values it names, however deep in the
  file they lie. A value a mod gives as `null` is `null`: the mods below it, and the game's own, are not asked for it.

## TAS SYNC

With **TAS SYNC** on, play is held to the original game's, frame for frame. A mod that may change play is set aside
then. A mod is only look or sound when every file in it is one of these, and only those mods stay on under TAS SYNC:

- pictures (`.png`);
- sounds and music (`.ogg`), and your own music tracks (`.pcm`, `.wav`);
- a sound's list of layers (`.layers.json`);
- languages (`languages/`);
- filters (`filters/`);
- Samus's colours (`samus/colours.json`), which a sprite set gives.

The MODS page says CHANGES PLAY of a mod that holds anything else.

## Making a mod

A mod is a zip. Its files lie at the same paths as the game's assets do, with a manifest, `mod.json`, at the top of the
zip, or at the top of its one folder:

```
my-mod.zip
├── mod.json
└── music/
    └── crateria_arrival.pcm
```

`mod.json`:

```json
{
  "id": "my-mod",
  "name": "My Mod",
  "version": "1.0",
  "author": "Me",
  "game_versions": "1.4",
  "source": "me/my-mod"
}
```

- **id**: lower-case letters, figures, `-` and `_`, beginning with a letter or figure. It names the mod's folder; a mod
  installed with the same id replaces the one installed.
- **name**, **version**, **author**: as the MODS page shows them. A name and a version are needed.
- **game_versions**: the game versions the mod is made for, as you write them.
- **source** (optional): the GitHub repository, `owner/repository`, whose releases carry the mod, so that **UPDATE**
  can find newer ones.

To change a data file, give only the values you change. To change a jump's height in water, for one, a mod's
`samus/samus.json` gives just that value inside its `mediums`, and every other value of the file stays the game's.

## Publishing a mod on GitHub

Each release of the repository carries the mod as **exactly one `.zip` file**. GitHub publishes a SHA-256 checksum of
every file of a release, and the game installs the zip only if the file it downloads has that checksum. **UPDATE**
installs a newer release when the newest release's tag differs from the one installed.

## Kinds of mods

- [Custom music (MSU-1 packs)](custom-music.md)
- [RetroArch shader filters](retroarch-shaders.md)
- Samus sprite sets: **IMPORT** a SpriteSomething sheet, or make a mod of the pictures it would give.
- Languages: a file in `languages/`, named for the language, holding every name of the English file.
- Physics: values of `samus/samus.json`.
