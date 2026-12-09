namespace AdventOfCode.Year2026;

public partial record Day9
{
    [Flags]
    public enum ConnectionDirections : byte
    {
        None,
        Right = 0b0001,
        Above = 0b0010,
        Left = 0b0100,
        Below = 0b1000,
        All = Right | Above | Left | Below
    }
}
