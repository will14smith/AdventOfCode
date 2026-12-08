using System.Text;

namespace AdventOfCode2026;

[Day]
public partial class Day08 : Day<Day08.Model, string, string>
{
    public record Model(string Seed, long Start, long Length);

    protected override Model Parse(string input)
    {
        var lines = input.Split('\n');

        var seed = lines[0]["Seed: ".Length..];
        var start = long.Parse(lines[1]["Password start: ".Length..]);
        var length = long.Parse(lines[2]["Password length: ".Length..]);

        return new Model(seed, start, length);
    }

    [Sample("Seed: abcde\nPassword start: 60\nPassword length: 8\n", "dceacbed")]
    protected override string Part1(Model input) => Solve(input, 0);

    [Sample("Seed: abcde\nPassword start: 60\nPassword length: 8\n", "edebcaac")]
    protected override string Part2(Model input) => Solve(input, 100_000_000_000_000);
    
    private static string Solve(Model input, long offset)
    {
        var buffer = new StringBuilder();
        
        for (var i = 0; i < input.Length; i++)
        {
            var x = GetSeedIndex(offset + input.Start + i - 1, input.Seed.Length);
            buffer.Append(input.Seed[(int)x]);
        }

        return buffer.ToString();
    }

    private static long Triangle(long n) => n * (n + 1) / 2;
    private static long ClosestRootBefore(long n) => (long)Math.Floor((1 + Math.Sqrt(1 + 8 * n)) / 2);
    
    private static long GetSeedIndex(long i, int seedLength)
    {
        // seed is 5 long

        // letter 5 = letter 0 - letter (seed + T(0)) = letter 0*2

        // letter 6 = letter 2 - letter (seed + T(1)) = letter 1*2
        // letter 7 = letter 1

        // letter 8  = letter 4 - letter (seed + T(2)) = letter 2*2
        // letter 9  = letter 3
        // letter 10 = letter 2

        // letter 11 = letter 6 - letter (seed + T(3)) = letter 3*2
        // letter 12 = letter 5
        // letter 13 = letter 4
        // letter 14 = letter 3

        // letter 15 = letter 8 - letter (seed + T(4)) = letter 4*2
        // letter 16 = letter 7
        // letter 17 = letter 6
        // letter 18 = letter 5
        // letter 19 = letter 4

        // letter (seed + T(n)) = letter n*2
        // T(n) = n * (n - 1) / 2

        // i = n * (n - 1) / 2
        // 2i = n * (n - 1)

        // n^2 - n - 2i = 0
        // n = (1 + sqrt(1 + 4 * 2*i)) / 2
        
        while (i >= seedLength)
        {
            // step 1: find start of reverse sequence
            var n = ClosestRootBefore(i - seedLength) - 1;
            var j = Triangle(n) + seedLength;

            // step 2: reduce to lower index, then repeat
            i = n * 2 - (i - j);
        }

        return i;
    }
}