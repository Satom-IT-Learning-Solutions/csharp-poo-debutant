# Installation et vérification de l'environnement

Le cours cible le **SDK .NET 10** et des applications console. Le SDK comprend le compilateur C# et la commande `dotnet`. Vous n'avez pas besoin d'installer un serveur ou une base de données.

<!-- satom-git:installation v1 -->
## Git et GitHub

**Git** enregistre l'historique de votre code sur votre ordinateur. **GitHub** conserve une copie de votre travail en ligne et vérifie automatiquement vos exercices.

### 1. Créer un compte GitHub

Si vous n'en avez pas encore, créez un compte sur [github.com/signup](https://github.com/signup). Notez votre identifiant.

### 2. Installer Git et GitHub CLI

- **Windows :** installez [Git for Windows](https://git-scm.com/download/win), puis [GitHub CLI](https://cli.github.com/).
- **macOS :** installez [Homebrew](https://brew.sh/) si nécessaire, puis `brew install git gh`.
- **Linux :** installez `git` avec votre gestionnaire de paquets, puis GitHub CLI avec [les instructions officielles](https://github.com/cli/cli/blob/trunk/docs/install_linux.md).

Vérifiez :

```bash
git --version
gh --version
```

### 3. Vous présenter à Git

```bash
git config --global user.name "Prénom Nom"
git config --global user.email "votre-adresse@example.com"
git config --global init.defaultBranch main
```

### 4. Connecter le terminal à GitHub

```bash
gh auth login
```

Choisissez `GitHub.com`, `HTTPS`, puis l'authentification via navigateur. Vérifiez :

```bash
gh auth status
```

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

## 4. Compiler et lancer le starter

Depuis la racine du dépôt :

```text
dotnet build starters/Bibliotheque/Bibliotheque.csproj
dotnet run --project starters/Bibliotheque/Bibliotheque.csproj
```

La compilation doit réussir et le programme affiche un message `TODO`. Ce message est normal : le starter est un canevas, pas une solution terminée.

## Dépannage

| Symptôme | Vérification à faire |
|---|---|
| `dotnet` n'est pas reconnu ou introuvable | Vérifiez l'installation du **SDK**, puis ouvrez un nouveau terminal. |
| Le runtime ne trouve pas la version requise | Vérifiez `dotnet --list-sdks` et installez le SDK .NET 10. |
| `cd` ne trouve pas le dossier | Revenez à la racine du dépôt avant de lancer les commandes du cours. |
| L'éditeur ne propose pas C# | Vérifiez l'installation de C# Dev Kit; l'éditeur n'est pas nécessaire pour compiler. |
| La première compilation restaure des paquets | Laissez la restauration se terminer et vérifiez la connexion réseau si elle échoue. |

**Critère de réussite :** les deux commandes de vérification affichent un SDK 10.0.x, et le projet temporaire ainsi que le starter démarrent.
