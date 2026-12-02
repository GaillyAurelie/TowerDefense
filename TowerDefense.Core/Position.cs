using System.Collections.Generic;

namespace TowerDefense.Core;

public class Position
{
    public readonly int X;
    public readonly int Y;
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
    public override string ToString()
    {
        return string.Format("({0}, {1})", X, Y);
    }
}
