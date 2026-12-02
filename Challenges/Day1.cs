using Spectre.Console;

namespace Advent2026.Challenges
{
    internal static class Day1
    {
        public const string Title = "Day 1: Dusty Shed";

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.1.txt");
            IReadOnlyList<string> input;

            try
            {
                input = Input.ReadLines(inputFilename);
            } catch (IOException e)
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(e.Message)}[/]");
                return;
            }

            var top = input
                .GroupBy(l => l)
                .OrderByDescending(l => l.Count())
                .Take(3)
                .Select(l => int.Parse(l.Key))
                .ToList();

            var part1 = top[0] * top[1] * top[2];

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {part1}[/]");

            var bottom = input
                .GroupBy(l => l)
                .OrderBy(l => l.Count())
                .Take(3)
                .Select(l => int.Parse(l.Key))
                .ToList();

            var part2 = bottom[0] * bottom[1] * bottom[2];

            AnsiConsole.MarkupLine($"[green]Part 2 Answer: {part2}[/]");
        }
    }
}
