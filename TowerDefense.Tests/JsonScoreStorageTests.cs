using TowerDefense.Core;

namespace TowerDefense.Tests;

public class JsonScoreStorageTests
{
    private static string TempPath()
    {
        return Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
    }

    [Fact]
    public void SaveThenLoad_ReturnsTheSameScores()
    {
        string path = TempPath();
        try
        {
            var storage = new JsonScoreStorage(path);
            var entries = new List<ScoreEntry>
            {
                new ScoreEntry { Score = 500, Date = new DateTime(2026, 12, 9) },
                new ScoreEntry { Score = 200, Date = new DateTime(2026, 12, 8) }
            };

            storage.Save(entries);
            List<ScoreEntry> loaded = new JsonScoreStorage(path).Load();

            Assert.Equal(2, loaded.Count);
            Assert.Equal(500, loaded[0].Score);
            Assert.Equal(new DateTime(2026, 12, 8), loaded[1].Date);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MissingFile_ReturnsEmptyList()
    {
        var storage = new JsonScoreStorage(TempPath());

        Assert.Empty(storage.Load());
    }

    [Fact]
    public void Load_CorruptedFile_ReturnsEmptyListWithoutThrowing()
    {
        string path = TempPath();
        try
        {
            File.WriteAllText(path, "ceci n'est pas du JSON {{{");

            Assert.Empty(new JsonScoreStorage(path).Load());
        }
        finally
        {
            File.Delete(path);
        }
    }
}