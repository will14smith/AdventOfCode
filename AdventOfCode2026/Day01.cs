namespace AdventOfCode2026;

[Day]
public partial class Day01 : Day<Day01.Model, long, long>
{
    public record Model(IReadOnlyList<long> Ids);

    protected override Model Parse(string input) => new([.. input.Split('\n').Where(x => !string.IsNullOrEmpty(x)).Select(long.Parse)]);

    [Sample("57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76\n", 186276)]
    protected override long Part1(Model input)
    {
        var idCounts = CountIds(input);
        return MultiplyFirstN(idCounts.OrderByDescending(x => x.Value).Select(x => x.Key));
    }
    
    [Sample("57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76\n", 193050)]
    protected override long Part2(Model input)
    {
        var idCounts = CountIds(input);
        return MultiplyFirstN(idCounts.OrderBy(x => x.Value).Select(x => x.Key));
    }
    
    private static Dictionary<long, int> CountIds(Model input) => input.Ids.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
    private static long MultiplyFirstN(IEnumerable<long> input, int n = 3) => input.Take(n).Aggregate(1L, (a, b) => a * b);
}