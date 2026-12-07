using TowerDefense.Core;

string[] layout = {
    "XXBBXXBXXB",
    "PPPPPPPPPB",
    "XXBXXXBBPX",
    "BPPPPPPPPB",
    "XPBBXXXBBX",
    "BPBXXXXXXX"
};

var waypoints = new List<Position>
{
    new Position(0, 1), new Position(8, 1), new Position(8, 3),
    new Position(1, 3), new Position(1, 5)
};

GameMap map = new GameMap(layout, waypoints);

for (int y = 0; y < map.Height; y++)
{
    for (int x = 0; x < map.Width; x++)
    {
        TileType tile = map.GetTile(x, y);
        if (tile == TileType.Path)
        {
            Console.Write('.');
        }
        else if (tile == TileType.Buildable)
        {
            Console.Write('#');
        }
        else
        {
            Console.Write('X');
        }
    }
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine(map.CanBuildAt(2, 0));
Console.WriteLine(map.CanBuildAt(0, 0));
Console.WriteLine(map.CanBuildAt(3, 1));
Console.WriteLine(map.CanBuildAt(20, 20));