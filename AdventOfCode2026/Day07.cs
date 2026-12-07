using Microsoft.Z3;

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
        using var ctx = new Context();
    
        var symbols = new Dictionary<string, (RealExpr X, RealExpr Y)>();
    
        using var solver = ctx.MkSolver();
        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case At at:
                {
                    var labelSymbol = GetLabelSymbols(at.Label);
    
                    solver.Add(ctx.MkEq(labelSymbol.X, ctx.MkInt(at.Position.X)));
                    solver.Add(ctx.MkEq(labelSymbol.Y, ctx.MkInt(at.Position.Y)));
                    break;
                }
    
                case Between between:
                {
                    var labelSymbol = GetLabelSymbols(between.Label);
                    var aSymbol = GetLabelSymbols(between.A);
                    var bSymbol = GetLabelSymbols(between.B);
    
                    solver.Add(ctx.MkEq(labelSymbol.X, ctx.MkDiv(ctx.MkAdd(aSymbol.X, bSymbol.X), ctx.MkInt(2))));
                    solver.Add(ctx.MkEq(labelSymbol.Y, ctx.MkDiv(ctx.MkAdd(aSymbol.Y, bSymbol.Y), ctx.MkInt(2))));
                    break;
                }
    
                case From from:
                {
                    var labelSymbol = GetLabelSymbols(from.Label);
                    var aSymbol = GetLabelSymbols(from.Base);
    
                    solver.Add(ctx.MkEq(labelSymbol.X, ctx.MkAdd(aSymbol.X, ctx.MkInt(from.Offset.X))));
                    solver.Add(ctx.MkEq(labelSymbol.Y, ctx.MkAdd(aSymbol.Y, ctx.MkInt(from.Offset.Y))));
                }
                    break;
            }
        }
    
        var result = solver.Check();
        if (result is not Status.SATISFIABLE)
        {
            throw new InvalidOperationException("Failed to solve");
        }
    
        var x = (RatNum)solver.Model.Evaluate(symbols[destination].X);
        var y = (RatNum)solver.Model.Evaluate(symbols[destination].Y);
    
        return $"{x},{y}";
    
        (RealExpr X, RealExpr Y) GetLabelSymbols(string label)
        {
            if (symbols.TryGetValue(label, out var existing))
            {
                return existing;
            }
    
            return symbols[label] = (ctx.MkRealConst(label + "_x"), ctx.MkRealConst(label + "_y"));
        }
    }
}