# Exercice 6 - Manipuler des documents par capacité

**Jalon :** `ex-06` | **Durée indicative :** 1 h 30 | **Guidage :** autonome

## 1. Objectifs et prérequis
- Utiliser la même opération sur des objets de types différents.
- Décrire une capacité avec une interface.
- Prérequis : exercice 5.
- **Rappel express :** pourquoi `Magazine` doit-il écrire `DescriptionCourte` ?

## 2. La notion en bref
Le **polymorphisme** : un même appel produit le comportement propre à chaque objet. Une **interface** décrit une capacité (« peut être emprunté ») sans imposer de classe de base.

```csharp
interface IAllumable
{
    bool Allumer();
}

class Lampe : IAllumable
{
    public bool Allumer() => true;
}
```

Une classe peut écrire `class X : Base, IContrat`. Le test `objet is IAllumable a` fonctionne comme avec une classe.

- **Vocabulaire :** un **contrat** est la liste des membres qu'une classe promet de fournir.
- **Pour aller plus loin :** [Interfaces](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface).

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/06-polymorphisme/Program.cs`.

```csharp
List<Document> documents =
[
    new Livre("Dune", "Frank Herbert"),
    new Magazine("Science", 42)
];
foreach (var document in documents)
    Console.WriteLine(document.DescriptionCourte());
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/06-polymorphisme/Bibliotheque.csproj`.
2. Une ligne par document s'affiche.

## 5. Investiguer (Investigate)
- La boucle ne contient aucun `if` : qui choisit le texte affiché ?
- Pourquoi `NombreDisponibles` devrait-il être modifié à chaque nouveau type empruntable ?
- Pourquoi ne pas placer `Emprunter` dans `Document` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : complétez le contrat `IEmpruntable`.
  - `TODO 2` : déclarez que `Livre` le respecte.
  - `TODO 3` : rendez `NombreDisponibles` indépendant de la classe `Livre`.
  - `TODO 4` : ajoutez la propriété `NombreEmpruntables`.
- **Création autonome :** ajoutez `int EmprunterTout()` au catalogue : elle emprunte tout ce qui peut l'être et retourne le nombre d'emprunts réussis.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-06: <ce que vous avez fait>"
  git push origin main
  git tag ex-06
  git push origin ex-06
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** seul `Livre` respecte le contrat ; le catalogue ne nomme plus `Livre` ; `EmprunterTout` retourne 0 au second appel.
- **Vérification automatique :** `dotnet test tests/06/Ex06.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-06`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Demandez-vous « cet objet peut-il être emprunté ? » plutôt que « est-ce un livre ? ».

</details>
<details><summary>Indice 2</summary>

`Livre` possède déjà les membres du contrat : seule la déclaration manque.

</details>
<details><summary>Indice 3</summary>

`error CS0535: does not implement interface member` : le message nomme le membre absent ou mal signé dans la classe indiquée.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** rendez `Dvd` empruntable sans toucher à `Catalogue`.
- **Questions de transfert :** quand préférer une interface à une classe abstraite ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
