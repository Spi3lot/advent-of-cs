using System.Numerics;

namespace AdventOfCode;

public static class AdventOfMath
{
    public static T FloorMod<T>(this T value, T modulus)
        where T : IModulusOperators<T, T, T>, IAdditionOperators<T, T, T>
    {
        return (value % modulus + modulus) % modulus;
    }
}
