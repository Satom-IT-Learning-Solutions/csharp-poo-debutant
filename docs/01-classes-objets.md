# Exercice 1 - Donner forme à un livre

**Jalon :** `ex-01` | **Durée indicative :** 1 h

## 1. Objectifs et prérequis
- Distinguer une classe (description) d'un objet (instance).
- Modéliser un livre avec une classe et créer plusieurs objets.
- **Rappel express :** qu'est-ce qu'une variable ? Que produit l'opérateur `new` dans le programme que vous avez déjà écrit ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var premier = new Livre("Dune");
var second = new Livre("Dune");
Console.WriteLine(premier.Titre);
Console.WriteLine(ReferenceEquals(premier, second));
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Comparez le message `TODO` observé à votre prédiction. Créez ensuite un projet d'essai si nécessaire et exécutez le court extrait après avoir défini le strict minimum de `Livre`.

## 4. Investiguer (Investigate)
- Quelles informations communes devraient décrire chaque livre de la bibliothèque ?
- Si deux objets ont le même titre, sont-ils nécessairement le même objet ? Justifiez avec une observation.
- Où ajouteriez-vous `Livre` pour que le compilateur puisse l'utiliser ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** créez la classe `Livre`; ajoutez les propriétés `Titre` et `Auteur`; créez deux livres et affichez leurs données.
- **Création autonome :** ajoutez un numéro de référence propre à chaque livre et affichez-le. Évitez de confondre l'identité de l'objet avec son titre.
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-01: classes et objets"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** le programme crée deux livres; chacun conserve ses propres données; vous pouvez expliquer classe, instance et `new`.
- **Vérification automatique :** `./tests/check-ex-01.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Commencez par une classe portant le nom du concept que vous modélisez.</details>
<details><summary>Indice 2</summary>Une propriété auto-implémentée peut stocker chaque valeur sur l'objet qui la déclare.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** ajoutez un genre ou une année de publication.
- **Questions de transfert :** comment modéliseriez-vous un magazine ? Quelles données restent communes, et lesquelles changent ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
