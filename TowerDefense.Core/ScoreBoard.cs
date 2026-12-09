namespace TowerDefense.Core;

public class ScoreBoard
{
    public const int MaxEntries = 5;
    private readonly IScoreStorage storage;
    private readonly List<ScoreEntry> entries;

    public IReadOnlyList<ScoreEntry> Entries
    {
        get { return entries.AsReadOnly(); }
    }

    public ScoreBoard(IScoreStorage storage)
    {
        this.storage = storage;
        entries = new List<ScoreEntry>(storage.Load());
        SortEntries();
    }

    private void SortEntries()
    {
        entries.Sort((a, b) => b.Score.CompareTo(a.Score));
    }

    public static int ComputeScore(Game game, int WaveNumber)
    {
        return game.Gold + 50 * game.baseHealth + 100 * WaveNumber;
        throw new NotImplementedException();
    }

    public bool Add(int score)
    {
        var entry = new ScoreEntry { Score = score, Date = DateTime.Now };
        entries.Add(entry);
        SortEntries();

        if (entries.Count > MaxEntries)
        {
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
        }

        storage.Save(entries);
        return entries.Contains(entry);
    }
}