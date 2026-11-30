using System.Globalization;
using AdventOfCode2026;

if (args.Length == 1 && args[0] == "--list")
{
    if (Solutions.ByDay.Count == 0)
    {
        Console.WriteLine("No puzzle solutions yet.");
    }

    foreach (var (day, solution) in Solutions.ByDay.OrderBy(entry => entry.Key))
    {
        var parts = solution.Part2 is null ? "part 1" : "parts 1 and 2";
        Console.WriteLine($"Day {day:00} — {parts}");
    }

    return 0;
}

if (args.Length == 1 && args[0] is "-h" or "--help")
{
    PrintUsage(Console.Out);
    return 0;
}

if (args.Length is < 1 or > 3 ||
    !int.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out var requestedDay) ||
    requestedDay is < 1 or > 25)
{
    PrintUsage(Console.Error);
    return 2;
}

var part = args.Length >= 2 ? args[1] : "both";
if (part is not ("1" or "2" or "both"))
{
    PrintUsage(Console.Error);
    return 2;
}

if (!Solutions.ByDay.TryGetValue(requestedDay, out var puzzle))
{
    Console.Error.WriteLine($"Day {requestedDay:00} has no solution yet. Use --list to see available days.");
    return 1;
}

if (part == "2" && puzzle.Part2 is null)
{
    Console.Error.WriteLine($"Day {requestedDay:00} has no part 2 solution.");
    return 1;
}

var inputPath = args.Length == 3 ? args[2] : Path.Combine("inputs", $"day{requestedDay:00}.txt");
string input;
try
{
    input = inputPath == "-" ? Console.In.ReadToEnd() : File.ReadAllText(inputPath);
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine($"Could not read input from '{inputPath}'. {error.Message}");
    return 1;
}

if (part is "1" or "both")
{
    Console.WriteLine($"Part 1: {puzzle.Part1(input)}");
}

if ((part is "2" or "both") && puzzle.Part2 is { } solvePart2)
{
    Console.WriteLine($"Part 2: {solvePart2(input)}");
}

return 0;

static void PrintUsage(TextWriter writer)
{
    writer.WriteLine("Usage: dotnet run -- <day> [1|2|both] [input-file|-]");
    writer.WriteLine("       dotnet run -- --list");
}
