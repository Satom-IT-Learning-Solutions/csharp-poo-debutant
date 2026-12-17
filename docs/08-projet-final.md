# Projet final - Bibliothèque de quartier

**Jalon :** `ex-08` | **Durée indicative :** 2 h 30 | **Guidage :** autonome

Travaillez dans `starters/08-projet-final/` et écrivez vos tests dans `mes-tests/08-projet-final/`.

## Cahier des charges

- Un menu au clavier pour ajouter, rechercher, emprunter, rendre et quitter.
- Au moins deux types de documents.
- Refus des doublons, des saisies invalides et des transitions impossibles, avec un message compréhensible.
- La logique reste dans les classes, `Program.cs` se limite au menu et à la saisie.
- Les données restent en mémoire pendant l'exécution.

## Étapes de réalisation

1. Écrivez les règles d'emprunt en cinq lignes.
2. Dessinez les classes et leurs relations.
3. Écrivez un test par règle, puis le code qui le fait passer.
4. Ajoutez le menu : `dotnet run --project starters/08-projet-final/Bibliotheque.csproj`.
5. Lancez `dotnet test mes-tests/08-projet-final/MesTests.csproj` (les tests n'attendent aucune saisie).
6. Préparez une explication orale de 3 à 5 minutes.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-08: <ce que vous avez fait>"
  git push origin main
  git tag ex-08
  git push origin ex-08
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

Une coche verte sur `ex-08` signifie que vos propres tests passent ; la note vient de la grille.

## Grille d'évaluation

| Critère | Insuffisant | Acquis | Maîtrisé |
|---|---|---|---|
| Classes et objets | Les données et responsabilités sont mélangées. | Classes, constructeurs et méthodes représentent le domaine. | Chaque classe a une responsabilité claire. |
| Protection de l'état | L'état se modifie librement. | Écritures protégées, opérations contrôlées. | Chaque invariant est expliqué et testé. |
| Composition et collections | La liste est exposée ou dupliquée. | Le catalogue gère sa liste. | Les opérations du catalogue couvrent les cas limites. |
| Héritage, abstraction, polymorphisme | Des tests sur le type concret partout. | Base abstraite et interface utiles. | Un nouveau type s'ajoute sans modifier le catalogue. |
| Fonctionnalité | Recherche ou emprunt incomplet. | Le cahier des charges fonctionne. | Il reste utilisable après des erreurs répétées. |
| Validation des entrées | Une saisie fait planter. | Les saisies invalides sont refusées. | Messages précis et cas limites testés. |
| Tests et cas limites | Aucun test personnel. | Un test par règle principale. | Cas normaux et limites justifiés. |
| Sécurité de base | Secret ou donnée personnelle réelle commité. | Aucun secret ni donnée réelle. | Les risques et limites sont expliqués. |
| Explication | Les choix ne sont pas justifiés. | Choix expliqués. | Le choix est comparé à une autre solution. |
| Diagnostic en direct | Ne sait pas localiser le problème. | Localise et corrige avec une indication. | Localise, corrige et vérifie seul. |

## Questions de transfert

- Comment adapter le modèle à plusieurs exemplaires d'un même titre ?
- Que faudrait-il apprendre pour conserver les données entre deux lancements ?

## Billet de sortie

- **Ce que je sais maintenant faire :** ...
- **Le choix de conception que je peux justifier :** ...
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **La prochaine notion que je veux travailler :** ...
