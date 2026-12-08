using System.Runtime.CompilerServices;

namespace TowerDefense.Core;

public class Game : IUpdatable
{
    private readonly List<Enemy> enemies;
    private readonly List<Tower> towers;

    public GameMap Map { get; }
    public int Gold { get; private set; }
    public int Lives { get; private set; }

    public bool IsGameOver
    {
        get { return Lives <= 0; }
    }

    public IReadOnlyList<Enemy> Enemies
    {
        get { return enemies.AsReadOnly(); }
    }

    public IReadOnlyList<Tower> Towers
    {
        get { return towers.AsReadOnly(); }
    }

    public Game(GameMap map, int startingGold, int startingLives)
    {
        Map = map;
        Gold = startingGold;
        Lives = startingLives;
        enemies = new List<Enemy>();
        towers = new List<Tower>();
    }

    public void SpawnEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    private bool IsOccupied(Position p)
    {
        foreach (Tower t in towers)
        {
            if (t.Position.X == p.X && t.Position.Y == p.Y)
            {
                return true;
            }
        }
        return false;
    }

    public bool SellTower(Tower tower)
    {
        if (!towers.Remove(tower))
        {
            return false;
        }
        Gold = Gold + tower.SellValue;
        return true;
    }

    public bool TryPlaceTower(Tower tower)
    {
        if (!Map.CanBuildAt(tower.Position.X, tower.Position.Y))
        {
            return false;
        }

        if (IsOccupied(tower.Position))
        {
            return false;
        }

        if (Gold < tower.Buildcost)
        {
            return false;
        }

        Gold = Gold - tower.Buildcost;
        towers.Add(tower);
        return true;
    }

    public bool TryUpgradeTower(Tower tower)
    {
        if (!towers.Contains(tower))
        {
            return false;
        }

        if (tower.IsMaxLevel)
        {
            return false;
        }

        if (Gold < tower.UpgradeCost)
        {
            return false;
        }

        Gold = Gold - tower.UpgradeCost;
        tower.Upgrade();
        return true;
    }

    public void Update(double dt)
    {
        if (IsGameOver)
        {
            return;
        }

        else
        {
            foreach (Enemy enemy in enemies)
            {
                enemy.Update(dt);
            }

            foreach (Tower tower in towers)
            {
                tower.Update(dt, enemies);
            }

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy e = enemies[i];
                if (e.IsDead)
                {
                    Gold = Gold + e.Reward;
                    enemies.RemoveAt(i);
                }

                else if (e.ReachedEnd)
                {
                    Lives = Math.Max(0, Lives - e.Damage);
                    enemies.RemoveAt(i);
                }
            }
        }
    }

}