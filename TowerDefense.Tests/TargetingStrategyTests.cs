using TowerDefense.Core;
using Xunit;

namespace TowerDefense.Tests;

public class TargetingStrategyTests
{
    private sealed class TestEnemy : Enemy
    {
        public TestEnemy(int x, int y, int health)
            : base(new List<Position> { new Position(x, y), new Position(x + 100, y) },
                   health, speed: 1.0, reward: 10, damage: 1)
        {
        }
    }

    private sealed class TestTower : Tower
    {
        public Enemy? Lasttarget { get; private set; }

        public TestTower(Position position)
            : base(position, baseDamage: 1, baseRange: 10, cooldown: 1.0, buildcost: 50)
        {
        }

        protected override void Attack(Enemy target)
        {
            Lasttarget = target;
        }
    }

    private static readonly Position TowerPosition = new Position(0, 0);

    [Fact]
    public void ClosestTargeting_ChooseClosestEnemy()
    {
        var far = new TestEnemy(5, 0, 100);
        var near = new TestEnemy(2, 0, 100);

        var result = new ClosestTargeting().Choose(TowerPosition, new[] { far, near });

        Assert.Same(near, result);
    }

    [Fact]
    public void WeakestTargeting_ChooseWeakestEnemy()
    {
        var strong = new TestEnemy(2, 0, 200);
        var weak = new TestEnemy(5, 0, 30);

        var result = new WeakestTargeting().Choose(TowerPosition, new[] { strong, weak });

        Assert.Same(weak, result);
    }

    [Fact]
    public void MostAdvancedTargeting_ChooseMostAdcvancedEnemy()
    {
        var behind = new TestEnemy(2, 0, 100);
        var ahead = new TestEnemy(3, 0, 100);
        ahead.Update(2.0);

        var result = new MostAdvancedTargeting().Choose(TowerPosition, new[] { behind, ahead });

        Assert.Same(ahead, result);
    }

    [Fact]
    public void Strategies_NoCandidate_SendNull()
    {
        var none = new List<Enemy>();

        Assert.Null(new ClosestTargeting().Choose(TowerPosition, none));
        Assert.Null(new WeakestTargeting().Choose(TowerPosition, none));
        Assert.Null(new MostAdvancedTargeting().Choose(TowerPosition, none));
    }

    [Fact]
    public void Tower_UseCurrentTargetingStrategy()
    {
        var near = new TestEnemy(2, 0, 200);
        var weak = new TestEnemy(5, 0, 30);
        var enemies = new List<Enemy> { near, weak };
        var tower = new TestTower(TowerPosition);

        tower.Targeting = new ClosestTargeting();
        tower.Update(1.0, enemies);

        Assert.Same(near, tower.LastTarget);
    }

    [Fact]
    public void Tower_CanChangeStrategyDuringGame()
    {
        var near = new TestEnemy(2, 0, 200);
        var weak = new TestEnemy(5, 0, 30);
        var enemies = new List<Enemy> { near, weak };
        var tower = new TestTower(TowerPosition);

        tower.Targeting = new ClosestTargeting();
        tower.Update(1.0, enemies);
        Assert.Same(near, tower.LastTarget);

        tower.Targeting = new WeakestTargeting();
        tower.Update(1.0, enemies);
        Assert.Same(weak, tower.LastTarget);
    }

    [Fact]
    public void Tower_IgnoreEnemiesOutOfRange()
    {
        var outOfRange = new TestEnemy(50, 0, 10);
        var tower = new TestTower(TowerPosition);

        tower.Update(1.0, new List<Enemy> { outOfRange });

        Assert.Null(tower.LastTarget);
    }
}