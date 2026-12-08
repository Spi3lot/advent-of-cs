using System.Collections.Frozen;

namespace AdventOfCode.Year2026;

public record Day7 : AdventDay<Day7>
{
    private readonly IReadOnlyDictionary<string, Func<Vector2I>> _instructions;

    public Day7() : base(2026)
    {
        _instructions = Input.ReplaceLineEndings("\n")
            .Split('\n')
            .Select<string, (string Name, Func<Vector2I> LocationFunction)>(line =>
            {
                string[] parts;
                Func<Vector2I> locationFunction;

                if (line.Contains(" is between "))
                {
                    parts = line.Split(" is between ");
                    string[] between = parts[1].Split(" and ");
                    locationFunction = () => (_instructions![between[0]]() + _instructions[between[1]]()) / 2;
                }
                else if (line.Contains(" is at "))
                {
                    parts = line.Split(" is at ");
                    var location = Vector2I.Parse(parts[1], null);
                    locationFunction = () => location;
                }
                else if (line.Contains(" is "))
                {
                    parts = line.Split(" is ");
                    string[] from = parts[1].Split(" from ");
                    var delta = Vector2I.Parse(from[0], null);
                    locationFunction = () => delta + _instructions![from[1]]();
                }
                else
                {
                    throw new InvalidOperationException();
                }

                return (parts[0], locationFunction);
            })
            .DistinctBy(x => x.Name)
            .ToFrozenDictionary(x => x.Name, x => x.LocationFunction);
    }

    public override void SolvePart1()
    {
        Console.WriteLine(_instructions["SHOVEL"]());
    }

    public override void SolvePart2()
    {
    }
}
