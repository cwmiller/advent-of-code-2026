using System.Text;
using Spectre.Console;

namespace Advent2026.Challenges
{
    internal static class Day9
    {
        public const string Title = "Day 9: Peaceful Parlor";

        private enum Cell
        {
            Damaged,
            Obstruction,
            Horizontal,
            Vertical,
            TopRight,
            TopLeft,
            BottomRight,
            BottomLeft
        }

        private static Dictionary<Cell, char> _cellChars = new()
        {
            { Cell.Damaged, '.' },
            { Cell.Obstruction, '#' },
            { Cell.Horizontal, '-' },
            { Cell.Vertical, '|' },
            { Cell.TopRight, 'L' },
            { Cell.TopLeft, 'J' },
            { Cell.BottomRight, 'F' },
            { Cell.BottomLeft, '7' }
        };

        private static Dictionary<Cell, int> _cellCosts = new()
        {
            { Cell.Damaged, 0 },
            { Cell.Obstruction, 0 },
            { Cell.Horizontal, 3 },
            { Cell.Vertical, 2 },
            { Cell.TopRight, 11 },
            { Cell.TopLeft, 13 },
            { Cell.BottomRight, 5 },
            { Cell.BottomLeft, 7 }
        };

        private static Dictionary<Cell, Vec[]> _cellConnections = new()
        {
            { Cell.Damaged, [] },
            { Cell.Obstruction, [] },
            { Cell.Horizontal, [Vec.Left, Vec.Right] },
            { Cell.Vertical, [Vec.Up, Vec.Down] },
            { Cell.TopRight, [Vec.Up, Vec.Right] },
            { Cell.TopLeft, [Vec.Up, Vec.Left] },
            { Cell.BottomRight, [Vec.Down, Vec.Right] },
            { Cell.BottomLeft, [Vec.Down, Vec.Left] }
        };

        class Map(int width, int height)
        {
            private Dictionary<Vec, Cell> _grid = [];

            public int Width { get; } = width;

            public int Height { get; } = height;

            public Cell Get(Vec v) => _grid.ContainsKey(v) ? _grid[v] : Cell.Obstruction;

            public void Set(Vec v, Cell cell) => _grid[v] = cell;

            public IEnumerable<(Vec Pos, Cell Value)> Cells => _grid.Select(g => (g.Key, g.Value));

            public override string ToString()
            {
                var image = new StringBuilder();

                for (var y = 0; y < Height; y++)
                {
                    for (var x = 0; x < Width; x++)
                    {
                        image.Append(_cellChars[_grid[new Vec(x, y)]]);
                    }

                    image.Append('\n');
                }

                return image.ToString();
            }

            public ulong CalculateTime()
            {
                ulong total = 0;

                foreach (var (pos, cell) in _grid)
                {
                    var factor = 1UL + (ulong)pos.Y + (1000UL * (ulong)pos.X);
                    total += factor * (ulong)_cellCosts[cell];
                }

                return total;
            }
        }

        private static Cell CharToCell(char ch) => ch switch
        {
            '.' => Cell.Damaged,
            '#' => Cell.Obstruction,
            '-' => Cell.Horizontal,
            '|' => Cell.Vertical,
            'L' => Cell.TopRight,
            'J' => Cell.TopLeft,
            'F' => Cell.BottomRight,
            '7' => Cell.BottomLeft,
            _ => throw new NotImplementedException()
        };

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.9.txt");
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

            var map = MapFromInput(input);

            DeduceTraces(map);

            AnsiConsole.WriteLine(map.ToString());

            AnsiConsole.MarkupLine($"[green]Part 1 Answer: {map.CalculateTime()}[/]");
        }

        private static void DeduceTraces(Map map)
        {
            FillCorners(map);

            var adjusted = true;

            while (adjusted)
            {
                adjusted = false;

                foreach (var (pos, cell) in map.Cells)
                {
                    var newCell = DeduceCell(map, pos, cell);

                    if (newCell.HasValue)
                    {
                        map.Set(pos, newCell.Value);
                        adjusted = true;
                    }
                }
            }
        }

        private static Cell? DeduceCell(Map map, Vec v, Cell cell)
        {
            if (cell != Cell.Damaged)
            {
                return null;
            }

            var abovePossibilities = GetPossibilitiesFromAbove(map.Get(v + Vec.Up)).ToHashSet();
            var belowPossibilities = GetPossibilitiesFromBelow(map.Get(v + Vec.Down)).ToHashSet();
            var leftPossibilities = GetPossibilitiesFromLeft(map.Get(v + Vec.Left)).ToHashSet();
            var rightPossibilities = GetPossibilitiesFromRight(map.Get(v + Vec.Right)).ToHashSet();

            var possibilities = abovePossibilities
                .Intersect(belowPossibilities)
                .Intersect(leftPossibilities)
                .Intersect(rightPossibilities)
                .ToList();

            if (possibilities.Count == 1)
            {
                return possibilities[0];
            }

            return null;
        }

