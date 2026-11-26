#!/usr/bin/env bash
# Sweep: refuses secrets and private data in a public repository. Runs first in tools/gate.sh and as its own CI job.
#
# Two scans with one pattern list: the tracked tree (every text file, LFS pointers included) and every line added by
# the commits after the baseline in tools/sweep.baseline (the commits up to it were audited by hand; see the vault).
# The built-in patterns cover private keys, access tokens, quoted or YAML secret assignments, e-mail addresses
# other than noreply ones, and home folders on Windows, macOS and Linux. An untracked denylist adds the owner's own
# strings (a real name, a private e-mail, a machine path), one extended regex per line, '#' for comments.
#
# Usage: tools/sweep.sh
#   SWEEP_BASELINE=<rev>    history start; default: the commit in tools/sweep.baseline
#   SWEEP_DENYLIST=<file>   extra patterns; default: .sweep.local at the repo root (ignored, never committed)
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

fail() { echo "SWEEP RED: $*" >&2; exit 1; }

read_baseline() {
  grep -v -E '^[[:space:]]*(#|$)' tools/sweep.baseline | head -1 | tr -d '[:space:]'
}

baseline="${SWEEP_BASELINE:-$(read_baseline)}"
[[ -n "$baseline" ]] || fail "no baseline: set SWEEP_BASELINE or fill tools/sweep.baseline"
git cat-file -e "$baseline^{commit}" 2>/dev/null || fail "baseline $baseline is not in this clone (fetch the full history)"

# Every pattern starts from a literal or a bounded class, so long lines (Unity YAML, base64) scan in linear time.
patterns=(
  'BEGIN [A-Z ]*PRIVATE KEY'
  'gh[pousr]_[A-Za-z0-9]{20,}'
  'github_pat_[A-Za-z0-9_]{20,}'
  'AKIA[0-9A-Z]{16}'
  'AIza[0-9A-Za-z_-]{30,}'
  'xox[baprs]-[A-Za-z0-9-]{10,}'
  '(api[_-]?key|secret|passwd|password|token)["'"'"']?[[:space:]]*[:=][[:space:]]*["'"'"'][^"'"'"']{8,}'
  '^[[:space:]]*[A-Za-z_]*(password|secret|token|api_?key)[A-Za-z_]*:[[:space:]]+[^[:space:]$][^[:space:]]{7,}'
  '(^|[^A-Za-z0-9._%+-])[A-Za-z0-9._%+-]{1,64}@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}'
  '[A-Za-z]:\\+Users\\+[^\\/[:space:]]+'
  '(^|[^A-Za-z0-9])(/Users|/home)/[^/[:space:]]+/'
)
allow='users\.noreply\.github\.com|noreply@github\.com|noreply@anthropic\.com'

denylist="${SWEEP_DENYLIST:-.sweep.local}"
if [[ -f "$denylist" ]]; then
  while IFS= read -r line || [[ -n "$line" ]]; do
    [[ "$line" =~ ^[[:space:]]*(#|$) ]] || patterns+=("$line")
  done <"$denylist"
fi

grep_args=()
for p in "${patterns[@]}"; do grep_args+=(-e "$p"); done

# 1. The tracked tree: text files only; the sweep itself is excluded because it holds the patterns.
tree_hits="$(git grep -I -n -i -E "${grep_args[@]}" -- . ':!tools/sweep.sh' | grep -v -E "$allow" || true)"

# 2. Lines added after the baseline, each with the commit that added it.
history_hits="$(git log --format='commit %h %s' -p --no-color --diff-filter=AM "$baseline..HEAD" -- . ':!tools/sweep.sh' \
  | awk '/^commit /{c=$0} /^\+[^+]/{print c ": " substr($0, 2)}' \
  | grep -i -E "${grep_args[@]}" | grep -v -E "$allow" || true)"

hits=0
if [[ -n "$tree_hits" ]]; then
  echo "sweep: tracked tree:"
  sed 's/^/  /' <<<"$tree_hits"
  hits=1
fi
if [[ -n "$history_hits" ]]; then
  echo "sweep: history since $baseline:"
  sed 's/^/  /' <<<"$history_hits"
  hits=1
fi
if (( hits )); then
  fail "private data or credentials found (see above)"
fi

echo "SWEEP GREEN: tree and $(git rev-list --count "$baseline..HEAD") commit(s) since $baseline"
