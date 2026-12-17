# Exercice 6 - Traiter des documents sans connaître leur type concret

**Jalon :** `ex-06` | **Durée indicative :** 1 h 30

## 1. Objectifs et prérequis
- Appeler une même opération sur plusieurs types et obtenir un comportement propre à chacun.
- Distinguer polymorphisme, héritage et contrat d'interface.
- **Rappel express :** pourquoi certains comportements sont-ils abstraits ? Quel est le rôle de `override` ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
List<Document> documents =
[
    new Livre("Dune", "Frank Herbert"),
    new Magazine("Science", 42)
];
foreach (var document in documents)
    Console.WriteLine(document.DescriptionCourte());
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Faites passer plusieurs types concrets par une même collection et observez la méthode appelée.

## 4. Investiguer (Investigate)
- Comment le programme choisit-il le comportement de `DescriptionCourte()` ?
- Pourquoi une suite de `if` vérifiant le type concret serait-elle plus fragile à mesure que le catalogue grandit ?
- Si un document peut être empruntable ou non indépendamment de son type, quel contrat pourriez-vous introduire ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** définissez une opération abstraite ou virtuelle adaptée; fournissez une implémentation dans chaque type concret; appelez-la depuis une collection de la classe de base.
- **Création autonome :** ajoutez un contrat `IEmpruntable` si plusieurs types partagent la capacité d'emprunt sans partager nécessairement la même classe de base.
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-06: polymorphisme"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** la boucle manipule le type commun; le résultat varie selon l'objet concret; aucun branchement par type n'est nécessaire pour l'opération polymorphe.
- **Vérification automatique :** `./tests/check-ex-06.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Le type de la variable décrit ce que l'appelant peut demander; le type réel de l'objet détermine l'implémentation virtuelle exécutée.</details>
<details><summary>Indice 2</summary>Une interface décrit une capacité sans imposer une hiérarchie de classes.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** calculez le nombre de documents empruntables sans tester leur classe concrète.
- **Questions de transfert :** quand choisir une interface plutôt qu'une classe abstraite ? Comment le programme réagirait-il à un nouveau type de document ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
