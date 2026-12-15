#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
[ ! -d "${ALIS_TOOLCHAIN:-$HOME/.local/share/alis-toolchain}" ] || . scripts/toolchain-env.sh

repo="$(pwd -P)"
tests_folder="tests/Alis.Reactive.Conformance.PlaywrightTests"
trees_at_once=4

usage() {
  cat >&2 <<'USAGE'
usage: scripts/mutants.sh --rows <file> [--rows <file>]... [--check] [--minutes <m>]
       scripts/mutants.sh --all [--check] [--minutes <m>]
       scripts/mutants.sh --resume <pass folder> [--minutes <m>]

Plants each mutant row in a throwaway worktree, runs the row's test and says whether the test caught it. A row is one
JSON object a line, in the mutants.jsonl beside the tests it serves, as Vendors/Bench/mutants.jsonl under
tests/Alis.Reactive.Conformance.PlaywrightTests/:
  {"id": "...", "test": "M3_F1.X8_27_2", "file": "...", "replace": "...", "with": "..."}
  test     the promise constant of the test that must catch the row, as a test writes it after Promises.
  file     a path under Alis.Reactive/, Alis.Reactive.Assets/, Alis.Reactive.Analyzers/, Alis.Reactive.Native/,
           Alis.Reactive.Fusion/ or Alis.Reactive.OpenTelemetry/
  replace  found there exactly once; with is the planted form of the promise's defect
--all takes every mutants.jsonl under that folder; a path given to --rows is read from the repository's root.

Before it plants, a pass refuses a line that is no such row, two rows with one id, a test the World declares no
promise constant for, a file outside the six folders, and two rows with the same file, replace and with. Then it holds
the build lock (scripts/one-build.sh) for the whole pass and judges the tree it is run in, HEAD with its uncommitted
changes, planting only in up to four throwaway worktrees it makes of that tree and removes, each after reading its git
status:
  1. the rows, ordered by file, shared among the trees;
  2. the opening control: each tree runs its rows' tests unplanted, the trees at once;
  3. each row planted alone in its tree and its test run (scripts/playwright.sh --test), a build of its own for each
     plant, the file restored after it;
  4. the closing control: the opening control again, the trees at once.
A red control voids the pass and names the rows whose test was red unplanted. A row whose text is not found exactly
once in its file, or whose plant the build refuses, has no verdict, and is named.
  [mutants] N rows, C caught, E escaped                      every row judged, each escape named on a line before it
  [mutants] N rows, C caught, E escaped, F with no verdict   each row with no verdict named on a line before it

  --check     read the rows and count each replace in its file; nothing is built or planted
  --minutes   take no new row after that many minutes (100 by default), close with the control and print how to
              resume; a session that was interrupted before its closing control leaves its rows to the next
  --resume    go on with a pass from the folder it printed; the session opens with a control of its own

A pass writes .work/logs/mutants-<stamp>/: rows.jsonl, judged (the commit), each session's logs and verdicts, and at
its end caught.txt and escaped.txt, one id a line.
Exit: 0 every row caught; 1 every row judged and some escaped; 2 refused, nothing planted; 3 a void pass, a row with
no verdict, or a tree that held a change at its end; 5 stopped at --minutes, with rows left.
USAGE
  exit 2
}

refuse() {
  echo "[mutants] REFUSED: $1" >&2
  exit 2
}

