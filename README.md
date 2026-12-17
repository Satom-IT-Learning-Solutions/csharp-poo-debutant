# Programmation orientée objet avec C#

Un parcours guidé pour apprendre les bases de la programmation orientée objet en C# en faisant évoluer une petite application de bibliothèque de quartier.

## Objectifs opérationnels

À la fin du parcours, vous pourrez :

- créer des classes et des objets adaptés à un problème ;
- définir des constructeurs, des propriétés et des méthodes ;
- protéger l'état d'un objet et valider les opérations ;
- relier des objets par composition et gérer des collections ;
- expliquer et mettre en œuvre l'héritage, l'abstraction et le polymorphisme ;
- lire une saisie sans faire planter le programme et écrire des tests ;
- tester des cas limites, diagnostiquer une erreur et expliquer vos choix.

## Public, prérequis, durée et environnement

- **Public :** débutants en C# connaissant les bases de la programmation.
- **Prérequis :** variables, types, conditions, boucles, méthodes simples et usage élémentaire du terminal.
- **Durée indicative :** 11 h 30, projet final inclus (hors installation).
- **Environnement :** SDK .NET 10 et un éditeur de texte ou Visual Studio Code avec l'extension C# Dev Kit. Les commandes `dotnet` sont identiques sur Windows, macOS et Linux.

## Avant de commencer

1. Faites le [diagnostic de départ](docs/auto-diagnostic.md), sans chercher les réponses.
2. Suivez la section [Git et GitHub](docs/00-installation.md) pour installer les outils.
3. Copiez le cours dans votre compte GitHub.

<!-- satom-git:copie v1 -->
### Copier le cours dans votre compte GitHub

Ce dépôt est un **modèle** : vous travaillez dans **votre propre copie**, jamais dans le dépôt du cours.

1. En haut de la page de ce dépôt, cliquez sur **Use this template**, puis **Create a new repository**.
2. Remplissez le formulaire :
   - **Owner :** votre compte ;
   - **Repository name :** `csharp-poo-debutant` ;
   - **Visibilité :** **Private**, sauf consigne contraire de votre enseignant.
3. Cliquez sur **Create repository**. Vous arrivez sur votre copie : `https://github.com/<votre-identifiant>/csharp-poo-debutant`.
4. Dans un terminal, placez-vous dans le dossier où vous rangez vos cours, puis récupérez votre copie :

   ```bash
   gh repo clone <votre-identifiant>/csharp-poo-debutant
   cd csharp-poo-debutant
   ```

   **Toutes les commandes du cours se lancent depuis ce dossier** (la racine du dépôt).
5. Vérifiez que votre dossier est bien relié à votre copie :

   ```bash
   git remote -v
   ```

   Les deux lignes affichées doivent contenir `github.com/<votre-identifiant>/csharp-poo-debutant`. Si elles contiennent `Satom-IT-Learning-Solutions`, vous avez récupéré le dépôt du cours au lieu de votre copie : supprimez ce dossier et recommencez à l'étape 1.
6. *Si votre enseignant le demande*, donnez-lui accès à votre copie : **Settings** → **Collaborators** → **Add people**, puis saisissez son identifiant GitHub.

4. Terminez l'installation propre à C# et lancez le starter de l'exercice 1.

## Travailler avec Git et GitHub

<!-- satom-git:travail v1 -->
### Enregistrer son travail

Un **commit** est une photo de votre code à un instant donné, accompagnée d'un message qui dit ce qui a changé. Un **push** envoie vos commits sur GitHub. Faites un commit dès qu'une étape fonctionne, et un push au moins à la fin de chaque séance.

```bash
git status
git add .
git commit -m "ex-01: <ce que vous avez fait>"
git push origin main
```

| Commande | Ce qu'elle fait |
|---|---|
| `git status` | Liste les fichiers modifiés depuis le dernier commit. |
| `git add .` | Ajoute toutes ces modifications au prochain commit. |
| `git commit -m "…"` | Crée le commit avec votre message. |
| `git push origin main` | Envoie vos commits sur votre copie GitHub. |

- Dans le message, remplacez `01` par le numéro de l'exercice en cours et décrivez la modification en quelques mots, par exemple `ex-02: ajouter le constructeur`.
- Avant `git add .`, lisez la liste affichée par `git status` : aucun mot de passe, fichier personnel ou dossier de compilation ne doit y apparaître.
- Pour revoir vos derniers commits : `git log --oneline -5`.

<!-- satom-git:jalon v1 -->
### Poser un jalon

Un **jalon** est une étiquette Git (un *tag*) nommée `ex-01`, `ex-02`… que vous posez sur votre dernier commit pour dire « j'ai terminé cet exercice ». Quand vous envoyez cette étiquette sur GitHub, les tests de l'exercice se lancent automatiquement.

