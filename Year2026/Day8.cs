namespace AdventOfCode.Year2026;

public record Day8 : AdventDay<Day8>
{
    private readonly string _seed;
    private readonly int _passwordStart;
    private readonly int _passwordLength;

    public Day8() : base(2026)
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

        _seed = seed;
        _passwordStart = int.Parse(passwordStartString) - 1;
        _passwordLength = int.Parse(passwordLengthString);
    }

    public override void SolvePart1()
    {
        Console.WriteLine(GeneratePasswordSlow(_seed, _passwordStart, _passwordLength));
    }

    public override void SolvePart2()
    {
        Console.WriteLine(GeneratePasswordFast(_seed, _passwordStart + 100_000_000_000_000L, _passwordLength));
    }

    private static string GeneratePasswordSlow(string seed, int startIndex, int length)
    {
        return string.Create(startIndex + length, seed, static (chars, seed) =>
        {
            seed.CopyTo(chars);
            int currentStringLength = seed.Length;
            int stepCount = TriangleNumberIndex(chars.Length - currentStringLength).Ceiled;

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

    private static string GeneratePasswordFast(string seed, long startIndex, int length)
    {
        return string.Create(length, (Seed: seed, StartIndex: startIndex), static (span, state) =>
        {
            for (int i = 0; i < span.Length; i++)
            {
                span[i] = PasswordCharAt(i + state.StartIndex, state.Seed);
            }
        });
    }

    private static char PasswordCharAt(long index, string seed)
    {
        while (index >= seed.Length)
        {
            index = SourceIndex(index, seed.Length);
        }

        return seed[(int) index];
    }

    private static long SourceIndex(long index, int seedLength)
    {
        int n = LengthOfSourceChunk(index, seedLength);
        long absoluteSourceChunkStartIndex = n - 1;
        long absoluteDestinationChunkEndIndex = seedLength + AdventOfMath.TriangleNumber(n) - 1;
        long indexRelativeToSourceChunkStart = absoluteDestinationChunkEndIndex - index;
        return absoluteSourceChunkStartIndex + indexRelativeToSourceChunkStart;
    }

    private static int LengthOfSourceChunk(long index, int seedLength)
    {
        return 1 + TriangleNumberIndex(index - seedLength).Floored;
    }

    private static (int Floored, int Ceiled) TriangleNumberIndex(long triangleNumber)
    {
        double index = AdventOfMath.TriangleNumberIndex(triangleNumber);
        return (Convert.ToInt32(Math.Floor(index)), Convert.ToInt32(Math.Ceiling(index)));
    }
}