rows_tool() {
  python3 -I - "$@" <<'PY'
import json
import pathlib
import posixpath
import re
import sys

FROZEN = ("Alis.Reactive/", "Alis.Reactive.Assets/", "Alis.Reactive.Analyzers/", "Alis.Reactive.Native/",
          "Alis.Reactive.Fusion/", "Alis.Reactive.OpenTelemetry/")
KEYS = ("id", "test", "file", "replace", "with")
ID = re.compile(r"[A-Za-z0-9][A-Za-z0-9._-]*")
CONSTANT = re.compile(r"[A-Za-z_][A-Za-z0-9_]*\.[A-Za-z_][A-Za-z0-9_]*")
PROMISES = pathlib.Path("tests/Alis.Reactive.Conformance.World/Promises.g.cs")
CHEAP = (".ts", ".js", ".mjs", ".css")


def say(line, stream=sys.stdout):
    print(f"[mutants] {line}", file=stream, flush=True)


def text_of(path):
    return path.read_bytes().decode("utf-8")


def declared_constants():
    constants, owner = {}, None
    for line in text_of(PROMISES).splitlines():
        opened = re.search(r"\bstatic class (\w+)", line)
        if opened and opened.group(1) != "Promises":
            owner = opened.group(1)
        constant = re.search(r'\bconst string (\w+) = "([^"]*)"', line)
        if constant and owner:
            constants[f"{owner}.{constant.group(1)}"] = constant.group(2)
    return constants


def read_rows(files):
    constants = declared_constants()
    rows, problems, id_at, plant_at = [], [], {}, {}
    for name in files:
        path = pathlib.Path(name)
        if not path.is_file():
            problems.append(f"{name}: no file of rows")
            continue
        for number, line in enumerate(text_of(path).splitlines(), 1):
            where = f"{name}:{number}"
            try:
                row = json.loads(line)
            except json.JSONDecodeError as error:
                problems.append(f"{where}: no JSON object ({error.msg}); a row is one object a line")
                continue
            if not isinstance(row, dict) or sorted(row) != sorted(KEYS) or not all(isinstance(row[key], str) for key in KEYS):
                problems.append(f"{where}: a row is one object of five strings, {', '.join(KEYS)}")
                continue
            row_id, test, file = row["id"], row["test"], row["file"]
            if not ID.fullmatch(row_id):
                problems.append(f"{where}: '{row_id}' is no id; an id is letters, digits, dots, underscores and hyphens")
            elif row_id in id_at:
                problems.append(f"{where}: {row_id} is the id of the row at {id_at[row_id]} too")
            id_at.setdefault(row_id, where)
            if not CONSTANT.fullmatch(test) or test not in constants:
                problems.append(f"{where}: {row_id}'s test '{test}' is no promise constant {PROMISES} declares")
            if file != posixpath.normpath(file) or file.startswith(("/", "../")) or "\\" in file:
                problems.append(f"{where}: {row_id}'s file '{file}' is no plain path from the repository's root")
            elif not file.startswith(FROZEN):
                problems.append(f"{where}: {row_id}'s file {file} is outside the six folders a mutant is planted in, {', '.join(FROZEN)}")
            if not row["replace"]:
                problems.append(f"{where}: {row_id}'s replace is empty")
            elif row["replace"] == row["with"]:
                problems.append(f"{where}: {row_id}'s with is the text it replaces, so it plants nothing")
            plant = (file, row["replace"], row["with"])
            if plant in plant_at:
                problems.append(f"{where}: {row_id} plants what {plant_at[plant]} plants, the same file, replace and with")
            plant_at.setdefault(plant, f"{row_id} at {where}")
            rows.append(row)
    if not rows and not problems:
        problems.append(f"{' '.join(files)} holds no row")
    if problems:
        for problem in problems:
            say(f"REFUSED: {problem}", sys.stderr)
        say(f"{len(problems)} {'problem' if len(problems) == 1 else 'problems'} in the rows; nothing planted", sys.stderr)
        sys.exit(2)
    return sorted(rows, key=lambda row: row["file"])


def times_found(root, row):
    path = root / row["file"]
    return text_of(path).count(row["replace"]) if path.is_file() else 0


def rows_of(folder):
    return [json.loads(line) for line in text_of(folder / "rows.jsonl").splitlines()]


def verdicts_in(path, judged):
    for line in text_of(path).splitlines():
        row_id, verdict, detail = line.split("\t", 2)
        judged[row_id] = (verdict, detail)


def judged_of(folder):
    judged = {}
    verdicts_in(folder / "unfound", judged)
    for session in sorted(folder.glob("session-*"), key=lambda path: int(path.name.split("-")[1])):
        if (session / "closed").exists():
            for verdicts in sorted(session.glob("verdicts-*")):
                verdicts_in(verdicts, judged)
    return judged


def check(files):
    rows = read_rows(files)
    unfound = [(row, times_found(pathlib.Path("."), row)) for row in rows]
    unfound = [(row, found) for row, found in unfound if found != 1]
    for row, found in unfound:
        say(f"NO VERDICT: {row['id']}: the text to replace is found {found} times in {row['file']}")
    say(f"{len(rows)} rows checked, {len(rows) - len(unfound)} found once in their file; none planted")
    sys.exit(3 if unfound else 0)


def start(folder, files):
    rows = read_rows(files)
    folder = pathlib.Path(folder)
    (folder / "rows.jsonl").write_bytes("".join(json.dumps(row, ensure_ascii=False) + "\n" for row in rows).encode("utf-8"))
    lines = []
    for row in rows:
        found = times_found(pathlib.Path("."), row)
        if found != 1:
            lines.append(f"{row['id']}\tno verdict\tthe text to replace is found {found} times in {row['file']}\n")
    (folder / "unfound").write_bytes("".join(lines).encode("utf-8"))


def plan(folder, session, trees):
    folder, session = pathlib.Path(folder), pathlib.Path(session)
    judged = judged_of(folder)
    groups = {}
    for row in rows_of(folder):
        if row["id"] not in judged:
            groups.setdefault(row["file"], []).append(row)
    promise_of = declared_constants()
    loads = [[0, tree, []] for tree in range(1, int(trees) + 1)]
    cost = lambda file: len(groups[file]) * (1 if file.endswith(CHEAP) else 3)
    for file in sorted(groups, key=lambda file: (-cost(file), file)):
        lightest = min(loads, key=lambda load: (load[0], load[1]))
        lightest[0] += cost(file)
        lightest[2].append(file)
    used = 0
    for _, tree, files in loads:
        if not files:
            continue
        used += 1
        rows = [row for file in sorted(files) for row in groups[file]]
        (session / f"plan-{tree}").write_text("".join(row["id"] + "\n" for row in rows), encoding="utf-8")
        (session / f"control-{tree}").write_text("".join(promise_of[test] + "\n" for test in sorted({row["test"] for row in rows})), encoding="utf-8")
    print(used)


def plant(tree, folder, row_id, backup):
    row = next(row for row in rows_of(pathlib.Path(folder)) if row["id"] == row_id)
    path = pathlib.Path(tree) / row["file"]
    text = text_of(path) if path.is_file() else ""
    found = text.count(row["replace"])
    print(f"{row['file']}\t{row['test']}\t{found}")
    if found != 1:
        sys.exit(3)
    pathlib.Path(backup).write_bytes(path.read_bytes())
    path.write_bytes(text.replace(row["replace"], row["with"], 1).encode("utf-8"))


def red(folder, session, tree, log):
    text = text_of(pathlib.Path(log))
    folder, session = pathlib.Path(folder), pathlib.Path(session)
    planned = set(text_of(session / f"plan-{tree}").split())
    rows = [row for row in rows_of(folder) if row["id"] in planned]
    run = re.search(r"^\[playwright:runner\] log: (.+)/run\.log$", text, re.M)
    listed = pathlib.Path(run.group(1)) / "tests.tsv" if run else None
    promise_of = {}
    if listed is not None and listed.is_file():
        for line in text_of(listed).splitlines():
            cells = line.split("\t")
            if len(cells) >= 3:
                promise_of[(cells[1], cells[2])] = cells[0]
    constant_of = {value: constant for constant, value in declared_constants().items()}
    for case in re.findall(r"^\[playwright:result\] (?:failed \([^)]*\)|selected and not run): (.+)$", text, re.M):
        named = re.fullmatch(r"([^(]+?)(?:\(.*\))?\.([^.()]+)", case)
        constant = constant_of.get(promise_of.get((named.group(1), named.group(2)), "")) if named else None
        ids = [row["id"] for row in rows if row["test"] == constant]
        say(f"RED UNPLANTED: {', '.join(ids) or 'no row'}: {constant or 'a test no row names'}, {case}")


def summary(folder):
    folder = pathlib.Path(folder)
    rows = rows_of(folder)
    judged = judged_of(folder)
    kind = lambda verdict: [row for row in rows if judged.get(row["id"], ("", ""))[0] == verdict]
    caught, escaped, unjudged = kind("caught"), kind("escaped"), kind("no verdict")
    left = [row for row in rows if row["id"] not in judged]
    for row in escaped:
        say(f"ESCAPED: {row['id']}: {row['test']} passed with {row['file']} planted ({judged[row['id']][1]})")
    for row in unjudged:
        say(f"NO VERDICT: {row['id']}: {judged[row['id']][1]}")
    if left:
        say(f"{len(rows) - len(left)} of {len(rows)} rows judged, {len(left)} left; go on with: scripts/mutants.sh --resume {folder}")
        sys.exit(5)
    (folder / "caught.txt").write_text("".join(row_id + "\n" for row_id in sorted(row["id"] for row in caught)), encoding="utf-8")
    (folder / "escaped.txt").write_text("".join(row_id + "\n" for row_id in sorted(row["id"] for row in escaped)), encoding="utf-8")
    line = f"{len(rows)} rows, {len(caught)} caught, {len(escaped)} escaped"
    say(line + (f", {len(unjudged)} with no verdict" if unjudged else ""))
    sys.exit(3 if unjudged else 1 if escaped else 0)


command, arguments = sys.argv[1], sys.argv[2:]
if command == "refusals":
    read_rows(arguments)
elif command == "check":
    check(arguments)
elif command == "start":
    start(arguments[0], arguments[1:])
elif command == "plan":
    plan(*arguments)
elif command == "plant":
    plant(*arguments)
elif command == "red":
    red(*arguments)
elif command == "summary":
    summary(*arguments)
PY
}

