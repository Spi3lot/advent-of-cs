namespace AdventOfCode.Year2026;

public record Day6 : AdventDay<Day6>
{
    private readonly Dictionary<int, (int X, int Y)> _lightPositions = new()
    {
        [1] = (47, 30),
        [2] = (29, 59),
        [3] = (56, 35),
    };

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
        Console.WriteLine(MultilaterateUntilUnambiguous(2026));
    }

    private (int X, int Y) MultilaterateUntilUnambiguous(int targetLightId)
    {
        bool foundAnyNewLightPosition;

        do
        {
            foundAnyNewLightPosition = false;

            foreach (int lightId in _connections
                         .Select(conn => conn.Key)
                         .Where(id => !_lightPositions.ContainsKey(id)))
            {
                if (Multilaterate(lightId).ToArray() is not [var position])
                {
                    continue;
                }

                _lightPositions[lightId] = position;
                foundAnyNewLightPosition = true;

                if (Multilaterate(targetLightId).ToArray() is [var solution])
                {
                    return solution;
                }
            }
        } while (foundAnyNewLightPosition);

        throw new InvalidOperationException($"{targetLightId} is not trilateratable");
    }

    private IEnumerable<(int X, int Y)> Multilaterate(int lightId)
    {
        try
        {
            return LightDistancesFromOriginWhere(lightId, _lightPositions.ContainsKey, (uint) _lightPositions.Count)
                .Select(result => GetManhattanBorderPoints(_lightPositions[result.LightId], result.Distance))
                .Aggregate(Enumerable.Intersect);
        }
        catch (InvalidOperationException) // Sequence contains no elements
        {
            return [];
        }
    }

    private IEnumerable<(int LightId, int Distance)> LightDistancesFromOriginWhere(
        int originLightId,
        Func<int, bool> predicate,
        uint maxMatches = uint.MaxValue)
    {
        if (maxMatches == 0) yield break;

        var visited = new HashSet<int> { originLightId };
        var queue = new Queue<(int LightId, int Distance)>();
        queue.Enqueue((originLightId, 0));

        while (queue.TryDequeue(out var state))
        {
            if (predicate(state.LightId))
            {
                yield return state;
                if (--maxMatches == 0) break;
            }

            foreach (int neighborLightId in _connections[state.LightId].Where(visited.Add))
            {
                queue.Enqueue((neighborLightId, state.Distance + 1));
            }
        }
    }

    private static IEnumerable<(int X, int Y)> GetManhattanBorderPoints((int X, int Y) center, int distance)
    {
        if (distance == 0)
        {
            yield return center;
            yield break;
        }

        var rightCorner = center with { X = center.X + distance };
        var topCorner = center with { Y = center.Y - distance };
        var leftCorner = center with { X = center.X - distance };
        var bottomCorner = center with { Y = center.Y + distance };

        for (int offset = 0; offset <= distance; offset++)
        {
            yield return (rightCorner.X - offset, rightCorner.Y - offset);
            yield return (topCorner.X - offset, topCorner.Y + offset);
            yield return (leftCorner.X + offset, leftCorner.Y + offset);
            yield return (bottomCorner.X + offset, bottomCorner.Y - offset);
        }
    }
}
