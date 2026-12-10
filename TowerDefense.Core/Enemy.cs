
namespace TowerDefense.Core;

public abstract class Enemy : IUpdatable, IDamageable
{
    private readonly IReadOnlyList<Position> path;
    private int nextWaypoint;

    public double X { get; private set; }
    public double Y { get; private set; }
    public int Health { get; private set; }
    public double Speed { get; }
    public int Reward { get; }
    public int Damage { get; }
    public bool ReachedEnd { get; private set; }
    public int MaxHealth { get; }
    private double slowFactor = 1.0;
    private double slowTimeLeft = 0;
    private double distanceTravelled;
    public double DistanceTravelled => distanceTravelled;

    public bool IsDead
    {
        get { return Health <= 0; }
    }

    public virtual bool IsFlying
    {
        get { return false; }
    }

    public double CurrentSpeed
    {
        get { return Speed * slowFactor; }
    }

    public void ApplySlow(double factor, double duration)
    {
        slowFactor = Math.Min(slowFactor, factor);
        slowTimeLeft = Math.Max(slowTimeLeft, duration);
    }

    protected Enemy(IReadOnlyList<Position> path, int health, double speed, int reward, int damage)
    {
        this.path = path;
        Health = health;
        MaxHealth = health;
        Speed = speed;
        Reward = reward;
        Damage = damage;

        X = path[0].X;
        Y = path[0].Y;

        nextWaypoint = 1;
    }

    public virtual void TakeDamage(int amount)
    {
        if (Health >= amount)
        {
            Health = Health - amount;
        }
        else
        {
            Health = 0;
        }
    }

    public void Update(double dt)
    {
        if (IsDead || ReachedEnd) { return; }

        double remaining = CurrentSpeed * dt;

        if (slowTimeLeft > 0)
        {
            slowTimeLeft = slowTimeLeft - dt;
            if (slowTimeLeft <= 0)
            {
                slowFactor = 1.0;
            }
        }

        while (remaining > 0 && !ReachedEnd)
        {
            Position target = path[nextWaypoint];

            double dx = target.X - X;
            double dy = target.Y - Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist <= remaining)
            {
                X = target.X;
                Y = target.Y;
                remaining = remaining - dist;
                distanceTravelled = distanceTravelled + dist;
                nextWaypoint++;
                if (nextWaypoint == path.Count)
                {
                    ReachedEnd = true;
                }
            }
            else
            {
                X = X + dx / dist * remaining;
                Y = Y + dy / dist * remaining;
                distanceTravelled = distanceTravelled + remaining;
                remaining = 0;
            }

        }
    }
}