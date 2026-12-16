#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

project=tests/Alis.Reactive.Conformance.PlaywrightTests
results="$project/TestResults"

usage() {
  cat <<'USAGE'
Usage:
  scripts/test.sh                          every check and test, the browser tests last
  scripts/test.sh --no-browser             every check and test but the browser tests
  scripts/test.sh --browser [filter]       the browser tests alone: all, or those a dotnet test filter names
  scripts/test.sh --host <name> [filter]   the browser tests under one host

In order, stopping at the first that fails:
  1. npm ci when node_modules differs from package-lock.json; npm audit; the Syncfusion pin
  2. the promise constants from spec/Reference/app.json, the plan contract and the net48 time zone table;
     the last two must equal the tracked files
  3. the browser bundle; dotnet restore in locked mode; dotnet build -c Release
  4. tsc and eslint; vitest; the onboarding tool's tests
  5. dotnet format; the architecture, analyzer, test-rule and module tests
  6. the TLA+ outcomes spec/tla.tsv records (python3 scripts/tla.py --recorded)
  7. the browser tests, 8 at once, under every host but net48, consumerNet10 and consumerNet48

A filter is dotnet test's: FullyQualifiedName~FusionDropDownList, or Name~a_nurse_picks.
--host runs one host's tests: net48 and consumerNet48 run on Windows under IIS Express, and consumerNet10
and both net48 hosts need their app built on the packs first, as CI's jobs do.
The browser run's TRX is under tests/Alis.Reactive.Conformance.PlaywrightTests/TestResults/.
USAGE
}

mode=all
filter=""
host=""
case "${1:-}" in
  "") ;;
  --no-browser) mode=checks ;;
  --browser) mode=browser; filter="${2:-}" ;;
  --host)
    [ "$#" -ge 2 ] || { echo "--host takes a host's name." >&2; exit 2; }
    mode=browser; host="$2"; filter="${3:-}" ;;
  -h|--help) usage; exit 0 ;;
  *) echo "Unexpected argument '$1'." >&2; usage >&2; exit 2 ;;
esac

step() {
  echo
  echo "[test] $1"
}

checks() {
  step "npm packages"
  npm ls --all > /dev/null 2>&1 || npm ci
  node scripts/npm-audit.mjs
  node scripts/pin-syncfusion.mjs --check

  step "generated files"
  python3 -B spec/tools/generate.py
  dotnet run --project tools/PlanContractGenerator -c Release --property:RestoreLockedMode=true -- Alis.Reactive.Assets/runtime/Schema
  dotnet run scripts/windows-zones.cs -p:RestorePackagesWithLockFile=false -- \
    spec/probes/cldr/windowsZones.xml.txt spec/probes/cldr/windowsZones.lock Alis.Reactive/PathsAndWire/WindowsZones.g.Net48.cs
  git diff --exit-code --stat -- Alis.Reactive.Assets/runtime/Schema/plan.ts Alis.Reactive.Assets/runtime/Schema/plan.schema.json \
    Alis.Reactive/PathsAndWire/WindowsZones.g.Net48.cs

  step "build"
  node build.mjs
  dotnet restore Alis.Reactive.slnx --locked-mode
  dotnet build Alis.Reactive.slnx -c Release --no-restore --nologo

  step "TypeScript"
  node node_modules/typescript/bin/tsc -b Alis.Reactive.Assets Alis.Reactive.OpenTelemetry Alis.Reactive.Native Alis.Reactive.Fusion \
    Alis.Reactive.Fusion/Onboarding tests/Alis.Reactive.Conformance.App
  node node_modules/eslint/bin/eslint.js Alis.Reactive.Assets Alis.Reactive.OpenTelemetry Alis.Reactive.Native Alis.Reactive.Fusion \
    tests/Alis.Reactive.Conformance.App --max-warnings 0
  node node_modules/vitest/vitest.mjs run
  node --test Alis.Reactive.Fusion/Onboarding/*.test.ts

  step "dotnet format"
  Configuration=Release dotnet format Alis.Reactive.slnx --verify-no-changes --severity warn --no-restore

  step ".NET tests"
  dotnet test tests/Alis.Reactive.ArchitectureTests -c Release --no-build --nologo --filter "FullyQualifiedName!~WhenAConsumerAppIsBuilt"
  dotnet test tests/Alis.Reactive.AnalyzerTests -c Release --no-build --nologo
  dotnet test tests/Alis.Reactive.TestRules.AnalyzerTests -c Release --no-build --nologo
  dotnet test tests/Alis.Reactive.ModuleTests -c Release --no-build --nologo

  step "TLA+"
  python3 -B scripts/tla.py --recorded | grep -v '^ok '
}

browser() {
  local where command
  if [ -n "$host" ]; then
    where="TestCategory=$host"
  else
    where="TestCategory!=net48&TestCategory!=consumerNet10&TestCategory!=consumerNet48"
  fi
  [ -z "$filter" ] || where="($where)&($filter)"
  case "$host" in
    "") ALIS_PREPARE_MOVE_IN=net10,admissions ;;
    net10|admissions) ALIS_PREPARE_MOVE_IN="$host" ;;
    *) ALIS_PREPARE_MOVE_IN="" ;;
  esac
  export ALIS_PREPARE_MOVE_IN

  step "browser tests: $where"
  command=(dotnet test "$project" -c Release --no-build --nologo --filter "$where"
    --logger "console;verbosity=normal" --logger trx --results-directory "$results"
    -- NUnit.NumberOfTestWorkers=8)
  if [ "${OS:-}" = Windows_NT ]; then
    pwsh -NoProfile -File scripts/playwright-windows.ps1 "$results/hosts" "$host" "${command[@]:1}"
  else
    "${command[@]}"
  fi
}

if [ "$mode" = browser ]; then
  step "build"
  node build.mjs
  dotnet build "$project" -c Release --nologo
else
  checks
fi
[ "$mode" = checks ] || browser

echo
echo "[test] passed"
