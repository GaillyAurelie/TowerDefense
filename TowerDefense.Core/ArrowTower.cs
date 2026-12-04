namespace TowerDefense.Core;

public class ArrowTower : Tower
{
    public ArrowTower(Position position) : base(position, baseDamage: 10, baseRange: 3.0, cooldown: 0.5, buildcost: 50) { }

    protected override void Attack(Enemy target)
    {
        target.TakeDamage(Damage);
    }
}