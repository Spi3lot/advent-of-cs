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

        public static IReadOnlySet<long> ExecuteReversed(long initialAccumulator, ReadOnlyMemory<Instruction> program)
        {
            return ReverseRecurse(initialAccumulator, program)
                .Where(acc => initialAccumulator == Execute(acc, program.Span))
                .ToHashSet();

            static IEnumerable<long> ReverseRecurse(long accumulator, ReadOnlyMemory<Instruction> partialProgram)
            {
                if (partialProgram.IsEmpty)
                {
                    yield return accumulator;
                    yield break;
                }

                foreach (long inv in partialProgram.Span[^1].EvaluateInverses(accumulator))
                {
                    foreach (long possibility in ReverseRecurse(inv, partialProgram[..^1]))
                    {
                        yield return possibility;
                    }
                }
            }
        }
    }
}
