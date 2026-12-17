# Exercice 7 - Lire une saisie et la tester

**Jalon :** `ex-07` | **Durée indicative :** 1 h 30 | **Guidage :** autonome

## 1. Objectifs et prérequis
- Convertir une saisie au clavier sans faire planter le programme.
- Écrire un test automatisé.
- Prérequis : exercices 1 à 6.
- **Rappel express :** quelle exception lève `new Magazine("Science", 0)` ?

## 2. La notion en bref
`Console.ReadLine()` retourne le texte tapé. `int.TryParse` tente de le convertir : elle retourne `false` au lieu de planter, et range le résultat dans un paramètre `out`.

```csharp
string? texte = Console.ReadLine();
if (int.TryParse(texte, out var age))
    Console.WriteLine(age + 1);
```

On sépare la conversion (testable) du clavier (dans `Program.cs`). Un **test unitaire** vérifie un petit comportement : préparer, agir, vérifier.

```csharp
public class CompteTests
{
    [Fact]
    public void UnNomVideEstRefuse()
    {
        Assert.Throws<ArgumentException>(() => new Compte(""));
    }
}
```

- **Vocabulaire :** `[Fact]` marque un test ; une **assertion** (`Assert.Equal`, `Assert.False`, `Assert.Null`…) échoue si le résultat diffère. `static` : la méthode s'appelle sur la classe (`Saisie.CreerMagazine(...)`) sans `new`.
- **Pour aller plus loin :** [Tests avec xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit).
- Un exemple de test se trouve dans `mes-tests/07-saisie-tests/MesTests.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/07-saisie-tests/Program.cs`.

```csharp
var reussi = int.TryParse("douze", out var nombre);
Console.WriteLine(reussi);
Console.WriteLine(nombre);
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/07-saisie-tests/Bibliotheque.csproj`.
2. Deux lignes s'affichent : le résultat de la conversion, puis la valeur obtenue.

## 5. Investiguer (Investigate)
- Que contient `nombre` après une conversion ratée ?
- Lancez `dotnet test mes-tests/07-saisie-tests/MesTests.csproj` : combien de tests passent ?
- Dans l'exemple de test, modifiez `42` dans `Assert.Equal`, relancez et lisez `Expected` et `Actual`. Rétablissez ensuite la valeur.

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : n'acceptez qu'un entier strictement positif.
  - `TODO 2` : construisez un magazine seulement à partir d'une saisie valide.
  - `TODO 3` : demandez titre et numéro au clavier.
  - `TODO 4` : écrivez un test du refus d'un numéro non numérique.
- **Création autonome :** ajoutez `bool EssayerLireChoix(string? texte, int maximum, out int choix)` à `Saisie` (choix entre 1 et `maximum`), et écrivez vous-même un test pour elle.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-07: <ce que vous avez fait>"
  git push origin main
  git tag ex-07
  git push origin ex-07
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** aucune saisie ne fait planter le programme ; vos tests passent et s'exécutent sans clavier.
- **Vérification automatique :** `dotnet test tests/07/Ex07.Tests.csproj` et `dotnet test mes-tests/07-saisie-tests/MesTests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-07`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Une méthode peut en appeler une autre : la validation d'un numéro sert partout.

</details>
<details><summary>Indice 2</summary>

Un paramètre `out` doit recevoir une valeur sur tous les chemins, même quand on retourne `false`.

</details>
<details><summary>Indice 3</summary>

`Assert.Equal() Failure` affiche `Expected:` (votre attente) puis `Actual:` (le résultat) et la ligne du test : décidez lequel des deux a tort.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** redemandez la saisie tant qu'elle est invalide.
- **Questions de transfert :** pourquoi est-il difficile de tester une méthode qui appelle elle-même `Console.ReadLine()` ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
