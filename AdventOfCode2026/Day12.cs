using System.Collections;

namespace AdventOfCode2026;

[Day]
public partial class Day12 : Day<Day12.Model, long, long>
{
    public const string Sample =
        "Room \"T\":\n\n92tt9\n2929t\nTTt2T\nttt29\n99t9t\n\n##.##\n##..#\n..#..\n#...#\n##.##\n\n\nRoom \"t\":\n\nt9tt9\n9t2tt\nt9t9t\ntt22t\n9tt29\n\n##.##\n##..#\n..#..\n#..##\n##.##\n\n\nRoom \"9\":\n\n92229\nttt9t\nt2ttt\nt9t29\n9tt9t\n\n##.##\n###.#\n..#..\n#.###\n##.##\n\n\nRoom \"2\":\n\n92299\n222t2\n222t2\n9t222\n29229\n\n##.##\n#..##\n..#..\n##..#\n##.##";

    public record Model(IReadOnlyDictionary<char, Room> Rooms);

    public record Room(char Name, Grid<char> Recursive, Grid<bool> Mundane);

    protected override Model Parse(string input) => new(input.Split("\n\n\n").Select(ParseRoom).ToDictionary(x => x.Name));
    private static Room ParseRoom(string input)
    {
        var parts = input.Split("\n\n");
        if (parts.Length != 3 || !parts[0].StartsWith("Room \""))
        {
            throw new InvalidOperationException();
        }

        var name = parts[0]["Room \"".Length];

        var recursive = GridParser.ParseChar(parts[1], x => x);
        var mundane = GridParser.ParseBool(parts[2].Trim(), '.');

        return new Room(name, recursive, mundane);
    }

    private enum Side
    {
        Top,
        Bottom,
        Left,
        Right,
    }

    [Sample(Sample, 19472200)]
    protected override long Part1(Model input)
    {
        var mundanePaths = input.Rooms.ToDictionary(x => x.Key, x => CalculateMundanePaths(x.Value));
        var recursivePaths = new Dictionary<(char Room, int Depth), IReadOnlyDictionary<Side, IReadOnlyDictionary<Side, long>>>();

        return Depth('T', 9)[Side.Left][Side.Right] - 1;

        IReadOnlyDictionary<Side, IReadOnlyDictionary<Side, long>> Depth(char name, int depth)
        {
            if (depth == 0)
            {
                return mundanePaths[name];
            }

            if (recursivePaths.TryGetValue((name, depth), out var existing))
            {
                return existing;
            }

            var map = input.Rooms[name].Recursive;

            // BIG assumption (based on sample & input) that only the middle door matters on the recursive maps too
            var entrances = new Dictionary<Side, Position>
            {
                [Side.Top] = new((map.Width - 1) / 2, 0),
                [Side.Bottom] = new((map.Width - 1) / 2, map.Height - 1),
                [Side.Left] = new(0, (map.Height - 1) / 2),
                [Side.Right] = new(map.Width - 1, (map.Height - 1) / 2),
            };
            
            var paths = new Dictionary<Side, IReadOnlyDictionary<Side, long>>();
            
            foreach (var (entrance, position) in entrances)
            {
                paths[entrance] = CalculateRecursivePathsFrom(map, entrances, (position, entrance), (name, side) => Depth(name, depth - 1).TryGetValue(side, out var x) ? x : new Dictionary<Side, long>());
            }

            return recursivePaths[(name, depth)] = paths;
        }
    }
    
