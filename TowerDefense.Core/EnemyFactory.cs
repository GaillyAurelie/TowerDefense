namespace TowerDefense.Core;

public class EnemyFactory
{
    private readonly Dictionary<string, Func<IReadOnlyList<Position>, Enemy>> creators = new(StringComparer.OrdinalIgnoreCase);

    public void Register(string id, Func<IReadOnlyList<Position>, Enemy> creator)
    {
        creators[id] = creator;
    }

    public bool IsRegistered(string id)
    {
        return creators.ContainsKey(id);
    }

    public Enemy Create(string id, IReadOnlyList<Position> path)
    {
        if (!creators.TryGetValue(id, out var creator))
        {
            throw new ArgumentException("Type d'ennemi inconnu : " + id);
        }
        return creator(path);
    }

    public static EnemyFactory CreateDefault()
    {
        var factory = new EnemyFactory();
        factory.Register("archer", path => new Archer(path));
        factory.Register("ogre", path => new Ogre(path));
        factory.Register("dragon", path => new Dragon(path));
        return factory;
    }
}