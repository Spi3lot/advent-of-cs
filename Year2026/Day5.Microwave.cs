using System.Collections.Frozen;

namespace AdventOfCode.Year2026;

public partial record Day5
{
    public interface IMicrowave
    {
        int Screen { get; }
        IReadOnlySet<Button> Buttons { get; }

        void Press(Button button);
        void Undo();
    }

    public class FancyMicrowave : IMicrowave
    {
        private readonly Stack<int> _history = [];

        public FancyMicrowave(string representation)
        {
            Buttons = representation.Split(' ')
                .Select(buttonRepresentation => new Button(buttonRepresentation))
                .ToFrozenSet();
        }

        public int Screen { get; private set; }
        public IReadOnlySet<Button> Buttons { get; }

        public void Press(Button button)
        {
            _history.Push(Screen);
            Screen = button.Press(Screen);
        }

        public void Undo()
        {
            Screen = _history.Pop();
        }
    }
}
