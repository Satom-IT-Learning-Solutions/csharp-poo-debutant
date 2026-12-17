# Exercice 3 - Faire agir les objets

**Jalon :** `ex-03` | **Durée indicative :** 1 h

## 1. Objectifs et prérequis
- Ajouter des méthodes qui expriment des actions métier et préservent les invariants.
- Distinguer une action d'un simple accès à une donnée.
- **Rappel express :** pourquoi limiter l'accès en écriture à une propriété ? Comment une méthode reçoit-elle ses paramètres ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
Console.WriteLine(livre.EstEmprunte);
livre.Emprunter();
Console.WriteLine(livre.EstEmprunte);
livre.Emprunter();
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Modifiez le programme pour observer l'état avant et après une action; confrontez la seconde tentative à votre prédiction.

## 4. Investiguer (Investigate)
- Où placer la règle qui interdit d'emprunter deux fois le même livre ?
- Quelle information doit renvoyer `Emprunter` pour que l'appelant sache si l'action a réussi ?
- Que se passe-t-il si un autre objet change directement l'état d'emprunt ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** ajoutez un état d'emprunt non modifiable directement; écrivez une méthode d'emprunt qui vérifie l'état courant; écrivez une opération permettant le retour.
- **Création autonome :** ajoutez une date d'échéance ou un nombre d'emprunts, en explicitant la règle métier.
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-03: methodes et regles metier"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** l'état initial est connu; une transition valide fonctionne; les transitions impossibles ne corrompent pas l'état; l'appelant peut constater le résultat.
- **Vérification automatique :** `./tests/check-ex-03.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Une propriété en lecture seule depuis l'extérieur oblige les appelants à passer par les opérations prévues.</details>
<details><summary>Indice 2</summary>Avant de modifier l'état, vérifiez si l'action est permise; choisissez comment signaler un refus.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** interdire un emprunt si le livre est déjà réservé.
- **Questions de transfert :** si la durée d'emprunt change, quel objet devrait porter cette règle ? Comment testeriez-vous une opération répétée ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
