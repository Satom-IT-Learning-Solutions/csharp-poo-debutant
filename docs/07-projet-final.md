# Projet final - Bibliothèque de quartier

**Jalon :** `ex-07` | **Durée indicative :** 2 h 30

## Cahier des charges

Faites évoluer le programme des exercices pour réaliser une petite bibliothèque console. Un membre du personnel doit pouvoir consulter un catalogue, rechercher un document, emprunter un document disponible et enregistrer son retour. Choisissez au moins deux types de documents (par exemple livre et magazine), puis rendez leur description différente.

Le programme conserve son état en mémoire pendant son exécution. La persistance sur disque est facultative; aucune base de données n'est requise. Vous pouvez réorganiser les fichiers, mais gardez un point d'entrée simple et des responsabilités compréhensibles.

## Étapes de réalisation

1. Écrivez le scénario utilisateur et les règles d'emprunt en quelques lignes.
2. Dessinez les classes et leurs relations avant de coder.
3. Implémentez progressivement, en faisant un commit à chaque étape cohérente.
4. Testez les chemins normaux, les valeurs invalides et les opérations répétées.
5. Préparez une explication de 3 à 5 minutes : choix de conception, difficulté rencontrée, correction et amélioration possible.

## Grille d'évaluation

| Critère | Attendu |
|---|---|
| Fonctionnalité | Recherche, emprunt et retour suivent les règles annoncées. |
| Validation des entrées | Les entrées invalides et recherches sans résultat sont gérées explicitement. |
| Accès aux données / persistance | Le catalogue protège sa collection; son cycle de vie est expliqué. La persistance disque est facultative. |
| Sécurité de base | Pas de secrets committés; les entrées sont vérifiées; aucune donnée personnelle réelle n'est utilisée. |
| Explication de la démarche | Vous expliquez les responsabilités des objets et justifiez vos choix à l'oral ou à l'écrit. |
| Diagnostic en direct | Vous savez examiner un cas limite, localiser le problème et proposer une correction. |

## Questions de transfert

- Comment adapter le modèle si plusieurs exemplaires existent pour un même titre ?
- Que changeriez-vous pour enregistrer les données entre deux lancements ?
- Quel comportement devrait rester identique si on ajoute un nouveau type de document ? Lequel devrait varier ?

## Billet de sortie

- **Ce que je sais maintenant faire :** ...
- **Le choix de conception que je peux justifier :** ...
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **La prochaine notion que je veux travailler :** ...
