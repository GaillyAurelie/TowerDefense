using TowerDefense.Core;

namespace TowerDefense.Tests;

public class TowerTests
{
    private static List<Position> PathNearTower()
    {
        return new List<Position> { new Position(0, 0), new Position(4, 0) };
    }

    private static List<Position> PathFarFromTower()
    {
        return new List<Position> { new Position(10, 0), new Position(14, 0) };
    }

    [Fact]
    public void Tower_DamagesEnemyInRange()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());

        tower.Update(0.1, new List<Enemy> { ogre });

        Assert.Equal(290, ogre.Health);
    }

    [Fact]
    public void Tower_IgnoresEnemyOutOfRange()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathFarFromTower());

        tower.Update(0.1, new List<Enemy> { ogre });

        Assert.Equal(300, ogre.Health);
    }

    [Fact]
    public void Tower_RespectsCooldown()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());
        var enemies = new List<Enemy> { ogre };

        tower.Update(0.1, enemies);
        tower.Update(0.1, enemies);
        Assert.Equal(290, ogre.Health);
    }

    [Fact]
    public void Tower_FiresAgainAfterCooldown()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());
        var enemies = new List<Enemy> { ogre };

        tower.Update(0.5, enemies);
        tower.Update(0.5, enemies);

        Assert.Equal(280, ogre.Health);
    }

    [Fact]
    public void Tower_SkipsFarEnemyAndHitsNearOne()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre far = new Ogre(PathFarFromTower());
        Ogre near = new Ogre(PathNearTower());

        tower.Update(0.1, new List<Enemy> { far, near });

        Assert.Equal(300, far.Health);
        Assert.Equal(290, near.Health);
    }

    [Fact]
    public void Tower_DoesNotTargetDeadEnemy()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre dead = new Ogre(PathNearTower());
        Ogre alive = new Ogre(PathNearTower());
        dead.TakeDamage(1000);

        tower.Update(0.1, new List<Enemy> { dead, alive });

        Assert.Equal(290, alive.Health);
    }

    [Fact]
    public void Cannon_CannotTargetFlyingEnemy()
    {
        CannonTower tower = new CannonTower(new Position(1, 0));
        Dragon dragon = new Dragon(PathNearTower());

        tower.Update(0.1, new List<Enemy> { dragon });

        Assert.Equal(150, dragon.Health);
    }

    [Fact]
    public void Cannon_HitsGroundEnemy()
    {
        CannonTower tower = new CannonTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());

        tower.Update(0.1, new List<Enemy> { ogre });

        Assert.Equal(260, ogre.Health);
    }

    [Fact]
    public void IceTower_DamagesAndSlowEnemy()
    {
        IceTower tower = new IceTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());

        tower.Update(0.1, new List<Enemy> { ogre });

        Assert.Equal(295, ogre.Health);
        Assert.Equal(0.4, ogre.CurrentSpeed, 3);
    }

    [Fact]
    public void Upgrade_IncreasesDamageAndRange()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        tower.Upgrade();
        Assert.Equal(2, tower.Level);
        Assert.Equal(15, tower.Damage);
        Assert.Equal(3.25, tower.Range, 3);
    }

    [Fact]
    public void Upgrade_StopsAtMaxLevel()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        tower.Upgrade();
        tower.Upgrade();
        tower.Upgrade();
        Assert.Equal(Tower.MaxLevel, tower.Level);
        Assert.True(tower.IsMaxLevel);
    }

    [Fact]
    public void UpgradedTower_DealsMoreDamage()
    {
        ArrowTower tower = new ArrowTower(new Position(1, 0));
        Ogre ogre = new Ogre(PathNearTower());
        tower.Upgrade();
        tower.Update(0.1, new List<Enemy> { ogre });
        Assert.Equal(285, ogre.Health);
    }

    private sealed class SellTestTower : Tower
    {
        public SellTestTower() : base(new Position(0, 0), 1, 10, 1.0, 50) { }
        protected override void Attack(Enemy target) { }
    }

    [Fact]
    public void SellValue_EstLaMoitieDeCeQuiAEteInvesti()
    {
        var tower = new SellTestTower();
        Assert.Equal(25, tower.SellValue);   // niveau 1 : 50 investis

        tower.Upgrade();
        Assert.Equal(50, tower.SellValue);   // niveau 2 : 100 investis

        tower.Upgrade();
        Assert.Equal(100, tower.SellValue);  // niveau 3 : 200 investis
    }
}