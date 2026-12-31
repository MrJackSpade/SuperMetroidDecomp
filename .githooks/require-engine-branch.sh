#!/bin/sh
# Refuses a push that moves the engine (the submodule Engine) on main or a release branch to a commit that is not on the
# engine's branch of the same name, in the engine's own repository as it is now: main takes the engine's main, and
# release/vX.Y.0 the engine's release/vX.Y.0, which is cut from the engine commit that release was made with and takes
# that release's engine fixes. A commit only made here and not pushed there does not count. Another branch may name any
# commit, so that work on both is done together.
# The owner, 2026-12-30: "Build and enforce engine forking into the code so that all releases use an engine release and
# all mains use engin emain", and asked whether tags are no longer required, the matching branch being the rule: "yes".
# (It takes the place of the rule of 2026-12-23 that main and the release branches take only tagged engine commits.)
#
# Run by pre-push, which gives it what git gives it: a line for each ref pushed.
set -eu
zero=0000000000000000000000000000000000000000

# The engine's commit in a commit of this repository; nothing where it holds the engine as files, or not at all.
engine_of() { git ls-tree "$1" Engine | awk '$2 == "commit" { print $3 }'; }

top=$(git rev-parse --show-toplevel)

while read -r local_ref local_sha remote_ref remote_sha; do
    [ -z "$local_sha" ] && continue
    [ "$local_sha" = "$zero" ] && continue
    case "$remote_ref" in
        refs/heads/main | refs/heads/release/*) ;;
        *) continue ;;
    esac
    branch=${remote_ref#refs/heads/}
    engine=$(engine_of "$local_sha")
    [ -z "$engine" ] && continue
    if [ "$remote_sha" != "$zero" ] && git cat-file -e "$remote_sha^{commit}" 2>/dev/null && [ "$(engine_of "$remote_sha")" = "$engine" ]; then
        continue
    fi
    address=$(git config --blob "$local_sha:.gitmodules" submodule.Engine.url)
    if ! git -C "$top/Engine" rev-parse --git-dir >/dev/null 2>&1; then
        echo "Push blocked: $branch moves the engine, and the submodule Engine is not checked out here to read the engine's history. Run git submodule update --init Engine first." >&2
        exit 1
    fi
    if ! git -C "$top/Engine" fetch --quiet "$address" "refs/heads/$branch" 2>/dev/null; then
        cat >&2 <<REFUSED
Push blocked: $branch would take the engine at $engine, but $address has no branch $branch.
main takes the engine's main, and a release branch the engine's branch of the same name. Cut the engine's $branch from
the engine commit the release was made with, push it, and put the release's engine changes there.
REFUSED
        exit 1
    fi
    if ! git -C "$top/Engine" merge-base --is-ancestor "$engine" FETCH_HEAD 2>/dev/null; then
        cat >&2 <<REFUSED
Push blocked: $branch would take the engine at $engine, which is not on the engine's $branch in $address.
main takes the engine's main, and a release branch the engine's branch of the same name. Push the engine commit to the
engine's $branch first, then move Engine to it.
REFUSED
        exit 1
    fi
done
