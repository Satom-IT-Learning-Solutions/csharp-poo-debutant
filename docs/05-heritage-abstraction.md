# Exercice 5 - Décrire des documents spécialisés

**Jalon :** `ex-05` | **Durée indicative :** 1 h 30 | **Guidage :** guidé

## 1. Objectifs et prérequis
- Identifier les données communes à plusieurs types.
- Utiliser une classe de base abstraite.
- Prérequis : classes, constructeurs, méthodes et collection.
- **Rappel express :** quelles données sont communes à plusieurs documents ? Pourquoi `Livre` possède-t-il une collection dans le catalogue ?

## 2. La notion en bref
Une **classe de base** contient les membres communs. Une **classe abstraite** représente un concept qui ne doit pas être instancié directement.

```csharp
abstract class Fichier
{
    public string Nom { get; }
    protected Fichier(string nom) => Nom = nom;
    public abstract string Apercu();
}
```

- **Vocabulaire :** une **classe dérivée** spécialise une classe de base avec `: Base`.
- **Pour aller plus loin :** [Héritage en C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/inheritance).
- Les classes `Document`, `Livre` et `Magazine` sont dans `starters/05-heritage-abstraction/`.

## 3. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
Document document = new Livre("Dune", "Frank Herbert");
Console.WriteLine(document.Titre);
Console.WriteLine(document.DescriptionCourte());
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet run --project starters/05-heritage-abstraction/Bibliotheque.csproj`.
2. La description peut encore contenir `[TODO]`; observez avant de corriger les méthodes.

## 5. Investiguer (Investigate)
- Pourquoi `Document` ne devrait-il pas être instancié directement ?
- Pourquoi `: base(titre)` initialise-t-il la partie commune ?
- Quelles données appartiennent à `Livre` mais pas à `Magazine` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :**
  - `TODO 1` : donnez une description propre au livre.
  - `TODO 2` : donnez une description propre au magazine avec son numéro.
  - Gardez `Titre` dans `Document`.
- **Création autonome :** ajoutez un troisième type concret sans copier les données communes.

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
- **Critères de réussite observables :** `Document` est abstrait; `Livre` et `Magazine` héritent de lui; chaque description est spécifique.
- **Vérification automatique :** `dotnet test tests/05/Ex05.Tests.csproj`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Une méthode abstraite oblige chaque classe dérivée à fournir une implémentation.</details>
<details><summary>Indice 2</summary>Dans une classe dérivée, utilisez <code>public override string DescriptionCourte()</code>.</details>

## 8. Défi facultatif et questions de réflexion
*Cette section est facultative et n'est pas comptée dans la durée indicative.*
- **Défi (optionnel) :** ajoutez une classe `Revue` avec une périodicité.
- **Questions de transfert :** quelle donnée devient-elle commune à tous les types ? Quelle donnée reste propre à un seul type ?

## 9. Billet de sortie
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
