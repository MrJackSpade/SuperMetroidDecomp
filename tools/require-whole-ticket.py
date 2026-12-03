"""Claude Code PreToolUse hook: refuses a shell command that reads a GitHub ticket's text by any route but
tools/read-ticket.py, and refuses one that cuts that tool's output short.

The owner's rule (2026-12-03): a ticket is read whole, comments and all, before any work on it. In the owner's words:
"you ALWAYS write shit in the fucking comments of tickets, and then you NEVER read it. Which means a ton of work YOU LOG,
doesn't get done correctly". Tickets had been read through filters that kept the body up to a heading, its first
hundreds of characters, or its first lines, and never the comments.

Reading only a ticket's title, state, labels or milestone (`gh issue view N --json title,labels`) is not reading its
text, and is let through. Reads the hook payload on stdin; prints a deny decision for a refused command and nothing
otherwise."""
import json
import re
import sys

#: `gh issue view` as a command line or as a list of arguments in a script.
VIEW = re.compile(r"\bgh(?:\.exe)?[\"']?\s+issue\s+view\b[^\n|;&]*")
VIEW_ARGUMENTS = re.compile(r"[\"']issue[\"']\s*,\s*[\"']view[\"']")

#: A ticket's text read through the API: an issue itself, or its comments.
BY_API = re.compile(r"\bgh(?:\.exe)?[\"']?\s+api\b[^\n|;&]*/issues/\d+(?:/comments)?(?![/\w])")

#: The fields of `--json` that hold a ticket's text.
TEXT_FIELDS = {"body", "comments"}

#: The tool that reads a ticket whole, and what would cut its output short.
TOOL = re.compile(r"tools[\\/]read-ticket\.py")
CUT = re.compile(r"\|\s*(?:head|tail|cut|grep|sed|awk|less|more|Select-Object|Select-String|findstr)\b")


def deny(reason: str) -> None:
    print(json.dumps({"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny", "permissionDecisionReason": reason}}))
    sys.exit(0)


def reads_text(view: str) -> bool:
    """Whether a `gh issue view` command line reads the ticket's text: with no --json it prints the body, and with
    --json it does when the fields asked for include the body or the comments."""
    fields = re.search(r"--json[=\s]+[\"']?([\w,]+)", view)
    if fields is None:
        return True
    return bool(TEXT_FIELDS & set(fields.group(1).split(",")))


def main() -> None:
    payload = json.load(sys.stdin)
    command = (payload.get("tool_input") or {}).get("command") or ""
    if not command:
        return
    whole = "Read a ticket whole, its body and every comment, with `python tools/read-ticket.py N [N ...]`, never cut short (the owner's rule of 2026-12-03, tools/require-whole-ticket.py)."
    for view in VIEW.finditer(command):
        if reads_text(view.group(0)):
            deny(f"Refused: `gh issue view` reads a ticket's text by another route. {whole}")
    if VIEW_ARGUMENTS.search(command):
        deny(f"Refused: a script reads a ticket with `gh issue view`. {whole}")
    for api in BY_API.finditer(command):
        if not re.search(r"(?:-X|--method)\s+(?:PATCH|POST|PUT|DELETE)", api.group(0)):
            deny(f"Refused: `gh api` reads a ticket's text. {whole}")
    for line in command.splitlines():
        if TOOL.search(line) and CUT.search(line):
            deny(f"Refused: the output of tools/read-ticket.py is cut short. {whole}")


if __name__ == "__main__":
    try:
        main()
    except Exception as exception:
        print(f"require-whole-ticket.py failed: {exception!r}", file=sys.stderr)
        sys.exit(2)
