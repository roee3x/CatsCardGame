#!/usr/bin/env bash
# Local gate: run before every push. Matches what CI runs, uncached and in order.
# Usage: tools/gate.sh            fast gate (sweep + compile + EditMode tests)
#        FULL=1 tools/gate.sh     also PlayMode tests and an Android build
#
# Requires the Unity CLI on PATH. With the Editor open on the project, the gate drives it through the
# Pipeline package (`unity command ...`) and reads every result payload itself, because a status command
# exits 0 even when the run it reports failed. With no Editor open, the CLI starts a headless one
# (`unity test`, `unity build`), which is what CI does. The project path is passed to every command: the
# CLI does not read it from the environment.
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$repo_root/CatsDice"
out_dir="$repo_root/Builds/gate"
export UNITY_NON_INTERACTIVE=1
pipeline=(unity command --project-path "$project" --no-banner --format json)
mkdir -p "$out_dir"

fail() { echo "GATE RED: $*" >&2; exit 1; }

editor_open() {
  "${pipeline[@]}" editor status >/dev/null 2>&1
}

# Reads the first occurrence of a field in a compact JSON payload (the Pipeline writes no spaces). Empty when absent.
json_field() { # $1 = payload, $2 = field name
  grep -Eo "\"$2\":(\"[^\"]*\"|-?[0-9.]+|true|false|null)" <<<"$1" | head -1 | sed -E "s/^\"$2\"://; s/^\"//; s/\"$//"
}

# Polls an async Pipeline status command until its status leaves the in-flight states, then prints the last payload.
poll_pipeline() { # $1 = status command, $2 = in-flight statuses as a regex alternation
  local out
  for _ in $(seq 1 720); do
    set +e
    out="$("${pipeline[@]}" $1 2>/dev/null)"
    set -e
    if [[ -n "$out" ]] && ! grep -Eq "\"status\":\"($2)\"" <<<"$out"; then
      printf '%s\n' "$out"
      return 0
    fi
    sleep 5
  done
  fail "timed out waiting for '$1'"
}

# Fails unless the counts show at least one pass and no failure.
require_passed() { # $1 = label, $2 = passed, $3 = failed
  echo "gate: $1: ${2:-?} passed, ${3:-?} failed"
  [[ "${2:-}" =~ ^[0-9]+$ && "${3:-}" =~ ^[0-9]+$ ]] || fail "$1: unreadable test counts"
  (( $3 == 0 )) || fail "$1: $3 test(s) failed"
  (( $2 > 0 )) || fail "$1: no test ran"
}

run_tests() { # $1 = EditMode|PlayMode
  local lower report records payload status
  lower="$(tr '[:upper:]' '[:lower:]' <<<"$1")"
  report="$out_dir/test-results-$lower.xml"
  if editor_open; then
    if [[ "$1" == "EditMode" ]]; then
      set +e
      records="$("${pipeline[@]}" test run --mode editor --filter-type assembly --filter CatsDice.Tests.EditMode 2>&1)"
      set -e
      grep '"status":"Failed"' <<<"$records" | sed 's/^/  /' || true
      require_passed "$1" "$(grep -c '"status":"Passed"' <<<"$records" || true)" "$(grep -c '"status":"Failed"' <<<"$records" || true)"
    else
      "${pipeline[@]}" test run --mode playmode --filter-type assembly --filter CatsDice.Tests.PlayMode --async-tests true >/dev/null
      payload="$(poll_pipeline "test status --detail failures" 'running')"
      status="$(json_field "$payload" status)"
      [[ "$status" == "completed" ]] || fail "$1: run ended with status '$status': $(json_field "$payload" message)"
      grep -Eo '"fullName":"[^"]*","status":"Failed"' <<<"$payload" | sed 's/^/  /' || true
      require_passed "$1" "$(json_field "$payload" passed)" "$(json_field "$payload" failed)"
    fi
  else
    unity test "$project" --mode "$1" --output "$report" --no-banner
  fi
}

run_android_build() {
  local payload result
  if editor_open; then
    "${pipeline[@]}" build run --target Android --output-path "$out_dir/CatsDice.apk" --confirm true >/dev/null
    payload="$(poll_pipeline "build status" 'queued|building')"
    result="$(json_field "$payload" result)"
    echo "gate: Android build: status $(json_field "$payload" status), result ${result:-?}, errors $(json_field "$payload" totalErrors)"
    if [[ "$result" != "Succeeded" ]]; then
      grep -Eo '"message":"[^"]*"' <<<"$payload" | head -20 | sed 's/^/  /' || true
      fail "Android build did not succeed"
    fi
  else
    unity build "$project" --target Android --output-path "$out_dir/CatsDice.apk" --no-banner
  fi
}

echo "== gate: sweep =="
"$repo_root/tools/sweep.sh"

echo "== gate: compile =="
unity recompile --project-path "$project" --no-banner

echo "== gate: EditMode tests =="
run_tests EditMode

if [[ "${FULL:-0}" == "1" ]]; then
  echo "== gate: PlayMode tests =="
  run_tests PlayMode
  echo "== gate: Android build =="
  run_android_build
fi

echo "GATE GREEN at $(git -C "$repo_root" rev-parse --short HEAD)"
