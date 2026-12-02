namespace Advent2026.Challenges
{
    internal static class Input
    {
        public static IReadOnlyList<string> ReadLines(string path) =>
            File.ReadAllText(path)
                .Split(Environment.NewLine)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0)
                .ToList();
    }
}
