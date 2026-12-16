#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

usage() {
  cat <<'USAGE'
Usage:
  scripts/delivery.sh [--no-browser]

Proves what the packages deliver to an app, in order, and stops at the first that fails:
  1. scripts/pack.sh at a version of this run's own, 0.0.0-delivery.<UTC time>, into ./nupkgs
  2. the net48 twin, tests/Alis.Reactive.Conformance.App.Net48, built on those packs with
     warnings as errors: net48 is proved by its compile, its pages run on Windows alone
  3. WhenAConsumerAppIsBuilt, whose cases build small apps on those packs, restored
     from ./nupkgs and nuget.org into each app's own obj folder, and whose tests build
     tests/Alis.Reactive.Consumer.Net10 on them; its test of the fresh MVC 5 app,
     tests/Alis.Reactive.Consumer.Net48, builds it with Visual Studio's MSBuild, which
     Windows alone holds, so it is left out here
  4. the fresh net10 app, tests/Alis.Reactive.Consumer.Net10, built on the same packs, and the
     browser tests under consumerNet10, scripts/test.sh --host consumerNet10

Options:
  --no-browser  Leave step 4 out.

Its last line is "[delivery] every delivery check passed."
USAGE
}

browser=1
case "${1:-}" in
  "") ;;
  --no-browser) browser=0 ;;
  -h|--help) usage; exit 0 ;;
  *) echo "Unexpected argument '$1'." >&2; usage >&2; exit 2 ;;
esac

version="0.0.0-delivery.$(date -u +%Y%m%d%H%M%S)"

echo "[delivery] packing at $version"
scripts/pack.sh "$version"

echo "[delivery] the net48 twin on the packs"
PACKAGE_VERSION="$version" dotnet build tests/Alis.Reactive.Conformance.App.Net48 -c Release -warnaserror

echo "[delivery] WhenAConsumerAppIsBuilt"
dotnet build tests/Alis.Reactive.ArchitectureTests -c Release --nologo
dotnet test tests/Alis.Reactive.ArchitectureTests -c Release --no-build --filter "FullyQualifiedName~WhenAConsumerAppIsBuilt&FullyQualifiedName!~fresh_net48_app"

if [ "$browser" -eq 1 ]; then
  echo "[delivery] the browser tests under consumerNet10"
  PACKAGE_VERSION="$version" dotnet build tests/Alis.Reactive.Consumer.Net10 -c Release -warnaserror --nologo
  PACKAGE_VERSION="$version" scripts/test.sh --host consumerNet10
fi

echo "[delivery] every delivery check passed."
