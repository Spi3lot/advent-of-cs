namespace AdventOfCode.Year2026;

public partial record Day9
{
    public readonly record struct Tile(char Representation, int BasePrintMicroseconds, Trace Trace) // TODO: Consider nullable Trace
    {
        public static readonly Tile Obstruction = new('#', 0, (Trace) ConnectionDirections.None);
        public static readonly Tile Damaged = new('.', 0, (Trace) ConnectionDirections.All);
        public static readonly Tile Vertical = new('|', 2, Trace.Vertical);
        public static readonly Tile Horizontal = new('-', 3, Trace.Horizontal);
        public static readonly Tile RightBelow = new('F', 5, Trace.RightBelow);
        public static readonly Tile LeftBelow = new('7', 7, Trace.LeftBelow);
        public static readonly Tile RightAbove = new('L', 11, Trace.RightAbove);
        public static readonly Tile LeftAbove = new('J', 13, Trace.LeftAbove);

        public static Tile FromChar(char c) => c switch
        {
            '#' => Obstruction,
            '.' => Damaged,
            '|' => Vertical,
            '-' => Horizontal,
            'L' => RightAbove,
            'J' => LeftAbove,
            'F' => RightBelow,
            '7' => LeftBelow,
            _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
        };

        public static Tile FromTrace(Trace trace) => trace switch
        {
            Trace.Vertical => Vertical,
            Trace.Horizontal => Horizontal,
            Trace.RightAbove => RightAbove,
            Trace.LeftAbove => LeftAbove,
            Trace.RightBelow => RightBelow,
            Trace.LeftBelow => LeftBelow,
            _ => throw new ArgumentException("Traces connect in exactly two directions", nameof(trace))
        };
    }
}
