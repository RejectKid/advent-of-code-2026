using AdventOfCode2026.Days;

namespace AdventOfCode2026;

internal static class Solutions
{
    public static IReadOnlyDictionary<int, Puzzle> ByDay { get; } = new Dictionary<int, Puzzle>
    {
        [1] = new(Day01.Part1, Day01.Part2),
        [2] = new(Day02.Part1, Day02.Part2),
        [3] = new(Day03.Part1, Day03.Part2),
        [4] = new(Day04.Part1, Day04.Part2),
        [5] = new(Day05.Part1, Day05.Part2),
        [6] = new(Day06.Part1, Day06.Part2),
        [7] = new(Day07.Part1, Day07.Part2),
        [8] = new(Day08.Part1, Day08.Part2),
        [9] = new(Day09.Part1, Day09.Part2),
        [10] = new(Day10.Part1, Day10.Part2),
        [11] = new(Day11.Part1, Day11.Part2),
        [12] = new(Day12.Part1)
    };
}

internal sealed record Puzzle(Func<string, string> Part1, Func<string, string>? Part2 = null);
