namespace AdventOfCode.Year2026;

public record Day8() : AdventDay<Day8>(2026)
{
    public override void SolvePart1()
    {
        if (Input.ReplaceLineEndings("\n").Split('\n') is not
            [
                ['S','e','e','d',':',' ', .. var seed],
                ['P','a','s','s','w','o','r','d',' ','s','t','a','r','t',':',' ', .. var passwordStartString],
                ['P','a','s','s','w','o','r','d',' ','l','e','n','g','t','h',':',' ', .. var passwordLengthString],
            ])
        {
            throw new InvalidOperationException();
        }

        int passwordStart = int.Parse(passwordStartString) - 1;
        int passwordLength = int.Parse(passwordLengthString);
        Console.WriteLine(GeneratePassword(seed, passwordStart, passwordLength));
    }

    public override void SolvePart2()
    {
    }

    private static string GeneratePassword(string seed, int startIndex, int length)
    {
        return string.Create(startIndex + length, seed, static (chars, seed) =>
        {
            int currentStringLength = seed.Length;
            int stepCount = NextLargestTriangleNumberIndex(chars.Length - currentStringLength);
            seed.CopyTo(chars);

            for (int i = 0; i < stepCount; i++)
            {
                int n = i + 1;
                int deltaLength = Math.Min(n, chars.Length - currentStringLength);
                Span<char> destination = chars.Slice(currentStringLength, deltaLength);

                int overshoot = n - deltaLength;
                int chunkStartIndex = i + overshoot;
                chars.Slice(chunkStartIndex, deltaLength).CopyTo(destination);
                destination.Reverse();
                currentStringLength += deltaLength;
            }
        })[startIndex..];
    }

    private static int NextLargestTriangleNumberIndex(int triangleNumber)
    {
        return Convert.ToInt32(Math.Ceiling(AdventOfMath.TriangleNumberIndex(triangleNumber)));
    }
}
