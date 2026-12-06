namespace AdventOfCode2026;

[Day]
public partial class Day06 : LineDay<Day06.Instruction, int, string>
{
    public record Instruction(int Source, IReadOnlyList<int> Destinations);

    protected override Instruction ParseLine(string input)
    {
        var parts = input.Split('-');

        var source = int.Parse(parts[0]);
        var destinations = parts[1].Split(',').Select(int.Parse).ToArray();

        return new Instruction(source, destinations);
    }

    [Sample("7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3\n", 6)]
    protected override int Part1(IEnumerable<Instruction> input)
    {
        var allNeighbors = InstructionsToNeighbours(input);
        var grid = BuildGrid(allNeighbors);

        return grid[grid.GetLength(0) / 2, grid.GetLength(1) / 2];
    }

    protected override string Part2(IEnumerable<Instruction> input)
    {
        var allNeighbors = InstructionsToNeighbours(input);
        var grid = BuildGrid(allNeighbors);

        // align grid to coordinates
        var id1 = Position.Identity;
        var id3 = Position.Identity;
        var id2026 = Position.Identity;

        for (var y = 0; y < grid.GetUpperBound(1); y++)
        for (var x = 0; x < grid.GetUpperBound(0); x++)
        {
            switch (grid[x, y])
            {
                case 1: id1 = new Position(x, y); break;

                case 3: id3 = new Position(x, y); break;

                case 2026: id2026 = new Position(x, y); break;
            }
        }

        // The light with ID 1 goes at coordinates 47,30.
        // The light with ID 3 goes at coordinates 56,35.
        
        // figure out the grid alignment relative to those 2 points
        var deltaCheckX = id3.X - id1.X;
        var deltaCheckY = id3.Y - id1.Y;

        var deltaResultX = id2026.X - id1.X;
        var deltaResultY = id2026.Y - id1.Y;

        var (resultX, resultY) = (deltaCheckX, deltaCheckY) switch
        {
            (9, 5) => (deltaResultX, deltaResultY),
            (9, -5) => (deltaResultX, -deltaResultY),
            (-9, 5) => (-deltaResultX, deltaResultY),
            (-9, -5) => (-deltaResultX, -deltaResultY),
            
            (5, 9) => (-deltaResultY, -deltaResultX),
            (5, -9) => (-deltaResultY, deltaResultX),
            (-5, 9) => (deltaResultY, -deltaResultX),
            (-5, -9) => (deltaResultY, deltaResultX),
        };

        return $"{47 + resultX},{30 + resultY}";
    }

    private static IReadOnlyDictionary<int, List<int>> InstructionsToNeighbours(IEnumerable<Instruction> input)
    {
        var allNeighbors = new Dictionary<int, List<int>>();

        foreach (var (source, destinations) in input)
        {
            if (!allNeighbors.TryGetValue(source, out var sourceNeighbours))
            {
                allNeighbors[source] = sourceNeighbours = [];
            }

            foreach (var destination in destinations)
            {
                if (!allNeighbors.TryGetValue(destination, out var destinationNeighbours))
                {
                    allNeighbors[destination] = destinationNeighbours = [];
                }

                sourceNeighbours.Add(destination);
                destinationNeighbours.Add(source);
            }
        }

        return allNeighbors;
    }

    private static int[,] BuildGrid(IReadOnlyDictionary<int, List<int>> allNeighbors)
    {
        var size = (int)Math.Sqrt(allNeighbors.Count);
        var grid = new int[size, size];

        // pick a random first corner to start building
        var firstCorner = allNeighbors.First(x => x.Value.Count == 2);

        grid[0, 0] = firstCorner.Key;
        grid[1, 0] = firstCorner.Value[0];
        grid[0, 1] = firstCorner.Value[1];

        // build the top edge
        for (var x = 1; x < size - 1; x++)
        {
            var previous = grid[x - 1, 0];

            var current = grid[x, 0];
            var currentNeighbours = allNeighbors[current];

            // find the neighbour on the edge/corner
            var next = currentNeighbours.Single(n => n != previous && allNeighbors[n].Count is 2 or 3);
            grid[x + 1, 0] = next;
        }

        // build the left edge
        for (var y = 1; y < size - 1; y++)
        {
            var previous = grid[0, y - 1];

            var current = grid[0, y];
            var currentNeighbours = allNeighbors[current];

            // find the neighbour on the edge/corner
            var next = currentNeighbours.Single(n => n != previous && allNeighbors[n].Count is 2 or 3);
            grid[0, y + 1] = next;
        }

        // populate the initial right side
        grid[size - 1, 1] = allNeighbors[grid[size - 1, 0]].Single(n => n != grid[size - 2, 0]);

        // build the right edge
        for (var y = 1; y < size - 1; y++)
        {
            var previous = grid[size - 1, y - 1];

            var current = grid[size - 1, y];
            var currentNeighbours = allNeighbors[current];

            // find the neighbour on the edge/corner
            var next = currentNeighbours.Single(n => n != previous && allNeighbors[n].Count is 2 or 3);
            grid[size - 1, y + 1] = next;
        }

        // fill in the rest of the rows
        for (var y = 1; y < size; y++)
        for (var x = 1; x < size - 1; x++)
        {
            var upLeft = grid[x - 1, y - 1];
            var up = grid[x, y - 1];
            var left = grid[x - 1, y];

            // pick the only allowed cell?
            var current = allNeighbors[up].Intersect(allNeighbors[left]).Single(n => n != upLeft);
            grid[x, y] = current;
        }

        return grid;
    }
}