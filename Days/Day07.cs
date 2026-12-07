using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day07
{
    public static string Part1(string input)
    {
        var instructions = ParseInstructions(input);
        var resolved = new Dictionary<string, Point>(StringComparer.Ordinal);
        var resolving = new HashSet<string>(StringComparer.Ordinal);

        Point FindLocation(string name)
        {
            if (resolved.TryGetValue(name, out var location))
            {
                return location;
            }

            if (!resolving.Add(name))
            {
                throw new InvalidOperationException($"Circular reference while locating {name}.");
            }

            var instruction = instructions[name].Single();
            location = instruction switch
            {
                { First: null } => instruction.Offset,
                { First: var first, Second: null } => FindLocation(first) + instruction.Offset,
                { First: var first, Second: var second } => Point.Midpoint(FindLocation(first), FindLocation(second))
            };

            resolving.Remove(name);
            resolved.Add(name, location);
            return location;
        }

        return FindLocation("SHOVEL").ToString();
    }

    public static string Part2(string input)
    {
        var instructions = ParseInstructions(input);
        var variables = new Dictionary<string, int>(StringComparer.Ordinal);

        void Register(string name)
        {
            if (name != "X")
            {
                variables.TryAdd(name, variables.Count);
            }
        }

        foreach (var (name, definitions) in instructions)
        {
            Register(name);
            foreach (var instruction in definitions)
            {
                if (instruction.First is { } first)
                {
                    Register(first);
                }

                if (instruction.Second is { } second)
                {
                    Register(second);
                }
            }
        }

        // Put X last so a row with a pivot in its column determines X on its own.
        var targetColumn = variables.Count;
        variables.Add("X", targetColumn);
        var pivots = new BigInteger[variables.Count][];

        foreach (var (name, definitions) in instructions)
        {
            foreach (var instruction in definitions)
            {
                var row = new BigInteger[variables.Count + 2];
                row[variables[name]] = 1;
                if (instruction.First is { } first)
                {
                    row[variables[first]]--;
                }

                if (instruction.Second is { } second)
                {
                    // A midpoint adds the equation 2 * name - first - second = 0.
                    row[variables[name]]++;
                    row[variables[second]]--;
                }

                row[^2] = (BigInteger)instruction.Offset.X;
                row[^1] = (BigInteger)instruction.Offset.Y;

                for (var column = 0; column < variables.Count; column++)
                {
                    if (row[column].IsZero)
                    {
                        continue;
                    }

                    if (column == targetColumn)
                    {
                        return $"{FormatCoordinate(row[^2], row[column])},{FormatCoordinate(row[^1], row[column])}";
                    }

                    if (pivots[column] is not { } pivot)
                    {
                        pivots[column] = row;
                        break;
                    }

                    Eliminate(row, pivot, column);
                }
            }
        }

        throw new InvalidOperationException("The instructions do not determine the coordinates of X.");
    }

    private static void Eliminate(BigInteger[] row, BigInteger[] pivot, int column)
    {
        var factor = BigInteger.GreatestCommonDivisor(row[column], pivot[column]);
        var rowMultiplier = pivot[column] / factor;
        var pivotMultiplier = row[column] / factor;
        row[column] = BigInteger.Zero;

        var divisor = BigInteger.Zero;
        for (var index = column + 1; index < row.Length; index++)
        {
            row[index] = row[index] * rowMultiplier - pivot[index] * pivotMultiplier;
            if (!divisor.IsOne)
            {
                divisor = BigInteger.GreatestCommonDivisor(divisor, row[index]);
            }
        }

        if (divisor > BigInteger.One)
        {
            for (var index = column + 1; index < row.Length; index++)
            {
                row[index] /= divisor;
            }
        }
    }

    private static string FormatCoordinate(BigInteger numerator, BigInteger denominator)
    {
        var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
        if (remainder.IsZero)
        {
            return quotient.ToString(CultureInfo.InvariantCulture);
        }

        var common = BigInteger.GreatestCommonDivisor(numerator, denominator);
        var value = (decimal)(numerator / common) / (decimal)(denominator / common);
        return value.ToString("G29", CultureInfo.InvariantCulture);
    }

    private static Dictionary<string, HashSet<Instruction>> ParseInstructions(string input)
    {
        var instructions = new Dictionary<string, HashSet<Instruction>>(StringComparer.Ordinal);
        foreach (var line in input.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var (name, instruction) = words switch
            {
                [var id, "is", "at", var point] => (id, new Instruction(ParsePoint(point), null, null)),
                [var id, "is", var offset, "from", var origin] => (id, new Instruction(ParsePoint(offset), origin, null)),
                [var id, "is", "between", var first, "and", var second] => (id, new Instruction(default, first, second)),
                _ => throw new FormatException($"Unrecognized location instruction: {line}")
            };

            if (!instructions.TryGetValue(name, out var definitions))
            {
                definitions = [];
                instructions.Add(name, definitions);
            }

            definitions.Add(instruction);
        }

        return instructions;
    }

    private static Point ParsePoint(string text)
    {
        var separator = text.IndexOf(',');
        if (separator < 0)
        {
            throw new FormatException($"Expected a pair of coordinates: {text}");
        }

        return new Point(
            decimal.Parse(text.AsSpan(0, separator), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture),
            decimal.Parse(text.AsSpan(separator + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture));
    }

    private readonly record struct Instruction(Point Offset, string? First, string? Second);

    private readonly record struct Point(decimal X, decimal Y)
    {
        public static Point operator +(Point left, Point right) => new(left.X + right.X, left.Y + right.Y);

        public static Point Midpoint(Point left, Point right) => new((left.X + right.X) / 2, (left.Y + right.Y) / 2);

        public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{X:G29},{Y:G29}");
    }
}
