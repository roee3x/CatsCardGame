#!/usr/bin/env bash
# Local gate: run before every push. Matches what CI runs, uncached and in order.
# Usage: tools/gate.sh            fast gate (compile + EditMode tests)
#        FULL=1 tools/gate.sh     also PlayMode tests and an Android build
#
# Requires the Unity CLI on PATH and an Editor with the Pipeline package
# (either already open on the project, or the CLI starts a headless one).
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$repo_root/CatsDice"
export UNITY_PROJECT_PATH="$project"
export UNITY_NON_INTERACTIVE=1

echo "== gate: compile =="
unity recompile --no-banner

echo "== gate: EditMode tests =="
unity test --mode EditMode --output "$repo_root/Builds/gate/test-results-editmode.xml" --no-banner

if [[ "${FULL:-0}" == "1" ]]; then
  echo "== gate: PlayMode tests =="
  unity test --mode PlayMode --output "$repo_root/Builds/gate/test-results-playmode.xml" --no-banner
  echo "== gate: Android build =="
  unity build --target Android --output-path "$repo_root/Builds/gate/" --no-banner
fi

echo "GATE GREEN at $(git -C "$repo_root" rev-parse --short HEAD)"
