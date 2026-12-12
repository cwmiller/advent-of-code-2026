using Spectre.Console;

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

            Part1(seed, start, length);
            Part2(seed, start, length);
        }

        private static void Part1(string seed, int start, int length)
        {
            var extendedSeed = ExtendSeed(seed, start + length);
            var part1 = extendedSeed.Substring(start - 1, length);

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {part1}[/]");
        }

        private static void Part2(string seed, int start, int length)
        {
            var part2 = "";
            var part2Start = 100000000000000 + (ulong)start;

            for (var i = 0; i < length; i++)
            {
                var idx = (int)SourceIndex(seed, (ulong)part2Start + (ulong)i);
                part2 += seed[idx];
            }
            
            AnsiConsole.MarkupLine($"[green]Part 2 Answer: {part2}[/]");
        }
        
        
        private static ulong SourceIndex(string seed, ulong n)
        {
            ulong step = 1;
            ulong seedLength = (ulong)seed.Length;

            while (step < n)
            {
                ulong t = ((step * (step + 1)) / 2) + seedLength;

                if (t >= n)
                {
                    break;
                }

                step++;
            }

            var triangle =  ((step * (step + 1)) / 2);
            var lengthAfterAppended = seedLength + triangle;
            var indexFromEnd = lengthAfterAppended - n;
            var sourceIndex = step + indexFromEnd - 1;

            if (sourceIndex >= (ulong)seed.Length)
            {
                return SourceIndex(seed, sourceIndex + 1);
            }

            return (ulong)sourceIndex;
        }

        /*
        public static void DrawTree(string seed, int length)
        {
            var input = seed;
            int step = 1;

            while (input.Length <= length)
            {
                var segment = input.Substring(step - 1, step);
                char[] reversed = segment.ToCharArray().Reverse().ToArray();

                var formatted = string.Join(" ", reversed.Select(c => c switch
                {
                    'a' => "[red]a[/]",
                    'b' => "[green]b[/]",
                    'c' => "[blue]c[/]",
                    'd' => "[yellow]d[/]",
                    'e' => "[Orange1]e[/]",
                    _ => c.ToString()
                }));

                var text = new Markup(formatted);
                AnsiConsole.Write(Align.Center(text));
                AnsiConsole.WriteLine();

                input += new string(reversed);
                step++;
            }
        }
        */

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