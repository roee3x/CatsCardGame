#!/usr/bin/env bash
# Sweep: refuses secrets and private data in a public repository. Runs first in tools/gate.sh and as its own CI job.
#
# Two scans share one pattern list: the tracked tree (every text file, LFS pointers included) and every line added
# by the commits after the baseline in tools/sweep.baseline (the commits up to it were audited by hand; see the
# vault), merge commits included against their first parent. Key markers and token prefixes match case-sensitively,
# so base64 payloads in Unity YAML do not trip them; secret assignments, e-mail addresses, home folders and the local
# denylist match case-insensitively. The allowed noreply addresses are erased from a line before it is judged, so a
# line that also carries something else still fails. Every pattern is compiled before use: a typo in the denylist is
# an error, not a silent pass.
#
# Usage: tools/sweep.sh
#   SWEEP_BASELINE=<rev>    history start; default: the commit in tools/sweep.baseline
#   SWEEP_DENYLIST=<file>   extra patterns (extended regexes, one per line, '#' comments); default: .sweep.local at
#                           the repo root, which is ignored and never committed
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

fail() { echo "SWEEP RED: $*" >&2; exit 1; }

# grep whose "no match" (status 1) is fine and whose real errors stop the sweep instead of passing it.
grep_ok() {
  local status=0
  grep "$@" || status=$?
  (( status <= 1 )) || fail "grep failed with status $status"
}

read_baseline() {
  grep -v -E '^[[:space:]]*(#|$)' tools/sweep.baseline | head -1 | tr -d '[:space:]'
}

baseline="${SWEEP_BASELINE:-$(read_baseline)}"
[[ -n "$baseline" ]] || fail "no baseline: set SWEEP_BASELINE or fill tools/sweep.baseline"
git cat-file -e "$baseline^{commit}" 2>/dev/null || fail "baseline $baseline is not in this clone (fetch the full history)"

# Case-sensitive: key markers and token prefixes.
sensitive=(
  'BEGIN [A-Z ]*PRIVATE KEY'
  'gh[pousr]_[A-Za-z0-9]{20,}'
  'github_pat_[A-Za-z0-9_]{20,}'
  'AKIA[0-9A-Z]{16}'
  'AIza[0-9A-Za-z_-]{30,}'
  'xox[baprs]-[A-Za-z0-9-]{10,}'
)
# Case-insensitive: a quoted secret assignment, a YAML key with a literal value, an e-mail address, a home folder on
# Windows (either slash) or on macOS and Linux. Lines are judged with a "where<TAB>" prefix, hence boundaries instead
# of ^, and every pattern starts from a literal or a bounded class so long lines scan in linear time.
insensitive=(
  '(api[_-]?key|secret|passwd|password|token)["'"'"']?[[:space:]]*[:=][[:space:]]*["'"'"'][^"'"'"']{8,}'
  '(^|[[:blank:]:])[A-Za-z_]*(password|secret|token|api_?key)[A-Za-z_]*:[[:space:]]+[^[:space:]$][^[:space:]]{7,}'
  '(^|[^A-Za-z0-9._%+-])[A-Za-z0-9._%+-]{1,64}@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}'
  '[A-Za-z]:[\\/]+Users[\\/]+[^\\/[:space:]]+'
  '(^|[^A-Za-z0-9])(/Users|/home)/[^/[:space:]]+'
)
allowed='[A-Za-z0-9._%+-]+@users\.noreply\.github\.com|noreply@(github|anthropic)\.com'

denylist="${SWEEP_DENYLIST:-.sweep.local}"
if [[ -f "$denylist" ]]; then
  while IFS= read -r line || [[ -n "$line" ]]; do
    line="${line%$'\r'}"
    [[ "$line" =~ ^[[:space:]]*(#|$) ]] || insensitive+=("$line")
  done <"$denylist"
fi

for pattern in "${sensitive[@]}" "${insensitive[@]}"; do
  status=0
  grep -E -e "$pattern" </dev/null || status=$?
  (( status == 1 )) || fail "pattern does not compile: $pattern"
done

sensitive_args=()
for pattern in "${sensitive[@]}"; do sensitive_args+=(-e "$pattern"); done
insensitive_args=()
for pattern in "${insensitive[@]}"; do insensitive_args+=(-e "$pattern"); done

# Judges a file of "where<TAB>content" lines: erases the allowed addresses, matches both groups, prints the offenders.
judge() { # $1 = stream file
  sed -E "s/$allowed//g" "$1" >"$1.judged"
  {
    grep_ok -E "${sensitive_args[@]}" "$1.judged"
    grep_ok -i -E "${insensitive_args[@]}" "$1.judged"
  } | sort -u | tr '\t' ' '
}

# 1. The tracked tree as "path<TAB>line:content", text files only; the sweep itself is excluded (it holds the patterns).
git grep -I -n -z -E -e '^' -- . ':!tools/sweep.sh' | tr '\0' '\t' >"$work/tree"
judge "$work/tree" >"$work/tree.hits"

# 2. Every line added after the baseline as "commit<TAB>content", merges diffed against their first parent, renames
#    and copies included (no diff filter: deletions add no lines).
git log --format='commit %h %s' -p --no-color --diff-merges=first-parent "$baseline..HEAD" -- . ':!tools/sweep.sh' \
  | awk '/^commit /{where=$0; next} /^\+/ && !/^\+\+\+ (b\/|\/dev\/null)/{print where "\t" substr($0, 2)}' >"$work/history"
judge "$work/history" >"$work/history.hits"

hits=0
if [[ -s "$work/tree.hits" ]]; then
  echo "sweep: tracked tree:"
  sed 's/^/  /' "$work/tree.hits"
  hits=1
fi
if [[ -s "$work/history.hits" ]]; then
  echo "sweep: history since $baseline:"
  sed 's/^/  /' "$work/history.hits"
  hits=1
fi
if (( hits )); then
  fail "private data or credentials found (see above)"
fi

echo "SWEEP GREEN: tree and $(git rev-list --count "$baseline..HEAD") commit(s) since $baseline"
