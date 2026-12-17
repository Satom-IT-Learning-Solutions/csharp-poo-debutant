# Exercice 6 - Manipuler des documents par capacité

**Jalon :** `ex-06` | **Durée indicative :** 1 h 30 | **Guidage :** autonome

## 1. Objectifs et prérequis
- Utiliser une même opération sur plusieurs types.
- Introduire une interface pour une capacité indépendante.
- Prérequis : héritage, classe abstraite et méthodes.
- **Rappel express :** pourquoi une classe dérivée fournit-elle une implémentation abstraite ? Quand éviter un branchement sur le type ?

## 2. La notion en bref
Le **polymorphisme** permet d'appeler une opération sur un type commun. Une **interface** décrit une capacité que différentes classes peuvent partager.

```csharp
interface IActif
{
    bool EstActif { get; }
}

List<IActif> elements = new();
```

- **Vocabulaire :** un **contrat** est l'ensemble des membres qu'une classe doit fournir.
- **Pour aller plus loin :** [Interfaces C#](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface).
- Le contrat est dans `starters/06-polymorphisme/IEmpruntable.cs`.

## 3. Prédire (Predict)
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

## 4. Exécuter et observer (Run)
1. Lancez `dotnet run --project starters/06-polymorphisme/Bibliotheque.csproj`.
2. Comparez les descriptions observées à celles prévues pour `Livre` et `Magazine`.

## 5. Investiguer (Investigate)
- Que détermine l'implémentation réellement exécutée ?
- Pourquoi un `if` sur la classe concrète rend-il l'ajout d'un nouveau type fragile ?
- Pourquoi une capacité peut-elle être décrite indépendamment d'une hiérarchie ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : faites implémenter `IEmpruntable` à `Livre`.
  - `TODO 2` : comptez les documents dont le type expose ce contrat.
  - `TODO 3` : ajoutez `Emprunter` et `Rendre` au contrat.
- **Création autonome :** ajoutez une opération qui emprunte tous les documents empruntables.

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
- **Critères de réussite observables :** `Livre` implémente `IEmpruntable`; `Magazine` ne l'implémente pas; le catalogue compte par contrat.
- **Vérification automatique :** `dotnet test tests/06/Ex06.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Le mot-clé <code>is</code> vérifie si un objet respecte un type ou un contrat.</details>
<details><summary>Indice 2</summary>Une liste de <code>Document</code> peut contenir un objet qui ne possède pas la capacité voulue.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez un nouveau type empruntable sans modifier la hiérarchie existante.
- **Questions de transfert :** quand préférer une interface à une classe abstraite ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
