# Exercice 2 - Construire un livre valide

**Jalon :** `ex-02` | **Durée indicative :** 1 h

## 1. Objectifs et prérequis
- Initialiser un objet avec un constructeur et contrôler l'accès à ses propriétés.
- Empêcher qu'un livre existe avec un titre vide ou un état incohérent.
- **Rappel express :** comment crée-t-on une instance ? Quelle différence y a-t-il entre deux livres distincts ?

## 2. Prédire (Predict)
> Avant d'exécuter le code ci-dessous, notez ce que vous pensez qu'il va afficher ou produire, et pourquoi.

```csharp
var livre = new Livre("Fondation", "Isaac Asimov");
Console.WriteLine(livre.Titre);
livre.Titre = "";
Console.WriteLine(livre.Titre);
```

## 3. Exécuter et observer (Run)
1. Ouvrez `starters/Bibliotheque/` et lancez `dotnet run`.
2. Ajoutez progressivement le constructeur et les propriétés, puis comparez le comportement de la version modifiée à votre prédiction.

## 4. Investiguer (Investigate)
- Que garantit un constructeur par rapport à une série d'affectations après `new` ?
- Qui devrait avoir le droit de changer le titre une fois le livre créé ?
- Comment signaleriez-vous clairement une donnée invalide à l'appelant ?

## 5. Modifier puis créer (Modify & Make)
- **Modification guidée :** ajoutez un constructeur recevant titre et auteur; stockez-les dans des propriétés lisibles; refusez une valeur vide selon la stratégie choisie et documentez-la.
- **Création autonome :** ajoutez une propriété modifiable uniquement par l'objet ou à la création, et démontrez qu'un autre code ne peut pas casser l'invariant.
- 💡 *Pensez à faire un commit local à la fin de cette étape (`git commit -m "ex-02: constructeur et encapsulation"`).*

## 6. Point de contrôle
- **Critères de réussite observables :** un livre valide est initialisé en une étape; les données ne peuvent pas être corrompues librement; le cas du titre vide a un comportement explicite.
- **Vérification automatique :** `./tests/check-ex-02.sh` (Windows : compilez et lancez le projet avec les commandes de [l'installation](00-installation.md)); le statut du contrôle de démarrage est visible dans l'onglet **Actions** après `git push`.
- **Indices progressifs :**
<details><summary>Indice 1</summary>Le constructeur porte le même nom que la classe.</details>
<details><summary>Indice 2</summary>Une propriété avec un accesseur privé peut être lue de l'extérieur sans y être librement modifiée.</details>

## 7. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** définissez un format cohérent pour un identifiant unique.
- **Questions de transfert :** préféreriez-vous refuser la création (exception) ou conserver un résultat d'erreur explicite ? Dans quel contexte votre choix est-il utile ?

## 8. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j'ai retenu :** ...
- **Blocage rencontré / besoin d'aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
