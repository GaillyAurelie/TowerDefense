namespace TowerDefense.Core;

public class Ogre : Enemy
{
    public Ogre(IReadOnlyList<Position> path) : base(path, health: 300, speed: 0.8, reward: 30, damage: 5) { }
}