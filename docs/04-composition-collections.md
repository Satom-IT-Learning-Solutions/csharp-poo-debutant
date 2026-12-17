# Exercice 4 - Composer un catalogue

**Jalon :** `ex-04` | **Durée indicative :** 1 h 30 | **Guidage :** guidé

## 1. Objectifs et prérequis
- Représenter une bibliothèque qui possède plusieurs livres.
- Encapsuler une collection dans une classe dédiée.
- Prérequis : classes, méthodes, propriétés privées.
- **Rappel express :** quelle règle protège `Livre` ? Pourquoi exposer une méthode plutôt qu'un champ ?

## 2. La notion en bref
Une **collection** contient plusieurs objets. Dans une relation de **composition**, `Catalogue` possède les objets qu'il gère.

```csharp
class Panier
{
    private readonly List<string> noms = new();
    public int Nombre => noms.Count;

    public void Ajouter(string nom) => noms.Add(nom);
}
```

- **Vocabulaire :** `List<T>` est une collection modifiable contenant des objets du type `T`.
- **Pour aller plus loin :** [Collections C#](https://learn.microsoft.com/dotnet/csharp/tour-of-the-language/arrays).
- Le catalogue à compléter est dans `starters/04-composition-collections/Catalogue.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var catalogue = new Catalogue();
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
Console.WriteLine(catalogue.NombreDeLivres);
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet run --project starters/04-composition-collections/Bibliotheque.csproj`.
2. Ajoutez les objets à l'aide de `Catalogue.Ajouter`, puis comparez le nombre observé à votre prédiction.

## 5. Investiguer (Investigate)
- Où la collection doit-elle être stockée ?
- Comment reconnaître un doublon par titre et auteur ?
- Pourquoi ne pas exposer directement la `List<Livre>` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : faites retourner `livres.Count`.
  - `TODO 2` : ajoutez un livre et refusez un doublon.
  - `TODO 3` : trouvez un livre sans exposer la collection.
- **Création autonome :** ajoutez une opération qui compte les livres disponibles.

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
- **Critères de réussite observables :** deux livres différents sont comptés; un doublon est refusé; une recherche trouve ou non un livre.
- **Vérification automatique :** `dotnet test tests/04/Ex04.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>La propriété <code>NombreDeLivres</code> doit lire la taille de la collection privée.</details>
<details><summary>Indice 2</summary>Si le paramètre est nul, vérifiez-le avant d'accéder à ses propriétés. Cela évite une exception inattendue.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** recherchez sans tenir compte de la casse.
- **Questions de transfert :** quel identifiant distinguerait les doublons dans un vrai catalogue ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
