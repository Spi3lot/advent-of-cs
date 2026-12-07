namespace AdventOfCode.Year2026;

public record Day6 : AdventDay<Day6>
{
    private readonly ILookup<int, int> _connections;

    public Day6() : base(2026)
    {
        _connections = Input.ReplaceLineEndings("\n")
            .Split("\n")
            .Select(line => line.Split('-'))
            .Select(parts => (Source: int.Parse(parts[0]), Destinations: parts[1].Split(',').Select(int.Parse).ToArray()))
            .SelectMany(conn => conn.Destinations.SelectMany<int, (int, int)>(dest =>
            [
                (conn.Source, dest),
                (dest, conn.Source)
            ]))
            .ToLookup(conn => conn.Item1, conn => conn.Item2);
    }

    public override void SolvePart1()
    {
        int centerId = _connections
            .Select(conn => conn.Key)
            .MaxBy(o => LightDistancesFromOriginWhere(o, l => _connections[l].Count() < 4, maxMatches: 1).Single().Distance);

        Console.WriteLine(centerId);
    }

    public override void SolvePart2()
    {
    }

    private IEnumerable<(int LightId, int Distance)> LightDistancesFromOriginWhere(
        int originLightId,
        Func<int, bool> predicate,
        uint maxMatches = uint.MaxValue)
    {
        if (maxMatches == 0) yield break;

        int distance = 0;
        var visited = new HashSet<int> { originLightId };
        var queue = new Queue<int>();
        queue.Enqueue(originLightId);

        while (queue.TryDequeue(out int currentLightId))
        {
            if (predicate(currentLightId))
            {
                yield return (currentLightId, distance);
                if (--maxMatches == 0) break;
            }

            foreach (int neighborLightId in _connections[currentLightId].Where(visited.Add))
            {
                queue.Enqueue(neighborLightId);
            }

            distance++;
        }

        throw new InvalidOperationException();
    }
}
