namespace AdventOfCode.Year2026;

public record Day1 : AdventDay<Day1>
{
    private readonly int[] _sortedDistinctIds;

    public Day1() : base(2026)
    {
        int[] allIds =
        [
            .. Input.Split('\n')
                .Where(amount => !string.IsNullOrWhiteSpace(amount))
                .Select(int.Parse)
        ];

        _sortedDistinctIds = [.. allIds.Distinct()];
        _sortedDistinctIds.Sort((id1, id2) => allIds.Count(id1) - allIds.Count(id2));
    }

    public override void SolvePart1()
    {
        int product = _sortedDistinctIds.TakeLast(3)
            .Aggregate((result, id) => result * id);

        Console.WriteLine(product);
    }

    public override void SolvePart2()
    {
        int product = _sortedDistinctIds.Take(3)
            .Aggregate((result, id) => result * id);

        Console.WriteLine(product);
    }
}
