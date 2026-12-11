using TowerDefense.Core;

namespace TowerDefense.Tests;

public class EnemyTests
{
    private class TestEnemy : Enemy
    {
        public TestEnemy(IReadOnlyList<Position> path)
            : base(path, health: 100, speed: 2.0, reward: 10, damage: 1)
        {
        }
    }

    private static List<Position> StraightPath()
    {
        return new List<Position> { new Position(0, 0), new Position(4, 0) };
    }

    private static List<Position> CornerPath()
    {
        return new List<Position>
        {
            new Position(0, 0), new Position(2, 0), new Position(2, 2)
        };
    }

    [Fact]
    public void Enemy_StartsOnFirstWaypoint()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        Assert.Equal(0, e.X);
        Assert.Equal(0, e.Y);
        Assert.False(e.ReachedEnd);
    }

    [Fact]
    public void Update_MovesAlongTheSegment()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.Update(1.0);
        Assert.Equal(2.0, e.X, 3);
        Assert.Equal(0.0, e.Y, 3);
    }

    [Fact]
    public void Update_ReachesTheEnd()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.Update(10.0);
        Assert.True(e.ReachedEnd);
        Assert.Equal(4.0, e.X, 3);
    }

    [Fact]
    public void Update_AfterReachingEnd_DoesNotMove()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.Update(10.0);
        e.Update(10.0);
        Assert.Equal(4.0, e.X, 3);
    }

    [Fact]
    public void Update_TakesACornerInOneStep()
    {
        TestEnemy e = new TestEnemy(CornerPath());
        e.Update(1.5);
        Assert.Equal(2.0, e.X, 3);
        Assert.Equal(1.0, e.Y, 3);
        Assert.False(e.ReachedEnd);
    }

    [Fact]
    public void TakeDamage_ReducesHealth()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.TakeDamage(30);
        Assert.Equal(70, e.Health);
        Assert.False(e.IsDead);
    }

    [Fact]
    public void TakeDamage_NeverGoesBelowZero()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.TakeDamage(500);
        Assert.Equal(0, e.Health);
        Assert.True(e.IsDead);
    }

    [Fact]
    public void Update_WhenDead_DoesNotMove()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.TakeDamage(500);
        e.Update(1.0);
        Assert.Equal(0.0, e.X, 3);
    }

    [Fact]
    public void Archer_IsFastAndFragile()
    {
        Archer a = new Archer(StraightPath());
        Assert.Equal(30, a.Health);
        Assert.Equal(3.0, a.Speed, 3);
        Assert.False(a.IsFlying);
    }

    [Fact]
    public void Ogre_IsSlowTankyAndHitHard()
    {
        Ogre o = new Ogre(StraightPath());
        Assert.Equal(300, o.Health);
        Assert.Equal(5, o.Damage);
        Assert.False(o.IsFlying);
    }

    [Fact]
    public void Dragon_IsFlying()
    {
        Dragon d = new Dragon(StraightPath());
        Assert.True(d.IsFlying);
    }

    [Fact]
    public void Dragon_FollowsThePathToo()
    {
        Dragon d = new Dragon(StraightPath());
        d.Update(1.0);
        Assert.Equal(1.5, d.X, 3);
        Assert.Equal(0.0, d.Y, 3);
    }

    [Fact]
    public void Enemies_CanBeUsePolymorphically()
    {
        List<Enemy> enemies = new List<Enemy>
        {
            new Archer(StraightPath()),
            new Ogre(StraightPath()),
            new Dragon(StraightPath())
        };
        foreach (Enemy e in enemies)
        {
            e.Update(1.0);
        }

        Assert.Equal(3.0, enemies[0].X, 3);
        Assert.Equal(0.8, enemies[1].X, 3);
        Assert.Equal(1.5, enemies[2].X, 3);
    }

    [Fact]
    public void ApplySlow_ReducesMovement()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.ApplySlow(0.5, 5.0);
        e.Update(1.0);
        Assert.Equal(1.0, e.X, 3);
    }

    [Fact]
    public void Slow_WearOff()
    {
        TestEnemy e = new TestEnemy(StraightPath());
        e.ApplySlow(0.5, 1.0);
        e.Update(1.0);
        e.Update(0.5);
        Assert.Equal(2.0, e.X, 3);
    }
}