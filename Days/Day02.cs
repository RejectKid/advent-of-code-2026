using System.Globalization;

namespace AdventOfCode2026.Days;

internal static class Day02
{
    private const string Waypoints = "roygbv";

    public static string Part1(string input)
    {
        var current = 0;
        long distance = 0;

        foreach (var instruction in input.AsSpan().Trim())
        {
            var next = GetColorIndex(instruction);
            distance += ForwardSteps(current, next);
            current = next;
        }

        return distance.ToString(CultureInfo.InvariantCulture);
    }

    public static string Part2(string input)
    {
        var remaining = new int[Waypoints.Length];
        foreach (var instruction in input.AsSpan().Trim())
        {
            remaining[GetColorIndex(instruction)]++;
        }

        var current = 0;
        long distance = 0;

        // The farthest available color is the nearest one in reverse cycle order.
        // Once selected, repeating that color is always the longest move.
        for (var offset = 0; offset < Waypoints.Length; offset++)
        {
            var next = (Waypoints.Length - offset) % Waypoints.Length;
            var count = remaining[next];
            if (count == 0)
            {
                continue;
            }

            distance += ForwardSteps(current, next) + (count - 1L) * Waypoints.Length;
            current = next;
        }

        return distance.ToString(CultureInfo.InvariantCulture);
    }

    private static int ForwardSteps(int current, int next)
    {
        var steps = next - current;
        return steps > 0 ? steps : steps + Waypoints.Length;
    }

    private static int GetColorIndex(char instruction)
    {
        var index = Waypoints.IndexOf(instruction);
        if (index < 0)
        {
            throw new FormatException($"Unknown waypoint color '{instruction}'.");
        }

        return index;
    }
}
