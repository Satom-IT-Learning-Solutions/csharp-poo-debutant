# Exercice 1 - Donner forme à un livre

**Jalon :** `ex-01` | **Durée indicative :** 1 h | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Distinguer une classe d'une instance d'objet.
- Créer plusieurs objets `Livre` avec des données propres.
- Prérequis : variables, types, méthodes simples et commande `dotnet run`.
- **Rappel express :** que contient une variable après une affectation ? À quoi sert le mot clé `new` ?

## 2. La notion en bref
Une **classe** décrit les données communes à plusieurs objets. Une **instance** est un objet créé à partir de cette classe.

```csharp
class Animal
{
    public string Nom { get; set; } = "";
}

var chat = new Animal { Nom = "Moka" };
```

- **Vocabulaire :** une **propriété** stocke une donnée nommée sur un objet.
- **Pour aller plus loin :** [Classes et objets en C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes).
- L'exemple commenté se trouve dans `starters/01-classes-objets/Livre.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var premier = new Livre("Dune", "Frank Herbert");
var second = new Livre("Dune", "Frank Herbert");
Console.WriteLine(premier.Titre);
Console.WriteLine(ReferenceEquals(premier, second));
```

## 4. Exécuter et observer (Run)
1. Depuis la racine, lancez `dotnet run --project starters/01-classes-objets/Bibliotheque.csproj`.
2. La sortie doit commencer par `Bibliothèque de quartier` et afficher le message `[TODO] Modélisez votre premier livre.`.
3. Comparez cette sortie avec votre prédiction.

## 5. Investiguer (Investigate)
- Où `Livre` est-il déclaré et pourquoi les objets peuvent-ils avoir les mêmes valeurs ?
- Que représente `ReferenceEquals(premier, second)` : l'objet ou seulement ses données ?
- Ajoutez un appel dans `Program.cs` et vérifiez où une propriété est lue.

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : dans `Livre.cs`, affectez l'auteur reçu au constructeur à `Auteur`.
  - `TODO 2` : dans `Program.cs`, créez deux `Livre` distincts avec des auteurs différents.
  - Affichez chaque titre avec `Console.WriteLine`.
- **Création autonome :** ajoutez une propriété `NumeroReference` à chaque livre et affichez-la.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-01: <ce que vous avez fait>"
  git push origin main
  git tag ex-01
  git push origin ex-01
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** deux objets sont créés, leurs auteurs sont conservés et les variables désignent des instances distinctes.
- **Vérification automatique :** `dotnet test tests/01/Ex01.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Ajoutez la classe dans un fichier .cs placé dans le dossier du projet.</details>
<details><summary>Indice 2</summary>Dans le constructeur, une affectation ressemble à <code>Auteur = auteur;</code>. Ne modifiez pas le nom du paramètre.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez une année de publication.
- **Questions de transfert :** comment modéliseriez-vous un magazine ? Quelles données resteraient propres à chaque objet ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
