using Spectre.Console;

namespace Advent2026.Challenges
{
    internal static class Day2
    {
        public const string Title = "Day 2: Fulminating Farmland";

        private static readonly char[] Order = ['r', 'o', 'y', 'g', 'b', 'v'];

        private const int NumWaypoints = 6;

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.2.txt");
            IReadOnlyList<char> input;

            try
            {
                input = Input.ReadCharacters(inputFilename);
            }
            catch (IOException e)
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(e.Message)}[/]");
                return;
            }

            Step1(input);
            Step2(input);
        }

        private static void Step1(IReadOnlyList<char> input)
        {
            var steps = CalculateSteps(input);

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {steps}[/]");
        }

        private static void Step2(IReadOnlyList<char> input)
        {
            var counts = new int[NumWaypoints];

            foreach (var waypoint in input)
            {
                counts[Order.IndexOf(waypoint)]++;
            }

            var rearranged = new string(Order[0], counts[0]);

            for (var i = NumWaypoints - 1; i > 0; i--)
            {
                rearranged += new string(Order[i], counts[i]);
            }

            var steps = CalculateSteps(rearranged);

            AnsiConsole.MarkupLine($"[green]Part 2 Answer: {steps}[/]");
        }

        private static int CalculateSteps(IEnumerable<char> waypoints)
        {
            var steps = 0;
            var cur = 0;

            foreach (var waypoint in waypoints)
            {
                var dest = Order.IndexOf(waypoint);

                if (dest > cur)
                {
                    steps += (dest - cur);
                }
                else
                {
                    steps += (NumWaypoints - cur);
                    steps += dest;
                }

                cur = dest;
            }

            return steps;
        }
    }
}
