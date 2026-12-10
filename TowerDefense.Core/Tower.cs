namespace TowerDefense.Core;

public abstract class Tower
{
    private readonly int baseDamage;
    private readonly double baseRange;
    private readonly double cooldown;
    private double timeSinceLastShot;

    public const int MaxLevel = 3;
    public const double SellRatio = 0.5;

    public Position Position { get; }
    public int Level { get; private set; }
    public int Buildcost { get; }
    public ITargetingStrategy Targeting { get; set; } = new ClosestTargeting();
    public Enemy? LastTarget { get; private set; }
    public bool IsFiring => LastTarget != null && timeSinceLastShot < 0.15;

    protected Tower(Position position, int baseDamage, double baseRange, double cooldown, int buildcost)
    {
        Position = position;
        this.baseDamage = baseDamage;
        this.baseRange = baseRange;
        this.cooldown = cooldown;
        Buildcost = buildcost;

        Level = 1;
        timeSinceLastShot = cooldown;
    }

    public int Damage
    {
        get { return (int)(baseDamage * (1 + 0.5 * (Level - 1))); }
    }

    public double Range
    {
        get { return baseRange + 0.25 * (Level - 1); }
    }

    public virtual bool CanTarget(Enemy enemy)
    {
        return true;
    }

    public bool IsMaxLevel
    {
        get { return Level >= MaxLevel; }
    }

    public int UpgradeCost
    {
        get { return Buildcost * Level; }
    }

    public int SellValue
    {
        get { return (int)(TotalInvested * SellRatio); }
    }
    public void Upgrade()
    {
        if (IsMaxLevel)
        {
            return;
        }
        Level = Level + 1;
    }

    public int TotalInvested
    {
        get
        {
            int total = Buildcost;
            for (int level = 1; level < Level; level++)
            {
                total = total + Buildcost * level;
            }
            return total;
        }
    }

    public void Update(double dt, IReadOnlyList<Enemy> enemies)
    {
        timeSinceLastShot += dt;
        if (timeSinceLastShot < cooldown)
        {
            return;
        }
        Enemy? target = ChooseTarget(enemies);
        if (target != null)
        {
            LastTarget = target;
            Attack(target);
            timeSinceLastShot = 0;
        }
    }

    private Enemy? ChooseTarget(IReadOnlyList<Enemy> enemies)
    {
        IEnumerable<Enemy> candidates = enemies.Where(e => !e.IsDead && !e.ReachedEnd && CanTarget(e) && DistanceTo(e) <= Range);
        return Targeting.Choose(Position, candidates);
    }

    private double DistanceTo(Enemy enemy)
    {
        double dx = enemy.X - Position.X;
        double dy = enemy.Y - Position.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
    protected abstract void Attack(Enemy target);
}