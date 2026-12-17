# Exercice 4 - Composer un catalogue

**Jalon :** `ex-04` | **Durée indicative :** 1 h 30

## 1. Objectifs et prérequis
- Représenter une bibliothèque qui possède et gère plusieurs livres.
- Utiliser une collection et déléguer une responsabilité au bon objet.
- **Rappel express :** quel invariant protège la classe `Livre` ? Pourquoi une méthode est-elle préférable à une modification directe ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var catalogue = new Catalogue();
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
Console.WriteLine(catalogue.NombreDeLivres);
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Ajoutez plusieurs livres au programme et comparez la taille observée avec votre prédiction.

## 4. Investiguer (Investigate)
- Qui devrait posséder la collection : le programme principal, `Livre` ou une classe `Catalogue` ?
- Deux livres avec des titres identiques sont-ils nécessairement des doublons ?
- Comment rechercher un livre sans exposer la collection modifiable à l'extérieur ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** créez une classe `Catalogue`; stockez-y une collection privée; ajoutez une opération pour ajouter un livre et une opération de recherche.
- **Création autonome :** empêchez un ajout qui viole une règle explicitement formulée, puis ajoutez une fonctionnalité utile (par exemple compter les livres disponibles).
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-04: composition et collections"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** le catalogue gère plusieurs objets; une recherche produit un résultat compréhensible; les règles de `Livre` restent valables lorsque le catalogue agit.
- **Vérification automatique :** `./tests/check-ex-04.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Une relation « bibliothèque possède des livres » est une relation de composition.</details>
<details><summary>Indice 2</summary>Gardez la collection interne et exposez des opérations plutôt que sa référence modifiable.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** ajoutez une recherche insensible à la casse ou un filtre sur la disponibilité.
- **Questions de transfert :** quelle règle utiliser pour reconnaître un doublon : titre, auteur, identifiant ? Quels compromis cela entraîne-t-il ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
