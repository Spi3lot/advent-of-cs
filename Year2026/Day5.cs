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

        var shallowestRemainingDepthForScreen = new Dictionary<int, int>();
        Search(maxPresses, 0);
        return reachable;

        void Search(int remainingDepth, int screen)
        {
            foreach (var button in _buttons)
            {
                int nextScreen = pressFunc(button, screen);
                reachable.Add(nextScreen);

                if (remainingDepth > 1
                    && (!shallowestRemainingDepthForScreen.TryGetValue(nextScreen, out int shallowest)
                        || remainingDepth > shallowest))
                {
                    shallowestRemainingDepthForScreen[nextScreen] = remainingDepth;
                    Search(remainingDepth - 1, nextScreen);
                }
            }
        }
    }
}
