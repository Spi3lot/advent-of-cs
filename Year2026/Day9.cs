namespace AdventOfCode.Year2026;

public partial record Day9 : AdventDay<Day9>
{
    private readonly Mainboard _mainboard;

    public Day9() : base(2026)
    {
        _mainboard = new Mainboard(Input.ReplaceLineEndings("\n"));
    }

    public override void SolvePart1()
    {
        _mainboard.Deduce();
        Console.WriteLine(_mainboard.TotalPrintMicroseconds());
    }

    public override void SolvePart2()
    {
    }
}
