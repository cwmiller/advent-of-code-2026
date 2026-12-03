namespace Advent2026.Challenges
{
    internal static class Input
    {
        public static IReadOnlyList<string> ReadLines(string path) =>
            File.ReadLines(path)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0)
                .ToList();

        public static IReadOnlyList<char> ReadCharacters(string path) =>
            File.ReadAllText(path).Trim().ToCharArray();   
    }
}
