namespace AdventOfCode.Year2026;

public partial record Day11
{
    public readonly record struct Condition(
        long Operand,
        Func<long, long, bool> Predicate)
    {
        public static Condition Parse(string conditionString)
        {
            if (conditionString.Split(' ') is not ["acc", var operatorString and ("<" or ">"), var rightOperandString])
            {
                throw new InvalidOperationException();
            }

            return operatorString switch
            {
                "<" => LessThan(long.Parse(rightOperandString)),
                ">" => GreaterThan(long.Parse(rightOperandString)),
            };
        }

        public static Condition GreaterThan(long operand) => new(operand, static (k, op) => k > op);
        public static Condition LessThan(long operand) => new(operand, static (k, op) => k < op);

        public bool Evaluate(long k) => Predicate(k, Operand);
        // TODO?: public long EvaluateInverse?(long k) => ...;
    }
}
