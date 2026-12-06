using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;

namespace Advent2026.Challenges
{
    internal static class Day5
    {
        public const string Title = "Day 5: Rhythmic Factory";

        record Append(int N);

        record Mul(int N);

        record Div(int N);

        record Replace(int Old, int New);

        record Oct();

        record Bksp();

        union Button(
            Append,
            Mul,
            Div,
            Replace,
            Oct,
            Bksp
        );

        private static Button Parse(string str) => str switch
        {
            "[oct]" => new Oct(),
            "[bksp]" => new Bksp(),
            _ when Regex.Match(str, @"\[(\d+)\]") is { Success: true } m => new Append(int.Parse(m.Groups[1].Value)),
            _ when Regex.Match(str, @"\[\*(\d+)\]") is { Success: true } m => new Mul(int.Parse(m.Groups[1].Value)),
            _ when Regex.Match(str, @"\[\/(\d+)\]") is { Success: true } m => new Div(int.Parse(m.Groups[1].Value)),
            _ when Regex.Match(str, @"\[(\d+)->(\d+)\]") is { Success: true } m => new Replace(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)),
            _ => throw new NotImplementedException()
        };

        private static int Execute(int value, Button button) => button switch
        {
            Append a => ParseInt(value.ToString() + a.N.ToString()),
            Mul m => value * m.N,
            Div d => value / d.N,
            Replace d => ParseInt(value.ToString().Replace(d.Old.ToString(), d.New.ToString())),
            Oct => ParseInt(Convert.ToString(value, 8)),
            Bksp => ParseInt(value.ToString().Substring(0, value.ToString().Length - 1))
        };

        private static int ParseInt(string str)
        {
            if (str.Length == 0)
            {
                return 0;
            }

            return int.Parse(str);
        }

        class TreeNode
        {
            public int Value { get; }

            public List<TreeNode> Children { get; set; } = new();

            public TreeNode(int value)
            {
                Value = value;
            }
        }

        public static void Run()
        {
            var inputFilename = AnsiConsole.Ask("Input filename:", "input.5.txt");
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

            if (input.Count != 1)
            {
                AnsiConsole.MarkupLine($"[red]Input should only be a single line[/]");
                return;
            }

            var buttons = input[0].Split(' ').Select(btn => Parse(btn));

            Part1(buttons);
            Part2(buttons);
        }

        private static void Part1(IEnumerable<Button> buttons)
        {
            var root = BuildTree(buttons, 3);
            var sum = GetAllValuesFromTree(root).Sum();

            AnsiConsole.MarkupLine($"[green]Step 1 Answer: {sum}[/]");
        }

        private static void Part2(IEnumerable<Button> buttons)
        {
            var root = BuildTree(buttons);
            var sum = GetAllValuesFromTree(root).Sum();

            AnsiConsole.MarkupLine($"[green]Step 2 Answer: {sum}[/]");
        }

        private static TreeNode BuildTree(IEnumerable<Button> buttons, int? steps = null)
        {
            var root = new TreeNode(0);

            var foundValues = new HashSet<int>();

            root.Children = BuildTreeChildren(steps, 0, buttons, foundValues);

            return root;
        }

        private static List<TreeNode> BuildTreeChildren(int? steps, int previousValue, IEnumerable<Button> buttons, HashSet<int> foundValues)
        {
            var children = new List<TreeNode>();

            if (steps == 0)
            {
                return children;
            }

            foreach (var button in buttons)
            {
                var value = Execute(previousValue, button);

                if (!steps.HasValue && foundValues.Contains(value))
                {
                    continue;
                }

                if (value > 9999) 
                {
                    continue;
                }

                foundValues.Add(value);


                var child = new TreeNode(value);
                child.Children = BuildTreeChildren(steps.HasValue ? steps - 1 : null, value, buttons, foundValues);

                children.Add(child);
            }

            return children;
        }

        private static IEnumerable<int> GetAllValuesFromTree(TreeNode node)
        {
            var values = new List<int>();

            values.Add(node.Value);
            foreach (var child in node.Children)
            {
                values.AddRange(GetAllValuesFromTree(child));
            }


            return values.Distinct();
        }
    }
}
