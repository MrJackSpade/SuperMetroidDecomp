# Clips

A **clip** is what the Mods page shows of a mod before anyone has it: a few seconds of the mod being played. It does the work of
a video, and is not one. It holds a scene and the few files of the mod that the scene needs, and the player's own game plays
it. The game's own rooms, pictures and sounds are only named in it, and come from the assets the player has made from their ROM. So
a clip shows the game without holding any of it, and is a few kilobytes where a video would be megabytes.

## Where it is

One file for a mod, beside the others here:

```
Mods/clips/<mod id>.clip
```

It is apart from the mod's own files (`Mods/<mod id>/Release/`), so that it is fetched alone: how large the mod is makes no
difference to it, and installing the mod does not fetch it. Any repository of mods may give clips, in the same place.

## The format

A zip, its name ending in `.clip`, of files each at the path it has in the mod's `Release` folder:

| In it | What it is |
| --- | --- |
| `preview.json` | The scene. Every clip has one. |
| `needs.json` | The mod's own, where the mod has code: the version of the game's mod API it is written for. |
| anything else | The files of the mod that the scene uses, unchanged, at their own paths. An option's are in `options/<option>/`. |

- **It is 1 MB at the most.** A larger one is not fetched, and the mod is shown by its pictures.
- **It holds nothing of the game's.** A file of the game's that the scene uses is left out: a path the clip has no file for is read
  from the player's assets. That is the whole of how it refers to them, and no list of them is kept.
- **It holds no `mod.json`.** The mod's name and its options are read from `Mods/mods.json`. The options that are on there are
  on in the clip.
- **It is played with no other mod.** What the mod would take from one it needs is not there.

### The scene

`preview.json` is written as the demos the title plays are. [What each value is](../../Docs/mod-api/world.md#modpreviewdata) is in the
reference; here is Grapple Anywhere's, shortened:

```json
{
  "scene": {
    "room": "rooms/crateria/statues_hallway.room",
    "entry_point": "",
    "start": { "x": 330, "y": 171, "facing": "right", "as": "standing" },
    "view": { "x": 202, "y": 21 },
    "equipment": ["grapple_beam"],
    "capacities": { "energy": 199 },
    "amounts": { "energy": 199 },
    "inputs": [
      { "updates": 40, "held": [] },
      { "updates": 3, "held": ["item_select"] },
      { "updates": 20, "held": ["up", "attack"] }
    ],
    "lasts_updates": 63
  },
  "shows_hud": true
}
```

- `inputs` is what is pressed, a stretch at a time; there are 60 updates in a second.
- What is pressed is named as CLASSIC's controls are (`left`, `jump`, `attack`, `item_select`, `angle_up`, `run`). For a mod that gives a control scheme
  they are that scheme's: Redux and GBA Controls have a missile out while `ready` is held.
- `shows_hud` shows the whole screen. Without it the view is close about Samus, which cuts off what is far above or beside her.
- `items` puts another item at a place one lies, by the name the place is remembered by.
- `facts` is what has already happened, as `zebes_awake`.

The same file, in the mod's `Release` folder, is the scene shown once the mod is installed.

## Making one

For a mod in this folder, write `Mods/<mod id>/Release/preview.json` and run

```
pwsh -File Tests/clips.ps1 <mod id>
```

It plays the scene, notes every file of the mod that is read, packs those, and plays the clip back. The clip is written only where nothing
is missing from it and it shows what the whole mod did. Run it again when the mod or its scene changes, and commit the clip with the
change: a check (`AClipIsOfItsModAsItIsNow`) fails while a clip holds a file that is no longer the mod's.

For a mod elsewhere, zip `preview.json` with the files the scene uses, at their paths, and give it the mod's name and `.clip`. All of the mod's
files will do where they come to less than 1 MB.

## How the game plays it

- The Mods page asks each repository what is in its `Mods/clips` as it reads the list of its mods, which tells which mods have a clip
  and how large each is before any is fetched.
- A clip is fetched once the cursor has rested on its mod. It is unpacked beside the player's own mods and never among them:
  nothing is installed or switched on.
- It is played in a game of its own, which is not heard, saves nothing and takes no presses. The mod's code runs there as it does once
  installed, with the same limits.
- A clip with something wrong in it says so in its place, with the file and the line. One that cannot be fetched leaves the mod its pictures.
