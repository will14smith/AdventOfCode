namespace AdventOfCode2026;

[Day]
public partial class Day11 : LineDay<Day11.Instruction, long, long>
{
    private const string Sample =
        """
        acc = acc + 48 if acc < 460
        acc = 1538 - acc
        acc = 2109 - acc if acc > 1055
        acc = acc + 513
        acc = acc + -8 if acc > 1554
        acc = 3937 - acc
        acc = 4773 - acc if acc > 2385
        acc = acc + 1 if acc > 2380
        acc = 4765 - acc if acc < 2382
        acc = acc + -1 if acc < 2384
        acc = 4769 - acc if acc < 2385
        acc = acc + -359
        """;

    public record Instruction(InstructionType Type, long X, (InstructionCondition Type, long Y)? Condition);

    public enum InstructionType
    {
        AccPlusX,
        XMinusAcc,
    }

    public enum InstructionCondition
    {
        AccLessThanY,
        AccGreaterThanY,
    }

    [Sample(Sample, 3545)]
    protected override long Part1(IEnumerable<Instruction> input) => input.Aggregate(2026L,
        (acc, instruction) => PassesCondition(instruction, acc)
            ? instruction.Type switch
            {
                InstructionType.AccPlusX => acc + instruction.X,
                InstructionType.XMinusAcc => instruction.X - acc,
                _ => throw new ArgumentOutOfRangeException()
            }
            : acc);

    private static bool PassesCondition(Instruction instruction, long acc) => instruction.Condition?.Type switch
    {
        InstructionCondition.AccLessThanY => acc < instruction.Condition.Value.Y,
        InstructionCondition.AccGreaterThanY => acc > instruction.Condition.Value.Y,
        _ => true,
    };

    // Min and Max are both inclusive, so Range(10, 12) is [10, 11, 12] 
    private record Range(long Min, long Max)
    {
        public long Size => Max - Min + 1;

        public static IEnumerable<Range> Merge(IEnumerable<Range> ranges)
        {
            var currentRangeStart = long.MinValue;
            var currentRangeEnd = long.MinValue;

            foreach (var (min, max) in ranges.OrderBy(x => x.Min))
            {
                if (min >= currentRangeStart && min <= currentRangeEnd + 1)
                {
                    currentRangeEnd = Math.Max(currentRangeEnd, max);
                }
                else
                {
                    if (currentRangeStart != long.MinValue && currentRangeEnd != long.MinValue)
                    {
                        yield return new Range(currentRangeStart, currentRangeEnd);
                    }

                    currentRangeStart = min;
                    currentRangeEnd = max;
                }
            }

            if (currentRangeStart != long.MinValue && currentRangeEnd != long.MinValue)
            {
                yield return new Range(currentRangeStart, currentRangeEnd);
            }
        }
    }

    [Sample(Sample, 40)]
    protected override long Part2(IEnumerable<Instruction> inputInstructions)
    {
        var instructions = inputInstructions.ToList();

        IReadOnlyList<Range> output = new List<Range>
        {
            new(2026, 2026)
        };

        for (var i = instructions.Count - 1; i >= 0; i--)
        {
            var instruction = instructions[i];

            var input = new List<Range>();

            // foreach acc in accs, what input would result in acc?
            foreach (var acc in output)
            {
                var nextMin = instruction.Type switch
                {
                    InstructionType.AccPlusX => acc.Min - instruction.X,
                    InstructionType.XMinusAcc => instruction.X - acc.Min,
                    _ => throw new ArgumentOutOfRangeException()
                };

                var nextMax = instruction.Type switch
                {
                    InstructionType.AccPlusX => acc.Max - instruction.X,
                    InstructionType.XMinusAcc => instruction.X - acc.Max,
                    _ => throw new ArgumentOutOfRangeException()
                };

                var next = new Range(Math.Min(nextMin, nextMax), Math.Max(nextMin, nextMax));

                if (instruction.Condition is not { } condition)
                {
                    input.Add(next);
                    continue;
                }

                // add valid part of acc
                switch (condition.Type)
                {
                    case InstructionCondition.AccLessThanY:
                        if (acc.Max < condition.Y)
                        {
                            // top of the range is below the condition so the whole thing would be in `next`
                            break;
                        }

                        if (acc.Min >= condition.Y)
                        {
                            // bottom of the range is above the condition so it'll never apply
                            input.Add(acc);
                            break;
                        }

                        input.Add(new Range(condition.Y, acc.Max));
                        break;

                    case InstructionCondition.AccGreaterThanY:
                        if (acc.Min > condition.Y)
                        {
                            // bottom of the range is above the condition so the whole thing would be in `next`
                            break;
                        }

                        if (acc.Max <= condition.Y)
                        {
                            // top of the range is below the condition so it'll never apply
                            input.Add(acc);
                            break;
                        }

                        input.Add(new Range(acc.Min, condition.Y));
                        break;

                    default:
                        throw new InvalidOperationException();
                }

                // add valid part of next
                switch (condition.Type)
                {
                    case InstructionCondition.AccLessThanY:
                        if (next.Min >= condition.Y)
                        {
                            // bottom of range is above condition so none of it is valid
                            break;
                        }

                        if (next.Max < condition.Y)
                        {
                            // top of the range is below the condition so the whole thing is valid
                            input.Add(next);
                            break;
                        }

                        input.Add(new Range(next.Min, condition.Y - 1));
                        break;

                    case InstructionCondition.AccGreaterThanY:
                        if (next.Max <= condition.Y)
                        {
                            // top of range is below condition so none of it is valid
                            break;
                        }

                        if (next.Min > condition.Y)
                        {
                            // bottom of the range is above the condition so the whole thing is valid
                            input.Add(next);
                            break;
                        }

                        input.Add(new Range(condition.Y + 1, next.Max));
                        break;

                    default:
                        throw new InvalidOperationException();
                }
            }

            output = [.. Range.Merge(input)];
        }

        return output.Sum(x => x.Size);
    }
}