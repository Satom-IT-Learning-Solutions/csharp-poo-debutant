# Exercice 3 - Faire agir les objets

**Jalon :** `ex-03` | **Durée indicative :** 1 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Écrire des méthodes qui font changer l'état d'un objet.
- Refuser une transition impossible.
- Prérequis : exercices 1 et 2.
- **Rappel express :** qu'apporte `private set` ? Comment observe-t-on une exception sans arrêter le programme ?

## 2. La notion en bref
L'**état** d'un objet est la valeur de ses données à un instant. Une méthode vérifie les règles **avant** de changer cet état, puis indique par `true` ou `false` si elle l'a fait. Un livre emprunté ne peut pas être emprunté une seconde fois.

```csharp
class Badge
{
    public bool EstActif { get; private set; }

    public bool Activer()
    {
        if (EstActif) return false;
        EstActif = true;
        return true;
    }
}
```

- **Vocabulaire :** une **transition** est le passage d'un état à un autre (disponible → emprunté).
- **Pour aller plus loin :** [Méthodes](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/methods).

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher, et pourquoi.

Il se trouve en haut de `starters/03-methodes-regles-metier/Program.cs`.

```csharp
try
{
    var invalide = new Livre("   ", "Anonyme");
    Console.WriteLine("Accepté");
}
catch (ArgumentException)
{
    Console.WriteLine("Refusé");
}
```

## 4. Exécuter et observer (Run)
1. Depuis la racine du dépôt, avant toute modification, lancez `dotnet run --project starters/03-methodes-regles-metier/Bibliotheque.csproj`.
2. Comparez la ligne affichée avec votre prédiction : quel bloc a été exécuté ?

## 5. Investiguer (Investigate)
- Quelle ligne du constructeur provoque le passage dans `catch` ?
- Que retourne `Emprunter()` dans le starter, quel que soit l'état ?
- Pourquoi `EstEmprunte` ne doit-il pas être modifiable depuis `Program.cs` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : écrivez la règle d'emprunt dans `Emprunter`.
  - `TODO 2` : écrivez la règle de retour dans `Rendre`.
  - `TODO 3` : dans `Program.cs`, empruntez deux fois le même livre et affichez les deux résultats.
- **Création autonome :** ajoutez `NombreEmprunts`, qui compte les emprunts réussis et ne se modifie pas de l'extérieur.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-03: <ce que vous avez fait>"
  git push origin main
  git tag ex-03
  git push origin ex-03
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** premier emprunt `True`, second `False` ; un retour réussit une seule fois ; le compteur ignore les refus.
- **Vérification automatique :** `dotnet test tests/03/Ex03.Tests.csproj`, puis le statut dans l'onglet **Actions** après le push du tag `ex-03`.
- **Indices progressifs :**

<details><summary>Indice 1</summary>

Commencez par le cas de refus : une condition, puis `return false`.

</details>
<details><summary>Indice 2</summary>

Le compteur change au même endroit que l'état, après la vérification. `++` ajoute 1.

</details>
<details><summary>Indice 3</summary>

`error CS0161: not all code paths return a value` : un chemin de votre méthode se termine sans `return`. La ligne indiquée est celle de la méthode.

</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** interdisez plus de 50 emprunts du même exemplaire.
- **Questions de transfert :** un appelant reçoit `false` : quelles informations lui manquent ? Comment les fournir ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
