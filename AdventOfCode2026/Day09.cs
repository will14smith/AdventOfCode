namespace AdventOfCode2026;

[Day]
public partial class Day09 : Day<Day09.Model, long, long>
{
    public record Model(Grid<Cell> Circuit);

    public enum Cell
    {
        Obstruction,
        Damaged,
        Vertical,
        Horizontal,
        BottomRight,
        BottomLeft,
        AboveRight,
        AboveLeft,
    }

    protected override Model Parse(string input) => new(GridParser.ParseChar(input,
        x => x switch
        {
            '#' => Cell.Obstruction,
            '.' => Cell.Damaged,
            '|' => Cell.Vertical,
            '-' => Cell.Horizontal,
            'F' => Cell.BottomRight,
            '7' => Cell.BottomLeft,
            'L' => Cell.AboveRight,
            'J' => Cell.AboveLeft,
        }));

    [Sample("F-7\n|#|\nL-J\n", 50104)]
    [Sample("...#..\n......\nF...F.\nL..7..\n......\n...#..\n", 290521)]
    [Sample("..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........\n", 1853455)]
    protected override long Part1(Model input)
    {
        var circuit = input.Circuit;

        SolvePart1(circuit, circuit.Keys());

        return Score(circuit);
    }

    [Sample("...#..\n......\nF...F.\nL..7..\n......\n...#..\n", 662985)]
    [Sample("..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........\n", 2663193)]
    protected override long Part2(Model input)
    {
        var circuit = input.Circuit;
        SolvePart1(circuit, circuit.Keys());

        var solvedCircuit = SolvePart2(circuit);
        if (solvedCircuit is null)
        {
            throw new InvalidOperationException("invalid");
        }

        return Score(solvedCircuit);
    }

    private static void SolvePart1(Grid<Cell> circuit, IEnumerable<Position> seedPositions)
    {
        var search = new Queue<Position>(seedPositions);
        while (search.Count > 0)
        {
            var position = search.Dequeue();
            if (circuit[position] != Cell.Damaged)
            {
                continue;
            }

            var options = CalculateAvailableOptions(circuit, position);
            if (options.Count != 1)
            {
                continue;
            }

            circuit[position] = options[0];
            foreach (var neighbour in position.OrthogonalNeighbours())
            {
                if (circuit.IsValid(neighbour) && circuit[neighbour] == Cell.Damaged)
                {
                    search.Enqueue(neighbour);
                }
            }
        }
    }

    private enum DirectionState
    {
        NotAllowed,
        Allowed,
        Forced
    }

    private static (DirectionState Up, DirectionState Down, DirectionState Left, DirectionState Right) CalculateCellNeighbours(Grid<Cell> circuit, Position position)
    {
        var up = position.Y > 0
            ? circuit[position.X, position.Y - 1] switch { Cell.Damaged => DirectionState.Allowed, Cell.Vertical or Cell.BottomRight or Cell.BottomLeft => DirectionState.Forced, _ => DirectionState.NotAllowed }
            : DirectionState.NotAllowed;
        var down = position.Y + 1 < circuit.Height
            ? circuit[position.X, position.Y + 1] switch { Cell.Damaged => DirectionState.Allowed, Cell.Vertical or Cell.AboveRight or Cell.AboveLeft => DirectionState.Forced, _ => DirectionState.NotAllowed }
            : DirectionState.NotAllowed;
        var left = position.X > 0
            ? circuit[position.X - 1, position.Y] switch { Cell.Damaged => DirectionState.Allowed, Cell.Horizontal or Cell.BottomRight or Cell.AboveRight => DirectionState.Forced, _ => DirectionState.NotAllowed }
            : DirectionState.NotAllowed;
        var right = position.X + 1 < circuit.Width
            ? circuit[position.X + 1, position.Y] switch { Cell.Damaged => DirectionState.Allowed, Cell.Horizontal or Cell.BottomLeft or Cell.AboveLeft => DirectionState.Forced, _ => DirectionState.NotAllowed }
            : DirectionState.NotAllowed;

        return (up, down, left, right);
    }

