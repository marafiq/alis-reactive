#!/usr/bin/env bash
set -uo pipefail
cd "$(dirname "$0")/.."

usage() {
  cat <<'USAGE'
Usage:
  scripts/check.sh
  scripts/check.sh --no-spec

Runs every check that needs no browser, the independent ones at once, in four rounds; a round starts when the one
before it passed. check.py --ci starts when the build is done and runs on to the end of the third:
  1. the plan contract, generated from the grammar and compared with the tracked plan.ts and plan.schema.json;
     the net48 time zone table, written by scripts/windows-zones.cs from CLDR's windowsZones.xml at its pin and
     compared with the tracked Alis.Reactive/PathsAndWire/WindowsZones.g.Net48.cs; npm ci when node_modules is
     missing or differs from package-lock.json, or a refusal when a linked node_modules differs, npm audit by
     scripts/npm-audit.mjs past the advisories it excuses, then the Syncfusion pin's agreement in NuGet, npm and the lock
  2. the browser bundle, dotnet restore in locked mode and dotnet build -c Release; tsc -b over the runtime, the
     OpenTelemetry adapter, the Native components, the Fusion components and templates and conformance app, then eslint
     with --max-warnings 0; vitest over the runtime's pure tests; the onboarding tool's rules and every onboarded
     Fusion slice, which need no build and run on beside round 3
  3. on that build, the doors each browser test's pages call, written by scripts/page-doors.cs and compared with the
     tracked spec/Reference/page-doors.json, alone, since an architecture test runs the same script; then dotnet format
     --verify-no-changes over the solution in the Release configuration; the architecture tests but
     WhenAConsumerAppIsBuilt; the analyzer cases; the test rules' cases; the module tests; python3 spec/tools/check.py
     --ci, with recorded TLC outcomes from spec/STATE.json
  4. scripts/delivery.sh --no-browser: the six packages packed, the net48 twin built on them with warnings as errors,
     and WhenAConsumerAppIsBuilt on them
Each check prints one line with its seconds; a failed check prints the end of its log. The logs are under
.work/logs/check-<stamp>/.

Options:
  --no-spec   Leave check.py --ci out: scripts/land.sh runs it beside this script.
  -h, --help  Show this help.
USAGE
}

spec=1
case "${1:-}" in
  "") ;;
  --no-spec) spec=0 ;;
  -h|--help) usage; exit 0 ;;
  *) echo "Unexpected argument '$1'." >&2; usage >&2; exit 2 ;;
esac

logs=".work/logs/check-$(date +%Y%m%d-%H%M%S)-$$"
mkdir -p "$logs"
: > "$logs/started"
: > "$logs/checked"
began=$SECONDS

start() {
  local name="$1"
  shift
  printf '%s\n' "$name" >> "$logs/started"
  (
    from=$SECONDS
    "$@" > "$logs/$name.log" 2>&1 < /dev/null
    printf '%s %s\n' "$?" "$((SECONDS - from))" > "$logs/$name.done"
  ) &
  printf '%s\n' "$!" > "$logs/$name.pid"
}

settle() {
  local names name code took failed=0
  if [ "$#" -gt 0 ]; then names="$*"; else names="$(grep -v -x -F -f "$logs/checked" "$logs/started")"; fi
  for name in $names; do
    wait "$(cat "$logs/$name.pid")"
    printf '%s\n' "$name" >> "$logs/checked"
    read -r code took < "$logs/$name.done"
    if [ "$code" -eq 0 ]; then
      echo "[check] $name: passed (${took}s)"
    else
      failed=1
      echo "[check] $name: failed with exit $code (${took}s); the end of $logs/$name.log:"
      tail -40 "$logs/$name.log"
    fi
  done
  [ "$failed" -eq 0 ] || { echo "[check] a check failed; the rounds after it did not run."; wait; exit 1; }
}

