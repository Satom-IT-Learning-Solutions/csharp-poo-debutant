# Exercice 3 - Faire agir les objets

**Jalon :** `ex-03` | **Durée indicative :** 1 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Ajouter des méthodes qui expriment des actions métier.
- Refuser une transition d'état invalide.
- Prérequis : constructeur, propriétés privées et exception.
- **Rappel express :** pourquoi protéger un setter ? Que signifie un invariant ?

## 2. La notion en bref
Une méthode fait changer ou demander l'état d'un objet. Elle vérifie les règles avant toute modification.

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

- **Vocabulaire :** une **transition** est le passage d'un état à un autre.
- **Pour aller plus loin :** [Méthodes C#](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/methods).
- Les méthodes à compléter sont dans `starters/03-methodes-regles-metier/Livre.cs`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
Console.WriteLine(livre.EstEmprunte);
livre.Emprunter();
Console.WriteLine(livre.EstEmprunte);
livre.Emprunter();
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet run --project starters/03-methodes-regles-metier/Bibliotheque.csproj`.
2. Comparez la sortie au résultat attendu de votre prédiction.

## 5. Investiguer (Investigate)
- Quelle condition empêche un double emprunt ?
- Quelle valeur permet à l'appelant de savoir si l'action a réussi ?
- Pourquoi `EstEmprunte` reste-t-il privé en écriture ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : dans `Emprunter`, refusez un état déjà emprunté.
  - `TODO 2` : dans `Rendre`, refusez un retour si le livre n'est pas emprunté.
  - Faites retourner `true` seulement lorsqu'une transition a eu lieu.
- **Création autonome :** ajoutez un compteur d'emprunts accessible en lecture seule.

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
- **Critères de réussite observables :** le premier emprunt réussit, le deuxième échoue, le retour fonctionne une fois.
- **Vérification automatique :** `dotnet test tests/03/Ex03.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Si une condition est vraie, une méthode peut retourner <code>false</code> avant de modifier l'état.</details>
<details><summary>Indice 2</summary>Recherchez les lignes marquées par le message de test; commencez par <code>TODO 1</code> dans <code>Emprunter</code>.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez une règle qui empêche un livre réservé d'être emprunté.
- **Questions de transfert :** si l'opération échoue, quelle information doit recevoir l'appelant ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
