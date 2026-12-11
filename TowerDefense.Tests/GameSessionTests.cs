using TowerDefense.Core;

namespace TowerDefense.Tests;

public class GameSessionTests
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
    private static GameSession CreateSession(List<Wave> waves, int baseHealth)
    {
        Game game = new Game(CreateMap(), 100, baseHealth);
        WaveManager manager = new WaveManager(game, waves, EnemyFactory.CreateDefault(), false);
        return new GameSession(game, manager);
    }
    private static List<Wave> ArchersWave(int count)
    {
        var archers = new List<string>();
        for (int i = 0; i < count; i++)
        {
            archers.Add("archer");
        }
        return new List<Wave> { new Wave(archers, 1.0) };
    }

    [Fact]
    public void State_Start_IsPlaying()
    {
        GameSession session = CreateSession(ArchersWave(1), 10);
        Assert.Equal(GameState.Playing, session.State);
    }

    [Fact]
    public void State_AfterLastWaveEliminated_IsWon()
    {
        GameSession session = CreateSession(ArchersWave(1), 10);
        session.Waves.StartNextWave();
        session.Update(0.1);
        session.Update(1000.0);
        Assert.Equal(GameState.Won, session.State);
    }

    [Fact]
    public void State_WhenBaseIsDestroyed_IsLoest()
    {
        GameSession session = CreateSession(ArchersWave(3), 1);
        session.Waves.StartNextWave();
        session.Update(0.1);
        session.Update(1000.0);
        Assert.Equal(GameState.Lost, session.State);
        Assert.False(session.Waves.AllWavesCompleted);
    }

    [Fact]
    public void Update_AfterEndOfTheGame_NothingChange()
    {
        GameSession session = CreateSession(ArchersWave(3), 1);
        session.Waves.StartNextWave();
        session.Update(0.1);
        session.Update(1000.0);
        Assert.Equal(GameState.Lost, session.State);
        session.Update(1000.0);
        Assert.Equal(GameState.Lost, session.State);
        Assert.Empty(session.Game.Enemies);
    }

    [Fact]
    public void State_LostAndWonSimultaneous_IsLost()
    {
        GameSession session = CreateSession(ArchersWave(1), 1);
        session.Waves.StartNextWave();
        session.Update(0.1);
        session.Update(1000.0);
        Assert.True(session.Game.IsGameOver);
        Assert.True(session.Waves.AllWavesCompleted);
        Assert.Equal(GameState.Lost, session.State);
    }
}