        private static IEnumerable<Cell> GetPossibilitiesFromAbove(Cell aboveCell)
        {
            switch (aboveCell)
            {
                case Cell.Damaged:
                    return [Cell.Horizontal, Cell.Vertical, Cell.TopLeft, Cell.TopRight, Cell.BottomLeft, Cell.BottomRight];

                case Cell.Vertical:
                case Cell.BottomLeft:
                case Cell.BottomRight:
                    return [Cell.Vertical, Cell.TopLeft, Cell.TopRight];

                case Cell.Obstruction:
                case Cell.Horizontal:
                case Cell.TopLeft:
                case Cell.TopRight:
                    return [Cell.Horizontal, Cell.BottomLeft, Cell.BottomRight];

                default:
                    throw new NotImplementedException();
            }
        }

        private static IEnumerable<Cell> GetPossibilitiesFromBelow(Cell belowCell)
        {
            switch (belowCell)
            {
                case Cell.Damaged:
                    return [Cell.Horizontal, Cell.Vertical, Cell.TopLeft, Cell.TopRight, Cell.BottomLeft, Cell.BottomRight];

                case Cell.Vertical:
                case Cell.TopLeft:
                case Cell.TopRight:
                    return [Cell.Vertical, Cell.BottomLeft, Cell.BottomRight];

                case Cell.Obstruction:
                case Cell.Horizontal:
                case Cell.BottomLeft:
                case Cell.BottomRight:
                    return [Cell.Horizontal, Cell.TopLeft, Cell.TopRight];

                default:
                    throw new NotImplementedException();
            }
        }

        private static IEnumerable<Cell> GetPossibilitiesFromLeft(Cell leftCell)
        {
            switch (leftCell)
            {
                case Cell.Damaged:
                    return [Cell.Horizontal, Cell.Vertical, Cell.TopLeft, Cell.TopRight, Cell.BottomLeft, Cell.BottomRight];

                case Cell.Horizontal:
                case Cell.TopRight:
                case Cell.BottomRight:
                    return [Cell.Horizontal, Cell.TopLeft, Cell.BottomLeft];

                case Cell.Obstruction:
                case Cell.Vertical:
                case Cell.TopLeft:
                case Cell.BottomLeft:
                    return [Cell.Vertical, Cell.TopRight, Cell.BottomRight];

                default:
                    throw new NotImplementedException();
            }
        }

        private static IEnumerable<Cell> GetPossibilitiesFromRight(Cell rightCell)
        {
            switch (rightCell)
            {
                case Cell.Damaged:
                    return [Cell.Horizontal, Cell.Vertical, Cell.TopLeft, Cell.TopRight, Cell.BottomLeft, Cell.BottomRight];

                case Cell.Horizontal:
                case Cell.TopLeft:
                case Cell.BottomLeft:
                    return [Cell.Horizontal, Cell.TopRight, Cell.BottomRight];

                case Cell.Obstruction:
                case Cell.Vertical:
                case Cell.TopRight:
                case Cell.BottomRight:
                    return [Cell.Vertical, Cell.TopLeft, Cell.BottomLeft];

                default:
                    throw new NotImplementedException();
            }
        }

        private static void FillCorners(Map map)
        {
            var topleft = new Vec(0, 0);
            var topright = new Vec(map.Width - 1, 0);
            var bottomleft = new Vec(0, map.Height - 1);
            var bottomright = new Vec(map.Width - 1, map.Height - 1);

            if (map.Get(topleft) == Cell.Damaged)
            {
                map.Set(topleft, Cell.BottomRight);
            }

            if (map.Get(topright) == Cell.Damaged)
            {
                map.Set(topright, Cell.BottomLeft);
            }

            if (map.Get(bottomleft) == Cell.Damaged)
            {
                map.Set(bottomleft, Cell.TopRight);
            }

            if (map.Get(bottomright) == Cell.Damaged)
            {
                map.Set(bottomright, Cell.TopLeft);
            }
        }

        private static Map MapFromInput(IReadOnlyList<string> lines)
        {
            if (!lines.Any())
            {
                throw new ArgumentException("Lines is empty", nameof(lines));
            }

            var width = lines[0].Length;
            var height = lines.Count;

            var map = new Map(width, height);

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    map.Set(new Vec(x, y), CharToCell(lines[y][x]));
                }
            }

            return map;
        }
    }
}