À la fin de chaque exercice, depuis la racine du dépôt (exemple pour l'exercice 01) :

```bash
git status
git push origin main
git tag ex-01
git push origin ex-01
```

| Commande | Ce qu'elle fait |
|---|---|
| `git status` | Doit afficher `nothing to commit, working tree clean`. Sinon, faites d'abord un commit (voir « Enregistrer son travail »). |
| `git push origin main` | Envoie votre code sur GitHub, s'il ne l'est pas déjà. |
| `git tag ex-01` | Pose l'étiquette `ex-01` sur votre dernier commit. |
| `git push origin ex-01` | Envoie l'étiquette sur GitHub : la vérification démarre. |

Pour voir vos étiquettes et le commit sur lequel chacune est posée :

```bash
git tag
git log --oneline --decorate -5
```

L'étiquette apparaît entre parenthèses à côté du commit, par exemple `(tag: ex-01)`.

Vous pouvez reposer une étiquette autant de fois que nécessaire (voir « Problèmes fréquents ») : seule la dernière vérification compte.

<!-- satom-git:resultat v1 -->
### Lire le résultat de la vérification

1. Sur la page de votre copie GitHub, ouvrez l'onglet **Actions**.
2. Repérez la ligne **Vérification ex-01** (avec le numéro de votre exercice). Un rond jaune signifie que la vérification est en cours : attendez quelques minutes.
3. Lisez le résultat :
   - ✅ **coche verte** : les tests de l'exercice passent. Vous pouvez passer à l'exercice suivant.
   - ❌ **croix rouge** : au moins un test échoue. Cliquez sur la ligne, puis sur l'étape marquée en rouge, et cherchez les lignes qui commencent par `[TEST]`. Elles indiquent ce qui était attendu, ce qui a été observé et une piste à vérifier.
4. Après une croix rouge : corrigez votre code, relancez les tests sur votre ordinateur avec la commande indiquée dans l'exercice, faites un commit, puis reposez l'étiquette (voir « Problèmes fréquents »).

Un push sans étiquette lance seulement une vérification de compilation, nommée **Vérification main** : une coche verte sur celle-ci ne signifie pas que l'exercice est réussi.

<!-- satom-git:problemes v1 -->
### Problèmes fréquents

| Message ou situation | Que faire |
|---|---|
| `fatal: not a git repository` | Vous n'êtes pas dans le dossier du cours. Placez-vous dedans avec `cd`, puis recommencez. |
| `Author identity unknown` ou `Please tell me who you are` | Faites l'étape « Vous présenter à Git » du guide d'installation. |
| `Authentication failed`, `Permission denied`, ou le terminal demande un mot de passe | Lancez `gh auth login` (voir le guide d'installation), puis `gh auth setup-git`, et recommencez. |
| `nothing to commit, working tree clean` au moment du commit | Il n'y a rien de nouveau à enregistrer. Vérifiez que vos fichiers sont bien sauvegardés dans l'éditeur. |
| `src refspec main does not match any` | Aucun commit n'existe encore. Faites un commit, puis recommencez le push. |
| `! [rejected] main -> main (fetch first)` | Votre copie GitHub contient un commit que vous n'avez pas (par exemple une modification faite sur le site). Lancez `git pull --no-rebase --no-edit origin main`, puis `git push origin main`. N'utilisez **jamais** `--force`. |
| `CONFLICT` après `git pull` | Ouvrez chaque fichier indiqué, gardez la bonne version entre les marqueurs `<<<<<<<`, `=======` et `>>>>>>>`, supprimez les marqueurs, puis lancez `git add .`, `git commit -m "ex-01: résoudre le conflit"` et `git push origin main`. En cas de doute, demandez de l'aide avant de continuer. |
| `tag 'ex-01' already exists`, étiquette posée sur le mauvais commit, ou exercice corrigé après une croix rouge | Reposez l'étiquette sur votre dernier commit avec les commandes ci-dessous. |
| L'étiquette est envoyée mais pas le code | Lancez `git push origin main`, puis reposez l'étiquette avec les commandes ci-dessous. |
| Aucune vérification n'apparaît dans l'onglet **Actions** | Vérifiez que l'étiquette a été envoyée (`git push origin ex-01`) et que vous regardez **votre copie**, pas le dépôt du cours. |

**Reposer une étiquette** (exemple pour l'exercice 01) :

```bash
git tag -d ex-01
git push origin --delete ex-01
git tag ex-01
git push origin ex-01
```

| Commande | Ce qu'elle fait |
|---|---|
| `git tag -d ex-01` | Supprime l'étiquette sur votre ordinateur. |
| `git push origin --delete ex-01` | Supprime l'étiquette sur GitHub. Si GitHub répond qu'elle n'existe pas, continuez. |
| `git tag ex-01` | Pose l'étiquette sur votre dernier commit. |
| `git push origin ex-01` | Envoie l'étiquette : une nouvelle vérification démarre. |

## Parcours

| Étape | Sujet | Jalon | Durée indicative |
|---|---|---:|---:|
| [01 — Classes et objets](docs/01-classes-objets.md) | Modéliser un livre et créer des instances | `ex-01` | 1 h |
| [02 — Constructeurs et encapsulation](docs/02-constructeurs-encapsulation.md) | Initialiser et protéger l'état | `ex-02` | 1 h |
| [03 — Méthodes et règles métier](docs/03-methodes-regles-metier.md) | Faire changer l'état selon des règles | `ex-03` | 1 h |
| [04 — Composition et collections](docs/04-composition-collections.md) | Construire un catalogue | `ex-04` | 1 h 30 |
| [05 — Héritage et abstraction](docs/05-heritage-abstraction.md) | Factoriser des types apparentés | `ex-05` | 1 h 30 |
| [06 — Polymorphisme](docs/06-polymorphisme.md) | Agir par capacité plutôt que par classe | `ex-06` | 1 h 30 |
| [07 — Saisie et tests](docs/07-saisie-tests.md) | Lire le clavier et vérifier son code | `ex-07` | 1 h 30 |
| [Projet final](docs/08-projet-final.md) | Réaliser et expliquer sa version | `ex-08` | 2 h 30 |

## Glossaire

- **Assertion** : vérification qui fait échouer un test si le résultat diffère. [Exercice 7](docs/07-saisie-tests.md).
- **Classe** : description d'une famille d'objets, avec ses données et ses comportements. [Exercice 1](docs/01-classes-objets.md).
- **Classe abstraite** : modèle commun qui ne peut pas être instancié directement. [Exercice 5](docs/05-heritage-abstraction.md).
- **Classe de base** : classe dont d'autres héritent. [Exercice 5](docs/05-heritage-abstraction.md).
- **Classe dérivée** : classe qui hérite d'une classe de base. [Exercice 5](docs/05-heritage-abstraction.md).
- **Collection** : objet qui en contient plusieurs autres. [Exercice 4](docs/04-composition-collections.md).
- **Composition** : relation dans laquelle un objet possède d'autres objets. [Exercice 4](docs/04-composition-collections.md).
- **Constructeur** : bloc appelé par `new` pour initialiser un objet. [Exercice 1](docs/01-classes-objets.md).
- **Contrat** : liste des membres qu'une classe promet de fournir. [Exercice 6](docs/06-polymorphisme.md).
- **Encapsulation** : protection de l'état d'un objet derrière ses propriétés et opérations. [Exercice 2](docs/02-constructeurs-encapsulation.md).
- **État** : valeur des données d'un objet à un instant. [Exercice 3](docs/03-methodes-regles-metier.md).
- **Exception** : signal d'erreur que l'on déclenche avec `throw` et récupère avec `catch`. [Exercice 2](docs/02-constructeurs-encapsulation.md).
- **Héritage** : reprise par une classe des membres d'une classe de base. [Exercice 5](docs/05-heritage-abstraction.md).
- **Instance** : objet concret créé à partir d'une classe. [Exercice 1](docs/01-classes-objets.md).
- **Interface** : contrat qui décrit une capacité sans imposer de classe de base. [Exercice 6](docs/06-polymorphisme.md).
- **Invariant** : règle que l'état d'un objet respecte toujours. [Exercice 2](docs/02-constructeurs-encapsulation.md).
- **Polymorphisme** : même appel, comportement propre à chaque objet. [Exercice 6](docs/06-polymorphisme.md).
- **Propriété** : donnée nommée d'un objet. [Exercice 1](docs/01-classes-objets.md).
- **Test unitaire** : code qui vérifie automatiquement un petit comportement. [Exercice 7](docs/07-saisie-tests.md).
- **Transition** : passage d'un état à un autre. [Exercice 3](docs/03-methodes-regles-metier.md).

## Lire un message d'erreur

Dans un message C#, lisez d'abord le fichier, puis le numéro de ligne, puis la description de l'erreur. Corrigez la **première** erreur avant celles qui suivent. Exemple :

```text
Program.cs(8,19): error CS0103: The name 'titre' does not exist in the current context
```

Ici, `Program.cs` est le fichier, `8` est la ligne, `19` est la colonne et `CS0103` indique un nom inconnu.

## Règles de travail et usage transparent de l'IA

- Ne commitez jamais de mot de passe réel, de clé API ou de donnée personnelle.
- Vous pouvez demander à une IA d'expliquer un message d'erreur, de reformuler une notion ou de proposer des questions de révision. Ne lui demandez pas de générer tout l'exercice à votre place et ne rendez pas un code que vous ne pouvez pas expliquer.
- Indiquez en une ligne l'aide utilisée dans chaque billet de sortie : IA, pair, documentation, ou « aucune ».
- La compréhension est vérifiée par l'explication, le débogage et une modification de contrainte. Elle n'est pas mesurée par un détecteur de texte IA ni par le nombre de commits.

## Ressources

- [Télécharger le SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Tutoriel Microsoft Learn sur la POO en C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/tutorials/oop)
- [Classes et objets en C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes)
- [Documentation du langage C#](https://learn.microsoft.com/dotnet/csharp/)
- [Visual Studio Code — prise en main de C#](https://code.visualstudio.com/docs/csharp/get-started)
- [Installation .NET sous Windows](https://learn.microsoft.com/dotnet/core/install/windows)
- [Installation .NET sous macOS](https://learn.microsoft.com/dotnet/core/install/macos)
- [Installation .NET sous Linux](https://learn.microsoft.com/dotnet/core/install/linux)
