namespace TowerDefense.Core;

public class WaveManager
{
    private readonly Game game;
    private readonly List<Wave> waves;
    private int currentIndex = -1;
    private readonly EnemyFactory factory;

    public int WaveNumber
    {
        get { return currentIndex + 1; }
    }

    public int TotalWaves
    {
        get { return waves.Count; }
    }

    public WaveManager(Game game, List<Wave> waves, EnemyFactory factory)
    {
        this.game = game;
        this.waves = new List<Wave>(waves);
        this.factory = factory;
    }

    public bool IsWaveInProgress
    {
        get
        {
            if (currentIndex < 0)
            {
                return false;
            }
            return !waves[currentIndex].IsFinished || game.Enemies.Count > 0;

        }
    }

    public bool AllWavesCompleted
    {
        get
        {
            if (currentIndex == waves.Count - 1 && !IsWaveInProgress)
            {
                return true;
            }
            return false;
        }
    }

    public bool StartNextWave()
    {
        if (IsWaveInProgress)
        {
            return false;
        }
        if (AllWavesCompleted)
        {
            return false;
        }
        currentIndex++;
        return true;
    }

    public void Update(double dt)
    {
        if (currentIndex < 0)
        {
            return;
        }

        string? type = waves[currentIndex].Update(dt);

        if (type != null)
        {
            Enemy enemy = factory.Create(type, game.Map.Waypoints);
            game.SpawnEnemy(enemy);
        }
    }
}