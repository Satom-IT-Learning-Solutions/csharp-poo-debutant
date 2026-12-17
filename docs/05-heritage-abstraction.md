# Exercice 5 - Décrire des documents spécialisés

**Jalon :** `ex-05` | **Durée indicative :** 1 h 30

## 1. Objectifs et prérequis
- Identifier les propriétés et comportements communs à plusieurs types.
- Utiliser une classe de base abstraite sans dupliquer les éléments communs.
- **Rappel express :** qu'est-ce qui est encapsulé dans `Livre` ? Quelle classe possède la collection de documents ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
Document document = new Livre("Dune", "Frank Herbert");
Console.WriteLine(document.Titre);
Console.WriteLine(document.DescriptionCourte());
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Modélisez un livre et un autre type de document; observez les données qu'ils partagent et celles qui diffèrent.

## 4. Investiguer (Investigate)
- Quel comportement ou quelle donnée est réellement commun à tous les documents ?
- Une instance de `Document` générique aurait-elle un sens dans votre domaine ?
- Que doit faire une classe dérivée pour initialiser la partie héritée ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** introduisez une classe de base `Document`; déplacez-y uniquement les membres réellement communs; créez deux types concrets qui précisent leurs données.
- **Création autonome :** ajoutez une règle ou une propriété propre au second type et expliquez pourquoi elle n'appartient pas à la base.
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-05: heritage et abstraction"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** le code commun n'est pas dupliqué; la base exprime un concept général; chaque type concret reste constructible et préserve ses propres règles.
- **Vérification automatique :** `./tests/check-ex-05.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Une classe abstraite peut représenter un concept commun qui ne doit pas être instancié directement.</details>
<details><summary>Indice 2</summary>En C#, une classe dérivée peut initialiser la base avec `: base(...)`.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** ajoutez un troisième type de document sans copier les données communes.
- **Questions de transfert :** à partir de quel moment une classe de base devient-elle trop générale ? Quels indices indiquent qu'il faut préférer la composition ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
