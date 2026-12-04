namespace AdventOfCode.Year2026;

public record Day3 : AdventDay<Day3>
{
    private readonly List<(int X, int Y)> _trees = [];
    private readonly Dictionary<int, HashSet<int>> _treesByRow = [];
    private readonly Dictionary<int, HashSet<int>> _treesByColumn = [];

    public Day3() : base(2026)
    {
        bool[,] grid = Input.ReplaceLineEndings("\n")
            .Split('\n')
            .Select(line => line.Select(c => c == '#').ToArray())
            .ToArray()
            .To2D();

        grid.ForEachCell((isTree, x, y) =>
        {
            if (!isTree) return;
            _trees.Add((x, y));

            if (_treesByRow.TryGetValue(y, out var row)) row.Add(x);
            else _treesByRow.Add(y, [x]);

            if (_treesByColumn.TryGetValue(x, out var column)) column.Add(y);
            else _treesByColumn.Add(x, [y]);
        });
    }

    public override void SolvePart1()
    {
        int squareCount = _trees.Sum(topLeft => _treesByRow[topLeft.Y]
            .Where(rightX => rightX > topLeft.X)
            .Select(rightX => (X: rightX, Y: topLeft.Y + rightX - topLeft.X))
            .Count(bottomRight => _treesByColumn[topLeft.X].Contains(bottomRight.Y)
                                  && _treesByColumn[bottomRight.X].Contains(bottomRight.Y)));

        int squareCount2 = _trees.Sum(topLeft => _treesByRow[topLeft.Y]
            .Where(rightX => rightX > topLeft.X)
            .Select(rightX => (X: rightX, Y: topLeft.Y + rightX - topLeft.X))
            .Count(bottomRight => _treesByRow.TryGetValue(bottomRight.Y, out var bottomRow)
                                  && bottomRow.Contains(topLeft.X)
                                  && bottomRow.Contains(bottomRight.X)));

        Console.WriteLine(squareCount);
        Console.WriteLine(squareCount2);
    }

    public override void SolvePart2()
    {
    }
}
