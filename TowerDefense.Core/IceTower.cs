namespace TowerDefense.Core;

public class IceTower : Tower
{
    public IceTower(Position position) : base(position, baseDamage: 5, baseRange: 2.5, cooldown: 1.0, buildcost: 75) { }

    protected override void Attack(Enemy target)
    {
        target.TakeDamage(Damage);
        target.ApplySlow(0.5, 2.0);
    }
}