arguments=("$@")
rows=()
all=0
check=0
resume=""
minutes=100
while [ "$#" -gt 0 ]; do
  case "$1" in
    --rows) [ "$#" -ge 2 ] || usage; rows+=("$2"); shift 2 ;;
    --all) all=1; shift ;;
    --check) check=1; shift ;;
    --resume) [ "$#" -ge 2 ] || usage; resume="$2"; shift 2 ;;
    --minutes) [ "$#" -ge 2 ] || usage; minutes="$2"; shift 2 ;;
    *) usage ;;
  esac
done
modes=$all
[ "${#rows[@]}" -eq 0 ] || modes=$((modes + 1))
[ -z "$resume" ] || modes=$((modes + 1))
[ "$modes" -eq 1 ] || usage
[ -z "$resume" ] || [ "$check" -eq 0 ] || usage
[[ "$minutes" =~ ^[1-9][0-9]*$ ]] || refuse "--minutes takes a whole number of minutes, and '$minutes' is not one."

if [ "$all" -eq 1 ]; then
  while IFS= read -r rows_file; do
    rows+=("$rows_file")
  done < <(find "$tests_folder" -name mutants.jsonl -not -path "*/bin/*" -not -path "*/obj/*" | LC_ALL=C sort)
  [ "${#rows[@]}" -gt 0 ] || refuse "$tests_folder holds no mutants.jsonl."
