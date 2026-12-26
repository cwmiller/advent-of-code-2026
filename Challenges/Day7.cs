using System.Text.RegularExpressions;
using Microsoft.Z3;
using Spectre.Console;

namespace Advent2026.Challenges
{
    internal static class Day7
    {
        public const string Title = "Day 7: Lava Flows";

        abstract record Instruction(string Label);

        record Set(string Label, Vec Vec) : Instruction(Label);

        record Relative(string Label, string Other, Vec Vec) : Instruction(Label);

        record Between(string Label, string Other1, string Other2) : Instruction(Label);

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.7.txt");
            IReadOnlyList<string> input;

            try
            {
                input = Input.ReadLines(inputFilename);
            }
            catch (IOException e)
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(e.Message)}[/]");
                return;
            }

            var instructions = input.Select(ParseInstruction).ToList();

            using var ctx = new Context();
            var solver = ctx.MkSolver();

            foreach (var instruction in instructions)
            {
                var label = instruction.Label;

                ctx.MkRealConst(label + "_X");
                ctx.MkRealConst(label + "_Y");

                switch (instruction)
                {
                    case Set s:
                        solver.Assert(ctx.MkEq(ctx.MkRealConst(s.Label + "_X"), ctx.MkReal(s.Vec.X)));
                        solver.Assert(ctx.MkEq(ctx.MkRealConst(s.Label + "_Y"), ctx.MkReal(s.Vec.Y)));
                        break;

                    case Relative r:
                        solver.Assert(ctx.MkEq(
                            ctx.MkRealConst(r.Label + "_X"),
                            ctx.MkAdd(ctx.MkRealConst(r.Other + "_X"), ctx.MkReal(r.Vec.X))
                        ));
                        solver.Assert(ctx.MkEq(
                            ctx.MkRealConst(r.Label + "_Y"),
                            ctx.MkAdd(ctx.MkRealConst(r.Other + "_Y"), ctx.MkReal(r.Vec.Y))
                        ));
                        break;

                    case Between b:
                        solver.Assert(
                            ctx.MkEq(
                                ctx.MkMul(ctx.MkReal(2), ctx.MkRealConst(b.Label + "_X")),
                                ctx.MkAdd(ctx.MkRealConst(b.Other1 + "_X"), ctx.MkRealConst(b.Other2 + "_X"))
                            )
                        );

                        solver.Assert(
                            ctx.MkEq(
                                ctx.MkMul(ctx.MkReal(2), ctx.MkRealConst(b.Label + "_Y")),
                                ctx.MkAdd(ctx.MkRealConst(b.Other1 + "_Y"), ctx.MkRealConst(b.Other2 + "_Y"))
                            )
                        );
                        break;
                }

            }

            if (solver.Check() == Microsoft.Z3.Status.SATISFIABLE)
            {
                var model = solver.Model;

                foreach (var label in new string[] { "SHOVEL", "X" })
                {
                    var x = model.Evaluate(ctx.MkRealConst(label + "_X"));
                    var y = model.Evaluate(ctx.MkRealConst(label + "_Y"));

                    Console.WriteLine($"{label}: {x},{y}");
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[red]No solution found.[/]");
            }
        }

        private static Instruction ParseInstruction(string line) => line switch
        {
            _ when TryMatch(line, @"^(\w+) is at (\d+),(\d+)$", out var match) =>
                new Set(match.Groups[1].Value, new Vec(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value))),
            _ when TryMatch(line, @"^(\w+) is ([\-+]?\d+),([\-+]?\d+) from (\w+)$", out var match) =>
                new Relative(match.Groups[1].Value, match.Groups[4].Value, new Vec(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value))),
            _ when TryMatch(line, @"^(\w+) is between (\w+) and (\w+)$", out var match) =>
                new Between(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value),
            _ => throw new InvalidOperationException($"Invalid instruction: {line}")
        };

        private static bool TryMatch(string input, string pattern, out Match match)
        {
            match = Regex.Match(input, pattern);
            return match.Success;
        }
    }
}