namespace AdventOfCode2026;

internal static class Solutions
{
    public static IReadOnlyDictionary<int, Puzzle> ByDay { get; } = new Dictionary<int, Puzzle>();
}

internal sealed record Puzzle(Func<string, string> Part1, Func<string, string>? Part2 = null);
