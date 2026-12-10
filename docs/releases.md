# Tagged application releases

Push a tag such as `v1.0.0` or `v1.1.0-rc.1` to run `.github/workflows/release.yml`.
The workflow builds the tagged source, stages the download in a draft GitHub
Release, and publishes it only after the build and asset checks pass. Tags with a
suffix become prereleases. Ordinary branch pushes and pull requests do not publish.

Downloads are Rebirth for Windows (`SuperMetroid-Rebirth-windows-x64.zip`), for Linux
(`SuperMetroid-Rebirth-linux-x86_64.tar.gz`, a tar so that its two programs keep their leave to run, #4708) and
for Android (`SuperMetroid-Rebirth-android-arm64.apk`), and `SHA256SUMS.txt`. None contains a ROM or extracted
game resources. Players supply their ROM at first launch.

Packaging checks: `python -m unittest discover -s tests -p test_release.py` checks what
each build must carry and that no archive holds private game data or signing material.

A tag push runs it and publishes. Started by hand (`workflow_dispatch`) it builds the same
artifacts and publishes nothing: they are left on the run, for trying a build before it is
tagged. The repository has no other workflow. Tag builds require the persistent signing secrets.

## The Android engine is our own build

The Android game does not run on Godot's official engine. The owner's decision, 2026-12-09: Godot's
bugs that crash the game are fixed by us, in our own fork of Godot, and are not taken to Godot.
Godot closed the report of the first one unworked (godotengine/godot#122724).

- The fork is [MrJackSpade/godot](https://github.com/MrJackSpade/godot). Its branch `rebirth-4.7.2`
  (the fork's default) is Godot's `4.7.2-stable` with our fixes as commits, and a workflow of its
  own in place of Godot's CI (`.github/workflows/rebirth_android_engine.yml`).
  - The 2D renderer's light buffer and item buffers are copied with `glBufferSubData`, never mapped
    (#4796). Godot mapped them with `glMapBufferRange` and copied into the mapping unchecked; the
    Retroid Pocket Classic's Adreno driver gave no mapping (null) and the game crashed as play began.
    Godot's Web build already uploads these buffers this way.
- A pushed `rebirth-*` tag in the fork builds Godot's C# Android release engine
  (`libgodot_android.so`, arm64) from that commit as Godot builds its official one (production,
  debug symbols, the C# module, Swappy frame pacing, Godot's pinned NDK), and publishes it as the
  tag's release: the engine stripped as Godot ships it, its symbols (`libgodot_android.so.debug`),
  `libc++_shared.so` from the same NDK, `BUILD.txt` and `SHA256SUMS.txt`. The engine's version
  string carries `rebirth` (Godot's `BUILD_NAME`), which the game's log prints first. This project's
  workflow builds no engine.
- `release.yml` names the fork's release it uses (`ANDROID_ENGINE_RELEASE`), downloads its two
  libraries and checks them against `tools/android-engine.sha256`. `python tools/release.py
  swap-android-engine <android_source.zip> <folder>` then puts them into the official export
  templates' Android build template, in place of Godot's arm64 libraries in
  `libs/release/godot-lib.template_release.aar`, before the Android export, whose gradle build is
  made from that template. Only the release engine is ours: an export with `--export-debug` would
  use Godot's debug engine.
- Read a native crash's backtrace against `libgodot_android.so.debug` from the fork's release the
  APK used (`llvm-symbolizer --obj=libgodot_android.so.debug <address>`).
- A local Android export carries our engine when the local templates have had it swapped in:
  `gh release download <release> --repo MrJackSpade/godot --pattern 'lib*.so' -D <folder>`, then the
  same swap into `%APPDATA%\Godot\export_templates\<version>\android_source.zip`. Reinstalling
  Godot's templates undoes it.
- A new engine fix: commit it to the fork's branch, push the next tag (`rebirth-4.7.2-2`), and when
  its release is built, set `ANDROID_ENGINE_RELEASE` to it and `tools/android-engine.sha256` to its
  `SHA256SUMS.txt` lines for the two libraries.
- Moving to a new Godot release: a new branch in the fork from Godot's tag (`rebirth-4.8`) with our
  commits carried onto it (a fix Godot has made itself is dropped), Godot's CI files removed and our
  workflow kept, then the same tag, `ANDROID_ENGINE_RELEASE` and checksums here, with `GODOT_RELEASE`
  and the templates' folder name.

## One-time GitHub configuration

Repository Actions secrets:

- `ANDROID_KEYSTORE_BASE64`: base64 bytes of the existing compatible Android keystore.
- `ANDROID_KEY_ALIAS`, `ANDROID_KEY_PASSWORD`, `ANDROID_STORE_PASSWORD`: signing identity.
- `DISCORD_RELEASES_WEBHOOK_URL`: webhook created in the Discord **releases** channel.
- `DISCORD_TEST_RELEASES_WEBHOOK_URL`: webhook created in the Discord **test releases** channel.

Repository Actions variables `DISCORD_RELEASES_CHANNEL_ID` and `DISCORD_TEST_RELEASES_CHANNEL_ID`
identify those channels. A full release (`v1.2.0`) is announced in the releases channel; a test
release, any tag with a pre-release suffix (`v1.2.12-test.7`), in the test releases channel.
The notifier additionally verifies server `1547270817312809112` before sending.
Keep the keystore backed up privately. The workflow decodes it into a temporary file,
passes passwords using MSBuild's `env:` mechanism, and deletes its temporary copy in
`finally`. No secret belongs in a workflow file, Git commit, release asset, or log.

This workflow does not submit the APK to an app store.
Android version codes use the workflow run number plus one (reruns retain the same code).
Keep using this workflow for monotonically increasing codes; recreating it with a reset
run counter would require choosing a higher code before shipping another update.

## Discord delivery and retries

The announcement runs in the publishing job after release publication. It uses a
separate webhook from the commit-update tracker, disables mentions/link embeds, and
waits for Discord's message receipt. It reports the release link and both target platforms.
Missing configuration or a failed send makes the job fail visibly while keeping the
already-published GitHub release available.

The release body keeps a hidden `discord-release` JSON comment recording the send intent
and then the confirmed message ID. Rerunning a completed release updates that message
instead of posting another one. Published binaries are not overwritten on a rerun.
If the receipt remains `pending`, delivery is uncertain and automatic retries stop:

1. Inspect the release's channel for the exact tagged release link.
2. If it arrived, edit the hidden receipt to `status: "sent"` and add its
   `message_id`, retaining the `webhook_id` and `run_id` fields.
3. Only after confirming no message arrived, remove that pending comment and rerun.

Do not delete a sent receipt or replace the webhook to bypass reconciliation. A webhook
cannot make sending to Discord and saving the GitHub receipt one atomic transaction.

Actions permissions are read-only for builds; only the publishing job receives
`contents: write`. Credentials are scoped to their signing/notification steps, and official
actions are pinned to commit SHAs. Anyone allowed to push release tags can execute release
code with these credentials; restrict release-tag creation to trusted maintainers.

References: [GitHub tag triggers](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows),
[Android signing properties](https://learn.microsoft.com/en-us/dotnet/maui/android/deployment/publish-cli?view=net-maui-10.0),
and [Discord webhook receipts](https://docs.discord.com/developers/resources/webhook).
