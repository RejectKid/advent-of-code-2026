using System.Globalization;

namespace AdventOfCode2026.Days;

internal static class Day06
{
    public static string Part1(string input)
    {
        var graph = ParseGraph(input);
        var corners = FindCorners(graph);
        var distances = FindDistances(graph, corners);

        // The center of an odd square grid is farthest from its nearest corner.
        var farthest = distances.Values.Max();
        var center = distances.Single(light => light.Value == farthest).Key;
        return center.ToString(CultureInfo.InvariantCulture);
    }

    public static string Part2(string input)
    {
        var (x, y) = FindCoordinates(input, 2026, (47, 30), (29, 59), (56, 35));
        return string.Create(CultureInfo.InvariantCulture, $"{x},{y}");
    }

    internal static (int X, int Y) FindCoordinates(
        string input, long target, (int X, int Y) firstAnchor, (int X, int Y) secondAnchor, (int X, int Y) thirdAnchor)
    {
        var graph = ParseGraph(input);
        var corners = FindCorners(graph).ToArray();
        var fromOrigin = FindDistances(graph, [corners[0]]);
        var adjacentCorner = corners.Skip(1).MinBy(corner => fromOrigin[corner]);
        var fromAdjacent = FindDistances(graph, [adjacentCorner]);
        var sideLength = fromOrigin[adjacentCorner];

        // Distances from adjacent corners are x + y and (sideLength - x) + y.
        (int X, int Y) GridPoint(long light)
        {
            var x = (fromOrigin[light] - fromAdjacent[light] + sideLength) / 2;
            return (x, fromOrigin[light] - x);
        }

        var first = GridPoint(1);
        var second = GridPoint(2);
        var third = GridPoint(3);
        var targetPoint = GridPoint(target);
        var orientations = new (bool SwapAxes, int XSign, int YSign)[]
        {
            (false, 1, 1), (false, -1, 1), (false, 1, -1), (false, -1, -1),
            (true, 1, 1), (true, -1, 1), (true, 1, -1), (true, -1, -1)
        };

        foreach (var (swapAxes, xSign, ySign) in orientations)
        {
            (int X, int Y) Place((int X, int Y) point)
            {
                var dx = point.X - first.X;
                var dy = point.Y - first.Y;
                if (swapAxes)
                {
                    (dx, dy) = (dy, dx);
                }

                return (firstAnchor.X + dx * xSign, firstAnchor.Y + dy * ySign);
            }

            if (Place(second) == secondAnchor && Place(third) == thirdAnchor)
            {
                return Place(targetPoint);
            }
        }

        throw new InvalidOperationException("The three anchors do not match an orientation of the grid.");
    }

    private static IEnumerable<long> FindCorners(Dictionary<long, HashSet<long>> graph) =>
        graph.Where(light => light.Value.Count <= 2).Select(light => light.Key);

    private static Dictionary<long, int> FindDistances(
        Dictionary<long, HashSet<long>> graph, IEnumerable<long> starts)
    {
        var distances = new Dictionary<long, int>();
        var queue = new Queue<long>();
        foreach (var start in starts)
        {
            distances.Add(start, 0);
            queue.Enqueue(start);
        }

        while (queue.TryDequeue(out var light))
        {
            var nextDistance = distances[light] + 1;
            foreach (var neighbor in graph[light])
            {
                if (distances.TryAdd(neighbor, nextDistance))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }

    private static Dictionary<long, HashSet<long>> ParseGraph(string input)
    {
        var graph = new Dictionary<long, HashSet<long>>();
        foreach (var line in input.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf('-');
            if (separator < 0)
            {
                throw new FormatException($"Missing separator in connection list '{line}'.");
            }

            var light = long.Parse(line.AsSpan(0, separator), CultureInfo.InvariantCulture);
            var neighbors = GetNeighbors(graph, light);
            foreach (var id in line[(separator + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var neighbor = long.Parse(id, CultureInfo.InvariantCulture);
                neighbors.Add(neighbor);
                GetNeighbors(graph, neighbor).Add(light);
            }
        }

        return graph;
    }

    private static HashSet<long> GetNeighbors(Dictionary<long, HashSet<long>> graph, long light)
    {
        if (!graph.TryGetValue(light, out var neighbors))
        {
            neighbors = new HashSet<long>();
            graph.Add(light, neighbors);
        }

        return neighbors;
    }
}
