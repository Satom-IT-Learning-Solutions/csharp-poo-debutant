# Projet final - Bibliothèque de quartier

**Jalon :** `ex-07` | **Durée indicative :** 2 h 30 | **Guidage :** autonome

## Cahier des charges

Faites évoluer le modèle du cours pour réaliser une bibliothèque console qui intègre les notions vues :

- Gérez au moins deux types de documents.
- Faites rechercher un document par titre.
- Permettez l'emprunt et le retour d'un document empruntable.
- Refusez les doublons, les valeurs invalides et les transitions impossibles.
- Séparez l'interface console des opérations testables de la logique métier.
- Conservez l'état en mémoire pendant l'exécution.

## Étapes de réalisation

1. Décrivez les règles d'emprunt en cinq lignes.
2. Dessinez les classes et leurs relations.
3. Implémentez progressivement les règles de chaque objet.
4. Ajoutez des tests locaux pour les cas normaux et les cas limites.
5. Préparez une explication orale de 3 à 5 minutes.

## Grille d'évaluation

| Critère | Insuffisant | Acquis | Maîtrisé |
|---|---|---|---|
| Modèle orienté objet | Les types ou responsabilités sont confondus. | Les classes, propriétés et méthodes représentent le domaine. | Les responsabilités sont claires et les invariants sont protégés. |
| Fonctionnalité | Recherche ou emprunt reste incomplet. | Recherche, emprunt et retour suivent les règles annoncées. | Les opérations sont cohérentes sur plusieurs types et cas limites. |
| Validation des entrées | Une valeur invalide provoque une erreur ou modifie l'état. | Les cas invalides sont refusés explicitement. | Chaque règle est testée et expliquée. |
| Héritage et polymorphisme | La hiérarchie ou le contrat est inutile ou incomplet. | L'abstraction et le polymorphisme évitent les branchements fragiles. | Le programme ajoute un nouveau type sans modifier les opérations communes. |
| Sécurité de base | Un secret ou une donnée personnelle réelle est committé. | Aucun secret n'est committé; les entrées sont vérifiées. | Les protections sont visibles dans le code et expliquées avec leurs limites. |
| Explication | La démarche ne peut pas être justifiée. | Les choix sont expliqués oralement ou par écrit. | L'étudiant diagnostique et corrige un problème en direct. |

## Questions de transfert

- Comment adapter le modèle si plusieurs exemplaires existent pour un même titre ?
- Que changeriez-vous pour enregistrer les données entre deux lancements ?
- Quel comportement reste identique si on ajoute un nouveau type de document ?

## Billet de sortie

- **Ce que je sais maintenant faire :** ...
- **Le choix de conception que je peux justifier :** ...
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **La prochaine notion que je veux travailler :** ...
