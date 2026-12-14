using System.Runtime.Versioning;

namespace AdventOfCode.Year2026;

public partial record Day9 : AdventDay<Day9>
{
    private readonly Mainboard _mainboard;

    [SupportedOSPlatform("windows")]
    public Day9() : base(2026)
    {
        _mainboard = new Mainboard(Input.ReplaceLineEndings("\n"));
    }

    [SupportedOSPlatform("windows")]
    public override void SolvePart1()
    {
        Console.WriteLine(_mainboard);
        _mainboard.Deduce();
        Console.WriteLine();
        Console.WriteLine(_mainboard);
        Console.WriteLine(_mainboard.TotalPrintMicroseconds());
    }

    [SupportedOSPlatform("windows")]
    public override void SolvePart2()
    {
    }
}
