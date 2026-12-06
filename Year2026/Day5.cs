using System.Collections.Frozen;

namespace AdventOfCode.Year2026;

public partial record Day5 : AdventDay<Day5>
{
    private readonly IReadOnlySet<Button> _buttons;

    public Day5() : base(2026)
    {
        _buttons = Input.Split(' ')
            .Select(buttonRepresentation => new Button(buttonRepresentation))
            .ToFrozenSet();
    }


    public override void SolvePart1()
    {
        var numbers = new HashSet<int>();

        foreach (var button1 in _buttons)
        {
            int screen1 = button1.Press(0);
            numbers.Add(screen1);

            foreach (var button2 in _buttons)
            {
                int screen2 = button2.Press(screen1);
                numbers.Add(screen2);

                foreach (var button3 in _buttons)
                {
                    int screen3 = button3.Press(screen2);
                    numbers.Add(screen3);
                }
            }
        }

        Console.WriteLine(numbers.Sum());
    }

    public override void SolvePart2()
    {
    }
}
