namespace TowerDefense.Core;

public class Archer : Enemy
{
    public Archer(IReadOnlyList<Position> path) : base(path, health: 50, speed: 3.0, reward: 15, damage: 1) { }
}