using System.Collections.Generic;

namespace TowerDefense.Core;

public class GameMap
{
    private readonly TileType[,] tiles;
    private readonly List<Position> waypoints;
    public int Width { get; }
    public int Height { get; }
    public GameMap(string[] layout, List<Position> waypoints)
    {
        Width = layout[0].Length;
        Height = layout.Length;

        tiles = new TileType[Width, Height];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (layout[y][x] == 'P')
                {
                    tiles[x, y] = TileType.Path;
                }
                else
                {
                    tiles[x, y] = TileType.Buildable;
                }
            }
        }
        this.waypoints = new List<Position>(waypoints);
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public TileType GetTile(int x, int y)
    {
        return tiles[x, y];
    }

    public bool CanBuildAt(int x, int y)
    {
        return IsInside(x, y) && tiles[x, y] == TileType.Buildable;
    }

    public IReadOnlyList<Position> Waypoints
    {
        get { return waypoints.AsReadOnly(); }
    }
}