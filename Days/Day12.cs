using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day12
{
    public static string Part1(string input) =>
        MinimumSteps(input, recursiveExpansions: 8).ToString(CultureInfo.InvariantCulture);

    private static BigInteger MinimumSteps(string input, int recursiveExpansions)
    {
        var rooms = ReadRooms(input);
        var summaries = rooms.ToDictionary(entry => entry.Key, entry => SummarizeFloor(entry.Value.Floor));
        BigInteger childWidth = rooms['T'].Floor.Length;

        for (var depth = 0; depth < recursiveExpansions; depth++)
        {
            summaries = rooms.ToDictionary(entry => entry.Key, entry =>
            {
                var (graph, boundary) = BuildLayout(entry.Value.Layout, summaries, childWidth);
                return graph.Summarize(boundary);
            });
            childWidth *= rooms['T'].Layout.Length;
        }

        // The outer T uses its recursive layout even with zero expansions.
        // At this level, one search from all west doors gives the crossing cost.
        var (workshop, exterior) = BuildLayout(rooms['T'].Layout, summaries, childWidth);
        var distances = workshop.ShortestPaths(exterior.Where(port => port.Door.Side == Side.West)
            .Select(port => port.Vertex));
        var shortest = BigInteger.MinusOne;
        foreach (var port in exterior)
        {
            var steps = distances[port.Vertex];
            if (port.Door.Side == Side.East && steps >= 0 && (shortest < 0 || steps < shortest))
            {
                shortest = steps;
            }
        }
        return shortest >= 0 ? shortest : throw new FormatException("The workshop has no west-to-east route.");
    }

    private static RoomSummary SummarizeFloor(string[] floor)
    {
        var width = floor.Length;
        var graph = new Graph();
        graph.AddVertices(width * width);
        var boundary = new List<Boundary>();
        for (var row = 0; row < width; row++)
        {
            for (var column = 0; column < width; column++)
            {
                if (floor[row][column] != '.')
                {
                    continue;
                }

                var tile = row * width + column;
                if (column + 1 < width && floor[row][column + 1] == '.')
                {
                    graph.Connect(tile, tile + 1, BigInteger.One);
                }
                if (row + 1 < width && floor[row + 1][column] == '.')
                {
                    graph.Connect(tile, tile + width, BigInteger.One);
                }

                if (row == 0) boundary.Add(new(new Door(Side.North, column), tile));
                if (column == width - 1) boundary.Add(new(new Door(Side.East, row), tile));
                if (row == width - 1) boundary.Add(new(new Door(Side.South, column), tile));
                if (column == 0) boundary.Add(new(new Door(Side.West, row), tile));
            }
        }
        return graph.Summarize(boundary);
    }

    private static (Graph Graph, List<Boundary> Boundary) BuildLayout(
        string[] layout, Dictionary<char, RoomSummary> summaries, BigInteger childWidth)
    {
        var width = layout.Length;
        var graph = new Graph();
        var placed = new PlacedRoom[width * width];
        var boundary = new List<Boundary>();
        for (var row = 0; row < width; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var cell = row * width + column;
                var room = summaries[layout[row][column]];
                var start = graph.AddVertices(room.Doors.Length);
                placed[cell] = new PlacedRoom(room, start);
                for (var from = 0; from < room.Doors.Length; from++)
                {
                    var door = room.Doors[from];
                    var vertex = start + from;
                    for (var to = from + 1; to < room.Doors.Length; to++)
                    {
                        var cost = room.Distances[from, to];
                        if (cost >= 0)
                        {
                            graph.Connect(vertex, start + to, cost);
                        }
                    }

                    if (door.Side == Side.North && row > 0)
                    {
                        ConnectDoor(graph, vertex, placed[cell - width], new Door(Side.South, door.Offset));
                    }
                    if (door.Side == Side.West && column > 0)
                    {
                        ConnectDoor(graph, vertex, placed[cell - 1], new Door(Side.East, door.Offset));
                    }

                    var offset = door.Side switch
                    {
                        Side.North when row == 0 => column * childWidth,
                        Side.East when column == width - 1 => row * childWidth,
                        Side.South when row == width - 1 => column * childWidth,
                        Side.West when column == 0 => row * childWidth,
                        _ => BigInteger.MinusOne
                    };
                    if (offset >= 0)
                    {
                        boundary.Add(new Boundary(new Door(door.Side, offset + door.Offset), vertex));
                    }
                }
            }
        }
        return (graph, boundary);
    }

    private static void ConnectDoor(Graph graph, int from, PlacedRoom neighbor, Door opposite)
    {
        var door = Array.IndexOf(neighbor.Summary.Doors, opposite);
        if (door >= 0)
        {
            graph.Connect(from, neighbor.Start + door, BigInteger.One);
        }
    }

    private static Dictionary<char, Room> ReadRooms(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var rooms = new Dictionary<char, Room>();
        var index = 0;
        while (index < lines.Length)
        {
            var header = lines[index++];
            if (header.Length != 9 || !header.StartsWith("Room \"", StringComparison.Ordinal) ||
                !header.EndsWith("\":", StringComparison.Ordinal))
            {
                throw new FormatException("Expected a single-character room name.");
            }

            var layout = ReadSquare();
            var floor = ReadSquare();
            if (floor.Any(row => row.Any(tile => tile is not ('.' or '#'))))
            {
                throw new FormatException("Expected walls and floor tiles.");
            }
            rooms.Add(header[6], new Room(layout, floor));
        }

        if (!rooms.TryGetValue('T', out var root) || rooms.Values.Any(room =>
            room.Layout.Length != root.Layout.Length || room.Floor.Length != root.Floor.Length ||
            room.Layout.Any(row => row.Any(name => !rooms.ContainsKey(name)))))
        {
            throw new FormatException("Expected compatible room sizes and defined room names.");
        }
        return rooms;

        string[] ReadSquare()
        {
            if (index >= lines.Length)
            {
                throw new FormatException("Missing room diagram.");
            }
            var size = lines[index].Length;
            if (size > lines.Length - index)
            {
                throw new FormatException("Incomplete room diagram.");
            }
            var rows = lines[index..(index + size)];
            if (rows.Any(row => row.Length != size))
            {
                throw new FormatException("Expected a square room diagram.");
            }
            index += size;
            return rows;
        }
    }

    private enum Side { North, East, South, West }

    private readonly record struct Door(Side Side, BigInteger Offset);
    private readonly record struct Boundary(Door Door, int Vertex);
    private readonly record struct PlacedRoom(RoomSummary Summary, int Start);
    private readonly record struct Edge(int To, BigInteger Cost);
    private sealed record Room(string[] Layout, string[] Floor);
    private sealed record RoomSummary(Door[] Doors, BigInteger[,] Distances);

    private sealed class Graph
    {
        private readonly List<List<Edge>> adjacency = [];

        public int AddVertices(int count)
        {
            var first = adjacency.Count;
            for (var i = 0; i < count; i++)
            {
                adjacency.Add([]);
            }
            return first;
        }

        public void Connect(int from, int to, BigInteger cost)
        {
            adjacency[from].Add(new Edge(to, cost));
            adjacency[to].Add(new Edge(from, cost));
        }

        public RoomSummary Summarize(List<Boundary> boundary)
        {
            var components = FindComponents();
            var doorCount = new int[adjacency.Count];
            foreach (var port in boundary)
            {
                doorCount[components[port.Vertex]]++;
            }

            // A component touching only one door cannot carry a path through
            // the room. Discarding these dead ends keeps the summaries small.
            var ports = boundary.Where(port => doorCount[components[port.Vertex]] > 1).ToArray();
            var distances = new BigInteger[ports.Length, ports.Length];
            for (var from = 0; from < ports.Length; from++)
            {
                var costs = ShortestPaths([ports[from].Vertex]);
                for (var to = from + 1; to < ports.Length; to++)
                {
                    distances[from, to] = distances[to, from] = costs[ports[to].Vertex];
                }
            }
            return new RoomSummary(ports.Select(port => port.Door).ToArray(), distances);
        }

        private int[] FindComponents()
        {
            var components = new int[adjacency.Count];
            Array.Fill(components, -1);
            var pending = new Stack<int>();
            for (var start = 0; start < adjacency.Count; start++)
            {
                if (components[start] >= 0)
                {
                    continue;
                }
                components[start] = start;
                pending.Push(start);
                while (pending.TryPop(out var vertex))
                {
                    foreach (var edge in adjacency[vertex])
                    {
                        if (components[edge.To] < 0)
                        {
                            components[edge.To] = start;
                            pending.Push(edge.To);
                        }
                    }
                }
            }
            return components;
        }

        public BigInteger[] ShortestPaths(IEnumerable<int> starts)
        {
            var costs = new BigInteger[adjacency.Count];
            Array.Fill(costs, BigInteger.MinusOne);
            var queue = new PriorityQueue<int, BigInteger>();
            foreach (var start in starts)
            {
                costs[start] = BigInteger.Zero;
                queue.Enqueue(start, BigInteger.Zero);
            }
            while (queue.TryDequeue(out var vertex, out var distance))
            {
                if (costs[vertex] != distance)
                {
                    continue;
                }
                foreach (var edge in adjacency[vertex])
                {
                    var next = distance + edge.Cost;
                    if (costs[edge.To] < 0 || next < costs[edge.To])
                    {
                        costs[edge.To] = next;
                        queue.Enqueue(edge.To, next);
                    }
                }
            }
            return costs;
        }
    }
}
