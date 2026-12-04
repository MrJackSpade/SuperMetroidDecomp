# Super Metroid Rebirth: setting it up

Rebirth is the game written new in Godot. Like Classic, it ships with nothing of the game's own: no ROM, no
pictures, no sound. Its assets are made on your computer from your own ROM, once.

## Windows

1. Unpack the ZIP into a folder of its own.
2. Start `SuperMetroidRebirth.exe`. The first time, a window opens for you to choose your ROM.
3. Wait while the assets are made. A bar shows how far the making has come. Leave the game open until it is done:
   if it is closed part-way, nothing half-made is kept, and the making starts again the next time.
4. The game begins.

The game makes its assets with `SuperMetroidRebirthAssets.exe`, which came beside it; keep the two together. Your
ROM is read and never changed. The game keeps a copy of it beside its assets, in the game's folder, so that a new
version unpacked over this one can make its assets again without asking.

## Android

The game makes its own assets on the device, the first time it starts.

1. Copy your ROM to the device, anywhere its file chooser can reach: `Download`, say.
2. Install the APK and start the game. The device's file chooser opens: choose the ROM. (Leave it without one, and
   any button or a touch of the screen opens it again.)
3. Wait while the assets are made. A bar shows how far the making has come, with the step under way and a count
   that moves with the work. Leave the game open until it is done: if it is closed part-way, nothing half-made is
   kept, and the making starts again the next time.
4. The game begins.

Your ROM is read and never changed. The game keeps a copy of it in its own folder on the device, beside its
assets (`Android/data/org.supermetroid.rebirth/files/Documents`), so that a new version can make its assets again
without asking. Both go with the game when it is uninstalled.

## After an update

A new version may read assets the old one did not write.

- **Windows:** unpacked over the old version, it makes them again from the ROM it kept, the first time it starts.
  Unpacked into a new folder, it asks for the ROM again.
- **Android:** nothing to do. A new version sees that the assets were made by another, and makes them again from
  the ROM it kept, the first time it starts. To have it ask for a ROM again, clear the game's storage in the
  device's settings.
