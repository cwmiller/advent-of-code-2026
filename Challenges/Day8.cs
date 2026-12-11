using Spectre.Console;
using System.Text.RegularExpressions;

namespace Advent2026.Challenges
{
    internal static class Day8
    {
        public const string Title = "Day 8: Word Pass";

        public static void Run()
        {
            var seed = AnsiConsole.Ask("Seed:", "abcde");
            var start = AnsiConsole.Ask<int>("Password start:", 60);
            var length = AnsiConsole.Ask<int>("Password length:", 8);

            var extendedSeed = ExtendSeed(seed, start + length);
            var part1 = extendedSeed.Substring(start - 1, length);

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {part1}[/]");

            var x = ExtendSeed(seed, start + length);
        }

        private static string ExtendSeed(string seed, int length)
        {
            var input = seed;
            int step = 1;

            while (input.Length <= length)
            {
                var segment = input.Substring(step - 1, step);
                char[] reversed = segment.ToCharArray().Reverse().ToArray();

                input += new string(reversed);
                step++;
            }

            return input;
        }
    }
}