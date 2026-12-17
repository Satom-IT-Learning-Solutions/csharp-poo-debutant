# Exercice 1 - Donner forme à un livre

**Jalon :** `ex-01` | **Durée indicative :** 1 h | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Distinguer une classe d'une instance.
- Compléter une classe et créer des objets qui gardent leurs propres données.
- Prérequis : variables, types, méthodes simples, commandes de base du terminal.
- **Rappel express :** que contient une variable après une affectation ?

## 2. La notion en bref
Une **classe** décrit les données communes à une famille d'objets. Une **instance** (ou objet) est un exemplaire créé à partir de cette classe avec `new`. Dans notre bibliothèque, `Livre` est la classe ; « Dune » posé sur l'étagère est une instance.

```csharp
class Animal
{
    public string Nom { get; set; } = "";
}

var chat = new Animal();
chat.Nom = "Moka";
Console.WriteLine(chat.Nom);
```

- **Vocabulaire :** une **propriété** est une donnée nommée d'un objet. Un **constructeur** est le bloc `public Livre(...)` qui reçoit les valeurs écrites après `new Livre` ; il est fourni ici et vous l'écrirez à l'exercice 2.
- **Pour aller plus loin :** [Classes](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes).
- L'exemple commenté se trouve en haut de `starters/01-classes-objets/Livre.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/01-classes-objets/Program.cs`.

```csharp
var premier = new Livre("Dune", "Frank Herbert");
var second = new Livre("Dune", "Frank Herbert");
Console.WriteLine(premier.Titre);
Console.WriteLine(ReferenceEquals(premier, second));
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/01-classes-objets/Bibliotheque.csproj`.
2. Le terminal affiche deux lignes (la première exécution prend quelques secondes de plus). Comparez-les avec votre prédiction.

## 5. Investiguer (Investigate)
- Les deux livres ont le même titre et le même auteur : pourquoi la deuxième ligne affiche-t-elle cette réponse ?
- Dans `Program.cs`, ajoutez `Console.WriteLine(premier.Auteur);` et lancez à nouveau. Le résultat est faux : dans quel fichier et à quelle ligne est le problème ?
- Que compare `ReferenceEquals` : le contenu des objets ou les objets eux-mêmes ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : dans `Livre.cs`, faites conserver l'auteur reçu.
  - `TODO 2` : dans `Program.cs`, affichez l'auteur de `premier` (la ligne ajoutée à la section 5 convient).
  - `TODO 3` : dans `Program.cs`, créez `troisieme` avec un autre titre et un autre auteur, puis affichez les deux.
- **Création autonome :** ajoutez à `Livre` une propriété `NumeroReference` de type `int`, lisible et modifiable. Donnez un numéro différent à `premier` et `second`, puis affichez-les.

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
- **Critères de réussite observables :** l'auteur affiché est celui donné à `new` ; chaque livre garde son propre numéro de référence. Au départ, les trois tests échouent : c'est normal.
- **Vérification automatique :** `dotnet test tests/01/Ex01.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-01`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Une propriété se déclare dans la classe, en dehors du constructeur, sur le modèle de `Titre`.

</details>
<details><summary>Indice 2</summary>

Dans un constructeur, on recopie un paramètre dans une propriété : `NomDeLaPropriete = nomDuParametre;`. La majuscule compte.

</details>
<details><summary>Indice 3</summary>

`error CS1002: ; expected` : il manque un point-virgule. Le message commence par le fichier et `(ligne,colonne)` : ouvrez ce fichier à cette ligne et regardez aussi la précédente.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez une année de publication.
- **Questions de transfert :** comment modéliseriez-vous un magazine ? Quelles données resteraient propres à chaque exemplaire ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
