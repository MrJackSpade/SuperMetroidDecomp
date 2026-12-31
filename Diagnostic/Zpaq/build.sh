#!/bin/sh
# Compiles libzpaq and the diagnostic's bridge to it into a static library, libzpaq.a, which the Linux diagnostic links
# in (#5893), as build.cmd does zpaq.lib for the Windows one. Usage: build.sh <output folder>. Needs a C++ compiler (c++).
# libzpaq is told it is on Unix (-Dunix), and on any machine but x86-64 not to make x86 code as it runs (-DNOJIT).
set -e
out="$1"
if [ -z "$out" ]; then
    echo "Usage: build.sh <output folder>" >&2
    exit 2
fi
here="$(dirname "$(readlink -f "$0")")"
flags="-O2 -fPIC -DNDEBUG -w -Dunix"
case "$(uname -m)" in
    x86_64) ;;
    *) flags="$flags -DNOJIT" ;;
esac
mkdir -p "$out"
c++ $flags -c "$here/libzpaq.cpp" -o "$out/libzpaq.o"
c++ $flags -c "$here/ZpaqBridge.cpp" -o "$out/ZpaqBridge.o"
rm -f "$out/libzpaq.a"
ar rcs "$out/libzpaq.a" "$out/libzpaq.o" "$out/ZpaqBridge.o"
