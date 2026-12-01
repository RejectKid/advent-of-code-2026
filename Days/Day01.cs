using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day01
{
    public static string Part1(string input) => MultiplyRankedIds(input, mostCommon: true);

    public static string Part2(string input) => MultiplyRankedIds(input, mostCommon: false);

    private static string MultiplyRankedIds(string input, bool mostCommon)
    {
        var counts = new Dictionary<BigInteger, int>();
        foreach (var line in input.AsSpan().EnumerateLines())
        {
            if (line.IsWhiteSpace())
            {
                continue;
            }

            var id = BigInteger.Parse(line, CultureInfo.InvariantCulture);
            counts[id] = counts.GetValueOrDefault(id) + 1;
        }

        if (counts.Count < 3)
        {
            throw new FormatException("Expected at least three distinct IDs.");
        }

        var rankedIds = mostCommon
            ? counts.OrderByDescending(entry => entry.Value)
            : counts.OrderBy(entry => entry.Value);

        var product = BigInteger.One;
        foreach (var (id, _) in rankedIds.ThenBy(entry => entry.Key).Take(3))
        {
            product *= id;
        }

        return product.ToString(CultureInfo.InvariantCulture);
    }
}
