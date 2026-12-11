namespace AdventOfCode.Year2026;

public partial record Day11
{
    public class Computer(int initialAccumulator)
    {
        public long Accumulator { get; private set; } = initialAccumulator;

        public void Execute(params ReadOnlySpan<Instruction> program)
        {
            foreach (var instruction in program)
            {
                Accumulator = instruction.Evaluate(Accumulator);
            }
        }
    }
}
