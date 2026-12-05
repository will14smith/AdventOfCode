namespace AdventOfCode2026;

[Day]
public partial class Day05 : Day<Day05.Model, long, long>
{
    public record Model(IReadOnlyList<Button> Buttons);

    public record Append(int Digit);

    public record Multiply(int Value);

    public record Divide(int Value);

    public record Replace(int SourceDigit, int TargetDigit);

    public record Octal;

    public record Backspace;

    public union Button(Append, Multiply, Divide, Replace, Octal, Backspace);

    protected override Model Parse(string input) => new(input.Trim().Split(' ').Select(ParseButton).ToArray());
    private static Button ParseButton(string input)
    {
        if (input.Length < 3 || input[0] != '[' || input[^1] != ']')
        {
            throw new ArgumentException("Input must start with '[' or ']'.");
        }

        input = input[1..^1];

        if (input == "oct")
        {
            return new Octal();
        }

        if (input == "bksp")
        {
            return new Backspace();
        }

        if (input[0] == '*')
        {
            return new Multiply(int.Parse(input[1..]));
        }

        if (input[0] == '/')
        {
            return new Divide(int.Parse(input[1..]));
        }

        var arrowIndex = input.IndexOf("->", StringComparison.Ordinal);
        if (arrowIndex <= 0)
        {
            return new Append(int.Parse(input));
        }

        var left = input[..arrowIndex];
        var right = input[(arrowIndex + 2)..];

        return new Replace(int.Parse(left), int.Parse(right));
    }

    [Sample("[9] [*9] [/2] [1->9] [oct] [bksp]\n", 4268)]
    protected override long Part1(Model input)
    {
        return Step(3).Distinct().Sum();

        IEnumerable<long> Step(int n)
        {
            if (n == 0)
            {
                yield return 0;
                yield break;
            }

            foreach (var inner in Step(n - 1))
            {
                yield return inner;
            }

            foreach (var button in input.Buttons)
            {
                foreach (var inner in Step(n - 1))
                {
                    yield return Apply(inner, button);
                }
            }
        }
    }

    [Sample("[9] [*9] [/2] [1->9] [oct] [bksp]\n", 35332647)]
    protected override long Part2(Model input)
    {
        var found = new HashSet<long>();
        var search = new Queue<long>();

        found.Add(0);
        search.Enqueue(0);

        while (search.Count > 0)
        {
            var value = search.Dequeue();
            foreach (var button in input.Buttons)
            {
                var nextValue = Apply(value, button);
                if (nextValue > 9999)
                {
                    continue;
                }

                if (found.Add(nextValue))
                {
                    search.Enqueue(nextValue);
                }
            }
        }

        return found.Sum();
    }

    private static long Apply(long value, Button button) => button switch
    {
        Append append => value * 10 + append.Digit,
        Multiply multiply => value * multiply.Value,
        Divide divide => value / divide.Value,
        Replace replace => long.Parse(value.ToString().Replace((char)('0' + replace.SourceDigit), (char)('0' + replace.TargetDigit))),
        Octal => long.Parse(Convert.ToString(value, 8)),
        Backspace => value / 10,
        _ => throw new ArgumentOutOfRangeException(nameof(button))
    };
}