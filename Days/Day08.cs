using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day08
{
    public static string Part1(string input) => Solve(input, 0);

    public static string Part2(string input) => Solve(input, 100_000_000_000_000L);

    private static string Solve(string input, long additionalOffset)
    {
        var (seed, start, length) = ParseInput(input);
        var position = start - 1 + additionalOffset;
        var password = new char[length];
        for (var offset = 0; offset < password.Length; offset++)
        {
            password[offset] = ReadLetter(seed, position + offset);
        }

        return new string(password);
    }

    private static char ReadLetter(string seed, BigInteger position)
    {
        while (position >= seed.Length)
        {
            var step = FindStep(position - seed.Length);
            var blockStart = seed.Length + Triangular(step - 1);
            var sourceEnd = 2 * (step - 1);
            if (sourceEnd >= blockStart)
            {
                throw new FormatException("The seed is too short for the extension step.");
            }

            // The appended block copies its source backward from sourceEnd.
            position = sourceEnd - (position - blockStart);
        }

        return seed[(int)position];
    }

    private static BigInteger FindStep(BigInteger offset)
    {
        var lower = BigInteger.One;
        var upper = offset + 1;
        while (lower < upper)
        {
            var middle = (lower + upper) / 2;
            if (Triangular(middle) > offset)
            {
                upper = middle;
            }
            else
            {
                lower = middle + 1;
            }
        }

        return lower;
    }

    private static BigInteger Triangular(BigInteger value) => value * (value + 1) / 2;

    private static (string Seed, BigInteger Start, int Length) ParseInput(string input)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in input.AsSpan().EnumerateLines())
        {
            if (line.IsWhiteSpace())
            {
                continue;
            }

            var separator = line.IndexOf(':');
            if (separator < 0)
            {
                throw new FormatException("Expected a named input field.");
            }

            fields.Add(line[..separator].Trim().ToString(), line[(separator + 1)..].Trim().ToString());
        }

        var seed = fields["Seed"];
        var start = BigInteger.Parse(fields["Password start"], NumberStyles.None, CultureInfo.InvariantCulture);
        var length = int.Parse(fields["Password length"], NumberStyles.None, CultureInfo.InvariantCulture);
        if (seed.Length == 0 || start < 1)
        {
            throw new FormatException("Expected a seed and a positive password start.");
        }

        return (seed, start, length);
    }
}
