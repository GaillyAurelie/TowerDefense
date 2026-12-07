namespace TowerDefense.Core;

public static class EnemyFactory
{
    public static Enemy Create(EnemyType type, IReadOnlyList<Position> path)
    {
        switch (type)
        {
            case EnemyType.Archer: return new Archer(path);
            case EnemyType.Ogre: return new Ogre(path);
            case EnemyType.Dragon: return new Dragon(path);
            default: throw new ArgumentException("Type d'ennemi inconnu : " + type);
        }
    }
}