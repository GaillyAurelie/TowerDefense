using TowerDefense.Core;

namespace TowerDefense.Tests;

public class ScoreBoardTests
{
    private sealed class InMemoryStorage : IScoreStorage
    {
        public List<ScoreEntry> Stored { get; private set; } = new();
        public int SaveCount { get; private set; }

        public List<ScoreEntry> Load()
        {
            return new List<ScoreEntry>(Stored);
        }

        public void Save(List<ScoreEntry> entries)
        {
            Stored = new List<ScoreEntry>(entries);
            SaveCount++;
        }
    }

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

    [Fact]
    public void Add_TriesScoresFromHighestToLowest()
    {
        var board = new ScoreBoard(new InMemoryStorage());

        board.Add(100);
        board.Add(300);
        board.Add(200);

        Assert.Equal(new[] { 300, 200, 100 }, board.Entries.Select(e => e.Score));
    }

    [Fact]
    public void Add_KeepsOnlyTheBestMaxEntries()
    {
        var board = new ScoreBoard(new InMemoryStorage());

        for (int i = 1; i <= 8; i++)
        {
            board.Add(i * 100);
        }

        Assert.Equal(ScoreBoard.MaxEntries, board.Entries.Count);
        Assert.Equal(800, board.Entries[0].Score);
        Assert.Equal(400, board.Entries[ScoreBoard.MaxEntries - 1].Score);
    }

    [Fact]
    public void Add_ScoreTooLow_ReturnsFalse()
    {
        var board = new ScoreBoard(new InMemoryStorage());
        for (int i = 1; i <= ScoreBoard.MaxEntries; i++)
        {
            board.Add(i * 100);
        }

        bool entered = board.Add(50);

        Assert.False(entered);
        Assert.DoesNotContain(board.Entries, e => e.Score == 50);
    }

    [Fact]
    public void Add_GoodScore_ReturnsTrue()
    {
        var board = new ScoreBoard(new InMemoryStorage());

        Assert.True(board.Add(100));
    }

    [Fact]
    public void Add_SavesThroughTheStorage()
    {
        var storage = new InMemoryStorage();
        var board = new ScoreBoard(storage);

        board.Add(100);

        Assert.Equal(1, storage.SaveCount);
        Assert.Single(storage.Stored);
    }

    [Fact]
    public void NewScoreBoard_ReloadsWhatWasSaved()
    {
        var storage = new InMemoryStorage();
        new ScoreBoard(storage).Add(100);
        new ScoreBoard(storage).Add(300);

        var reloaded = new ScoreBoard(storage);

        Assert.Equal(new[] { 300, 100 }, reloaded.Entries.Select(e => e.Score));
    }

    [Fact]
    public void ComputeScore_CombinesGoldBaseHealthAndWave()
    {
        Game game = new Game(CreateMap(), 100, 10);

        int score = ScoreBoard.ComputeScore(game, 3);

        Assert.Equal(900, score);
    }
}