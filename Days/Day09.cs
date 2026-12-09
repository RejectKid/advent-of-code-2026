using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day09
{
    private const uint Up = 1, Right = 2, Down = 4, Left = 8;
    private const uint AllDirections = Up | Right | Down | Left;

    public static string Part1(string input) => Solve(input, singleCircuit: false);

    public static string Part2(string input) => Solve(input, singleCircuit: true);

    private static string Solve(string input, bool singleCircuit)
    {
        var (required, possible, tiles, stride) = ReadBoard(input);
        int[] offsets = [-stride, 1, stride, -1];
        if (singleCircuit)
        {
            required = (tiles.Count == 0 ? null : CompleteCircuit(required, possible, tiles, offsets))
                ?? throw new FormatException("The traces cannot form a single circuit.");
        }
        else if (!Propagate(required, possible, tiles, offsets))
        {
            throw new FormatException("A trace cannot have exactly two connections.");
        }

        long total = 0;
        foreach (var tile in tiles)
        {
            total += PrintCost(required[tile], tile / stride - 1, tile % stride - 1);
        }
        return total.ToString(CultureInfo.InvariantCulture);
    }

    private static (uint[] Required, uint[] Possible, List<int> Tiles, int Stride) ReadBoard(string input)
    {
        var rows = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (rows.Length == 0 || rows.Any(row => row.Length != rows[0].Length))
        {
            throw new FormatException("Expected a rectangular mainboard.");
        }

        // A border of blocked tiles lets every trace use the same neighbor rules.
        var width = rows[0].Length;
        var stride = width + 2;
        var required = new uint[stride * (rows.Length + 2)];
        var possible = new uint[required.Length];
        var tiles = new List<int>();
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var cell = (row + 1) * stride + column + 1;
                var tile = rows[row][column];
                if (tile == '#')
                {
                    continue;
                }
                if (tile != '.')
                {
                    required[cell] = ReadTrace(tile);
                }
                possible[cell] = tile == '.' ? AllDirections : required[cell];
                tiles.Add(cell);
            }
        }

        return (required, possible, tiles, stride);
    }

    private static bool Propagate(uint[] required, uint[] possible, List<int> tiles, int[] offsets)
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var cell in tiles)
            {
                var mustConnect = required[cell];
                var canConnect = possible[cell];
                for (var direction = 0; direction < offsets.Length; direction++)
                {
                    var neighbor = cell + offsets[direction];
                    var outward = 1u << direction;
                    var inward = 1u << (direction ^ 2);
                    if ((required[neighbor] & inward) != 0)
                    {
                        mustConnect |= outward;
                    }
                    if ((possible[neighbor] & inward) == 0)
                    {
                        canConnect &= ~outward;
                    }
                }

                var requiredCount = BitOperations.PopCount(mustConnect);
                var possibleCount = BitOperations.PopCount(canConnect);
                if ((mustConnect & ~canConnect) != 0 || requiredCount > 2 || possibleCount < 2)
                {
                    return false;
                }

                if (requiredCount == 2)
                {
                    canConnect = mustConnect;
                }
                else if (possibleCount == 2)
                {
                    mustConnect = canConnect;
                }

                changed |= mustConnect != required[cell] || canConnect != possible[cell];
                required[cell] = mustConnect;
                possible[cell] = canConnect;
            }
        } while (changed);

        return true;
    }

    private static uint[]? CompleteCircuit(uint[] required, uint[] possible, List<int> tiles, int[] offsets)
    {
        while (Propagate(required, possible, tiles, offsets))
        {
            var components = FindOpenComponents(required, tiles, offsets);
            if (components is null)
            {
                return null;
            }

            var undecided = tiles.Find(cell => required[cell] != possible[cell]);
            if (undecided == 0)
            {
                return required;
            }

            var removed = false;
            // Joining the ends of a forced path would close it off from the other traces.
            foreach (var cell in tiles)
            {
                var optional = possible[cell] & ~required[cell];

                // Check east and south so each undirected edge is visited once.
                for (var direction = 1; direction <= 2; direction++)
                {
                    var edge = 1u << direction;
                    var neighbor = cell + offsets[direction];
                    if ((optional & edge) == 0 || components[cell] != components[neighbor])
                    {
                        continue;
                    }

                    possible[cell] &= ~edge;
                    possible[neighbor] &= ~(1u << (direction ^ 2));
                    removed = true;
                }
            }
            if (removed)
            {
                continue;
            }

            // Try both states of an optional edge if propagation alone stalls.
            var choice = 1u << BitOperations.TrailingZeroCount(possible[undecided] & ~required[undecided]);
            var withEdge = (uint[])required.Clone();
            withEdge[undecided] |= choice;
            var completed = CompleteCircuit(withEdge, (uint[])possible.Clone(), tiles, offsets);
            if (completed is not null)
            {
                return completed;
            }

            possible[undecided] &= ~choice;
        }

        return null;
    }

    private static int[]? FindOpenComponents(uint[] required, List<int> tiles, int[] offsets)
    {
        var component = new int[required.Length];
        var frontier = new Queue<int>();
        foreach (var start in tiles)
        {
            if (component[start] != 0)
            {
                continue;
            }

            var size = 0;
            var closed = true;
            component[start] = start;
            frontier.Enqueue(start);
            while (frontier.TryDequeue(out var cell))
            {
                size++;
                closed &= BitOperations.PopCount(required[cell]) == 2;
                for (var direction = 0; direction < offsets.Length; direction++)
                {
                    var neighbor = cell + offsets[direction];
                    if ((required[cell] & (1u << direction)) != 0 && component[neighbor] == 0)
                    {
                        component[neighbor] = start;
                        frontier.Enqueue(neighbor);
                    }
                }
            }

            if (closed && size < tiles.Count)
            {
                return null;
            }
        }

        return component;
    }

    private static uint ReadTrace(char tile) => tile switch
    {
        '|' => Up | Down,
        '-' => Left | Right,
        'F' => Right | Down,
        '7' => Down | Left,
        'L' => Up | Right,
        'J' => Up | Left,
        _ => throw new FormatException($"Unknown trace '{tile}'.")
    };

    private static long PrintCost(uint trace, int row, int column)
    {
        var baseCost = trace switch
        {
            Up | Down => 2,
            Left | Right => 3,
            Right | Down => 5,
            Down | Left => 7,
            Up | Right => 11,
            Up | Left => 13,
            _ => 0
        };
        return baseCost * (1 + row + 1_000L * column);
    }
}
