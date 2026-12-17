#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
dirs=(01-classes-objets 02-constructeurs-encapsulation 03-methodes-regles-metier 04-composition-collections 05-heritage-abstraction 06-polymorphisme)

for dir in "${dirs[@]}"; do
  dotnet build "$root/starters/$dir/Bibliotheque.csproj" --nologo --verbosity quiet
done

echo "[TEST] Tous les starters compilent."
