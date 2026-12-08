using System.Collections.Frozen;

namespace AdventOfCode.Year2026;

public record Day7 : AdventDay<Day7>
{
    private readonly IReadOnlyDictionary<string, Func<Vector2I>> _instructions;

    public Day7() : base(2026)
    {
        _instructions = Input.ReplaceLineEndings("\n")
            .Split('\n')
            .Select(GetLocationFunction)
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

    private (string Name, Func<Vector2I> LocationFunction) GetLocationFunction(string line)
    {
        if (line.Split(" is between ") is [var betweenName, var between]
            && between.Split(" and ") is [var leftName, var rightName])
        {
            return (betweenName, () => (_instructions[leftName]() + _instructions[rightName]()) / 2);
        }

        if (line.Split(" is at ") is [var atName, var at])
        {
            var location = Vector2I.Parse(at, null);
            return (atName, () => location);
        }

        if (line.Split(" is ") is [var isFromName, var isFrom]
            && isFrom.Split(" from ") is [var stringDelta, var from])
        {
            var delta = Vector2I.Parse(stringDelta, null);
            return (isFromName, () => delta + _instructions[from]());
        }

        throw new InvalidOperationException();
    }
}
