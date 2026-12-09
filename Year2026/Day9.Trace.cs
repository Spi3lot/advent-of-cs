namespace AdventOfCode.Year2026;

public partial record Day9
{
    public enum Trace : byte
    {
        Vertical = ConnectionDirections.Above | ConnectionDirections.Below,
        Horizontal = ConnectionDirections.Left | ConnectionDirections.Right,
        RightBelow = ConnectionDirections.Below | ConnectionDirections.Right,
        LeftBelow = ConnectionDirections.Below | ConnectionDirections.Left,
        RightAbove = ConnectionDirections.Above | ConnectionDirections.Right,
        LeftAbove = ConnectionDirections.Above | ConnectionDirections.Left,
    }
}
