namespace AdventOfCode2026;

[Day]
public partial class Day03 : Day<Day03.Model, int, int>
{
    public record Model(Grid<bool> Forest);

    protected override Model Parse(string input) => new(GridParser.ParseBool(input, '#'));

    [Sample("#...#\n.....\n.....\n.....\n#...#\n", 1)]
    [Sample(".#..#\n.....\n.....\n.#..#\n.....\n", 1)]
    [Sample(".....\n.....\n.##..\n.##..\n.....\n", 1)]
    [Sample("#.###\n.##.#\n##.##\n.#.#.\n.##.#\n", 1)]
    [Sample("#..#\n.##.\n.##.\n#..#\n", 2)]
    [Sample("#...#\n.....\n..#.#\n.....\n#.#.#\n", 2)]
    [Sample("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#\n", 2)]
    [Sample(".##..\n.##.#\n.....\n#.##.\n..##.\n", 2)]
    [Sample("#.#.#\n.....\n#.#.#\n.....\n#.#.#\n", 5)]
    [Sample("#####\n#####\n#####\n#####\n#####\n", 30)]
    protected override int Part1(Model input)
    {
        var count = 0;

        foreach (var topLeft in input.Forest.Keys())
        {
            if (!input.Forest[topLeft])
            {
                continue;
            }

            var maxSize = Math.Min(input.Forest.Width - topLeft.X, input.Forest.Height - topLeft.Y) - 1;

            for (var d = 1; d <= maxSize; d++)
            {
                var topRight = new Position(topLeft.X + d, topLeft.Y);
                if (!input.Forest[topRight])
                {
                    continue;
                }

                var bottomLeft = new Position(topLeft.X, topLeft.Y + d);
                if (!input.Forest[bottomLeft])
                {
                    continue;
                }

                var bottomRight = new Position(topLeft.X + d, topLeft.Y + d);
                if (input.Forest[bottomRight])
                {
                    count++;
                }
            }
        }

        return count;
    }

    // [Sample("#...#\n.....\n.....\n.....\n#...#\n", 1)]
    [Sample(".#...\n....#\n.....\n#....\n...#.\n", 1)]
    [Sample("..#..\n.....\n#...#\n.....\n..#..\n", 1)]
    [Sample("....#..\n.......\n#......\n.......\n......#\n.......\n..#....\n", 1)]
    [Sample("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#\n", 6)]
    [Sample("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..\n", 6)]
    [Sample("#.###\n.##.#\n##.##\n.#.#.\n.##.#\n", 5)]
    [Sample("#######\n#######\n#######\n#######\n#######\n#######\n#######\n", 196)]
    protected override int Part2(Model input)
    {
        var count = 0;
        
        foreach (var point1 in input.Forest.Keys())
        {
            if (!input.Forest[point1])
            {
                continue;
            }

            // try all points to right/down of point1
            for (var x2 = point1.X + 1; x2 < input.Forest.Width; x2++)
            for (var y2 = point1.Y; y2 < input.Forest.Height; y2++)
            {
                var point2 = new Position(x2, y2);
                if (!input.Forest[point2])
                {
                    continue;
                }

                // counterclockwise rotate the vector between p1 & p2 by 90 deg
                var vector = (DX: point1.Y - point2.Y, DY: point2.X - point1.X);

                var point3 = new Position(point1.X + vector.DX, point1.Y + vector.DY);
                if (!input.Forest.IsValid(point3) || !input.Forest[point3])
                {
                    continue;
                }

                var point4 = new Position(point2.X + vector.DX, point2.Y + vector.DY);
                if (!input.Forest.IsValid(point4) || !input.Forest[point4])
                {
                    continue;
                }

                count++;
            }
        }

        return count;
    }
}