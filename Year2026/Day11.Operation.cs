namespace AdventOfCode.Year2026;

public partial record Day11
{
    public readonly record struct Operation(
        long Operand,
        Func<long, long, long> Forward,
        Func<long, long, long> Inverse)
    {
        private static readonly Func<long, long, long> ReverseSubtract = static (k, op) => op - k;

        public static Operation Parse(string operationString)
        {
            if (operationString.Split(' ') is not [var leftOperandString, var operatorString and ("+" or "-"), var rightOperandString]
                || (leftOperandString != "acc" && rightOperandString != "acc"))
            {
                throw new InvalidOperationException("Ha, get it?");
            }

            return operatorString switch
            {
                "+" => Add(long.Parse(rightOperandString)),
                "-" => SubtractFrom(long.Parse(leftOperandString))
            };
        }

        public static Operation Add(long operand) => new(operand, static (k, op) => k + op, static (k, op) => k - op);
        public static Operation SubtractFrom(long operand) => new(operand, ReverseSubtract, ReverseSubtract);

        public long Evaluate(long k) => Forward(k, Operand);
        public long EvaluateInverse(long k) => Inverse(k, Operand);
    }
}
