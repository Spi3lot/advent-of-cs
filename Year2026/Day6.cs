namespace AdventOfCode.Year2026;

public record Day6 : AdventDay<Day6>
{
    private readonly ILookup<int, int> _connections;

    public Day6() : base(2026)
    {
        _connections = Input.ReplaceLineEndings("\n")
            .Split("\n")
            .Select(line => line.Split('-'))
            .Select(parts =>
                (Source: int.Parse(parts[0]), Destinations: parts[1].Split(',').Select(int.Parse).ToArray()))
            .SelectMany(conn => conn.Destinations.SelectMany<int, (int, int)>(dest =>
            [
                (conn.Source, dest),
                (dest, conn.Source)
            ]))
            .ToLookup(conn => conn.Item1, conn => conn.Item2);
    }

    public override void SolvePart1()
    {
        foreach (var connection in _connections)
        {
            Console.WriteLine(IsCenter(connection.Key));
        }
    }

    public override void SolvePart2()
    {
    }

    private bool IsCenter(int light)
    {
        int edgeCount = _connections[light].Count();
        if (edgeCount == 0) return true;
        if (edgeCount != 4) return false;

        var visited = new HashSet<int> { light };
        var queue = new Queue<int>();
        queue.Enqueue(light);

        while (queue.TryDequeue(out int currentLight))
        {
            // TODO: empty array should be the 4 outermost vertices to be explored
            bool[] enclosed = [.. Array.Empty<int>().Select(l => _connections[l].Count() == 4)];

            if (enclosed.Any(x => x))
            {
                return enclosed.All(x => x);
            }

            foreach (int neighborLight in _connections[currentLight].Where(visited.Add))
            {
                queue.Enqueue(neighborLight);
            }
        }

        return false;
    }
}
