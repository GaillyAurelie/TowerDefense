namespace TowerDefense.Core;

public class CannonTower : Tower
{
    public CannonTower(Position position) : base(position, baseDamage: 40, baseRange: 3.5, cooldown: 2.0, buildcost: 100) { }

    public override bool CanTarget(Enemy enemy)
    {
        return !enemy.IsFlying;
    }

    protected override void Attack(Enemy target)
    {
        target.TakeDamage(Damage);
    }
}