fi

if [ "$check" -eq 1 ]; then
  rows_tool check "${rows[@]}"
  exit 0
fi

if [ -z "$resume" ]; then
  rows_tool refusals "${rows[@]}"
else
  [ -f "$resume/rows.jsonl" ] && [ -f "$resume/judged" ] && [ -f "$resume/unfound" ] \
    || refuse "$resume holds no pass: its rows.jsonl, judged or unfound is missing."
  [ ! -f "$resume/void" ] || refuse "the pass in $resume is void ($(cat "$resume/void")); a void pass is run again, never resumed."
fi
node_modules="$(cd node_modules 2>/dev/null && pwd -P)" \
  || refuse "no node_modules here, and each throwaway tree's build reads it; link the lane's: ln -s <lane>/node_modules node_modules"

if [ -z "${ALIS_BUILD_LOCK:-}" ]; then
  [ -x scripts/one-build.sh ] || refuse "scripts/one-build.sh is missing, and a pass holds the build lock through it."
  exec scripts/one-build.sh "$repo/scripts/mutants.sh" "${arguments[@]}"
fi

judge_the_tree() {
  local index tree
  index="$pass/index"
  GIT_INDEX_FILE="$index" git read-tree HEAD
  GIT_INDEX_FILE="$index" git add -A -- . ':(exclude)node_modules'
  tree="$(GIT_INDEX_FILE="$index" git write-tree)"
  rm -f "$index"
  if [ "$tree" = "$(git rev-parse 'HEAD^{tree}')" ]; then
    git rev-parse HEAD > "$pass/judged"
    echo "[mutants] judging HEAD, $(git rev-parse --short HEAD)"
  else
    git commit-tree "$tree" -p HEAD -m "The tree scripts/mutants.sh judged: HEAD with its uncommitted changes" > "$pass/judged"
    echo "[mutants] judging HEAD, $(git rev-parse --short HEAD), with its uncommitted changes, as $(cut -c1-9 "$pass/judged")"
  fi
}

if [ -z "$resume" ]; then
  pass="$repo/.work/logs/mutants-$(date +%Y%m%d-%H%M%S)-$$"
  mkdir -p "$pass"
  judge_the_tree
  rows_tool start "$pass" "${rows[@]}"
