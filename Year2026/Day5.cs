namespace AdventOfCode.Year2026;

public partial record Day5() : AdventDay<Day5>(2026)
{
    public override void SolvePart1()
    {
        var numbers = new HashSet<int>();
        var microwave = new FancyMicrowave(Input);

        foreach (var button1 in microwave.Buttons)
        {
            microwave.Press(button1);
            numbers.Add(microwave.Screen);

            foreach (var button2 in microwave.Buttons)
            {
                microwave.Press(button2);
                numbers.Add(microwave.Screen);

                foreach (var button3 in microwave.Buttons)
                {
                    microwave.Press(button3);
                    numbers.Add(microwave.Screen);
                    microwave.Undo();
                }

                microwave.Undo();
            }

            microwave.Undo();
        }

        Console.WriteLine(numbers.Sum());
    }

    public override void SolvePart2()
    {
    }
}
