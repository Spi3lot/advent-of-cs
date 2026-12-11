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
        var computer = new Computer(initialAccumulator: 2026);
        computer.Execute(_program);
        Console.WriteLine(computer.Accumulator);
    }

    public override void SolvePart2()
    {
    }
}
