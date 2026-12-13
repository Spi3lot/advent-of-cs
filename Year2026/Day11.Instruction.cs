namespace AdventOfCode.Year2026;

public partial record Day11
{
    // ReSharper disable once MemberHidesStaticFromOuterClass
    public readonly record struct Instruction(Operation Operation, Condition? Condition)
    {
        public static Instruction Parse(string instructionString)
        {
            if (instructionString.Split(" = ") is not ["acc", var rightHandSide])
            {
                throw new InvalidOperationException();
            }

            if (rightHandSide.Split(" if ") is not [var operationString, var conditionString])
            {
                return new Instruction(Operation.Parse(rightHandSide), null);
            }

            var operation = Operation.Parse(operationString);
            var condition = Day11.Condition.Parse(conditionString);
            return new Instruction(operation, condition);
        }

        public long Evaluate(long k) => (Condition?.Evaluate(k) ?? true) ? Operation.Evaluate(k) : k;

        public IEnumerable<long> EvaluateInverses(long k)
        {
            long inv = Operation.EvaluateInverse(k);

            if (Condition is null)
            {
                yield return inv;
                yield break;
            }

            if (k == Evaluate(inv))
            {
                yield return inv;
            }

            if (k != inv && k == Evaluate(k))
            {
                yield return k;
            }
        }
    }
}
