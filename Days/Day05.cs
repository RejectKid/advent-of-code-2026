using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day05
{
    public static string Part1(string input) => SumReachable(input, pressLimit: 3);

    public static string Part2(string input) => SumReachable(input, displayLimit: 9999);

    private static string SumReachable(string input, int pressLimit = int.MaxValue, int? displayLimit = null)
    {
        var buttons = ParseButtons(input);
        var reached = new HashSet<BigInteger> { BigInteger.Zero };
        var frontier = new List<BigInteger> { BigInteger.Zero };
        var sum = BigInteger.Zero;

        for (var presses = 0; presses < pressLimit && frontier.Count > 0; presses++)
        {
            var nextFrontier = new List<BigInteger>();
            foreach (var value in frontier)
            {
                foreach (var button in buttons)
                {
                    var next = button(value);

                    // An overflowing result leaves the display unchanged.
                    if ((displayLimit is null || next <= displayLimit.Value) && reached.Add(next))
                    {
                        nextFrontier.Add(next);
                        sum += next;
                    }
                }
            }

            frontier = nextFrontier;
        }

        return sum.ToString(CultureInfo.InvariantCulture);
    }

    private static Func<BigInteger, BigInteger>[] ParseButtons(string input) =>
        input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(ParseButton).ToArray();

    private static Func<BigInteger, BigInteger> ParseButton(string token)
    {
        if (token.Length < 3 || token[0] != '[' || token[^1] != ']')
        {
            throw new FormatException($"Invalid button: {token}");
        }

        var label = token[1..^1];
        if (label == "oct")
        {
            return OctalDigits;
        }

        if (label == "bksp")
        {
            return value => value / 10;
        }

        if (label[0] == '*')
        {
            var multiplier = ParseNumber(label.AsSpan(1));
            return value => value * multiplier;
        }

        if (label[0] == '/')
        {
            var divisor = ParseNumber(label.AsSpan(1));
            return value => value / divisor;
        }

        var arrow = label.IndexOf("->", StringComparison.Ordinal);
        if (arrow >= 0)
        {
            var from = label[..arrow];
            var to = label[(arrow + 2)..];
            return value => ParseNumber(value.ToString(CultureInfo.InvariantCulture).Replace(from, to, StringComparison.Ordinal));
        }

        var suffix = ParseNumber(label);
        var place = BigInteger.Pow(10, label.Length);
        return value => value * place + suffix;
    }

    private static BigInteger OctalDigits(BigInteger value)
    {
        var display = BigInteger.Zero;
        var place = BigInteger.One;
        while (value > 0)
        {
            value = BigInteger.DivRem(value, 8, out var digit);
            display += digit * place;
            place *= 10;
        }

        return display;
    }

    private static BigInteger ParseNumber(ReadOnlySpan<char> digits) =>
        BigInteger.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
}