unchanged() {
  git ls-files --error-unmatch "$@" > /dev/null || return 1
  git diff --exit-code -- "$@"
}

contract() {
  local folder=Alis.Reactive.Assets/runtime/Schema
  dotnet run --project tools/PlanContractGenerator -c Release --property:RestoreLockedMode=true -- "$folder" || return 1
  unchanged "$folder/plan.ts" "$folder/plan.schema.json" || { echo "The grammar generates another contract than the tracked one: stage the plan.ts and plan.schema.json it wrote."; return 1; }
}

zones() {
  local table=Alis.Reactive/PathsAndWire/WindowsZones.g.Net48.cs
  dotnet run scripts/windows-zones.cs -p:RestorePackagesWithLockFile=false -- spec/probes/cldr/windowsZones.xml.txt spec/probes/cldr/windowsZones.lock "$table" || return 1
  unchanged "$table" || { echo "CLDR's windowsZones.xml at its pin generates another table than the tracked one: stage the WindowsZones.g.Net48.cs it wrote."; return 1; }
}

packages() {
  if [ -L node_modules ]; then
    npm ls --all > /dev/null 2>&1 || { echo "node_modules links to a folder that does not hold what package-lock.json locks; run npm ci in that folder"; return 1; }
  else
    { [ -d node_modules ] && npm ls --all > /dev/null 2>&1; } || npm ci || return 1
  fi
  node scripts/npm-audit.mjs || return 1
  node scripts/pin-syncfusion.mjs --check
}

build() {
  node build.mjs || return 1
  dotnet restore Alis.Reactive.slnx --locked-mode || return 1
  dotnet build Alis.Reactive.slnx -c Release --no-restore
}

typescript() {
  node node_modules/typescript/bin/tsc -b Alis.Reactive.Assets Alis.Reactive.OpenTelemetry Alis.Reactive.Native Alis.Reactive.Fusion Alis.Reactive.Fusion/Onboarding tests/Alis.Reactive.Conformance.App || return 1
  node node_modules/eslint/bin/eslint.js Alis.Reactive.Assets Alis.Reactive.OpenTelemetry Alis.Reactive.Native Alis.Reactive.Fusion tests/Alis.Reactive.Conformance.App --max-warnings 0
}

doors() {
  local table=spec/Reference/page-doors.json
  dotnet run scripts/page-doors.cs -p:RestorePackagesWithLockFile=false -- \
    tests/Alis.Reactive.Conformance.App/bin/Release/net10.0/Alis.Reactive.Conformance.App.dll \
    tests/Alis.Reactive.Conformance.PlaywrightTests/bin/Release/net10.0/Alis.Reactive.Conformance.PlaywrightTests.dll "$table" || return 1
  unchanged "$table" || { echo "The built pages call other doors than the tracked table lands: stage the page-doors.json it wrote."; return 1; }
}

start contract contract
start zones zones
start packages packages
settle

start build build
start typescript typescript
start vitest node node_modules/vitest/vitest.mjs run
start onboarding bash -c 'node --test Alis.Reactive.Fusion/Onboarding/*.test.ts'
settle build typescript vitest
[ "$spec" -eq 0 ] || start spec python3 spec/tools/check.py --ci
start doors doors
settle doors

start format env Configuration=Release dotnet format Alis.Reactive.slnx --verify-no-changes --severity warn --no-restore
start architecture dotnet test tests/Alis.Reactive.ArchitectureTests -c Release --no-build --filter "FullyQualifiedName!~WhenAConsumerAppIsBuilt"
start analyzers dotnet test tests/Alis.Reactive.AnalyzerTests -c Release --no-build
start rules dotnet test tests/Alis.Reactive.TestRules.AnalyzerTests -c Release --no-build
start modules dotnet test tests/Alis.Reactive.ModuleTests -c Release --no-build
settle

start delivery scripts/delivery.sh --no-browser
settle

echo "[check] every check passed in $((SECONDS - began))s."
