using System.Drawing;

namespace AdventOfCode.Day6;

internal static class PointEx
{
    extension(Point x)
    {
        public bool IsLeftOf(Point y)
        {
            return x.X < y.X;
        }

        public bool IsRightOf(Point y)
        {
            return x.X > y.X;
        }

        public bool IsAbove(Point y)
        {
            return x.Y < y.Y;
        }

        public bool IsBelow(Point y)
        {
            return x.Y > y.Y;
        }
    }
}