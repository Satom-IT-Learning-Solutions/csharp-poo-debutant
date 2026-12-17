# Exercice 4 - Composer un catalogue

**Jalon :** `ex-04` | **Durée indicative :** 1 h 30 | **Guidage :** guidé

## 1. Objectifs et prérequis
- Ranger plusieurs objets dans une collection.
- Confier cette collection à une classe qui en contrôle l'accès.
- Prérequis : exercices 1 à 3, boucles.
- **Rappel express :** que retourne un second `Emprunter()` ? Pourquoi ?

## 2. La notion en bref
Une **collection** contient plusieurs objets. Avec la **composition**, `Catalogue` possède sa liste de livres : personne d'autre ne la modifie, tout passe par ses méthodes.

```csharp
class Panier
{
    private readonly List<string> noms = new();
    public int Nombre => noms.Count;

    public bool Contient(string cherche)
    {
        foreach (var nom in noms)
        {
            if (string.Equals(nom, cherche, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public void Ajouter(string nom) => noms.Add(nom);
}
```

- `texte.Contains(morceau, StringComparison.OrdinalIgnoreCase)` cherche un morceau de texte sans tenir compte de la casse.
- `Livre?` signifie « un `Livre` ou `null` » (aucun objet).
- **Vocabulaire :** `List<T>` est une liste d'objets de type `T`. `private readonly` : la liste est interne et ne sera pas remplacée.
- **Pour aller plus loin :** [Collections](https://learn.microsoft.com/dotnet/csharp/tour-of-the-language/arrays).

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/04-composition-collections/Program.cs`.

```csharp
var a = new Livre("Dune", "Frank Herbert");
var b = new Livre("Dune", "Frank Herbert");
a.Emprunter();
Console.WriteLine(a.EstEmprunte);
Console.WriteLine(b.EstEmprunte);
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/04-composition-collections/Bibliotheque.csproj`.
2. Deux lignes s'affichent : une par livre.

## 5. Investiguer (Investigate)
- Les deux livres ont le même contenu : pourquoi leurs états diffèrent-ils ?
- Pourquoi la liste `livres` de `Catalogue.cs` est-elle `private` ?
- Que vaut `NombreDeLivres` dans le starter, quoi qu'on ajoute ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : comptez réellement les livres.
  - `TODO 2` : ajoutez un livre en refusant `null` et les doublons.
  - `TODO 3` : recherchez par titre ; un texte vide ne trouve rien.
  - `TODO 4` : dans `Program.cs`, remplissez un catalogue avec `a` et `b` et expliquez le nombre affiché.
- **Création autonome :** ajoutez la méthode `int NombreDisponibles()` qui compte les livres non empruntés.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-04: <ce que vous avez fait>"
  git push origin main
  git tag ex-04
  git push origin ex-04
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** deux livres différents sont comptés ; un doublon (même titre et même auteur, casse ignorée) est refusé ; la recherche retourne le livre ou `null`.
- **Vérification automatique :** `dotnet test tests/04/Ex04.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-04`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Une boucle `foreach` permet à la fois de chercher un doublon, un titre et de compter.

</details>
<details><summary>Indice 2</summary>

Dans `Ajouter`, l'ordre est : `null`, puis doublon, puis ajout.

</details>
<details><summary>Indice 3</summary>

`System.NullReferenceException` : vous lisez une propriété de `null`. La pile d'appels indique `Catalogue.cs:line N` : testez la valeur avant cette ligne.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez une méthode `Retirer(string titre)`.
- **Questions de transfert :** dans une vraie bibliothèque, comment distinguer deux exemplaires du même livre ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
