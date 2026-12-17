# Tower Defense (C# / Avalonia UI)

Jeu de **Tower Defense** développé en C# avec le framework graphique **Avalonia UI**, structuré selon une architecture modulaire (Core / App MVVM / Tests).

---

## Prérequis

- [.NET SDK](https://dotnet.microsoft.com/download) (version 8.0 ou supérieure)
- Un terminal ou un IDE compatible C# (Visual Studio, VS Code, JetBrains Rider)

---

## Lancer le jeu

### 1. Cloner le dépôt

```bash
git clone [https://github.com/GaillyAurelie/TowerDefense.git](https://github.com/GaillyAurelie/TowerDefense.git)
cd TowerDefense
```

### 2. Exécuter l'application

Depuis la racine du projet :

```bash
dotnet run --project TowerDefense.App
```

> **Note :** Le fichier `waves.json` doit se trouver dans le répertoire de sortie (`AppContext.BaseDirectory`). Le fichier `scores.json` (classement Top 5) est généré automatiquement lors de la première sauvegarde de score.

### 3. Lancer les tests unitaires

```bash
dotnet test
```

---

## Structure du projet

- `TowerDefense.Core` : Logique métier du jeu (carte, ennemis, tours, stratégies de ciblage, vagues, gestion des scores).
- `TowerDefense.App` : Interface graphique Avalonia UI (architecture MVVM).
- `TowerDefense.Tests` : Tests unitaires de la logique métier.

---

## Comment jouer

1. **Choisir le mode de jeu** : cochez ou décochez le **Mode Infini** avant de lancer la partie (le mode classique suit les vagues définies dans `waves.json`).
2. **Construire une tour** : cliquez sur une case constructible (**grise**), puis sélectionnez le type de tour à placer :
   - **Tour d'Archer** (50 or) : rapide, cible tous les ennemis.
   - **Tour de Canon** (100 or) : dégâts élevés, ne cible pas les ennemis volants (_Dragon_).
   - **Tour de Glace** (75 or) : ralentit les ennemis touchés.
3. **Gérer une tour** : cliquez sur une tour déjà placée pour l'**améliorer** (jusqu'au niveau 3), la **vendre** ou changer sa **stratégie de ciblage** (_Le plus proche_, _Le plus faible_, _Le plus avancé_).
4. **Objectif** : empêchez les ennemis d'atteindre votre base. En fin de partie, si votre score entre dans le **Top 5**, vous pouvez enregistrer votre nom dans le classement.

```[cite: 2, 3, 4, 11, 14, 19, 22, 29, 32]

*(Pense simplement à remplacer `<URL_DU_DEPOT>` et `<NOM_DU_DOSSIER>` par les informations de ton dépôt Git, et à ajuster la version de .NET si tu utilises une version spécifique comme .NET 9.)*
```
