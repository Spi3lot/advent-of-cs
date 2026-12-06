namespace AdventOfCode.Year2026;

public partial record Day5() : AdventDay<Day5>(2026)
{
    public override void SolvePart1()
    {
        var numbers = new HashSet<int>();
        var microwave = new FancyMicrowave(Input);

        foreach (var button1 in microwave.Buttons)
        {
            foreach (var button2 in microwave.Buttons)
            {
                foreach (var button3 in microwave.Buttons)
                {
                    microwave.Press(button1);
                    numbers.Add(microwave.Screen);
                    microwave.Reset();

                    microwave.Press(button1);
                    microwave.Press(button2);
                    numbers.Add(microwave.Screen);
                    microwave.Reset();

                    microwave.Press(button1);
                    microwave.Press(button2);
                    microwave.Press(button3);
                    numbers.Add(microwave.Screen);
                    microwave.Reset();
                }
            }
        }

        Console.WriteLine(numbers.Sum());
    }

    public override void SolvePart2()
    {
    }
}
