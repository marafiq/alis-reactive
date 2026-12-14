import json
import os
import subprocess
import sys
import time
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

USAGE = """usage: python3 scripts/spec-checks.py [--skip <id,id>]

Runs every check python3 spec/tools/check.py --ci runs, each in its own process and as many at once as the machine has
cores, TLC read from the outcomes spec/STATE.json records, and prints one line:
  spec checks: N of N pass, slowest <id> <s>s; not run: <ids>
then one FAIL line for each check that failed. spec/STATE.json is left as it was. The plants check runs only under
check.py --ci itself, since it reads the other checks' outcomes."""

ROOT = Path(__file__).resolve().parent.parent
CHECK = ROOT / "spec" / "tools" / "check.py"
STATE = ROOT / "spec" / "STATE.json"
NOT_HERE = ("survival", "probes", "plants")


def check_ids():
    listed = subprocess.run([sys.executable, "-B", "-c", "import sys; sys.path.insert(0, 'spec/tools'); import check; print(' '.join(c[0] for c in check.CHECKS))"],
                            cwd=ROOT, capture_output=True, text=True, check=True)
    return listed.stdout.split()


def run(check_id):
    started = time.monotonic()
    done = subprocess.run([sys.executable, "-B", str(CHECK), "--check", check_id, "--recorded"], cwd=ROOT, capture_output=True, text=True, stdin=subprocess.DEVNULL)
    lines = done.stdout.strip().splitlines()
    try:
        outcome = json.loads(lines[-1]) if lines else {"pass": False, "detail": done.stderr.strip()[-400:]}
    except json.JSONDecodeError:
        outcome = {"pass": False, "detail": (done.stdout + done.stderr).strip()[-400:]}
    return check_id, outcome, time.monotonic() - started


def main():
    arguments = sys.argv[1:]
    if arguments in ([], ) or arguments[:1] == ["--skip"] and len(arguments) == 2:
        skipped = set(arguments[1].split(",")) if arguments else set()
    else:
        print(USAGE, file=sys.stderr)
        return 2
    known = check_ids()
    unknown = sorted(skipped - set(known))
    if unknown:
        print(f"spec-checks: {', '.join(unknown)} is no check of spec/tools/check.py", file=sys.stderr)
        return 2
    wanted = [check_id for check_id in known if check_id not in NOT_HERE and check_id not in skipped]
    kept = STATE.read_bytes() if STATE.exists() else None
    started = time.monotonic()
    try:
        with ThreadPoolExecutor(max_workers=os.cpu_count() or 4) as pool:
            outcomes = sorted(pool.map(run, wanted), key=lambda one: -one[2])
    finally:
        if kept is not None and STATE.read_bytes() != kept:
            STATE.write_bytes(kept)
    failed = [(check_id, outcome) for check_id, outcome, _ in outcomes if not outcome.get("pass")]
    not_run = sorted(set(known) - set(wanted))
    slowest = outcomes[0]
    print(f"spec checks: {len(wanted) - len(failed)} of {len(wanted)} pass, slowest {slowest[0]} {round(slowest[2])}s; not run: {', '.join(not_run)}")
    for check_id, outcome in failed:
        print(f"FAIL {check_id}: {str(outcome.get('detail', ''))[:400]}")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
