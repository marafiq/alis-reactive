import os
import subprocess
import sys
from pathlib import Path

root = Path(__file__).resolve().parent.parent
os.chdir(root)
asked = sys.argv[1:]
if not (len(asked) == 2 and asked[0] == "--scoped-ready"):
    raise SystemExit("usage: state.py --scoped-ready <remote commit>")


def git(*args):
    done = subprocess.run(["git", "--no-optional-locks", *args], stdin=subprocess.DEVNULL, capture_output=True, text=True)
    return done.stdout.rstrip("\n")


def scoped_gate_landed(lane):
    if lane["branch"] != "feature/rewrite" or lane["log"].exists():
        return False
    if git("log", "-1", "--format=%P") != lane["remote_sha"]:
        return False
    head = git("rev-parse", "HEAD")
    fusion = Path(".work/logs") / f"fusion-{head}.log"
    if fusion.is_file() and fusion.read_text().endswith("[gate] the Fusion component path: every check passed.\n"):
        return True
    paths = git("diff", "--name-only", "--no-renames", "HEAD^", "HEAD").splitlines()
    read = Path("spec/tools/check.py").read_text()
    quoted = [path for path in paths if not path.endswith(".md") or any(f"{mark}{Path(path).name}{mark}" in read for mark in "\"'")]
    markdown = Path(".work/logs") / f"markdown-{head}.log"
    return bool(paths) and not quoted and markdown.is_file() and markdown.read_text().endswith("[gate] the Markdown path: every check passed.\n")


def lane_at(remote_sha):
    head = git("rev-parse", "--short=9", "HEAD")
    return {"branch": git("branch", "--show-current") or "detached HEAD", "remote_sha": remote_sha,
            "log": Path(".work/logs") / f"spec-check-{head}.log"}


raise SystemExit(0 if scoped_gate_landed(lane_at(asked[1])) else 1)
