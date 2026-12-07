using TowerDefense.Core;

namespace TowerDefense.Tests;

public class GameMapTests
{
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
    public void Dimensions_AreReadFromLayout()
    {
        GameMap map = CreateMap();
        Assert.Equal(10, map.Width);
        Assert.Equal(6, map.Height);
    }

    [Fact]
    public void CanBuildAt_OnBuildableTile_ReturnsTrue()
    {
        Assert.True(CreateMap().CanBuildAt(2, 0));
    }

    [Fact]
    public void CanBuildAt_OnPath_ReturnsFalse()
    {
        Assert.False(CreateMap().CanBuildAt(3, 1));
    }

    [Fact]
    public void CanBuildAt_OnBlocked_ReturnsFalse()
    {
        Assert.False(CreateMap().CanBuildAt(0, 0));
    }

    [Fact]
    public void CanBuildAt_OutsideMap_ReturnsFalseWithoutCrashing()
    {
        Assert.False(CreateMap().CanBuildAt(20, 20));
        Assert.False(CreateMap().CanBuildAt(-1, 0));
    }
    [Fact]
    public void Constructor_WithUnknownCharacter_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GameMap(new[] { "PZ" }, new List<Position>()));
    }

    [Fact]
    public void Waypoints_AreCopiedByConstruct()
    {
        var waypoints = new List<Position> { new Position(0, 1) };
        var map = new GameMap(new[] { "PB", "BB" }, waypoints);

        waypoints.Add(new Position(5, 5));
        Assert.Single(map.Waypoints);
    }

    [Fact]
    public void Update_DeadEnemy_GivesRewardAndDissappears()
    {
        GameMap map = CreateMap();
        Game game = new Game(map, 100, 10);
        Archer archer = new Archer(map.Waypoints);
        game.SpawnEnemy(archer);

        archer.TakeDamage(1000);
        game.Update(0.1);

        Assert.Equal(115, game.Gold);
        Assert.Empty(game.Enemies);
    }

    [Fact]
    public void Update_EnemyReachingEnd_CostsLivesAndDisappears()
    {
        GameMap map = CreateMap();
        Game game = new Game(map, 100, 3);
        Ogre ogre = new Ogre(map.Waypoints);
        game.SpawnEnemy(ogre);

        game.Update(1000.0);

        Assert.Equal(0, game.Lives);
        Assert.True(game.IsGameOver);
    }
}
