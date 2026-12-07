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
            .MaxBy(light => DistanceUntilConditionIsMet(light, l => _connections[l].Count() < 4));

        Console.WriteLine(centerId);
    }

    public override void SolvePart2()
    {
    }

    private int DistanceUntilConditionIsMet(int light, Func<int, bool> predicate)
    {
        int distance = 0;
        var visited = new HashSet<int> { light };
        var queue = new Queue<int>();
        queue.Enqueue(light);

        while (queue.TryDequeue(out int currentLight))
        {
            if (predicate(currentLight))
            {
                return distance;
            }

            foreach (int neighborLight in _connections[currentLight].Where(visited.Add))
            {
                queue.Enqueue(neighborLight);
            }

            distance++;
        }

        throw new InvalidOperationException();
    }
}