else
  pass="$(cd "$resume" && pwd -P)"
  git cat-file -e "$(cat "$pass/judged")^{commit}" 2>/dev/null || refuse "the commit the pass in $resume judged is gone."
  echo "[mutants] going on with the pass in $pass, judging $(cut -c1-9 "$pass/judged")"
fi
judged="$(cat "$pass/judged")"

session_number=1
while [ -e "$pass/session-$session_number" ]; do session_number=$((session_number + 1)); done
session="$pass/session-$session_number"
mkdir -p "$session"
used="$(rows_tool plan "$pass" "$session" "$trees_at_once")"
if [ "$used" -eq 0 ]; then
  touch "$session/closed"
  rows_tool summary "$pass"
  exit 0
fi

trees=""
trees_made=0
held_a_change=0
workers=()

stop_tree() {
  local child
  for child in $(pgrep -P "$1" || true); do stop_tree "$child"; done
  kill "$1" 2>/dev/null || true
}

restore_plant() {
  local planted="$session/tree-$1.planted" backup="$session/tree-$1.backup" file
  [ -f "$planted" ] || return 0
  file="$trees/tree-$1/$(cat "$planted")"
  cp "$backup" "$file"
  touch "$file"
  if ! cmp -s "$backup" "$file"; then
    echo "[mutants] RESTORE FAILED: $file differs from its text before the plant, kept in $backup" >&2
    return 1
  fi
  rm -f "$planted" "$backup"
}

numbers() {
  local number=1
  while [ "$number" -le "$1" ]; do echo "$number"; number=$((number + 1)); done
}

end_the_trees() {
  local tree_number tree status
  for tree_number in $(numbers "$trees_made"); do
    tree="$trees/tree-$tree_number"
    restore_plant "$tree_number" || true
    rm -f "$tree/node_modules"
    status="$(git -C "$tree" status --porcelain --untracked-files=all 2>&1)" || status="git status failed: $status"
    if [ -n "$status" ]; then
      echo "[mutants] tree $tree_number held changes at its end, kept at $tree:" >&2
      printf '%s\n' "$status" | sed 's/^/[mutants]   /' >&2
      held_a_change=1
    else
      git worktree remove --force "$tree"
    fi
  done
  trees_made=0
  if [ -n "$trees" ] && [ "$held_a_change" -eq 0 ]; then rm -rf "$trees"; fi
}

stop_the_workers() {
  local worker
  for worker in ${workers[@]+"${workers[@]}"}; do
    stop_tree "$worker"
    wait "$worker" 2>/dev/null || true
  done
  workers=()
}

on_exit() {
  local status=$?
  trap - EXIT
  stop_the_workers
  end_the_trees
  if [ "$held_a_change" -eq 1 ] && [ "$status" -ne 2 ]; then status=3; fi
  exit "$status"
}

on_signal() {
  echo "[mutants] interrupted; this session's verdicts are dropped, since no closing control followed them. Go on with: scripts/mutants.sh --resume $pass" >&2
  exit 130
}

trap on_exit EXIT
trap on_signal INT TERM HUP

wait_for_the_workers() {
  local worker
  for worker in ${workers[@]+"${workers[@]}"}; do wait "$worker" || true; done
  workers=()
}

result_line() {
  grep -E '^\[playwright:result\] .*: [0-9]+ selected, [0-9]+ ran, [0-9]+ passed, [0-9]+ failed, ' "$1" | tail -1 || true
}

run_control() {
  local tree_number="$1" kind="$2" log status=0 result
  log="$session/$kind-control-$tree_number.log"
  (cd "$trees/tree-$tree_number" && exec scripts/playwright.sh --promises "$session/control-$tree_number") </dev/null >"$log" 2>&1 || status=$?
  result="$(result_line "$log")"
  if [ "$status" -eq 0 ] && [[ "$result" =~ :\ ([0-9]+)\ selected,\ ([0-9]+)\ ran,\ ([0-9]+)\ passed,\ 0\ failed, ]] \
    && [ "${BASH_REMATCH[1]}" -gt 0 ] && [ "${BASH_REMATCH[2]}" -eq "${BASH_REMATCH[1]}" ] && [ "${BASH_REMATCH[3]}" -eq "${BASH_REMATCH[2]}" ]; then
    echo "[mutants] tree $tree_number: the $kind control is green, ${result#*: }"
    touch "$session/$kind-green-$tree_number"
  else
    echo "[mutants] tree $tree_number: the $kind control is red, scripts/playwright.sh exit $status, ${result:-no result line}; its log is $log"
    rows_tool red "$pass" "$session" "$tree_number" "$log" || true
  fi
}

