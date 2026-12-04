namespace AdventOfCode.Year2026;

public partial record Day4 : AdventDay<Day4>
{
    private readonly Barcode[] _barcodes;

    public Day4() : base(2026)
    {
        _barcodes =
        [
            .. Input.ReplaceLineEndings("\n")
                .Split("\n")
                .Select(line => Barcode.Parse(line, provider: null))
        ];
    }

    public override void SolvePart1()
    {
    }

    public override void SolvePart2()
    {
    }
}
