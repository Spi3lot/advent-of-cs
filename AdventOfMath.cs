using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace AdventOfCode;

public static class AdventOfMath
{
    public static T FloorMod<T>(this T value, T modulus)
        where T : INumber<T>
    {
        return (value % modulus + modulus) % modulus;
    }

    public static long TriangleNumber(long triangleNumberIndex)
    {
        return triangleNumberIndex * (triangleNumberIndex + 1) / 2;
    }

    public static double TriangleNumberIndex(long triangleNumber)
    {
        return (-1 + Math.Sqrt(1 + 8 * triangleNumber)) / 2;
    }

    public static T ManhattanDistance<T>(this (T X, T Y) from, (T X, T Y) to)
        where T : INumber<T>
    {
        T dx = to.X - from.X;
        T dy = to.Y - from.Y;
        return (dx < T.Zero ? -dx : dx) + (dy < T.Zero ? -dy : dy);
    }
}

public readonly record struct Vector2I(int X, int Y) : IParsable<Vector2I>
{
    public static Vector2I Parse(string s, IFormatProvider? provider)
    {
        return TryParse(s, provider, out Vector2I result)
            ? result
            : throw new ArgumentException($"Cannot parse {s} as {nameof(Vector2I)}");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Vector2I result)
    {
        if (s?.Split(",") is not [var stringX, var stringY]
            || !int.TryParse(stringX, out int x)
            || !int.TryParse(stringY, out int y))
        {
            result = default;
            return false;
        }

        result = new Vector2I(x, y);
        return true;
    }

    public static Vector2I operator +(Vector2I a, Vector2I b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2I operator -(Vector2I a, Vector2I b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2I operator *(Vector2I a, int s) => new(a.X * s, a.Y * s);
    public static Vector2I operator /(Vector2I a, int s) => new(a.X / s, a.Y / s);
}
