namespace AdventOfCode2026;

public partial class Day11
{
    protected override Instruction ParseLine(string input)
    {
        if (!input.StartsWith("acc = "))
        {
            throw new InvalidOperationException();
        }

        input = input["acc = ".Length..];

        InstructionType type;
        long x;

        if (input.StartsWith("acc + "))
        {
            input = input["acc + ".Length..];

            type = InstructionType.AccPlusX;
            (input, x) = ParseNumber(input);
        }
        else
        {
            type = InstructionType.XMinusAcc;
            (input, x) = ParseNumber(input);

            if (!input.StartsWith(" - acc"))
            {
                throw new InvalidOperationException();
            }

            input = input[" - acc".Length..];
        }

        if (input.Length == 0)
        {
            return new Instruction(type, x, null);
        }

        if (!input.StartsWith(" if acc "))
        {
            throw new InvalidOperationException();
        }

        input = input[" if acc ".Length..];

        var condition = input[0] switch
        {
            '<' => InstructionCondition.AccLessThanY,
            '>' => InstructionCondition.AccGreaterThanY,

            _ => throw new InvalidOperationException()
        };

        input = input[2..];

        (input, var y) = ParseNumber(input);

        if (input.Length != 0)
        {
            throw new InvalidOperationException();
        }

        return new Instruction(type, x, (condition, y));

        static (string Remaining, long N) ParseNumber(string input)
        {
            var i = 0;
            if (input[0] == '-')
            {
                i++;
            }

            while (i < input.Length && char.IsDigit(input[i]))
            {
                i++;
            }

            return (input[i..], long.Parse(input[..i]));
        }
    }
}