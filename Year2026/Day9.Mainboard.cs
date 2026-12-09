namespace AdventOfCode.Year2026;

public partial record Day9
{
    public class Mainboard
    {
        private readonly Tile[,] _board;

        public Mainboard(string board)
        {
            _board = board.Split("\n")
                .Select(line => line.Select(Tile.FromChar).ToArray())
                .ToArray()
                .To2D();
        }

        public int TotalPrintMicroseconds()
        {
            int micros = 0;
            _board.ForEachCell((trace, x, y) => micros += trace.BasePrintMicroseconds * PositionFactor(x, y));
            return micros;
        }

        private static int PositionFactor(int x, int y) => 1 + 1000 * x + y;
    }
}
