namespace AdventOfCode.Year2026;

public partial record Day4() : AdventDay<Day4>(2026)
{
    public override void SolvePart1()
    {
        int total = Input.ReplaceLineEndings("\n")
            .Split("\n")
            .Select(line => new Barcode(line))
            .Sum(barcode => Math.Max(1, barcode.GetShortestProducingInstructions().Length));

        Console.WriteLine(total);
    }

    public override void SolvePart2()
    {
        var behemothBarcode = new Barcode(Input.ReplaceLineEndings(string.Empty));
        Console.WriteLine(behemothBarcode.GetShortestProducingInstructions().Length);
    }
}
