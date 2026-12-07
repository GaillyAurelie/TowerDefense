namespace TowerDefense.Core;

public class Wave
{
    private readonly Queue<string> remaining;
    private readonly double spawnInterval;
    private double timer;

    public bool IsFinished
    {
        get { return remaining.Count == 0; }
    }

    public Wave(List<string> enemies, double spawnInterval)
    {
        remaining = new Queue<string>(enemies);
        this.spawnInterval = spawnInterval;
        timer = spawnInterval;
    }

    public string? Update(double dt)
    {
        if (IsFinished)
        {
            return null;
        }

        timer = timer + dt;

        if (timer < spawnInterval)
        {
            return null;
        }
        else
        {
            timer = 0;
            return remaining.Dequeue();
        }
    }
}