    private static List<Cell> CalculateAvailableOptions(Grid<Cell> circuit, Position position)
    {
        var (up, down, left, right) = CalculateCellNeighbours(circuit, position);

        var vertical = (up, down, left, right) is (DirectionState.Allowed or DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced, not DirectionState.Forced);
        var horizontal = (up, down, left, right) is (not DirectionState.Forced, not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced);
        var bottomRight = (up, down, left, right) is (not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced);
        var bottomLeft = (up, down, left, right) is (not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced);
        var aboveRight = (up, down, left, right) is (DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced, not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced);
        var aboveLeft = (up, down, left, right) is (DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced, DirectionState.Allowed or DirectionState.Forced, not DirectionState.Forced);

        var cellOptions = new List<Cell>();

        if (vertical) cellOptions.Add(Cell.Vertical);
        if (horizontal) cellOptions.Add(Cell.Horizontal);
        if (bottomRight) cellOptions.Add(Cell.BottomRight);
        if (bottomLeft) cellOptions.Add(Cell.BottomLeft);
        if (aboveRight) cellOptions.Add(Cell.AboveRight);
        if (aboveLeft) cellOptions.Add(Cell.AboveLeft);

        return cellOptions;
    }

    private static Grid<Cell>? SolvePart2(Grid<Cell> circuit)
    {
        var didUpdate = false;
        var count = circuit.Keys().Count(x => circuit[x] is not Cell.Obstruction);


        var options = new Dictionary<Position, List<Cell>>();
        foreach (var position in circuit.Keys())
        {
            if (circuit[position] is not Cell.Damaged)
            {
                continue;
            }

            var positionOptions = CalculateAvailableOptions(circuit, position);

            // remove any options that force an invalid setup
            positionOptions =
            [
                .. positionOptions.Where(x =>
                {
                    var newCircuit = circuit.Clone();
                    newCircuit[position] = x;

                    SolvePart1(newCircuit, position.OrthogonalNeighbours().Where(circuit.IsValid));

                    var (complete, seen) = SizeOfConnectedCircuit(newCircuit, position);
                    if (!complete)
                    {
                        return true;
                    }

                    return seen.Count == count;
                })
            ];

            switch (positionOptions.Count)
            {
                case 0:
                    return null;

                case 1:
                    circuit[position] = positionOptions[0];
                    didUpdate = true;
                    continue;

                default:
                    options[position] = positionOptions;
                    break;
            }
        }

        if (didUpdate)
        {
            return SolvePart2(circuit);
        }

        if (options.Count == 0)
        {
            return circuit;
        }

        // pick the cell with the lowest options
        var cell = options.MinBy(x => x.Value.Count);

        while (cell.Value.Count > 0)
        {
            // pick a random option
            var option = cell.Value[^1];

            // set it and recurse.
            var newCircuit = circuit.Clone();
            newCircuit[cell.Key] = option;

            SolvePart1(newCircuit, cell.Key.OrthogonalNeighbours().Where(circuit.IsValid));

            newCircuit = SolvePart2(newCircuit);
            if (newCircuit is not null)
            {
                return newCircuit;
            }

            // that option didn't work, try another
            cell.Value.RemoveAt(cell.Value.Count - 1);
        }

        // no available options
        return null;
    }


    private static (bool ClosedCircuit, HashSet<Position> Seen) SizeOfConnectedCircuit(Grid<Cell> circuit, Position start)
    {
        var seen = new HashSet<Position>
        {
            start
        };

        var position = start;

        do
        {
            var cell = circuit[position];
            if (cell == Cell.Damaged)
            {
                return (false, seen);
            }

            var a = position
                + cell switch
                {
                    Cell.Vertical => new Position(0, -1),
                    Cell.Horizontal => new Position(-1, 0),
                    Cell.BottomRight => new Position(1, 0),
                    Cell.BottomLeft => new Position(-1, 0),
                    Cell.AboveRight => new Position(1, 0),
                    Cell.AboveLeft => new Position(-1, 0),
                    _ => throw new ArgumentOutOfRangeException()
                };
            var b = position
                + cell switch
                {
                    Cell.Vertical => new Position(0, 1),
                    Cell.Horizontal => new Position(1, 0),
                    Cell.BottomRight => new Position(0, 1),
                    Cell.BottomLeft => new Position(0, 1),
                    Cell.AboveRight => new Position(0, -1),
                    Cell.AboveLeft => new Position(0, -1),
                    _ => throw new ArgumentOutOfRangeException()
                };

            if (seen.Add(a))
            {
                position = a;
                continue;
            }

            if (seen.Add(b))
            {
                position = b;
                continue;
            }

            break;
        } while (start != position);

        return (true, seen);
    }


    private static long Score(Grid<Cell> circuit)
    {
        var score = 0L;

        foreach (var position in circuit.Keys())
        {
            var baseCellScore = circuit[position] switch
            {
                Cell.Vertical => 2,
                Cell.Horizontal => 3,
                Cell.BottomRight => 5,
                Cell.BottomLeft => 7,
                Cell.AboveRight => 11,
                Cell.AboveLeft => 13,

                _ => 0,
            };

            score += baseCellScore * (1 + position.Y + 1000 * position.X);
        }

        return score;
    }
}