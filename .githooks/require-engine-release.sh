#!/bin/sh
# Refuses a push that moves the engine (the submodule Engine) on main or a release branch to a commit that is no release
# of the engine: one that carries no version tag (vX.Y.Z or vX.Y.Z-unstable.N) in the engine's own repository, as that
# repository has its tags now. A tag only made here and not pushed there does not count. Another branch may name any
# commit, so that work on both is done together. The owner, 2026-12-23, of main having been moved to untagged commits of
# the engine: "The fix is to find a way to stop you from making the fucking mistake in the fucking first place".
#
# Run by pre-push, which gives it what git gives it: a line for each ref pushed.
set -eu
zero=0000000000000000000000000000000000000000

# The engine's commit in a commit of this repository; nothing where it holds the engine as files, or not at all.
engine_of() { git ls-tree "$1" Engine | awk '$2 == "commit" { print $3 }'; }

while read -r local_ref local_sha remote_ref remote_sha; do
    [ -z "$local_sha" ] && continue
    [ "$local_sha" = "$zero" ] && continue
    case "$remote_ref" in
        refs/heads/main | refs/heads/release/*) ;;
        *) continue ;;
    esac
    engine=$(engine_of "$local_sha")
    [ -z "$engine" ] && continue
    if [ "$remote_sha" != "$zero" ] && git cat-file -e "$remote_sha^{commit}" 2>/dev/null && [ "$(engine_of "$remote_sha")" = "$engine" ]; then
        continue
    fi
    address=$(git config --blob "$local_sha:.gitmodules" submodule.Engine.url)
    tags=$(git ls-remote --tags "$address")
    if ! printf '%s\n' "$tags" | grep -Eq "^$engine[[:space:]]+refs/tags/v[0-9]+\.[0-9]+\.[0-9]+(-unstable\.[0-9]+)?(\^\{\})?\$"; then
        cat >&2 <<REFUSED
Push blocked: ${remote_ref#refs/heads/} would take the engine at $engine, which is no release of the engine.
$address has no version tag on it. main and the release branches take releases of the engine alone.
Release the engine first (tag it with its release notes, and push the tag), then move Engine to the tag's commit.
REFUSED
        exit 1
    fi
done
