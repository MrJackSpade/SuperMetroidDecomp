#!/bin/sh
# Refuses a push that makes a release branch for a patch, and a release tag that is not on its minor version's release
# branch. Every release of a minor version, its patches among them, is made on one branch, release/vX.Y.0: a released
# game reads its mods from that branch of the public repository (ModRepository.ProjectBranch), so a patch tagged on
# another branch is published where no game reads it. On 2026-12-28 v2.2.2 was cut on a new release/v2.2.2, and no 2.2.x
# player was offered the Redux update it carried. The owner, 2026-12-28: "Now update the fucking scripts to block yourself
# from doing stupid fucking shit again".
#
# - A branch release/vX.Y.Z with Z other than 0 is refused. Deleting one is allowed.
# - A release tag vX.Y.Z (not an unstable build's) is refused unless its commit is on the own line (the first parents) of
#   release/vX.Y.0: as this push leaves it, as the local branch has it, or as last fetched.
#
# Run by pre-push, which gives it what git gives it: a line for each ref pushed.
set -eu
zero=0000000000000000000000000000000000000000
pushed=$(cat)
remote=${1:-origin}

while read -r local_ref local_sha remote_ref remote_sha; do
    [ -z "$local_sha" ] && continue
    [ "$local_sha" = "$zero" ] && continue
    case "$remote_ref" in
        refs/heads/release/v*)
            version=${remote_ref#refs/heads/release/v}
            if printf '%s\n' "$version" | grep -Eqx '[0-9]+\.[0-9]+\.[0-9]+'; then
                patch=${version##*.}
                if [ "$patch" != 0 ]; then
                    minor=${version%.*}
                    cat >&2 <<REFUSED
Push blocked: release/v$version is a release branch for a patch. Every release of $minor.x, its patches among them, is made
on release/v$minor.0: released games read their mods from that branch, so a patch on another is published where no game
reads it. Make the patch's commits on release/v$minor.0 and tag them there.
REFUSED
                    exit 1
                fi
            fi
            ;;
        refs/tags/v*)
            tag=${remote_ref#refs/tags/}
            printf '%s\n' "$tag" | grep -Eqx 'v[0-9]+\.[0-9]+\.[0-9]+' || continue
            version=${tag#v}
            branch="release/v${version%.*}.0"
            commit=$(git rev-parse "$local_sha^{commit}")
            lines=""
            for known in "refs/remotes/$remote/$branch" "refs/heads/$branch"; do
                sha=$(git rev-parse -q --verify "$known^{commit}" 2>/dev/null || true)
                [ -n "$sha" ] && lines="$lines $sha"
            done
            while read -r other_local other_sha other_remote other_remote_sha; do
                [ "$other_remote" = "refs/heads/$branch" ] && [ "$other_sha" != "$zero" ] && lines="$lines $other_sha"
            done <<EOF
$pushed
EOF
            found=""
            for line in $lines; do
                if git rev-list --first-parent "$line" | grep -qx "$commit"; then
                    found=yes
                fi
            done
            if [ -z "$found" ]; then
                cat >&2 <<REFUSED
Push blocked: the release tag $tag is on $commit, which is not on $branch's own line. Every release of a minor version,
its patches among them, is tagged on its release/vX.Y.0 branch: released games read their mods from that branch, so a
release tagged on another is published where no game reads it. Make the commits on $branch and tag them there.
REFUSED
                exit 1
            fi
            ;;
    esac
done <<EOF
$pushed
EOF
