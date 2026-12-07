using System.Numerics;

namespace AdventOfCode;

public static class AdventOfMath
{
    public static T FloorMod<T>(this T value, T modulus)
        where T : INumber<T>
    {
        return (value % modulus + modulus) % modulus;
    }

    public static T ManhattanDistance<T>(this (T X, T Y) from, (T X, T Y) to)
        where T : INumber<T>
    {
        T dx = to.X - from.X;
        T dy = to.Y - from.Y;
        return (dx < T.Zero ? -dx : dx) + (dy < T.Zero ? -dy : dy);
    }
}
