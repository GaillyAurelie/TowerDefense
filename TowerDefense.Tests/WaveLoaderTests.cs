using TowerDefense.Core;

namespace TowerDefense.Tests;

public class WaveLoaderTests
{
    private const string Json = """
    { "waves": [ { "interval": 1.0, "enemies": [
        { "type": "archer", "count": 2 },
        { "type": "ogre",   "count": 1 } ] } ] }
    """;

    [Fact]
    public void LoadFromJson_DeveloppeLesGroupesDansLOrdre()
    {
        var loader = new WaveLoader(EnemyFactory.CreateDefault());

        Wave wave = loader.LoadFromJson(Json)[0];

        var spawned = new List<string>();
        while (!wave.IsFinished)
        {
            string? type = wave.Update(1.0);
            if (type != null) spawned.Add(type);
        }
        Assert.Equal(new[] { "archer", "archer", "ogre" }, spawned);
    }

    [Fact]
    public void LoadFromJson_RefuseUnTypeInconnu()
    {
        var loader = new WaveLoader(EnemyFactory.CreateDefault());
        string json = """{ "waves": [ { "interval": 1.0, "enemies": [ { "type": "licorne", "count": 1 } ] } ] }""";

        Assert.Throws<InvalidDataException>(() => loader.LoadFromJson(json));
    }

    [Fact]
    public void Factory_AjouteUnNouveauTypeSansModifierLeCodeExistant()
    {
        var factory = EnemyFactory.CreateDefault();
        factory.Register("archer2", path => new Archer(path));

        Assert.True(factory.IsRegistered("archer2"));
    }
}