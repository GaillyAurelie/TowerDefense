using TowerDefense.Core;

namespace TowerDefense.Tests;

public class WaveManagerTests
{
    private static GameMap CreateMap()
    {
        string[] layout =
        {
            "XXBBXXBXXB",
            "PPPPPPPPPB",
            "XXBXXXBBPX",
            "BPPPPPPPPB",
            "XPBBXXXBBX",
            "BPBXXXXXXX"
        };

        var waypoints = new List<Position>
        {
            new Position(0, 1), new Position(8, 1), new Position(8, 3), new Position(1, 3), new Position(1, 5)
        };
        return new GameMap(layout, waypoints);
    }

    private static List<Wave> TwoSmallWaves()
    {
        return new List<Wave>
        {
            new Wave(new List<string> { "archer", "archer" }, 1.0),
            new Wave(new List<string> { "ogre" }, 1.0)
        };
    }

    private static WaveManager CreateManager(Game game, List<Wave> waves)
    {
        return new WaveManager(game, waves, EnemyFactory.CreateDefault(), false);
    }

    [Fact]
    public void Update_BeforeFirstWave_SpawnsNothing()
    {
        Game game = new Game(CreateMap(), 100, 10);
        WaveManager manager = CreateManager(game, TwoSmallWaves());
        manager.Update(5.0);
        Assert.Empty(game.Enemies);
    }

    [Fact]
    public void Update_AfterStartingWave_SpawnsEnemies()
    {
        Game game = new Game(CreateMap(), 100, 10);
        WaveManager manager = CreateManager(game, TwoSmallWaves());
        manager.StartNextWave();
        manager.Update(0.1);
        Assert.Single(game.Enemies);
        Assert.IsType<Archer>(game.Enemies[0]);
    }

    [Fact]
    public void StartNextWave_WhileWaveInProgress_Fails()
    {
        Game game = new Game(CreateMap(), 100, 10);
        WaveManager manager = CreateManager(game, TwoSmallWaves());
        Assert.True(manager.StartNextWave());
        Assert.False(manager.StartNextWave());
    }

    [Fact]
    public void StartNextWave_AfterWaveIsCleared_Succeds()
    {
        Game game = new Game(CreateMap(), 100, 10);
        WaveManager manager = CreateManager(game, TwoSmallWaves());
        manager.StartNextWave();
        manager.Update(0.1);
        manager.Update(1.0);
        game.Update(1000.0);
        Assert.False(manager.IsWaveInProgress);
        Assert.True(manager.StartNextWave());
        Assert.Equal(2, manager.WaveNumber);
    }

    [Fact]
    public void AllWavesCompleted_AfterLastWaveIsCleared()
    {
        Game game = new Game(CreateMap(), 100, 10);
        var waves = new List<Wave>
        {
            new Wave(new List<string> { "archer" }, 1.0)
        };
        WaveManager manager = CreateManager(game, waves);
        Assert.False(manager.AllWavesCompleted);
        manager.StartNextWave();
        manager.Update(0.1);
        game.Update(1000.0);
        Assert.True(manager.AllWavesCompleted);
        Assert.False(manager.StartNextWave());
    }
}
