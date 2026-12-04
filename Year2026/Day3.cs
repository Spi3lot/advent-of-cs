namespace AdventOfCode.Year2026;

public record Day3 : AdventDay<Day3>
{
    private readonly HashSet<(int X, int Y)> _trees = [];
    private readonly Dictionary<int, HashSet<int>> _treesByRow = [];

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
        });
    }

    public override void SolvePart1()
    {
        int squareCount = _trees.Sum(topLeft => _treesByRow[topLeft.Y]
            .Where(rightX => rightX > topLeft.X)
            .Select(rightX => (X: rightX, Y: topLeft.Y + rightX - topLeft.X))
            .Count(bottomRight => _trees.Contains((topLeft.X, bottomRight.Y))
                                  && _trees.Contains(bottomRight)));

        Console.WriteLine(squareCount);
    }

    public override void SolvePart2()
    {
        var squares = new HashSet<HashSet<(int, int)>>(HashSet<(int, int)>.CreateSetComparer());
        var trees = _trees.ToArray();

        for (int j = 0; j < trees.Length; j++)
        {
            var uppermost = trees[j];

            for (int i = j + 1; i < trees.Length; i++)
            {
                var rightmost = trees[i];

                // Technically not necessary but early prune means performance boost (~2x)
                if (uppermost.Y > rightmost.Y || rightmost.X < uppermost.X)
                {
                    continue;
                }

                int dx = rightmost.X - uppermost.X;
                int dy = rightmost.Y - uppermost.Y;
                var leftmost = (uppermost.X - dy, uppermost.Y + dx);
                var lowermost = (rightmost.X - dy, rightmost.Y + dx);

                if (_trees.Contains(leftmost) && _trees.Contains(lowermost))
                {
                    squares.Add([uppermost, rightmost, leftmost, lowermost]);
                }
            }
        }

        Console.WriteLine(squares.Count);
    }
}
