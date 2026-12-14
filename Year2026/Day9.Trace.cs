using static AdventOfCode.Year2026.Day9.Trace;

namespace AdventOfCode.Year2026;

public partial record Day9
{
    public enum Trace : uint
    {
        Obstruction = TraceBits.Obstruction,
        Damaged = TraceBits.Damaged,
        Vertical = TraceBits.Vertical,
        Horizontal = TraceBits.Horizontal,
        RightBelow = TraceBits.RightBelow,
        LeftBelow = TraceBits.LeftBelow,
        RightAbove = TraceBits.RightAbove,
        LeftAbove = TraceBits.LeftAbove,
    }

    public static class TraceBits
    {
        public const uint Obstruction = DirectionBits.None;
        public const uint Damaged = DirectionBits.Indeterminate;
        public const uint Vertical = DirectionBits.Above | DirectionBits.Below;
        public const uint Horizontal = DirectionBits.Left | DirectionBits.Right;
        public const uint RightBelow = DirectionBits.Below | DirectionBits.Right;
        public const uint LeftBelow = DirectionBits.Below | DirectionBits.Left;
        public const uint RightAbove = DirectionBits.Above | DirectionBits.Right;
        public const uint LeftAbove = DirectionBits.Above | DirectionBits.Left;
    }

    public static class DirectionBits
    {
        public const uint None = 0;
        public const uint Above = 1 << 0;
        public const uint Below = 1 << 1;
        public const uint Left = 1 << 2;
        public const uint Right = 1 << 3;
        public const uint Indeterminate = 1 << 4;
        public const uint All = Above | Below | Left | Right;
    }
}

public static class TraceExtensions
{
    extension(Day9.Trace trace)
    {
        public static Day9.Trace FromChar(char c) => c switch
        {
            '#' => Obstruction,
            '.' => Damaged,
            '|' => Vertical,
            '-' => Horizontal,
            'F' => RightBelow,
            '7' => LeftBelow,
            'L' => RightAbove,
            'J' => LeftAbove,
            _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
        };

        public int BasePrintMicroseconds => trace switch
        {
            Vertical => 2,
            Horizontal => 3,
            RightBelow => 5,
            LeftBelow => 7,
            RightAbove => 11,
            LeftAbove => 13,
            _ => 0
        };

        public char Representation => trace switch
        {
            Obstruction => '#',
            Damaged => '.',
            Vertical => '|',
            Horizontal => '-',
            RightBelow => 'F',
            LeftBelow => '7',
            RightAbove => 'L',
            LeftAbove => 'J',
            _ => throw new ArgumentOutOfRangeException(nameof(trace), trace, null)
        };
    }
}
