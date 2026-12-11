namespace AdventOfCode.Year2026;

using Instruction = Func<long, long>;
using Operation = Func<long, long>;
using Condition = Func<long, bool>;

public partial record Day11 : AdventDay<Day11>
{
    private readonly Instruction[] _program;

    public Day11() : base(2026)
    {
        _program =
        [
            .. Input.ReplaceLineEndings("\n")
                .Split('\n')
                .Select(ParseInstruction)
        ];
    }

    public override void SolvePart1()
    {
        var computer = new Computer(initialAccumulator: 2026);
        computer.Execute(_program);
        Console.WriteLine(computer.Accumulator);
    }

    public override void SolvePart2()
    {
    }

    private static Instruction ParseInstruction(string line)
    {
        if (line.Split(" = ") is not ["acc", var rightHandSide])
        {
            throw new InvalidOperationException();
        }

        if (rightHandSide.Split(" if ") is [var operationString, var conditionString])
        {
            var operation = ParseOperation(operationString);
            var condition = ParseCondition(conditionString);
            return acc => condition(acc) ? operation(acc) : acc;
        }

        return ParseOperation(rightHandSide);
    }

    private static Operation ParseOperation(string operationString)
    {
        if (operationString.Split(' ') is not [var leftOperandString, var operatorString and ("+" or "-"), var rightOperandString]
            || (leftOperandString != "acc" && rightOperandString != "acc"))
        {
            throw new InvalidOperationException("Ha, get it?");
        }

        switch (operatorString)
        {
            case "+":
                long rightOperand = long.Parse(rightOperandString);
                return acc => acc + rightOperand;
            case "-" or _:
                long leftOperand = long.Parse(leftOperandString);
                return acc => leftOperand - acc;
        }
    }

    private static Condition ParseCondition(string conditionString)
    {
        if (conditionString.Split(' ') is not ["acc", var operatorString and ("<" or ">"), var operandString])
        {
            throw new InvalidOperationException();
        }

        long operand = long.Parse(operandString);
        return operatorString switch
        {
            "<" => acc => acc < operand,
            ">" or _ => acc => acc > operand,
        };
    }
}
