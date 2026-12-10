using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode2026;

[Day]
public partial class Day10 : Day<Day10.Model, long, long>
{
    public record Model(IReadOnlyList<Grid<Cell>> Regions);

    public enum Cell
    {
        Empty,
        Crystal,
        Robot,
        Shelter
    }

    protected override Model Parse(string input) => new([
        .. input.Split("\n\n").Select(region => GridParser.ParseChar(region,
            x => x switch
            {
                '.' => Cell.Empty,
                '#' => Cell.Crystal,
                '@' => Cell.Robot,
                'S' => Cell.Shelter,
            }))
    ]);

    [Sample("###################\n#@#...#@....#@....#\n#.#.#.#.###.#.#####\n#...#.#.#.#.#.#...#\n#.#####.#.#.#.#.#.#\n#....S#...#S#...#S#\n###################", 28)]
    [Sample(
        "###################\n#@#...#@....#@....#\n#.#.#.#.###.#.#####\n#...#.#.#.#.#.#...#\n#.#####.#.#.#.#.#.#\n#....S#...#S#...#S#\n###################\n\n#########################\n#@..#.#@....#@..#.#@....#\n#.###.#.#####.#.#.#####.#\n#.....#.#...#.#.#.#.#...#\n#####.#.#.###.###.#.#.###\n#....S#....S#....S#....S#\n#########################\n\n#########################\n#@..#...#@....#.#@......#\n#.#.#.#.#.#####.#.#.#####\n#.#...#.#.#.....#.#.....#\n#.#######.#.###.#.#####.#\n#...#...#.#...#.#.#...#.#\n#.#.#.###.###.#.#.###.#.#\n#.#....S#.....#S#...#..S#\n#########################\n",
        48384)]
    protected override long Part1(Model input)
    {
        var result = 1L;

        foreach (var region in input.Regions)
        {
            var robots = region.Keys().Where(x => region[x] is Cell.Robot).ToList();
            var shelters = region.Keys().Where(x => region[x] is Cell.Shelter).ToHashSet();

            result *= robots.Sum(robot => SolveRobot(region, shelters, robot));
        }

        return result;
    }

    private static long SolveRobot(Grid<Cell> region, HashSet<Position> shelters, Position robot)
    {
        var distance = new Dictionary<Position, int>();
        var search = new Queue<Position>();

        distance.Add(robot, 0);
        search.Enqueue(robot);

        while (search.Count > 0)
        {
            var position = search.Dequeue();
            var positionDistance = distance[position];
            if (shelters.Contains(position))
            {
                return positionDistance;
            }

            foreach (var neighbour in position.OrthogonalNeighbours())
            {
                if (!region.IsValid(neighbour) || region[neighbour] == Cell.Crystal || distance.ContainsKey(neighbour))
                {
                    continue;
                }

                distance[neighbour] = positionDistance + 1;
                search.Enqueue(neighbour);
            }
        }

        throw new Exception("no solution");
    }

    [Sample("###################\n#@#...#@....#@....#\n#.#.#.#.###.#.#####\n#...#.#.#.#.#.#...#\n#.#####.#.#.#.#.#.#\n#....S#...#S#...#S#\n###################", 21)]
    [Sample("#########################\n#@..#.#@....#@..#.#@....#\n#.###.#.#####.#.#.#####.#\n#.....#.#...#.#.#.#.#...#\n#####.#.#.###.###.#.#.###\n#....S#....S#....S#....S#\n#########################", 16)]
    [Sample(
        "#########################\n#@..#...#@....#.#@......#\n#.#.#.#.#.#####.#.#.#####\n#.#...#.#.#.....#.#.....#\n#.#######.#.###.#.#####.#\n#...#...#.#...#.#.#...#.#\n#.#.#.###.###.#.#.###.#.#\n#.#....S#.....#S#...#..S#\n#########################",
        34)]
    protected override long Part2(Model input) => input.Regions.Aggregate(1L, (x, region) => x * SolveRegion(region));

    private readonly static IReadOnlyList<Position> Instructions =
    [
        new(1, 0),
        new(0, 1),
        new(-1, 0),
        new(0, -1),
    ];


    private static long SolveRegion(Grid<Cell> region)
    {
        var robots = region.Keys().Where(x => region[x] is Cell.Robot).OrderBy(x => x.X).ThenBy(x => x.Y).ToList();
        var shelters = region.Keys().Where(x => region[x] is Cell.Shelter).ToHashSet();

        var cache = new Dictionary<Position, long>();

        var distance = new Dictionary<RegionState, long>();
        var search = new PriorityQueue<RegionState, long>();

        var initial = new RegionState(robots);
        var goal = new RegionState([.. shelters.OrderBy(x => x.X).ThenBy(x => x.Y)]);

        distance.Add(initial, 0);
        search.Enqueue(initial, H(initial));

        while (search.Count > 0)
        {
            var state = search.Dequeue();
            var stateDistance = distance[state];
            if (Equals(state, goal))
            {
                return stateDistance;
            }

            foreach (var instruction in Instructions)
            {
                var nextState = new RegionState([
                    .. state.Robots.Select(x =>
                    {
                        var newPosition = x + instruction;
                        return !region.IsValid(newPosition) || region[newPosition] is Cell.Crystal ? x : newPosition;
                    })
                ]);

                if (stateDistance + 1 >= distance.GetValueOrDefault(nextState, long.MaxValue))
                {
                    continue;
                }

                distance[nextState] = stateDistance + 1;
                search.Enqueue(nextState, stateDistance + 1 + H(nextState));
            }
        }

        throw new Exception("no solution");

        long H(RegionState state)
        {
            var score = 0L;

            foreach (var robot in state.Robots)
            {
                if (cache.TryGetValue(robot, out var current))
                {
                    score = Math.Max(score, current);
                }
                else
                {
                    score = Math.Max(score, cache[robot] = SolveRobot(region, shelters, robot));
                }
            }

            return score;
        }
    }

    private readonly struct RegionState(IReadOnlyList<Position> robots) : IEquatable<RegionState>
    {
        public IReadOnlyList<Position> Robots { get; } = robots;

        public override bool Equals([NotNullWhen(true)] object? obj) => obj is RegionState state && Equals(state);
        public bool Equals(RegionState other) => Robots.SequenceEqual(other.Robots);

        public static bool operator ==(RegionState left, RegionState right) => left.Equals(right);
        public static bool operator !=(RegionState left, RegionState right) => !left.Equals(right);

        public override int GetHashCode()
        {
            var hashCode = new HashCode();

            foreach (var robot in Robots)
            {
                hashCode.Add(robot);
            }

            return hashCode.ToHashCode();
        }
    }
}