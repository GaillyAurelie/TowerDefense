namespace TowerDefense.Core;

public interface ITargetingStrategy
{
    string Name { get; }
    Enemy? Choose(Position towerposition, IEnumerable<Enemy> candidates);
}

public sealed class ClosestTargeting : ITargetingStrategy
{
    public string Name => "Le plus proche";
    public Enemy? Choose(Position towerPosition, IEnumerable<Enemy> candidates)
    {
        return candidates.MinBy(e =>
        (e.X - towerPosition.X) * (e.X - towerPosition.X) + (e.Y - towerPosition.Y) * (e.Y - towerPosition.Y));
    }
}

public sealed class WeakestTargeting : ITargetingStrategy
{
    public string Name => "Le plus faible";
    public Enemy? Choose(Position towerposition, IEnumerable<Enemy> candidates)
    {
        return candidates.MinBy(e => e.Health);
    }
}

public sealed class MostAdvancedTargeting : ITargetingStrategy
{
    public string Name => "Le plus avancé";
    public Enemy? Choose(Position towerposition, IEnumerable<Enemy> candidates)
    {
        return candidates.MaxBy(e => e.DistanceTravelled);
    }
}