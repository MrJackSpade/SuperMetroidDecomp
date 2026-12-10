#!/usr/bin/env bash
# Builds the engine the Android game runs on: Godot's C# Android release engine (libgodot_android.so, arm64), from
# Godot's own source at a release tag with this project's patches applied, as Godot builds its official one
# (godot-build-scripts' build-android: production=yes debug_symbols=yes module_mono_enabled=yes, with Swappy).
# The release workflow keeps it as a GitHub release of its own and puts it into the official export templates'
# Android build template in place of Godot's (tools/release.py swap-android-engine); see docs/releases.md, "The
# Android engine is our own build" (#4796).
#
# Usage: tools/godot-engine/build-android.sh <Godot tag, e.g. 4.7.2-stable> <output folder>
# Needs git, Python 3 and ANDROID_HOME with the SDK's cmdline-tools: Godot's build installs the NDK it pins itself.
# Writes libgodot_android.so (stripped, as Godot ships it), libgodot_android.so.debug (its symbols, for reading
# a crash's backtrace), libc++_shared.so (from the same NDK) and BUILD.txt (what it was built from).
set -euo pipefail

tag="$1"
out="$(mkdir -p "$2" && cd "$2" && pwd)"
here="$(cd "$(dirname "$0")" && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

git clone --quiet --depth 1 --branch "$tag" https://github.com/godotengine/godot.git "$work/godot"
cd "$work/godot"
for patch in "$here"/patches/*.patch; do
  git apply --verbose "$patch"
done

# SCons as Godot's own CI pins it (.github/actions/godot-deps), in a Python of its own (Ubuntu's own takes no pip
# installs), and Swappy as Godot pins it for Android.
python3 -m venv "$work/python"
source "$work/python/bin/activate"
python3 -m pip install --quiet scons==4.10.1
python3 misc/scripts/install_swappy_android.py

# BUILD_NAME marks the engine as ours in its version string, which the game's log prints first.
BUILD_NAME=rebirth scons -j"$(nproc)" platform=android arch=arm64 target=template_release \
  production=yes debug_symbols=yes module_mono_enabled=yes verbose=no progress=no

libs=platform/android/java/lib/libs/release/arm64-v8a
ndk_version="$(python3 -c 'import re; print(re.search(r"def get_ndk_version\(\):\s*return \"([^\"]+)\"", open("platform/android/detect.py").read()).group(1))')"
objcopy="$ANDROID_HOME/ndk/$ndk_version/toolchains/llvm/prebuilt/linux-x86_64/bin/llvm-objcopy"
"$objcopy" --only-keep-debug "$libs/libgodot_android.so" "$out/libgodot_android.so.debug"
"$objcopy" --strip-all --add-gnu-debuglink="$out/libgodot_android.so.debug" "$libs/libgodot_android.so" "$out/libgodot_android.so"
cp "$libs/libc++_shared.so" "$out/libc++_shared.so"

{
  echo "Godot $tag ($(git rev-parse HEAD)), NDK $ndk_version, BUILD_NAME=rebirth"
  for patch in "$here"/patches/*.patch; do
    echo "patch $(basename "$patch") $(sha256sum "$patch" | cut -d' ' -f1)"
  done
} > "$out/BUILD.txt"
cat "$out/BUILD.txt"
