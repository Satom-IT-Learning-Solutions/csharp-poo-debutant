# Exercice 2 - Construire un livre valide

**Jalon :** `ex-02` | **Durée indicative :** 1 h | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Refuser des valeurs invalides dès la création d'un objet.
- Protéger les données contre une modification extérieure.
- Prérequis : exercice 1.
- **Rappel express :** que crée `new Livre(...)` ? Deux variables peuvent-elles désigner le même objet ?

## 2. La notion en bref
Un **constructeur** porte le nom de la classe et s'exécute à chaque `new`. C'est l'endroit où refuser des valeurs invalides. L'**encapsulation** consiste à laisser l'objet seul maître de son état : avec `private set`, seul le code de la classe peut écrire.

```csharp
class Compte
{
    public Compte(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom est obligatoire.", nameof(nom));
        Nom = nom;
    }

    public string Nom { get; private set; }
}
```

Pour observer un refus sans arrêter le programme :

```csharp
try { var compte = new Compte(""); }
catch (ArgumentException) { Console.WriteLine("Nom refusé"); }
```

- **Vocabulaire :** une **exception** signale une erreur ; `throw` la déclenche, `catch` la récupère. Un **invariant** est une règle toujours vraie pour un objet (« un livre a un titre »).
- **Pour aller plus loin :** [Constructeurs](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/constructors).
- Les zones à compléter sont dans `starters/02-constructeurs-encapsulation/Livre.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/02-constructeurs-encapsulation/Program.cs`.

```csharp
var original = new Livre("Fondation", "Isaac Asimov");
var copie = original;
copie.Titre = "Autre titre";
Console.WriteLine(original.Titre);
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/02-constructeurs-encapsulation/Bibliotheque.csproj`.
2. Une seule ligne s'affiche. Notez quel objet a réellement été modifié.

## 5. Investiguer (Investigate)
- On a modifié `copie` : pourquoi `original` a-t-il changé ?
- Que se passe-t-il aujourd'hui avec `new Livre("", "")` ? Quel invariant est violé ?
- Après les `TODO 1` et `TODO 2`, lancez la compilation et lisez l'erreur `CS0272` : quelle ligne désigne-t-elle ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : réservez l'écriture de `Titre` à la classe.
  - `TODO 2` : faites de même pour `Auteur`.
  - `TODO 3` : dans le constructeur, refusez un titre vide ou composé d'espaces.
  - `TODO 4` : refusez de même un auteur vide.
  - `TODO 5` : dans `Program.cs`, retirez la ligne que le compilateur refuse désormais.
- **Création autonome :** ajoutez une propriété `NombreDePages` (non modifiable de l'extérieur) et une méthode `bool DefinirNombreDePages(int nombre)` qui refuse zéro et les négatifs en retournant `false`.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-02: <ce que vous avez fait>"
  git push origin main
  git tag ex-02
  git push origin ex-02
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** un titre ou un auteur vide lève `ArgumentException` ; `Titre`, `Auteur` et `NombreDePages` ne se modifient pas de l'extérieur.
- **Vérification automatique :** `dotnet test tests/02/Ex02.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-02`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Une méthode `bool` retourne `false` pour signaler un refus, avant de rien modifier.

</details>
<details><summary>Indice 2</summary>

Placez chaque vérification avant l'affectation correspondante, avec `string.IsNullOrWhiteSpace(...)` comme dans l'exemple.

</details>
<details><summary>Indice 3</summary>

`error CS0272 ... the set accessor is inaccessible` : `Program.cs(ligne,colonne)` essaie encore d'écrire dans une propriété protégée. Tant que cette ligne existe, les tests ne compilent pas.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** refusez aussi un titre de plus de 200 caractères.
- **Questions de transfert :** une exception est-elle toujours préférable à un `false` retourné ? Comparez le constructeur et `DefinirNombreDePages`.

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