    private IReadOnlyDictionary<Side, long> CalculateRecursivePathsFrom(Grid<char> map, Dictionary<Side, Position> entrances, (Position, Side) start, Func<char, Side, IReadOnlyDictionary<Side, long>> getNeighbours)
    {
        var paths = new Dictionary<(Position, Side), long>();
        var queue = new Queue<(Position, Side)>();

        paths.Add(start, 0);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var position = queue.Dequeue();
            var positionName = map[position.Item1];

            var distance = paths[position];

            foreach (var neighbour in getNeighbours(positionName, position.Item2))
            {
                var neighbourPosition = position.Item1
                    + neighbour.Key switch
                    {
                        Side.Top => new Position(0, -1),
                        Side.Bottom => new Position(0, 1),
                        Side.Left => new Position(-1, 0),
                        Side.Right => new Position(1, 0),
                        _ => throw new ArgumentOutOfRangeException()
                    };

                if (!map.IsValid(neighbourPosition))
                {
                    continue;
                }
                
                var neighbourSide = neighbour.Key switch
                {
                    Side.Top => Side.Bottom,
                    Side.Bottom => Side.Top,
                    Side.Left => Side.Right,
                    Side.Right => Side.Left,
                    _ => throw new ArgumentOutOfRangeException()
                };
                
                if (paths.TryAdd((neighbourPosition, neighbourSide), distance + neighbour.Value))
                {
                    queue.Enqueue((neighbourPosition, neighbourSide));
                }
            }
        }

        var sidePaths = new Dictionary<Side, long>();

        foreach (var (side, position) in entrances)
        {
            var pathToPosition = paths.Where(x => x.Key.Item1 == position).ToList();

            long? distance = null;
            foreach (var x in pathToPosition)
            {
                var neighbours = getNeighbours(map[position], x.Key.Item2);
                if (neighbours.TryGetValue(side, out var neighbourDistance))
                {
                    distance = x.Value + neighbourDistance;
                }
            }

            if (distance.HasValue)
            {
                sidePaths[side] = distance.Value;
            }
        }

        return sidePaths;
    }

    private IReadOnlyDictionary<Side, IReadOnlyDictionary<Side, long>> CalculateMundanePaths(Room room)
    {
        var map = room.Mundane;
        var entrances = ExtractEntrances(map);

        var paths = new Dictionary<Side, IReadOnlyDictionary<Side, long>>();

        foreach (var (entrance, position) in entrances)
        {
            paths[entrance] = CalculateMundanePathsFrom(map, entrances, position);
        }

        return paths;
    }

    private IReadOnlyDictionary<Side, long> CalculateMundanePathsFrom(Grid<bool> map, IReadOnlyDictionary<Side, Position> entrances, Position start)
    {
        var paths = new Dictionary<Position, long>();
        var queue = new Queue<Position>();

        paths.Add(start, 1);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var position = queue.Dequeue();
            var distance = paths[position];

            foreach (var neighbour in position.OrthogonalNeighbours())
            {
                if (!map.IsValid(neighbour) || !map[neighbour])
                {
                    continue;
                }

                if (paths.TryAdd(neighbour, distance + 1))
                {
                    queue.Enqueue(neighbour);
                }
            }
        }

        var sidePaths = new Dictionary<Side, long>();

        foreach (var (side, position) in entrances)
        {
            if (paths.TryGetValue(position, out var distance) && distance > 1)
            {
                sidePaths[side] = distance;
            }
        }

        return sidePaths;
    }

    private static IReadOnlyDictionary<Side, Position> ExtractEntrances(Grid<bool> map)
    {
        var entrances = new Dictionary<Side, Position>();

        for (var x = 0; x < map.Width; x++)
        {
            if (!map[x, 0]) continue;
            entrances[Side.Top] = new Position(x, 0);
            break;
        }

        for (var x = 0; x < map.Width; x++)
        {
            if (!map[x, map.Height - 1]) continue;
            entrances[Side.Bottom] = new Position(x, map.Height - 1);
            break;
        }

        for (var y = 0; y < map.Height; y++)
        {
            if (!map[0, y]) continue;
            entrances[Side.Left] = new Position(0, y);
            break;
        }

        for (var y = 0; y < map.Height; y++)
        {
            if (!map[map.Width - 1, y]) continue;
            entrances[Side.Right] = new Position(map.Width - 1, y);
            break;
        }

        return entrances;
    }

    protected override long Part2(Model input) => 0;
}