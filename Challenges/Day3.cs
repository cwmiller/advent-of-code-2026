using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Advent2026.Challenges
{
    internal static class Day3
    {
        public const string Title = "Day 3: Foggy Forest";

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.3.txt");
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

            var (map, width, height) = BuildTreeMap(input);

            Part1(map, width);
            Part2(map, width, height);
        }

        private static void Part1(HashSet<Vec> map, int width)
        {
            int squares = 0;

            foreach (var pos in map)
            {
                for (var beam = 1; beam < width; beam++)
                {
                    if (!map.Contains(new Vec(pos.X + beam, pos.Y)))
                    {
                        continue;
                    }

                    if (!map.Contains(new Vec(pos.X + beam, pos.Y + beam)))
                    {
                        continue;
                    }

                    if (!map.Contains(new Vec(pos.X, pos.Y + beam)))
                    {
                        continue;
                    }

                    squares++;
                }
            }

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {squares}[/]");
        }

        private static void Part2(HashSet<Vec> map, int width, int height)
        {
            var squares = 0;

            foreach (var topleft in map)
            {
                for (var y = 0; y < height; y++)
                {
                    for (var x = 1; x < width; x++)
                    {
                        var pos = topleft;
                        var v = new Vec(x, y);
                        var confirm = true;

                        for (var corners = 0; corners < 4; corners++)
                        {
                            pos = pos.Add(v);

                            if (!map.Contains(pos))
                            {
                                confirm = false;
                                break;
                            }

                            v = v.Rotate();
                        }

                        if (confirm)
                        {
                            squares++;
                        }
                    }
                }
            }

            AnsiConsole.MarkupLine($"[green]Part 2 Answer: {squares}[/]");
        }

        private static (HashSet<Vec> Map, int Width, int Height) BuildTreeMap(IReadOnlyList<string> lines)
        {
            if (!lines.Any())
            {
                throw new ArgumentException("Lines is empty", nameof(lines));
            }

            var trees = new HashSet<Vec>();
            var width = lines[0].Length;
            var height = lines.Count();

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (lines[y][x] == '#')
                    {
                        trees.Add(new Vec(x, y));
                    }
                }
            }

            return (trees, width, height);
        }
    }
}
