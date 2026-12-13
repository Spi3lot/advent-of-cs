namespace AdventOfCode.Year2026;

public partial record Day11
{
    public static class Computer
    {
        public static long Execute(long initialAccumulator, params ReadOnlySpan<Instruction> program)
        {
            long accumulator = initialAccumulator;

            foreach (var instruction in program)
            {
                accumulator = instruction.Evaluate(accumulator);
            }

            return accumulator;
        }

        public static IReadOnlySet<long> ExecuteReversed(long initialAccumulator, params ReadOnlySpan<Instruction> program)
        {
            var possibleInputs = new HashSet<long>();
            var states = new Queue<(long Accumulator, int InstructionPointer)>();
            states.Enqueue((initialAccumulator, program.Length - 1));

            while (states.TryDequeue(out var state))
            {
                if (state.InstructionPointer < 0)
                {
                    possibleInputs.Add(state.Accumulator);
                    continue;
                }

                foreach (long inv in program[state.InstructionPointer].EvaluateInverses(state.Accumulator))
                {
                    states.Enqueue((inv, state.InstructionPointer - 1));
                }
            }

            return possibleInputs;
        }
    }
}
