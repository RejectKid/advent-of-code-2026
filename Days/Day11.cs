using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days;

internal static partial class Day11
{
    private const int ItemNumber = 2026;

    public static string Part1(string input)
    {
        BigInteger accumulator = ItemNumber;
        foreach (var instruction in ReadProgram(input))
        {
            if (instruction.AppliesTo(accumulator))
            {
                accumulator = instruction.Apply(accumulator);
            }
        }
        return accumulator.ToString(CultureInfo.InvariantCulture);
    }

    public static string Part2(string input)
    {
        List<Interval> locations = [new(ItemNumber, ItemNumber)];
        foreach (var instruction in ReadProgram(input).Reverse())
        {
            var previous = new List<Interval>();
            foreach (var desired in locations)
            {
                var applied = instruction.Invert(desired);
                // Test the condition on the input to the instruction.
                switch (instruction.Condition)
                {
                    case '<':
                        AddRange(previous, applied.First, BigInteger.Min(applied.Last, instruction.Threshold - 1));
                        AddRange(previous, BigInteger.Max(desired.First, instruction.Threshold), desired.Last);
                        break;
                    case '>':
                        AddRange(previous, BigInteger.Max(applied.First, instruction.Threshold + 1), applied.Last);
                        AddRange(previous, desired.First, BigInteger.Min(desired.Last, instruction.Threshold));
                        break;
                    default:
                        previous.Add(applied);
                        break;
                }
            }
            MergeAdjacent(previous);
            locations = previous;
        }

        var count = BigInteger.Zero;
        foreach (var location in locations)
        {
            count += location.Last - location.First + 1;
        }
        return count.ToString(CultureInfo.InvariantCulture);
    }

    private static void AddRange(List<Interval> ranges, BigInteger first, BigInteger last)
    {
        if (first <= last)
        {
            ranges.Add(new Interval(first, last));
        }
    }

    private static void MergeAdjacent(List<Interval> ranges)
    {
        ranges.Sort(static (a, b) => a.First.CompareTo(b.First));
        var merged = 0;
        for (var i = 0; i < ranges.Count; i++)
        {
            var next = ranges[i];
            if (merged > 0 && next.First <= ranges[merged - 1].Last + 1)
            {
                var prior = ranges[merged - 1];
                ranges[merged - 1] = new Interval(prior.First, BigInteger.Max(prior.Last, next.Last));
            }
            else
            {
                ranges[merged++] = next;
            }
        }
        ranges.RemoveRange(merged, ranges.Count - merged);
    }

    private static IEnumerable<Instruction> ReadProgram(string input)
    {
        foreach (var line in input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var match = InstructionPattern().Match(line);
            if (!match.Success)
            {
                throw new FormatException("Unrecognized accumulator instruction.");
            }

            var reflection = match.Groups["reflect"];
            var condition = match.Groups["condition"];
            yield return new Instruction(
                BigInteger.Parse(reflection.Success ? reflection.ValueSpan : match.Groups["add"].ValueSpan,
                    CultureInfo.InvariantCulture),
                reflection.Success,
                condition.Success ? condition.ValueSpan[0] : '\0',
                condition.Success
                    ? BigInteger.Parse(match.Groups["threshold"].ValueSpan, CultureInfo.InvariantCulture)
                    : BigInteger.Zero);
        }
    }

    private readonly record struct Instruction(BigInteger Operand, bool Reflect, char Condition, BigInteger Threshold)
    {
        public bool AppliesTo(BigInteger value) => Condition switch
        {
            '<' => value < Threshold,
            '>' => value > Threshold,
            _ => true
        };

        public BigInteger Apply(BigInteger value) => Reflect ? Operand - value : value + Operand;

        public Interval Invert(Interval values) => Reflect
            ? new Interval(Operand - values.Last, Operand - values.First)
            : new Interval(values.First - Operand, values.Last - Operand);
    }

    private readonly record struct Interval(BigInteger First, BigInteger Last);

    [GeneratedRegex(@"^acc = (?:acc \+ (?<add>[+-]?\d+)|(?<reflect>[+-]?\d+) - acc)(?: if acc (?<condition>[<>]) (?<threshold>[+-]?\d+))?$", RegexOptions.CultureInvariant)]
    private static partial Regex InstructionPattern();
}
