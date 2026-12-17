#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$root/starters/Bibliotheque/Bibliotheque.csproj"
if ! dotnet build "$project" --nologo --verbosity quiet; then
  echo "[TEST] Attendu : le starter ex-03 compile. Observé : échec de compilation. Piste : vérifiez les types de retour et les blocs de méthode." >&2
  exit 1
fi
if ! output="$(dotnet run --project "$project" --no-build 2>&1)"; then
  echo "[TEST] Attendu : le starter ex-03 démarre. Observé : erreur à l'exécution. Piste : vérifiez le point d'entrée et les erreurs affichées." >&2
  exit 1
fi
if [[ -z "$output" ]]; then
  echo "[TEST] Attendu : un message de démarrage. Observé : aucune sortie. Piste : vérifiez les instructions d'affichage dans Program.cs." >&2
  exit 1
fi
echo "[TEST] ex-03 : compilation et démarrage réussis."
