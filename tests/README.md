# Tests des exercices

Depuis la racine du dépôt, les commandes sont identiques sous Windows, macOS et Linux. Remplacez `01` par le numéro de l'exercice (01 à 07).

```bash
dotnet test tests/01/Ex01.Tests.csproj
```

Sur un starter non terminé, les tests échouent avec un message `[TEST]` : attendu, observé, piste.

Les tests peuvent viser un autre dossier : `-p:CourseProject=/chemin/complet/Bibliotheque.csproj`.

Vos propres tests (exercice 07 et projet) sont dans `mes-tests/`.