record() {
  printf '%s\t%s\t%s\n' "$2" "$3" "$4" >> "$session/verdicts-$1"
  echo "[mutants] tree $1: $2 $3, $4"
}

plant_rows() {
  local tree_number="$1" tree="$trees/tree-$1" id planted file test found started log status result
  while IFS= read -r id <&3; do
    [ "$SECONDS" -lt "$deadline" ] || continue
    started=$SECONDS
    log="$session/$id.log"
    planted=""
    if ! planted="$(rows_tool plant "$tree" "$pass" "$id" "$session/tree-$tree_number.backup")"; then
      IFS=$'\t' read -r file test found <<<"$planted"
      record "$tree_number" "$id" "no verdict" "the text to replace is found ${found:-no} times in ${file:-its file} in the tree"
      continue
    fi
    IFS=$'\t' read -r file test found <<<"$planted"
    printf '%s\n' "$file" > "$session/tree-$tree_number.planted"
    status=0
    (cd "$tree" && exec scripts/playwright.sh --test "$test") </dev/null >"$log" 2>&1 || status=$?
    if ! restore_plant "$tree_number"; then
      record "$tree_number" "$id" "no verdict" "its file was not restored, so the tree takes no other row"
      return 1
    fi
    result="$(result_line "$log")"
    if [ "$status" -eq 4 ]; then
      record "$tree_number" "$id" "no verdict" "the build refuses the plant, so the compiler holds it; its log is $log"
    elif ! [[ "$result" =~ :\ ([0-9]+)\ selected,\ ([0-9]+)\ ran,\ ([0-9]+)\ passed,\ ([0-9]+)\ failed, ]]; then
      record "$tree_number" "$id" "no verdict" "the run printed no result line, scripts/playwright.sh exit $status; its log is $log"
    elif [ "${BASH_REMATCH[1]}" -eq 0 ] || [ "${BASH_REMATCH[2]}" -ne "${BASH_REMATCH[1]}" ]; then
      record "$tree_number" "$id" "no verdict" "the run selected ${BASH_REMATCH[1]} and ran ${BASH_REMATCH[2]}; its log is $log"
    elif [ "${BASH_REMATCH[3]}" -gt 0 ]; then
      record "$tree_number" "$id" "escaped" "$test passed ${BASH_REMATCH[3]} of ${BASH_REMATCH[2]} with the plant, $((SECONDS - started)) s"
    else
      record "$tree_number" "$id" "caught" "$test failed ${BASH_REMATCH[4]} of ${BASH_REMATCH[2]} with the plant, $((SECONDS - started)) s"
      rm -f "$log"
    fi
  done 3< "$session/plan-$tree_number"
}

void() {
  printf '%s\n' "$1" > "$pass/void"
  end_the_trees
  echo "[mutants] the pass is void: $1"
  exit 3
}

deadline=$((SECONDS + minutes * 60))
trees="$(cd "$(mktemp -d "${TMPDIR:-/tmp}/alis-mutants.XXXXXX")" && pwd -P)"
for tree_number in $(numbers "$used"); do
  git worktree add --detach --quiet "$trees/tree-$tree_number" "$judged"
  trees_made=$tree_number
  ln -s "$node_modules" "$trees/tree-$tree_number/node_modules"
done
echo "[mutants] session $session_number: $(cat "$session"/plan-* | wc -l | tr -d ' ') rows in $used throwaway trees under $trees; the pass's folder is $pass"

for kind in opening plants closing; do
  for tree_number in $(numbers "$used"); do
    if [ "$kind" = plants ]; then plant_rows "$tree_number" & else run_control "$tree_number" "$kind" & fi
    workers+=("$!")
  done
  wait_for_the_workers
  if [ "$kind" != plants ]; then
    red_trees=""
    for tree_number in $(numbers "$used"); do
      [ -f "$session/$kind-green-$tree_number" ] || red_trees="${red_trees:+$red_trees, }$tree_number"
    done
    [ -z "$red_trees" ] || void "the $kind control was red in tree $red_trees under the pass's load"
  fi
done

touch "$session/closed"
end_the_trees
summary_status=0
rows_tool summary "$pass" || summary_status=$?
if [ "$held_a_change" -eq 1 ]; then
  echo "[mutants] a throwaway tree held a change at its end, so the pass proves nothing of the rows planted there"
  exit 3
fi
exit "$summary_status"
