namespace TowerDefense.Core;

public interface IScoreStorage
{
    List<ScoreEntry> Load();
    void Save(List<ScoreEntry> entries);
}