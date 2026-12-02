namespace AdventOfCode2026;

[Day]
public partial class Day02 : Day<Day02.Model, int, int>
{
    public record Model(string Program);

    protected override Model Parse(string input) => new(input.Trim());

    [Sample("roygbv", 11)]
    [Sample("vbgyor", 30)]
    [Sample("vvvvvv", 35)]
    protected override int Part1(Model input) => input.Program.Aggregate(0, (current, instruction) => current + ColourDelta(current, instruction));
    
    [Sample("rybryb", 32)]
    [Sample("vrvbvg", 33)]
    [Sample("groovyyoyo", 55)]
    [Sample("roygbvroygbvroygbv", 103)]
    protected override int Part2(Model input)
    {
        var availableInstructions = input.Program.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

        var index = 0;
        while (availableInstructions.Count > 0)
        {
            var (bestInstruction, instructionCount) = availableInstructions.MaxBy(x => ColourDelta(index, x.Key));
            
            index += ColourDelta(index, bestInstruction);

            var remainingInstruction = instructionCount - 1;
            if (remainingInstruction > 0)
            {
                availableInstructions[bestInstruction] = remainingInstruction;
            }
            else
            {
                availableInstructions.Remove(bestInstruction);
            }
        }
        
        return index;
    }
    
    private static int ColourOffset(char c) => c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new NotSupportedException($"colour '{c}' not supported")
    };

    private static int ColourDelta(int index, char c)
    {
        var instructionOffset = ColourOffset(c);
        var indexDelta = instructionOffset - index % 6;
        if (indexDelta <= 0)
        {
            indexDelta += 6;
        }

        return indexDelta;
    }
}