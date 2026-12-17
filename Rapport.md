# Rapport de Projet — Tower Defense (C# / Avalonia)

## 1. Introduction et contexte du projet

Le projet réalisé est un jeu de type Tower Defense en C# avec Avalonia UI pour le framework graphique. Ce projet est une mise en application des différents concepts vus en cours de programmation orientée objet.

Le but du jeu est de défendre sa base contre des vagues successives d'ennemis progressant le long d'un chemin grâce à des tours défensives. Le joueur dispose d'or afin de construire et d'améliorer ses différentes tours (tours d'archer, tours de canon et tour de glace) sur les zones constructibles (grises) de la carte. Le joueur gagne de l'or en tuant les différents ennemis (archer en rouge, ogre en vert et dragon en beige) ou en vendant des tours défensives. Le joueur peut sélectionner une tour pour l'améliorer ou pour modifier sa stratégie de ciblage (attaque le plus proche, le plus faible ou le plus avancé sur le chemin). Le joueur gagne quand toutes les vagues d'ennemis sont passées et que la base a encore de la vie. Les 5 meilleurs scores sont enregistrés de manière persistante et affichés à la fin d'une partie.

L'architecture sépare la logique du jeu (`TowerDefense.Core`), les tests unitaires de la logique (`TowerDefense.Tests`) et le framework graphique (`TowerDefense.App`). L'interface graphique est structurée selon le modèle MVVM (Model-View-ViewModel).

---

## 2. Fonctionnalité supplémentaire : Mode Vagues Infinies

Le jeu contient 2 modes : un mode classique dont les vagues sont configurées par un fichier JSON (`waves.json`) et un mode de vagues infinies (Endless Mode).

Avant de commencer une partie, le joueur peut choisir entre les 2 modes en cochant ou décochant le mode infini.

Tant que l'indice de la vague reste inférieur ou égal au nombre de vagues définies dans le fichier JSON, le `WaveManager` déroule les vagues définies. Si le mode vagues infinies est actif (`IsEndless = true`), une fois que l'indice de la vague est supérieur au nombre de vagues définies dans le fichier JSON, la méthode `GenerateInfiniteWave` génère la vague avec une difficulté croissante selon l'indice de celle-ci.

L'augmentation du nombre d'ennemis est linéaire. La cadence d'apparition des ennemis accélère jusqu'à un seuil minimal de 0,35 seconde. Il y a un ajustement probabiliste de la composition des ennemis de la vague : plus l'indice de la vague est élevé, plus les ogres (robustes mais lents) et les dragons (puissants et rapides) sont majoritaires face aux archers (faibles et très rapides).

La partie s'arrête quand la base est détruite. Le score est calculé sur la base de l'or, des points de vie restants de la base et du nombre de vagues. Dans le mode vagues infinies, le score ne dépend que du nombre d'or et de vagues. Si le score est dans le top 5 des meilleurs scores, le joueur peut saisir son nom pour enregistrer son score dans le classement.

---

## 3. Diagramme de classes

Le diagramme suivant illustre l'architecture de la logique du projet.

```mermaid
classDiagram
    %% --- Interfaces & Enums ---
    class IUpdatable {
        <<interface>>
        +Update(dt : double) void
    }
    class IDamageable {
        <<interface>>
        +Health : int
        +IsDead : bool
        +TakeDamage(amount : int) void
    }
    class ITargetingStrategy {
        <<interface>>
        +Name : string
        +Choose(towerPosition : Position, candidates : IEnumerable~Enemy~) Enemy?
    }
    class IScoreStorage {
        <<interface>>
        +Load() List~ScoreEntry~
        +Save(entries : List~ScoreEntry~) void
    }
    class GameState {
        <<enumeration>>
        Won
        Lost
        Playing
    }
    class TileType {
        <<enumeration>>
        Buildable
        Path
        Blocked
    }

    %% --- Core Session & Map ---
    class GameSession {
        +State : GameState
        +GameSession(game : Game, waves : WaveManager)
        +Update(dt : double) void
    }
    class Game {
        +Gold : int
        +baseHealth : int
        +IsGameOver : bool
        +Enemies : IReadOnlyList~Enemy~
        +Towers : IReadOnlyList~Tower~
        +SpawnEnemy(enemy : Enemy) void
        +TryPlaceTower(tower : Tower) bool
        +TryUpgradeTower(tower : Tower) bool
        +SellTower(tower : Tower) bool
        +Update(dt : double) void
    }
    class GameMap {
        +Width : int
        +Height : int
        +Waypoints : IReadOnlyList~Position~
        +IsInside(x : int, y : int) bool
        +GetTile(x : int, y : int) TileType
        +CanBuildAt(x : int, y : int) bool
    }
    class Position {
        +X : int
        +Y : int
    }

    %% --- Enemies ---
    class Enemy {
        <<abstract>>
        -nextWaypoint : int
        -slowFactor : double
        -slowTimeLeft : double
        +X : double
        +Y : double
        +Health : int
        +MaxHealth : int
        +Speed : double
        +CurrentSpeed : double
        +Reward : int
        +Damage : int
        +ReachedEnd : bool
        +IsDead : bool
        +IsFlying : bool
        +DistanceTravelled : double
        +ApplySlow(factor : double, duration : double) void
        +TakeDamage(amount : int) void
        +Update(dt : double) void
    }
    class Archer
    class Ogre
    class Dragon {
        +IsFlying : bool
    }
    class EnemyFactory {
        -creators : Dictionary~string, Func~
        +Register(id : string, creator : Func) void
        +IsRegistered(id : string) bool
        +Create(id : string, path : IReadOnlyList~Position~) Enemy
        +CreateDefault()$ EnemyFactory
    }

    %% --- Towers & Targeting ---
    class Tower {
        <<abstract>>
        -baseDamage : int
        -baseRange : double
        -cooldown : double
        -timeSinceLastShot : double
        +MaxLevel : int$+SellRatio : double$
        +Level : int
        +Buildcost : int
        +Damage : int
        +Range : double
        +IsMaxLevel : bool
        +UpgradeCost : int
        +SellValue : int
        +IsFiring : bool
        +CanTarget(enemy : Enemy) bool
        +Upgrade() void
        +Update(dt : double, enemies : IReadOnlyList~Enemy~) void
        #Attack(target : Enemy)* void
    }
    class ArrowTower {
        #Attack(target : Enemy) void
    }
    class CannonTower {
        +CanTarget(enemy : Enemy) bool
        #Attack(target : Enemy) void
    }
    class IceTower {
        #Attack(target : Enemy) void
    }
    class ClosestTargeting
    class WeakestTargeting
    class MostAdvancedTargeting

    %% --- Waves ---
    class WaveManager {
        -currentIndex : int
        -delayBetweenWaves : double
        -timeUntilNextWave : double
        -infiniteSpawnQueue : Queue~string~
        +IsEndLess : bool
        +WaveNumber : int
        +TotalWaves : int
        +IsWaveInProgress : bool
        +AllWavesCompleted : bool
        +StartNextWave() bool
        +GenerateInfiniteWave(waveNumber : int) void
        +Update(dt : double) void
    }
    class Wave {
        -remaining : Queue~string~
        -spawnInterval : double
        -timer : double
        +IsFinished : bool
        +Update(dt : double) string?
    }
    class WaveLoader {
        +LoadFromFile(path : string) List~Wave~
        +LoadFromJson(json : string) List~Wave~
    }

    %% --- Scores ---
    class ScoreBoard {
        +MaxEntries : int$
        +Entries : IReadOnlyList~ScoreEntry~
        +ComputeScore(game : Game, waveNumber : int)$ int
        +IsInTopScores(score : int) bool
        +Add(score : int, playername : string) bool
    }
    class ScoreEntry {
        +NamePlayer : string
        +Score : int
        +Date : DateTime
    }
    class JsonScoreStorage {
        -path : string
        +Load() List~ScoreEntry~
        +Save(entries : List~ScoreEntry~) void
    }

    %% --- Relations ---
    GameSession ..|> IUpdatable
    Game ..|> IUpdatable
    Enemy ..|> IUpdatable
    Enemy ..|> IDamageable
    Archer --|> Enemy
    Ogre --|> Enemy
    Dragon --|> Enemy
    ArrowTower --|> Tower
    CannonTower --|> Tower
    IceTower --|> Tower
    ClosestTargeting ..|> ITargetingStrategy
    WeakestTargeting ..|> ITargetingStrategy
    MostAdvancedTargeting ..|> ITargetingStrategy
    JsonScoreStorage ..|> IScoreStorage

    GameSession *-- "1" Game
    GameSession *-- "1" WaveManager
    GameSession --> "1" GameState
    Game *-- "1" GameMap
    Game o-- "*" Enemy
    Game o-- "*" Tower
    GameMap *-- "*" TileType
    GameMap o-- "*" Position : waypoints
    Tower *-- "1" Position
    Tower o-- "1" ITargetingStrategy : Targeting
    Tower --> "0..1" Enemy : LastTarget
    WaveManager --> "1" Game
    WaveManager --> "1" EnemyFactory
    WaveManager o-- "*" Wave
    WaveLoader --> "1" EnemyFactory
    WaveLoader ..> Wave : crée
    EnemyFactory ..> Enemy : crée
    ScoreBoard o-- "1" IScoreStorage
    ScoreBoard *-- "0..5" ScoreEntry
    ScoreBoard ..> Game : ComputeScore
```

`````[cite: 32]

---

## 4. Diagramme de séquences

Ce diagramme de séquence décrit le déroulement d'une itération de la boucle de jeu (`OnTick` toutes les ~16 ms).

```mermaid
sequenceDiagram
    actor Timer as DispatcherTimer<br/>(MainWindow)
    participant VM as vm : GameViewModel
    participant Session as session : GameSession
    participant WM as waves : WaveManager
    participant Wave as wave : Wave
    participant Factory as factory : EnemyFactory
    participant Game as game : Game
    participant Enemy as enemy : Enemy
    participant Tower as tower : Tower
    participant Strat as strategy : ITargetingStrategy

    Timer->>+VM: Tick(dt)
    VM->>+Session: Update(dt)

    alt State == GameState.Playing
        %% --- Phase 1 : Vagues ---
        Session->>+WM: Update(dt)
        opt Vague en cours (mode normal)
            WM->>+Wave: Update(dt)
            Wave-->>-WM: type (string?)
            opt type != null
                WM->>+Factory: Create(type, map.Waypoints)
                Factory-->>-WM: enemy
                WM->>Game: SpawnEnemy(enemy)
            end
        end
        WM-->>-Session:

        %% --- Phase 2 : Mise à jour du jeu ---
        Session->>+Game: Update(dt)
        loop pour chaque enemy dans enemies
            Game->>+Enemy: Update(dt)
            Enemy-->>-Game:
        end
        loop pour chaque tower dans towers
            Game->>+Tower: Update(dt, enemies)
            opt timeSinceLastShot >= cooldown
                Tower->>+Strat: Choose(Position, candidates)
                Strat-->>-Tower: target (Enemy?)
                opt target != null
                    Tower->>Enemy: TakeDamage(Damage)
                    opt IceTower
                        Tower->>Enemy: ApplySlow(0.5, 2.0)
                    end
                end
            end
            Tower-->>-Game:
        end
        loop pour chaque enemy (en sens inverse)
            alt enemy.IsDead
                Game->>Game: Gold += enemy.Reward<br/>enemies.RemoveAt(i)
            else enemy.ReachedEnd
                Game->>Game: baseHealth -= enemy.Damage<br/>enemies.RemoveAt(i)
            end
        end
        Game-->>-Session:

        %% --- Phase 3 : État de la partie ---
        alt game.IsGameOver
            Session->>Session: State = GameState.Lost
        else waves.AllWavesCompleted
            Session->>Session: State = GameState.Won
        end
    end

    Session-->>-VM:
    VM-->>-Timer:
```
````[cite: 32]

---

## 5. Diagramme d'activité

Le diagramme d'activité ci-dessous retrace le cycle d'une partie de ce jeu de Tower Defense.

```mermaid
flowchart TD
    Start([Début]) --> Init["Initialiser la partie (State = Playing)"]
    Init --> Waves["Mettre à jour les vagues<br/>(lancer vague / faire apparaître les ennemis)"]
    Waves --> Move["Déplacer les ennemis"]
    Move --> Attack["Cibler et attaquer avec les tours prêtes"]
    Attack --> Resolve["Résoudre les sorties<br/>(ennemi mort : +Or / base atteinte : -PV)"]
    Resolve --> CheckHP{"PV de la base <= 0 ?"}
    CheckHP -- oui --> Lost["State = Lost"]
    CheckHP -- non --> CheckWaves{"Toutes les vagues terminées ?"}
    CheckWaves -- oui --> Won["State = Won"]
    CheckWaves -- non --> CheckPlaying
    Lost --> CheckPlaying{"State == Playing ?"}
    Won --> CheckPlaying
    CheckPlaying -- oui --> Waves
    CheckPlaying -- non --> Score["Calculer le score final"]
    Score --> Top5{"Score dans le Top 5 ?"}
    Top5 -- oui --> Save["Saisir le nom et sauvegarder le score"]
    Top5 -- non --> EndScreen["Afficher l'écran de fin (Victoire / Défaite)"]
    Save --> EndScreen
    EndScreen --> Stop([Fin])
```
````[cite: 32]

---

## 6. Design Patterns utilisés

Dans ce Tower Defense, 2 Design Patterns sont utilisés : un **Strategy Pattern** au niveau du ciblage des tours et un **Factory Pattern** dans la création des ennemis.

Le **Strategy Pattern** est un Behavioral Pattern qui définit une famille d'algorithmes pour les encapsuler et les rendre interchangeables. Dans ce Tower Defense, il est implémenté au niveau de l'interface `ITargetingStrategy`. La famille d'algorithmes est composée de `ClosestTargeting`, `WeakestTargeting` et `MostAdvancedTargeting`. Ce pattern est utilisé afin de rendre les stratégies de tir interchangeables sans perturber le déroulement de la partie.

L'utilisation de ce pattern permet au joueur de changer dynamiquement le comportement de la tour en pleine partie sans altérer le code de la tour. Sans lui, la méthode d'attaque de `Tower` aurait dû contenir une structure conditionnelle rigide, ce qui, en plus d'alourdir le code, aurait rendu le changement de stratégie de ciblage moins dynamique.

Le **Factory Pattern** est un Creational Pattern qui utilise une fonction ou une méthode pour créer une instance. Ce pattern est utile quand une classe abstraite veut déléguer la construction d'une instance à ses concrétions et quand le type concret à créer ne peut être déterminé que durant l'exécution. Dans ce Tower Defense, il est implémenté au niveau des vagues. Les vagues étant définies sous forme de chaînes de caractères dans un fichier extérieur ou dans la file procédurale du mode infini, ce pattern permet l'instanciation des classes concrètes en isolant le reste du système des détails de construction de chaque ennemi.

Ce pattern découple le chargement des vagues (chaînes de caractères issues du JSON ou de la file infinie) de l'instanciation des classes concrètes d'ennemis. Cela permet au jeu de ne pas être perturbé par la méconnaissance des ennemis qu'il va devoir construire.

---

## 7. Principes SOLID appliqués

Dans ce projet Tower Defense, 3 principes SOLID sont appliqués.

Le **Single Responsibility Principle (SRP)** stipule qu'une classe ne doit avoir qu'une seule responsabilité, ce qui garantit une forte cohésion et facilite la maintenance. Dans ce projet, chaque classe possède un périmètre fonctionnel clairement délimité : `WaveLoader` se charge uniquement de la lecture et de la validation du fichier JSON des vagues, `WaveManager` gère le séquençage et le rythme d'apparition des ennemis, `Game` orchestre la simulation (déplacements, combats, économie), et `JsonScoreStorage` s'occupe exclusivement de la persistance des scores. Cette séparation permet de modifier un aspect précis du jeu (comme le format de sauvegarde) sans risquer d'impacter le reste de la logique métier.

Le **Open/Closed Principle (OCP)** indique que les entités logicielles doivent être ouvertes à l'extension, mais fermées à la modification. Grâce aux classes abstraites `Enemy` et `Tower` ainsi qu'à l'interface `ITargetingStrategy`, il est possible d'ajouter de nouveaux ennemis, de nouvelles tours ou de nouvelles stratégies de ciblage par simple héritage ou implémentation, sans avoir à modifier le code existant de `Game`, `GameSession` ou `Tower`. Cela limite fortement le risque de régression lors de l'évolution du projet, comme le montre la démonstration de la section suivante.

Le **Dependency Inversion Principle (DIP)** recommande que les modules de haut niveau ne dépendent pas des implémentations concrètes, mais d'abstractions. Dans le projet, `ScoreBoard` dépend de l'interface `IScoreStorage` plutôt que de `JsonScoreStorage`, ce qui permet de changer facilement de support de stockage (ou d'utiliser un stockage fictif pour les tests unitaires) sans modifier `ScoreBoard`. De la même manière, `Tower` dépend de l'interface `ITargetingStrategy` plutôt que d'une stratégie précise, et `Game` manipule uniquement les abstractions `Enemy` et `Tower` sans dépendre de leurs sous-classes concrètes.

---

## 8. Extensibilité du projet

Grâce au respect du principe Ouvert/Fermé et à l'utilisation des Factory Pattern et Strategy Pattern, l'ajout d'une nouvelle entité s'effectue par simple extension.

### Ajouter un nouveau type d'ennemi

Pour créer un nouveau type d'ennemi, il faut d'abord créer un nouveau fichier dans `TowerDefense.Core`, par exemple :

```csharp
namespace TowerDefense.Core;

public class Knight : Enemy
{
    private const int Armor = 5;

    public Knight(IReadOnlyList<Position> path)
        : base(path, health: 120, speed: 1.8, reward: 20, damage: 2) { }

    public override void TakeDamage(int amount)
    {
        int reducedDamage = Math.Max(1, amount - Armor);
        base.TakeDamage(reducedDamage);
    }
}
```

Puis il faut enregistrer l'ennemi dans `EnemyFactory.cs` en ajoutant une seule ligne dans `EnemyFactory.CreateDefault()` :

```csharp
factory.Register("knight", path => new Knight(path));
```

Ensuite, il suffit d'ajouter ce type d'ennemi dans les vagues en ajoutant `"type": "Knight"` dans `waves.json`.

### Ajouter un nouveau type de tour

Pour créer un nouveau type de tour, il faut d'abord créer un nouveau fichier dans `TowerDefense.Core`, par exemple :

```csharp
namespace TowerDefense.Core;

public class AntiAirTower : Tower
{
    public AntiAirTower(Position position)
        : base(position, baseDamage: 35, baseRange: 4.5, cooldown: 1.2, buildcost: 80) { }

    public override bool CanTarget(Enemy enemy)
    {
        return enemy.IsFlying; // Ne cible que les ennemis volants (ex. Dragon)
    }

    protected override void Attack(Enemy target)
    {
        target.TakeDamage(Damage);
    }
}
```

Puis il faut exposer un bouton de construction dans l'UI en ajoutant dans `MainWindow.axaml.cs` :

```csharp
private void OnBuildAntiAirTowerClick(object? sender, RoutedEventArgs e)
{
    if (DataContext is GameViewModel vm && vm.SelectedTile != null)
    {
        vm.TryBuildTower(new AntiAirTower(vm.SelectedTile));
    }
}
```

Et ajouter cette ligne de code après le bouton de la tour de glace dans `MainWindow.axaml` :

```xml
<Button Click="OnBuildAntiAirTowerClick" Content="Tour Anti-aérien" Margin="0,5,0,0"/>
```

---

## 9. Conclusion

Le développement de ce projet Tower Defense a permis de mettre en œuvre une architecture orientée objet structurée en C# et Avalonia UI. La séparation entre le noyau métier (`TowerDefense.Core`) et l'interface graphique (`TowerDefense.App`) garantit la lisibilité du code, facilite le débogage et assure une forte modularité.

L'intégration de Design Patterns éprouvés (Factory Pattern et Strategy Pattern) et l'application de plusieurs des principes SOLID ont permis d'ajouter sereinement des fonctionnalités avancées (telles que le Mode Vagues Infinies, la gestion dynamique des stratégies de tours et la persistance JSON du classement Top 5) sans remettre en cause l'architecture existante.

```[cite: 32]

```
`````
