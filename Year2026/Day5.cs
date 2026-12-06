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
        var allReachableNumbers = FindAllReachableNumbers(
            maxPresses: 3,
            pressFunc: (button, screen) => button.Press(screen));

        Console.WriteLine(allReachableNumbers.Sum());
    }

    public override void SolvePart2()
    {
        var allReachableNumbers = FindAllReachableNumbers(
            maxPresses: int.MaxValue,
            pressFunc: (button, screen) => button.PressCapped(screen));

        Console.WriteLine(allReachableNumbers.Sum());
    }

    private HashSet<int> FindAllReachableNumbers(int maxPresses, Func<Button, int, int> pressFunc)
    {
        var reachable = new HashSet<int>();
        if (maxPresses < 1) return reachable;

        var queue = new Queue<(int Screen, int RemainingDepth)>();
        queue.Enqueue((0, maxPresses));

        while (queue.TryDequeue(out var state))
        {
            foreach (var button in _buttons)
            {
                int nextScreen = pressFunc(button, state.Screen);

                if (state.RemainingDepth > 0 && reachable.Add(nextScreen))
                {
                    queue.Enqueue((nextScreen, state.RemainingDepth - 1));
                }
            }
        }

        return reachable;
    }
}
