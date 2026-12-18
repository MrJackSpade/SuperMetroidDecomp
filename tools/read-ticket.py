"""Prints GitHub tickets whole: for each number given, its title, state, labels and milestone, its whole body, and every
comment on it in order, each with who wrote it and when. Nothing is cut short.

The owner's rule (2026-12-03): a ticket is read whole, comments and all, before any work on it. In the owner's words:
"you ALWAYS write shit in the fucking comments of tickets, and then you NEVER read it. Which means a ton of work YOU LOG,
doesn't get done correctly". The hook tools/require-whole-ticket.py refuses every other way of reading one.

Usage: python tools/read-ticket.py 4378 [4380 ...]"""
import json
import subprocess
import sys


def read(number: str) -> str:
    fields = "number,title,state,labels,milestone,body,comments"
    shown = subprocess.run(["gh", "issue", "view", number, "--json", fields], capture_output=True, text=True, encoding="utf-8")
    if shown.returncode != 0:
        raise RuntimeError(f"gh issue view {number} failed ({shown.returncode}): {shown.stderr.strip()}")
    ticket = json.loads(shown.stdout)
    labels = ", ".join(label["name"] for label in ticket["labels"]) or "none"
    milestone = ticket["milestone"]["title"] if ticket["milestone"] else "none"
    lines = [
        f"==== #{ticket['number']} {ticket['title']}",
        f"state: {ticket['state']}   labels: {labels}   milestone: {milestone}",
        "",
        ticket["body"] or "(no body)",
    ]
    comments = ticket["comments"]
    lines.append("")
    lines.append(f"---- {len(comments)} comment(s)")
    for index, comment in enumerate(comments, 1):
        lines.append("")
        lines.append(f"---- comment {index} of {len(comments)}: {comment['author']['login']}, {comment['createdAt']}")
        lines.append(comment["body"])
    lines.append(f"==== end of #{ticket['number']}")
    return "\n".join(lines)


def main() -> int:
    if len(sys.argv) < 2:
        print("Usage: python tools/read-ticket.py NUMBER [NUMBER ...]", file=sys.stderr)
        return 2
    try:
        sys.stdout.reconfigure(encoding="utf-8")
        for number in sys.argv[1:]:
            print(read(number.lstrip("#")))
            print()
        return 0
    except Exception as exception:
        print(repr(exception), file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
