namespace TowerDefense.Core;

public class Dragon : Enemy
{
    public Dragon(IReadOnlyList<Position> path) : base(path, health: 150, speed: 1.5, reward: 25, damage: 3) { }

    public override bool IsFlying
    {
        get { return true; }
    }
}