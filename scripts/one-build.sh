#!/bin/bash
test -z "${ALIS_BUILD_LOCK:-}" || exec "$@"
export ALIS_BUILD_LOCK=1
exec perl -MFcntl=:flock -e 'my $l = shift; open(my $f, ">>", $l) or die "one-build: $l: $!\n"; unless (flock($f, LOCK_EX | LOCK_NB)) { print STDERR "[one-build] waiting for the build lock\n"; flock($f, LOCK_EX) or die "one-build: flock: $!\n"; } my $rc = system(@ARGV); exit($rc == -1 ? 127 : ($rc & 127 ? 128 + ($rc & 127) : $rc >> 8));' "$HOME/.local/share/alis-toolchain/build.lock" "$@"
