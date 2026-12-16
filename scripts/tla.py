#!/usr/bin/env python3
import hashlib
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

USAGE = """Usage:
  python3 scripts/tla.py [--recorded] [spec ...]

Model-checks the TLA+ specs under spec/ with TLC: every spec, or the ones named (Request Lanes).
A config's name says what TLC must find:
  <Spec>.cfg                        holds: no error
  <Spec>.holds.<case>.cfg           holds: no error
  <Spec>.violates.<Inv>[.<n>].cfg   the mutant of <Inv>: <Inv> violated, and only it
Every invariant and property <Spec>.cfg lists has a mutant, and a spec with a <Spec>.cfg has a Reach witness.

spec/tla.tsv records each config's outcome by the SHA-256 of its .tla and .cfg. A config whose content is
recorded is not run again; a run records what TLC found. Commit spec/tla.tsv with the spec.
--recorded runs nothing and fails on content with no outcome recorded, as CI does.

TLC is the jar spec/tools/tla2tools.lock pins, fetched to ~/.local/share/tlaplus/ when missing.
Java is $JAVA_HOME's, else Homebrew's openjdk, else the one on PATH.
The last line: [tla] N configs, N as expected, N failed"""

ROOT = Path(__file__).resolve().parent.parent
SPEC = ROOT / "spec"
RECORD = SPEC / "tla.tsv"
LOCK = SPEC / "tools" / "tla2tools.lock"
GREEN = "Model checking completed. No error has been found."
LISTED = re.compile(r"(?:INVARIANTS?|PROPERTY|PROPERTIES)\s+([\w\s]+?)(?=\n[A-Z]+\b|\Z)")


def tlc_jar():
    lock = json.loads(LOCK.read_text())
    path = Path(os.environ.get("TLA2TOOLS_JAR", Path.home() / ".local/share/tlaplus/tla2tools.jar"))
    if not path.exists():
        path.parent.mkdir(parents=True, exist_ok=True)
        subprocess.run(["curl", "-fsSL", "-o", str(path), lock["url"]], check=True)
    found = hashlib.sha256(path.read_bytes()).hexdigest()
    if found != lock["sha256"]:
        raise SystemExit(f"[tla] {path} has SHA-256 {found}; {LOCK.relative_to(ROOT)} pins {lock['sha256']}")
    return path


def java():
    if os.environ.get("JAVA_HOME"):
        return str(Path(os.environ["JAVA_HOME"]) / "bin" / "java")
    brew = Path("/opt/homebrew/opt/openjdk/bin/java")
    return str(brew) if brew.exists() else "java"


def digest(tla, cfg):
    return hashlib.sha256(tla.read_bytes() + b"\0" + cfg.read_bytes()).hexdigest()


def expected(spec, cfg):
    case = cfg.name[len(spec) + 1:-len(".cfg")].split(".")
    return "breaks " + case[1] if case[0] == "violates" else "holds"


def run_tlc(tla, cfg, tools):
    java_path, jar = tools
    with tempfile.TemporaryDirectory() as meta:
        done = subprocess.run(
            [java_path, f"-Djava.io.tmpdir={meta}", "-cp", str(jar), "tlc2.TLC", "-deadlock", "-workers", "auto", "-metadir", meta, "-config", cfg.name, tla.name],
            cwd=tla.parent, capture_output=True, text=True,
        )
    lines = (done.stdout + done.stderr).splitlines()
    violated = sorted({match.group(1) for line in lines for match in [re.search(r"Invariant (\w+) is violated", line)] if match})
    if violated:
        return "breaks " + ",".join(violated)
    if done.returncode == 0 and any(GREEN in line for line in lines):
        return "holds"
    return "error: " + next((line.strip() for line in lines if "rror" in line), lines[-1].strip() if lines else "no output")


def unmutated(spec, main, configs):
    if not main.exists():
        return []
    listed = set(re.findall(r"\b(\w+)\b", " ".join(LISTED.findall(main.read_text()))))
    mutated = {cfg.name[len(spec) + 1:].split(".")[1] for cfg in configs if cfg.name.startswith(f"{spec}.violates.")}
    problems = [f"{name} has no mutant {spec}.violates.{name}.cfg" for name in sorted(listed - mutated)]
    return problems + ([] if any(name.startswith("Reach") for name in mutated) else ["no Reach witness"])


def main():
    arguments = sys.argv[1:]
    if "-h" in arguments or "--help" in arguments:
        print(USAGE)
        return 0
    recorded_only = "--recorded" in arguments
    named = [argument for argument in arguments if argument != "--recorded"]
    specs = sorted(SPEC.glob("*/*.tla"))
    if named:
        unknown = [name for name in named if not any(tla.stem == name for tla in specs)]
        if unknown:
            print(f"[tla] no spec {', '.join(unknown)} under spec/", file=sys.stderr)
            return 2
        specs = [tla for tla in specs if tla.stem in named]
    record = {}
    if RECORD.exists():
        for line in RECORD.read_text().splitlines():
            path, content, outcome = line.split("\t")
            record[path] = (content, outcome)
    tools = None
    checked = failed = 0
    for tla in specs:
        spec = tla.stem
        main_cfg = tla.with_suffix(".cfg")
        configs = sorted(tla.parent.glob(f"{spec}.cfg")) + sorted(tla.parent.glob(f"{spec}.holds.*.cfg")) + sorted(tla.parent.glob(f"{spec}.violates.*.cfg"))
        for problem in unmutated(spec, main_cfg, configs):
            print(f"FAIL {main_cfg.relative_to(ROOT)}: {problem}")
            failed += 1
        for cfg in configs:
            path = str(cfg.relative_to(ROOT))
            content = digest(tla, cfg)
            outcome = record[path][1] if record.get(path, ("", ""))[0] == content else None
            how = "recorded"
            if outcome is None:
                if recorded_only:
                    print(f"FAIL {path}: no outcome recorded for its content; run python3 scripts/tla.py {spec} and commit spec/tla.tsv")
                    failed += 1
                    checked += 1
                    continue
                tools = tools or (java(), tlc_jar())
                outcome, how = run_tlc(tla, cfg, tools), "ran"
                record[path] = (content, outcome)
                RECORD.write_text("".join(f"{key}\t{value[0]}\t{value[1]}\n" for key, value in sorted(record.items()) if (ROOT / key).exists()))
            checked += 1
            wanted = expected(spec, cfg)
            if outcome == wanted:
                print(f"ok   {path}: {outcome} ({how})")
            else:
                print(f"FAIL {path}: should be '{wanted}', TLC found '{outcome}' ({how})")
                failed += 1
    print(f"[tla] {checked} configs, {checked - failed if failed <= checked else 0} as expected, {failed} failed")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
