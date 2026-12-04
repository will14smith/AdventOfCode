namespace AdventOfCode2026;

[Day]
public partial class Day04 : Day<Day04.Model, int, int>
{
    public record Model(IReadOnlyList<string> Barcodes);

    protected override Model Parse(string input) => new(input.Split("\n", StringSplitOptions.RemoveEmptyEntries));

    [Sample("rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???\n", 3 + 2 + 5 + 4 + 1 + 1)]
    protected override int Part1(Model input) => input.Barcodes.Sum(ShortestInstructions);

    [Sample("rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r\n", 3 + 2 + 5 + 4 + 1 + 1)]
    protected override int Part2(Model input) => ShortestInstructions(string.Join("", input.Barcodes));

    private static int ShortestInstructions(string barcode)
    {
        outer: for (var length = 1; length < barcode.Length; length++)
        {
            var assignment = new char[length];

            for (var i = 0; i < barcode.Length; i++)
            {
                var bucket = i % length;
                var assigned = assignment[bucket];
                var c = barcode[i];
                if (c is '?')
                {
                    continue;
                }

                if (assigned is '\0')
                {
                    assignment[bucket] = c;
                    continue;
                }

                if (assigned != c)
                {
                    continue outer;
                }
            }

            return length;
        }

        return barcode.Length;
    }

}