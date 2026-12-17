#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$root/starters/Bibliotheque/Bibliotheque.csproj"
exercises=(01 02 03 04 05 06)

for exercise in "${exercises[@]}"; do
  "$root/tests/check-ex-$exercise.sh"
done

echo "[TEST] Jalons vérifiés : le starter compile et démarre pour chaque étape."
