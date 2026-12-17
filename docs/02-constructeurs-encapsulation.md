# Exercice 2 - Construire un livre valide

**Jalon :** `ex-02` | **Durée indicative :** 1 h | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Initialiser un objet avec un constructeur.
- Protéger les données avec des accesseurs privés.
- Prérequis : exercice 1, propriété, classe et mot clé `new`.
- **Rappel express :** que garantit `new Livre(...)` ? Deux objets identiques sont-ils identiques ?

## 2. La notion en bref
Un **constructeur** garantit une initialisation minimale. **Encapsulation** signifie que l'objet décide si son état peut être modifié.

```csharp
class Compte
{
    public Compte(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom est obligatoire.");
        Nom = nom;
    }

    public string Nom { get; private set; }
}
```

- **Vocabulaire :** un **invariant** est une règle que l'objet respecte en permanence.
- **Pour aller plus loin :** [Constructeurs](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/constructors).
- Les constructeurs à compléter sont dans `starters/02-constructeurs-encapsulation/Livre.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var livre = new Livre("Fondation", "Isaac Asimov");
Console.WriteLine(livre.Titre);
livre.Titre = "";
Console.WriteLine(livre.Titre);
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet run --project starters/02-constructeurs-encapsulation/Bibliotheque.csproj`.
2. Comparez le comportement actuel du starter avec votre prédiction.

## 5. Investiguer (Investigate)
- Que se passe-t-il si `titre` ou `auteur` contient uniquement des espaces ?
- Pourquoi une affectation extérieure peut-elle casser l'invariant ?
- Quelle exception est adaptée pour signaler un argument invalide ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` à `TODO 2` : utilisez `private set` pour `Titre` et `Auteur`.
  - `TODO 3` : vérifiez les deux arguments avec `string.IsNullOrWhiteSpace(...)`.
  - Lancez `ArgumentException` avec le nom du paramètre.
- **Création autonome :** ajoutez une propriété `Editeur` initialisée au constructeur et protégée en écriture.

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
- **Critères de réussite observables :** un titre ou auteur vide produit une exception; les propriétés n'ont plus de setter public.
- **Vérification automatique :** `dotnet test tests/02/Ex02.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Dans un setter privé, seul le code intérieur à la classe peut écrire.</details>
<details><summary>Indice 2</summary>Une erreur peut contenir <code>ArgumentException</code>; vérifiez d'abord la ligne marquée par le message du compilateur.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** imposez un format pour la première lettre du titre.
- **Questions de transfert :** une exception est-elle toujours préférable à une valeur d'erreur ? Selon quel contexte ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
