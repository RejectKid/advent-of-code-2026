using System.Globalization;

namespace AdventOfCode2026.Days;

internal static class Day04
{
    public static string Part1(string input)
    {
        long total = 0;
        foreach (var barcode in input.AsSpan().EnumerateLines())
        {
            if (!barcode.IsEmpty)
            {
                total += MinimumPeriod(barcode);
            }
        }

        return total.ToString(CultureInfo.InvariantCulture);
    }

    public static string Part2(string input) =>
        MinimumPeriod(input.ReplaceLineEndings(string.Empty)).ToString(CultureInfo.InvariantCulture);

    private static int MinimumPeriod(ReadOnlySpan<char> barcode)
    {
        var pattern = new char[barcode.Length];
        for (var period = 1; period < barcode.Length; period++)
        {
            var slots = pattern.AsSpan(0, period);
            slots.Clear();
            if (MatchesPeriod(barcode, slots))
            {
                return period;
            }
        }

        return barcode.Length;
    }

    private static bool MatchesPeriod(ReadOnlySpan<char> barcode, Span<char> pattern)
    {
        for (var index = 0; index < barcode.Length; index++)
        {
            var color = barcode[index];
            if (color == '?')
            {
                continue;
            }

            ref var slot = ref pattern[index % pattern.Length];
            if (slot != '\0' && slot != color)
            {
                return false;
            }

            slot = color;
        }

        return true;
    }
}
