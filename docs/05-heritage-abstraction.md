# Exercice 5 - Décrire des documents spécialisés

**Jalon :** `ex-05` | **Durée indicative :** 1 h 30 | **Guidage :** guidé

## 1. Objectifs et prérequis
- Regrouper ce qui est commun dans une classe de base abstraite.
- Spécialiser cette base dans plusieurs classes.
- Prérequis : exercices 1 à 4.
- **Rappel express :** quelles vérifications fait `Ajouter` avant d'ajouter ?

## 2. La notion en bref
Livres, magazines et DVD ont tous un titre. L'**héritage** permet d'écrire ce point commun une seule fois dans une **classe de base**. Elle est **abstraite** quand elle ne doit jamais être créée seule.

```csharp
abstract class Fichier
{
    protected Fichier(string nom) { Nom = nom; }
    public string Nom { get; private set; }
    public abstract string Apercu();
}

class Photo : Fichier
{
    public Photo(string nom, int largeur) : base(nom) { Largeur = largeur; }
    public int Largeur { get; private set; }
    public override string Apercu() => $"{Nom} ({Largeur} px)";
}
```

- `: base(nom)` appelle le constructeur de la base ; `protected` le réserve aux classes dérivées.
- `objet is Photo photo` vaut `true` si `objet` est une `Photo`, et la nomme `photo`.
- **Vocabulaire :** une **classe dérivée** hérite d'une base ; `abstract` annonce une méthode que chaque dérivée doit écrire avec `override`.
- **Pour aller plus loin :** [Héritage](https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/inheritance).

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/05-heritage-abstraction/Program.cs`.

```csharp
var catalogue = new Catalogue();
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
var ajoute = catalogue.Ajouter(new Livre("DUNE", "FRANK HERBERT"));
Console.WriteLine(ajoute);
Console.WriteLine(catalogue.NombreDeLivres);
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/05-heritage-abstraction/Bibliotheque.csproj`.
2. Deux lignes s'affichent. Reliez-les à la règle de doublon de l'exercice 4.

## 5. Investiguer (Investigate)
- Pourquoi le deuxième ajout est-il refusé malgré les majuscules ?
- Quelles lignes de `Livre.cs` seraient identiques dans une classe `Magazine` ?
- Après le `TODO 4`, deux lignes de `Program.cs` à adapter : lesquelles et pourquoi ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : écrivez `Document` (titre obligatoire, `DescriptionCourte()` abstraite).
  - `TODO 2` : faites dériver `Livre` de `Document` ; sa description contient titre et auteur.
  - `TODO 3` : écrivez `Magazine(string titre, int numero)` avec `Numero` ; refusez un numéro nul ou négatif avec `ArgumentOutOfRangeException`.
  - `TODO 4` : ouvrez le catalogue à tous les documents, avec `NombreDeDocuments` ; un doublon a la même description (casse ignorée).
  - `TODO 5` : `NombreDisponibles()` ne compte que les livres disponibles.
- **Création autonome :** créez `Dvd(string titre, int dureeMinutes)` avec la propriété `DureeMinutes`, strictement positive, et sa description.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-05: <ce que vous avez fait>"
  git push origin main
  git tag ex-05
  git push origin ex-05
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** `Document` est abstrait ; les trois types en héritent ; le catalogue les accepte tous ; chaque description contient le titre et la donnée propre.
- **Vérification automatique :** `dotnet test tests/05/Ex05.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-05`. Les tests couvrent `Document`, `Livre`, `Magazine` et `Dvd`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Déplacez plutôt que copier : le titre et sa validation quittent `Livre` pour `Document`.

</details>
<details><summary>Indice 2</summary>

Les signatures attendues sont `public abstract string DescriptionCourte();` dans la base et `public override ...` dans les dérivées.

</details>
<details><summary>Indice 3</summary>

`error CS0534: does not implement inherited abstract member` : la classe nommée dans le message n'a pas écrit la méthode abstraite. `CS7036` : il manque `: base(titre)`.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez un quatrième type de document de votre choix.
- **Questions de transfert :** quelle donnée deviendrait commune si chaque document avait une date d'acquisition ? Combien de fichiers changer ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
