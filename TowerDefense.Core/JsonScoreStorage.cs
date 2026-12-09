using System.Text.Json;

namespace TowerDefense.Core;

public class JsonScoreStorage : IScoreStorage
{
    private readonly string path;
    public JsonScoreStorage(string path)
    {
        this.path = path;
    }

    public List<ScoreEntry> Load()
    {
        if (!File.Exists(path))
        {
            return new List<ScoreEntry>();
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
        }
        catch (JsonException)
        {
            return new List<ScoreEntry>();
        }
    }

    public void Save(List<ScoreEntry> entries)
    {
        string json = JsonSerializer.Serialize(entries);
        File.WriteAllText(path, json);
    }
}