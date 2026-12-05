using Spectre.Console;

namespace Advent2026.Challenges
{
    internal static class Day4
    {
        public const string Title = "Day 4: Perilous Pier";

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.4.txt");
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

            Part1(input);
            Part2(input);
        }

        private static void Part1(IReadOnlyList<string> input)
        {
            var totalLegth = 0;

            foreach (var barcode in input)
            {
                var instructions = BestInstructions(barcode);

                AnsiConsole.MarkupLine($"[green]{barcode}[/] => [green]{instructions}[/] ([red]{instructions.Length}[/])");
                totalLegth += instructions.Length;
            }

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {totalLegth}[/]");
        }

        private static void Part2(IReadOnlyList<string> input)
        {
            var barcode = string.Join("", input);

            var validLengths = new HashSet<int>();

            for (var i = 1; i <= barcode.Length; i++)
            {
                var chunks = barcode
                    .Chunk(i)
                    .Select(c => new string(c))
                    .ToArray();

                if (ChunksMatch(chunks))
                {
                    AnsiConsole.MarkupLine($"[green]Part 2 Answer: {i}[/]");
                    return;
                }
            }
        }

        private static bool ChunksMatch(string[] chunks)
        {
            var found = new HashSet<char>();

            for (var i = 0; i < chunks[0].Length; i++)
            {
                found.Clear();

                foreach (var chunk in chunks)
                {
                    if (i < chunk.Length)
                    {
                        if (chunk[i] != '?')
                        {
                            found.Add(chunk[i]);
                        }
                    }
                }

                if (found.Count > 1)
                {
                    return false;
                }
            }

            return true;

        }


        private static string BestInstructions(string barcode)
        {
            var validChars = barcode.ToCharArray().Where(c => c != '?').Distinct();
            if (!validChars.Any())
            {
                validChars = ['r'];
            }

            for (var i = 0; i < barcode.Length; i++)
            {
                var slice = barcode[0..(i + 1)];
                var checks = AllPossibilities(i + 1, slice, validChars);

                foreach (var check in checks)
                {
                    if (IsMatch(check, barcode))
                    {
                        return check;
                    }
                }
            }

            return barcode;
        }

        private static IEnumerable<string> AllPossibilities(int len, string pattern, IEnumerable<char> chars)
        {
            char[] buffer = new char[len];
            foreach (var result in GeneratePossibilities(0, buffer, pattern, chars))
            {
                yield return result;
            }
        }

        private static IEnumerable<string> GeneratePossibilities(int index, char[] buffer, string pattern, IEnumerable<char> chars)
        {
            if (index == buffer.Length)
            {
                yield return new string(buffer);
                yield break;
            }

            var charAtPattern = pattern[index];
            var allowedChars = charAtPattern == '?' ? chars : [charAtPattern];

            foreach (char c in allowedChars)
            {
                buffer[index] = c;
                foreach (var result in GeneratePossibilities(index + 1, buffer, pattern, chars))
                {
                    yield return result;
                }
            }
        }

        private static bool IsMatch(string instructions, string barcode)
        {
            var pattern = string.Concat(Enumerable.Repeat(instructions, barcode.Length)).Substring(0, barcode.Length);

            for (var i = 0; i < pattern.Length; i++)
            {
                if (pattern[i] == '?')
                {
                    throw new ArgumentException("Instruction cannot contain wildcards", nameof(instructions));
                }

                if (barcode[i] == '?')
                {
                    continue;
                }

                if (pattern[i] != barcode[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
