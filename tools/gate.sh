#!/usr/bin/env bash
# Local gate: run before every push. Matches what CI runs, uncached and in order.
# Usage: tools/gate.sh            fast gate (compile + EditMode tests)
#        FULL=1 tools/gate.sh     also PlayMode tests and an Android build
#
# Requires the Unity CLI on PATH. With the Editor open on the project, the gate drives it through the
# Pipeline package (`unity command ...`); with no Editor open, the CLI starts a headless one (`unity test`,
# `unity build`), which is what CI does. The project path is passed to every command: the CLI does not
# read it from the environment.
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$repo_root/CatsDice"
export UNITY_NON_INTERACTIVE=1
pipeline=(unity command --project-path "$project" --no-banner --format json)

editor_open() {
  "${pipeline[@]}" editor status >/dev/null 2>&1
}

# Polls an async Pipeline command until its status leaves the in-flight states, then returns its exit code.
poll_pipeline() { # $1 = status command, $2 = in-flight pattern
  local out code
  for _ in $(seq 1 600); do
    set +e
    out="$("${pipeline[@]}" $1 2>&1)"
    code=$?
    set -e
    if ! grep -Eq "$2" <<<"$out"; then
      echo "$out" | tail -c 2000
      return "$code"
    fi
    sleep 5
  done
  echo "gate: timed out waiting for '$1'" >&2
  return 1
}

run_tests() { # $1 = EditMode|PlayMode
  local report="$repo_root/Builds/gate/test-results-$(tr '[:upper:]' '[:lower:]' <<<"$1").xml"
  if editor_open; then
    if [[ "$1" == "EditMode" ]]; then
      "${pipeline[@]}" test run --mode editor --filter-type assembly --filter CatsDice.Tests >/dev/null
    else
      "${pipeline[@]}" test run --mode playmode --async-tests true >/dev/null
      poll_pipeline "test status --detail summary" '"status":"(running|started|in_progress)"' >/dev/null
    fi
  else
    unity test "$project" --mode "$1" --output "$report" --no-banner
  fi
}

echo "== gate: compile =="
unity recompile --project-path "$project" --no-banner

echo "== gate: EditMode tests =="
run_tests EditMode

if [[ "${FULL:-0}" == "1" ]]; then
  echo "== gate: PlayMode tests =="
  run_tests PlayMode
  echo "== gate: Android build =="
  if editor_open; then
    "${pipeline[@]}" build run --target Android --output-path "$repo_root/Builds/gate/" --confirm true >/dev/null
    poll_pipeline "build status" '"status":"(running|building|started|in_progress)"' >/dev/null
  else
    unity build "$project" --target Android --output-path "$repo_root/Builds/gate/" --no-banner
  fi
fi

echo "GATE GREEN at $(git -C "$repo_root" rev-parse --short HEAD)"
