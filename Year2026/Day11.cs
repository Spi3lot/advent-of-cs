namespace AdventOfCode.Year2026;

public partial record Day11 : AdventDay<Day11>
{
    private readonly Instruction[] _program;

    public Day11() : base(2026)
    {
        _program =
        [
            .. Input.ReplaceLineEndings("\n")
                .Split('\n')
                .Select(Instruction.Parse)
        ];
    }

    public override void SolvePart1()
    {
        Console.WriteLine(Computer.Execute(2026, _program));
    }

    public override void SolvePart2()
    {
        Console.WriteLine(Computer.ExecuteReversed(2026, _program).Count);
    }
}
