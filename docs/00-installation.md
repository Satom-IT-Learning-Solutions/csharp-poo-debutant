# Installation et vérification de l'environnement

Le cours cible le **SDK .NET 10** et des applications console. Le SDK comprend le compilateur C# et la commande `dotnet`. Vous n'avez pas besoin d'installer un serveur ou une base de données.

<!-- satom-git:installation v1 -->
## Git et GitHub

**Git** enregistre l'historique de votre code sur votre ordinateur. **GitHub** conserve une copie de votre travail en ligne et vérifie automatiquement vos exercices. Ces étapes se font **une seule fois par ordinateur**.

### 1. Créer un compte GitHub

Si vous n'en avez pas encore, créez un compte sur [github.com/signup](https://github.com/signup). Notez votre **identifiant** : il apparaît dans l'adresse de vos dépôts, `https://github.com/<votre-identifiant>`.

### 2. Installer Git et GitHub CLI

- **Windows :** installez [Git for Windows](https://git-scm.com/download/win) en gardant les options par défaut, puis [GitHub CLI](https://cli.github.com/).
- **macOS :** installez [Homebrew](https://brew.sh/) si vous ne l'avez pas, puis lancez `brew install git gh`.
- **Linux :** installez le paquet `git` avec le gestionnaire de paquets de votre distribution, puis GitHub CLI en suivant [les instructions officielles](https://github.com/cli/cli/blob/trunk/docs/install_linux.md).

Fermez le terminal, ouvrez-en un nouveau, puis vérifiez :

```bash
git --version
gh --version
```

Chaque commande doit afficher un numéro de version (par exemple `git version 2.x.x` et `gh version 2.x.x`). Si le terminal répond que la commande est introuvable, fermez-le, rouvrez-le, et vérifiez l'installation.

### 3. Vous présenter à Git

```bash
git config --global user.name "Prénom Nom"
git config --global user.email "votre-adresse@example.com"
git config --global init.defaultBranch main
```

Remplacez le nom et l'adresse par les vôtres. Utilisez l'adresse de votre compte GitHub, ou l'adresse `…@users.noreply.github.com` indiquée dans **Settings → Emails** de GitHub si vous préférez garder votre adresse privée. Ces informations apparaissent dans l'historique de vos commits ; ce ne sont pas des mots de passe.

### 4. Connecter le terminal à GitHub

```bash
gh auth login
```

Répondez aux questions dans cet ordre : `GitHub.com` → `HTTPS` → `Yes` (authentifier Git avec vos identifiants GitHub) → `Login with a web browser`. Copiez le code à 8 caractères affiché, appuyez sur Entrée, collez le code dans la page qui s'ouvre et validez. Vérifiez ensuite :

```bash
gh auth status
```

La réponse doit contenir `Logged in to github.com account <votre-identifiant>`.

**Critère de réussite :** `git --version`, `gh --version` et `gh auth status` fonctionnent sans erreur.

## 1. Installer le SDK

- **Windows :** installez le SDK depuis [dotnet.microsoft.com/download/dotnet/10.0](https://dotnet.microsoft.com/download/dotnet/10.0), ou suivez [les instructions Windows](https://learn.microsoft.com/dotnet/core/install/windows).
- **macOS :** choisissez le programme d'installation adapté à votre processeur sur la [page .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), ou suivez [les instructions macOS](https://learn.microsoft.com/dotnet/core/install/macos).
- **Linux :** suivez [les instructions .NET pour Linux](https://learn.microsoft.com/dotnet/core/install/linux) correspondant à votre distribution et installez le paquet **SDK**, pas seulement le runtime.

## 2. Installer un éditeur

Un éditeur n'est pas obligatoire : tout le parcours peut se faire avec le terminal et un éditeur de texte. Pour une expérience guidée, installez [Visual Studio Code](https://code.visualstudio.com/) et l'extension Microsoft **C# Dev Kit**. Sous Windows, Visual Studio Community est aussi une option.

## 3. Vérifier les commandes

Ouvrez un nouveau terminal et exécutez :

```text
dotnet --version
dotnet --list-sdks
```

Le SDK `10.0.x` doit apparaître. Puis créez et exécutez un projet temporaire :

```text
dotnet new console -n VerificationCSharp
cd VerificationCSharp
dotnet run
```

Le programme doit afficher `Hello, World!`. Pour revenir au cours, quittez le dossier avec `cd ..`.

## 4. Compiler, lancer et tester le premier starter

Toutes les commandes se lancent depuis la racine du dépôt.

```text
dotnet build starters/01-classes-objets/Bibliotheque.csproj
dotnet run --project starters/01-classes-objets/Bibliotheque.csproj
dotnet test tests/01/Ex01.Tests.csproj
```

| Commande | Résultat attendu à ce stade |
|---|---|
| `build` | La compilation réussit sans erreur. |
| `run` | Deux lignes : `Dune` puis `False`. |
| `test` | **3 tests en échec**, avec des lignes `[TEST] Attendu : …` dont la piste mentionne le `TODO`. C'est normal : l'exercice n'est pas fait. |

Selon la langue de votre système, les messages de `dotnet` sont en français ou en anglais.

## Dépannage

| Symptôme | Vérification à faire |
|---|---|
| `dotnet` n'est pas reconnu ou introuvable | Vérifiez l'installation du **SDK**, puis ouvrez un nouveau terminal. |
| Le runtime ne trouve pas la version requise | Vérifiez `dotnet --list-sdks` et installez le SDK .NET 10. |
| `cd` ne trouve pas le dossier | Revenez à la racine du dépôt avant de lancer les commandes du cours. |
| L'éditeur ne propose pas C# | Vérifiez l'installation de C# Dev Kit; l'éditeur n'est pas nécessaire pour compiler. |
| La première compilation restaure des paquets | Laissez la restauration se terminer et vérifiez la connexion réseau si elle échoue. |

**Critère de réussite :** les deux commandes de vérification affichent un SDK 10.0.x, et le projet temporaire ainsi que le starter démarrent, et les tests de l'exercice 1 s'exécutent.
