namespace AdventOfCode2026;

[Day]
public partial class Day07 : LineDay<Day07.Instruction, string, string>
{
    public record At(string Label, Position Position);

    public record From(string Label, Position Offset, string Base);

    public record Between(string Label, string A, string B);

    public union Instruction(At, From, Between);

    protected override Instruction ParseLine(string input)
    {
        var labelEndIndex = input.IndexOf(' ');
        var label = input[..labelEndIndex];

        input = input[(labelEndIndex + 4)..];

        switch (input[0])
        {
            case 'a':
            {
                input = input[2..];
                var parts = input.Split(',');
                return new At(label, new Position(int.Parse(parts[0]), int.Parse(parts[1])));
            }

            case 'b':
            {
                input = input[8..];
                var parts = input.Split(" and ");

                return new Between(label, parts[0], parts[1]);
            }

            default:
            {
                var parts1 = input.Split(" from ");
                var parts2 = parts1[0].Split(',');

                return new From(label, new Position(int.Parse(parts2[0]), int.Parse(parts2[1])), parts1[1]);
            }
        }
    }

    [Sample("A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B\n", "10185,13797")]
    protected override string Part1(IEnumerable<Instruction> instructions)
    {
        return Solve(instructions, "SHOVEL");
    }

    protected override string Part2(IEnumerable<Instruction> instructions)
    {
        return Solve(instructions, "X");
    }

    private static string Solve(IEnumerable<Instruction> instructions, string destination)
    {
        var solver = new GaussianElimination();

        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case At at:
                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{at.Label}_x"] = 1,
                        [GaussianElimination.ConstantKey] = at.Position.X,
                    });

                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{at.Label}_y"] = 1,
                        [GaussianElimination.ConstantKey] = at.Position.Y,
                    });
                    break;

                case Between between:
                    // l = (a + b) / 2 
                    // 2l - a - b = 0 
                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{between.Label}_x"] = 2,
                        [$"{between.A}_x"] = -1,
                        [$"{between.B}_x"] = -1,
                        [GaussianElimination.ConstantKey] = 0,
                    });

                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{between.Label}_y"] = 2,
                        [$"{between.A}_y"] = -1,
                        [$"{between.B}_y"] = -1,
                        [GaussianElimination.ConstantKey] = 0,
                    });
                    break;

                case From from:
                    // l = b + offset
                    // l - b = offset
                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{from.Label}_x"] = 1,
                        [$"{from.Base}_x"] = -1,
                        [GaussianElimination.ConstantKey] = from.Offset.X,
                    });

                    solver.AddRow(new Dictionary<string, decimal>
                    {
                        [$"{from.Label}_y"] = 1,
                        [$"{from.Base}_y"] = -1,
                        [GaussianElimination.ConstantKey] = from.Offset.Y,
                    });
                    break;
            }
        }

        var solution = solver.Solve();

        var x = (int)solution.GetValueOrDefault($"{destination}_x");
        var y = (int)solution.GetValueOrDefault($"{destination}_y");

        return $"{x},{y}";
    }

    private class GaussianElimination
    {
        public const string ConstantKey = "constant";

        private readonly List<IReadOnlyDictionary<string, decimal>> _rows = [];
        public void AddRow(IReadOnlyDictionary<string, decimal> row) => _rows.Add(row);

        public IReadOnlyDictionary<string, decimal> Solve()
        {
            var keys = _rows.SelectMany(x => x.Keys).Distinct().ToList();

            // move constant column to the end
            if (!keys.Remove(ConstantKey)) throw new Exception();
            keys.Add(ConstantKey);

            var a = BuildMatrixFromRows(keys);

            var m = a.Length;
            var n = keys.Count;

            var pivotRow = 0;
            for (var col = 0; col < n - 1; col++)
            {
                if (pivotRow >= m)
                {
                    break;
                }

                // 1. Find the first nonzero entry in 'col' at or below 'pivot_row'
                var swapRow = -1;
                for (var i = pivotRow; i < m; i++)
                {
                    if (a[i][col] == 0)
                    {
                        continue;
                    }

                    swapRow = i;
                    break;
                }

                // If the entire column below is zero, move to the next column
                if (swapRow == -1)
                {
                    continue;
                }

                // 2. Swap the current pivot_row with swap_row
                if (swapRow != pivotRow)
                {
                    (a[pivotRow], a[swapRow]) = (a[swapRow], a[pivotRow]);
                }

                // 3. Normalise pivot row so the pivot becomes 1
                var pivot = a[pivotRow][col];
                if (pivot != 1)
                {
                    for (var j = col; j < n; j++)
                    {
                        a[pivotRow][j] /= pivot;
                    }
                }

                // 4. Eliminate entries above and below the pivot
                for (var i = 0; i < m; i++)
                {
                    if (i == pivotRow)
                    {
                        continue;
                    }

                    var factor = a[i][col];
                    if (factor == 0)
                    {
                        continue;
                    }

                    for (var j = col; j < n; j++)
                    {
                        a[i][j] -= factor * a[pivotRow][j];
                    }
                }

                // Advance to the next row only after a valid pivot is processed
                pivotRow++;
            }

            return BuildResultFromMatrix(keys, a);
        }

        private decimal[][] BuildMatrixFromRows(List<string> keys)
        {
            var a = new decimal[_rows.Count][];

            for (var i = 0; i < _rows.Count; i++)
            {
                var row = _rows[i];
                var rowA = a[i] = new decimal[keys.Count];

                for (var j = 0; j < keys.Count; j++)
                {
                    rowA[j] = row.GetValueOrDefault(keys[j]);
                }
            }

            return a;
        }
        
        private static IReadOnlyDictionary<string, decimal> BuildResultFromMatrix(List<string> keys, decimal[][] a)
        {
            var result = new Dictionary<string, decimal>();

            var n = a[0].Length;
            
            row: foreach (var row in a)
            {
                // valid row iff only single value is 1 and rest are 0
                var index = -1;

                for (var j = 0; j < n - 1; j++)
                {
                    if (row[j] == 0)
                    {
                        continue;
                    }

                    if (index != -1 || row[j] != 1)
                    {
                        continue row;
                    }

                    index = j;
                }

                result[keys[index]] = row[n - 1];
            }

            return result;
        }
    }
}