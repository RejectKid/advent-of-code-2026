using System.Globalization;

namespace AdventOfCode2026.Days;

internal static class Day03
{
    public static string Part1(string input)
    {
        var rows = ParseGrid(input);
        var height = rows.Length;
        var width = rows[0].Length;
        long squares = 0;

        for (var row = 0; row < height - 1; row++)
        {
            for (var column = 0; column < width - 1; column++)
            {
                if (rows[row][column] != '#')
                {
                    continue;
                }

                var maxSide = Math.Min(height - 1 - row, width - 1 - column);
                for (var side = 1; side <= maxSide; side++)
                {
                    if (rows[row][column + side] == '#' &&
                        rows[row + side][column] == '#' &&
                        rows[row + side][column + side] == '#')
                    {
                        squares++;
                    }
                }
            }
        }

        return squares.ToString(CultureInfo.InvariantCulture);
    }

    public static string Part2(string input)
    {
        var rows = ParseGrid(input);
        var trees = new List<(int Row, int Column)>();
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    trees.Add((row, column));
                }
            }
        }

        long diagonals = 0;
        for (var first = 0; first < trees.Count; first++)
        {
            var (firstRow, firstColumn) = trees[first];
            for (var second = first + 1; second < trees.Count; second++)
            {
                var (secondRow, secondColumn) = trees[second];

                // Rotate the first diagonal by 90 degrees around its midpoint.
                // Doubled coordinates keep the midpoint and corners exact.
                var rowSum = firstRow + secondRow;
                var columnSum = firstColumn + secondColumn;
                var rowDelta = secondRow - firstRow;
                var columnDelta = secondColumn - firstColumn;
                var thirdRow = rowSum + columnDelta;
                var thirdColumn = columnSum - rowDelta;
                if ((thirdRow & 1) != 0 || (thirdColumn & 1) != 0)
                {
                    continue;
                }

                var fourthRow = rowSum - columnDelta;
                var fourthColumn = columnSum + rowDelta;
                if (HasTree(rows, thirdRow / 2, thirdColumn / 2) &&
                    HasTree(rows, fourthRow / 2, fourthColumn / 2))
                {
                    diagonals++;
                }
            }
        }

        // Every square is found from each of its two diagonals.
        return (diagonals / 2).ToString(CultureInfo.InvariantCulture);
    }

    private static bool HasTree(string[] rows, int row, int column) =>
        row >= 0 && row < rows.Length && column >= 0 && column < rows[row].Length && rows[row][column] == '#';

    private static string[] ParseGrid(string input)
    {
        var rows = input.TrimEnd('\r', '\n').ReplaceLineEndings("\n").Split('\n');
        var width = rows[0].Length;
        if (width == 0 || rows.Any(row => row.Length != width || row.AsSpan().ContainsAnyExcept('.', '#')))
        {
            throw new FormatException("Expected a rectangular grid of trees and ground.");
        }

        return rows;
    }
}
