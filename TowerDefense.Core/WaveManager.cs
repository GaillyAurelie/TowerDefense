using System;
using System.Collections.Generic;

namespace TowerDefense.Core;

public class WaveManager
{
    private readonly Game game;
    private readonly List<Wave> waves;
    private int currentIndex = -1;
    private readonly EnemyFactory factory;
    private readonly double delayBetweenWaves = 5.0;
    private double timeUntilNextWave = 3.0;
    private readonly Queue<string> infiniteSpawnQueue = new();
    private double infiniteSpawnTimer;
    private double infiniteSpawnIntervale = 1.0;
    public bool IsEndLess { get; set; }

    public int WaveNumber
    {
        get { return currentIndex + 1; }
    }

    public int TotalWaves
    {
        get { return waves.Count; }
    }

    public WaveManager(Game game, List<Wave> waves, EnemyFactory factory, bool isendless)
    {
        this.game = game;
        this.waves = new List<Wave>(waves);
        this.factory = factory;
        IsEndLess = isendless;
    }

    public bool IsWaveInProgress
    {
        get
        {
            if (currentIndex < 0)
            {
                return false;
            }

            if (currentIndex < waves.Count)
            {
                return !waves[currentIndex].IsFinished || game.Enemies.Count > 0;
            }
            return infiniteSpawnQueue.Count > 0 || game.Enemies.Count > 0;
        }
    }

    public bool AllWavesCompleted
    {
        get
        {
            if (IsEndLess)
            {
                return false;
            }
            return currentIndex == waves.Count - 1 && !IsWaveInProgress;
        }
    }

    public bool StartNextWave()
    {
        if (IsWaveInProgress || AllWavesCompleted)
        {
            return false;
        }

        currentIndex++;
        if (currentIndex >= waves.Count)
        {
            GenerateInfiniteWave(WaveNumber);
        }

        return true;
    }

    public void GenerateInfiniteWave(int waveNumber)
    {
        infiniteSpawnQueue.Clear();

        int enemyCount = 6 + waveNumber * 2;
        infiniteSpawnIntervale = Math.Max(0.35, 1.2 - waveNumber * 0.04);
        infiniteSpawnTimer = 0.2;

        for (int i = 0; i < enemyCount; i++)
        {
            double roll = Random.Shared.NextDouble();
            double DragonChance = Math.Min(0.45, Math.Max(0.05, (waveNumber - 3) * 0.04));
            double OgreChance = Math.Min(0.45, 0.20 + waveNumber * 0.02);

            if (roll < DragonChance)
            {
                infiniteSpawnQueue.Enqueue("Dragon");
            }
            else if (roll < DragonChance + OgreChance)
            {
                infiniteSpawnQueue.Enqueue("Ogre");
            }
            else
            {
                infiniteSpawnQueue.Enqueue("Archer");
            }
        }
    }

    public void Update(double dt)
    {
        if (!IsWaveInProgress)
        {
            if (AllWavesCompleted)
            {
                return;
            }

            timeUntilNextWave -= dt;
            if (timeUntilNextWave <= 0)
            {
                StartNextWave();
                timeUntilNextWave = delayBetweenWaves;
            }
            return;
        }

        if (currentIndex < waves.Count)
        {
            string? type = waves[currentIndex].Update(dt);

            if (type != null)
            {
                Enemy enemy = factory.Create(type, game.Map.Waypoints);
                game.SpawnEnemy(enemy);
            }
            return;
        }

        if (infiniteSpawnQueue.Count > 0)
        {
            infiniteSpawnTimer -= dt;
            if (infiniteSpawnTimer <= 0)
            {
                string type = infiniteSpawnQueue.Dequeue();
                Enemy enemy = factory.Create(type, game.Map.Waypoints);
                game.SpawnEnemy(enemy);
                infiniteSpawnTimer = infiniteSpawnIntervale;
            }
        }
    }
}