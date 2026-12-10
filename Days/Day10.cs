using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Days;

internal static class Day10
{
    public static string Part1(string input) => Solve(input, MinimumInstructions);

    public static string Part2(string input) => Solve(input, MinimumBroadcasts);

    private static string Solve(string input, Func<Region, long> minimum)
    {
        var product = BigInteger.One;
        foreach (var rows in ReadRegions(input))
        {
            product *= minimum(ParseRegion(rows));
        }
        return product.ToString(CultureInfo.InvariantCulture);
    }

    private static long MinimumInstructions(Region region)
    {
        var costs = new int[region.Robots.Count, region.Shelters.Count];
        for (var robot = 0; robot < region.Robots.Count; robot++)
        {
            var distances = DistancesFrom(region.Moves, [region.Robots[robot]]);
            for (var shelter = 0; shelter < region.Shelters.Count; shelter++)
            {
                costs[robot, shelter] = distances[region.Shelters[shelter]];
            }
        }

        // With interchangeable robots, paths in a minimum assignment form a flow.
        // Remove any cycles, then move a robot along a remaining edge into an
        // empty tile. Acyclic flow can always be executed in this way.
        return MinimumAssignment(costs);
    }

    private static int[] DistancesFrom(int[][] moves, IEnumerable<int> starts)
    {
        var distances = new int[moves.Length];
        Array.Fill(distances, -1);
        var queue = new Queue<int>();
        foreach (var start in starts)
        {
            distances[start] = 0;
            queue.Enqueue(start);
        }
        while (queue.TryDequeue(out var tile))
        {
            foreach (var next in moves[tile])
            {
                if (distances[next] < 0)
                {
                    distances[next] = distances[tile] + 1;
                    queue.Enqueue(next);
                }
            }
        }
        return distances;
    }

    private static long MinimumAssignment(int[,] costs)
    {
        var robots = costs.GetLength(0);
        var shelters = costs.GetLength(1);
        var robotPotential = new long[robots + 1];
        var shelterPotential = new long[shelters + 1];
        var assignedRobot = new int[shelters + 1];
        var predecessor = new int[shelters + 1];

        // Extend the matching one robot at a time with the Hungarian algorithm.
        // Shelter zero is the starting point of each augmenting path.
        for (var robot = 1; robot <= robots; robot++)
        {
            assignedRobot[0] = robot;
            var visited = new bool[shelters + 1];
            var distance = new long[shelters + 1];
            Array.Fill(distance, long.MaxValue);
            var shelter = 0;
            do
            {
                visited[shelter] = true;
                var currentRobot = assignedRobot[shelter];
                var delta = long.MaxValue;
                var nextShelter = 0;
                for (var candidate = 1; candidate <= shelters; candidate++)
                {
                    if (visited[candidate])
                    {
                        continue;
                    }

                    var cost = costs[currentRobot - 1, candidate - 1];
                    if (cost >= 0)
                    {
                        var reducedCost = cost - robotPotential[currentRobot] - shelterPotential[candidate];
                        if (reducedCost < distance[candidate])
                        {
                            distance[candidate] = reducedCost;
                            predecessor[candidate] = shelter;
                        }
                    }
                    if (distance[candidate] < delta)
                    {
                        delta = distance[candidate];
                        nextShelter = candidate;
                    }
                }

                if (nextShelter == 0)
                {
                    throw new FormatException("The region has no reachable shelter assignment.");
                }

                for (var candidate = 0; candidate <= shelters; candidate++)
                {
                    if (visited[candidate])
                    {
                        robotPotential[assignedRobot[candidate]] += delta;
                        shelterPotential[candidate] -= delta;
                    }
                    else if (distance[candidate] != long.MaxValue)
                    {
                        distance[candidate] -= delta;
                    }
                }
                shelter = nextShelter;
            } while (assignedRobot[shelter] != 0);

            do
            {
                var previous = predecessor[shelter];
                assignedRobot[shelter] = assignedRobot[previous];
                shelter = previous;
            } while (shelter != 0);
        }

        return -shelterPotential[0];
    }

    private static long MinimumBroadcasts(Region region)
    {
        var start = region.Robots.ToArray();
        var toShelter = DistancesFrom(region.Moves, region.Shelters);
        var (patterns, sharedArea) = BuildPairDistances(region);
        var queue = new PriorityQueue<(int[] Positions, int Steps), (int Total, int Remaining)>();
        var bestSteps = new Dictionary<int[], int>(new PositionComparer());
        Enqueue(start, 0);
        while (queue.TryDequeue(out var state, out var priority))
        {
            if (state.Steps != bestSteps[state.Positions])
            {
                continue;
            }
            if (priority.Remaining == 0)
            {
                return state.Steps;
            }

            for (var direction = 0; direction < 4; direction++)
            {
                var next = Broadcast(region.Moves, state.Positions, direction, sharedArea);
                Enqueue(next, state.Steps + 1);
            }
        }
        throw new FormatException("No broadcast sequence reaches the shelters.");

        void Enqueue(int[] positions, int steps)
        {
            if (bestSteps.TryGetValue(positions, out var known) && known <= steps)
            {
                return;
            }

            var remaining = 0;
            foreach (var position in positions)
            {
                var distance = toShelter[position];
                if (distance < 0)
                {
                    return;
                }
                remaining = Math.Max(remaining, distance);
            }
            foreach (var pattern in patterns)
            {
                var first = pattern.First.LocalTile[positions[pattern.First.Robot]];
                var second = pattern.Second.LocalTile[positions[pattern.Second.Robot]];
                var distance = pattern.Distances[first * pattern.Second.Incoming.Length + second];
                if (distance < 0)
                {
                    return;
                }
                remaining = Math.Max(remaining, distance);
            }

            bestSteps[positions] = steps;
            queue.Enqueue((positions, steps), (steps + remaining, remaining));
        }
    }

    private static int[] Broadcast(int[][] moves, int[] positions, int direction, bool sharedArea)
    {
        var nextPositions = new int[positions.Length];
        for (var robot = 0; robot < positions.Length; robot++)
        {
            var tile = positions[robot];
            var next = moves[tile][direction];
            if (sharedArea)
            {
                // A line of robots can advance if its front robot can move.
                var front = tile;
                while (moves[front][direction] != front &&
                    Array.IndexOf(positions, moves[front][direction]) >= 0)
                {
                    front = moves[front][direction];
                }
                if (moves[front][direction] == front)
                {
                    next = tile;
                }
            }
            nextPositions[robot] = next;
        }
        return nextPositions;
    }

    private static (List<PairDistances> Patterns, bool SharedArea) BuildPairDistances(Region region)
    {
        var isolated = new List<RobotArea>();
        var sharedArea = false;
        for (var robot = 0; robot < region.Robots.Count; robot++)
        {
            var distances = DistancesFrom(region.Moves, [region.Robots[robot]]);
            if (region.Robots.Count(start => distances[start] >= 0) > 1)
            {
                sharedArea = true;
                continue;
            }

            var tiles = Enumerable.Range(0, distances.Length).Where(tile => distances[tile] >= 0).ToArray();
            var localTile = new int[distances.Length];
            for (var index = 0; index < tiles.Length; index++)
            {
                localTile[tiles[index]] = index;
            }

            var incoming = new int[tiles.Length][][];
            for (var index = 0; index < tiles.Length; index++)
            {
                var tile = tiles[index];
                incoming[index] = new int[4][];
                for (var direction = 0; direction < 4; direction++)
                {
                    // A reverse step can come from the opposite neighbor, or
                    // from this tile itself when the broadcast hits a wall.
                    var previous = region.Moves[tile][3 - direction];
                    var steps = new List<int>(2);
                    if (previous != tile)
                    {
                        steps.Add(localTile[previous]);
                    }
                    if (region.Moves[tile][direction] == tile)
                    {
                        steps.Add(index);
                    }
                    incoming[index][direction] = steps.ToArray();
                }
            }

            var shelters = region.Shelters.Where(tile => distances[tile] >= 0)
                .Select(tile => localTile[tile]).ToArray();
            isolated.Add(new RobotArea(robot, localTile, incoming, shelters));
        }

        var patterns = new List<PairDistances>();
        for (var first = 0; first < isolated.Count; first++)
        {
            for (var second = first + 1; second < isolated.Count; second++)
            {
                var a = isolated[first];
                var b = isolated[second];
                // Cap auxiliary tables. Omitting a pair only weakens the search bound.
                if ((long)a.Incoming.Length * b.Incoming.Length <= 2_000_000)
                {
                    patterns.Add(new PairDistances(a, b, ReverseDistances(a, b)));
                }
            }
        }
        return (patterns, sharedArea);
    }

    private static int[] ReverseDistances(RobotArea first, RobotArea second)
    {
        // Any complete sequence must also solve each isolated pair. Reverse BFS
        // gives the exact length for that pair from every reachable position.
        var stride = second.Incoming.Length;
        var distances = new int[first.Incoming.Length * stride];
        Array.Fill(distances, -1);
        var queue = new Queue<int>();
        foreach (var a in first.Shelters)
        {
            foreach (var b in second.Shelters)
            {
                var goal = a * stride + b;
                distances[goal] = 0;
                queue.Enqueue(goal);
            }
        }

        while (queue.TryDequeue(out var pair))
        {
            var a = pair / stride;
            var b = pair % stride;
            for (var direction = 0; direction < 4; direction++)
            {
                foreach (var previousA in first.Incoming[a][direction])
                {
                    foreach (var previousB in second.Incoming[b][direction])
                    {
                        var previous = previousA * stride + previousB;
                        if (distances[previous] < 0)
                        {
                            distances[previous] = distances[pair] + 1;
                            queue.Enqueue(previous);
                        }
                    }
                }
            }
        }
        return distances;
    }

    private static IEnumerable<string[]> ReadRegions(string input)
    {
        var rows = new List<string>();
        foreach (var line in input.Split('\n', StringSplitOptions.TrimEntries))
        {
            if (line.Length > 0)
            {
                rows.Add(line);
            }
            else if (rows.Count > 0)
            {
                yield return rows.ToArray();
                rows.Clear();
            }
        }
        if (rows.Count > 0)
        {
            yield return rows.ToArray();
        }
    }

    private static Region ParseRegion(string[] rows)
    {
        var width = rows[0].Length;
        var stride = width + 2;
        var tiles = new int[stride * (rows.Length + 2)];
        Array.Fill(tiles, -1);
        var positions = new List<int>();
        var robots = new List<int>();
        var shelters = new List<int>();
        for (var row = 0; row < rows.Length; row++)
        {
            if (rows[row].Length != width)
            {
                throw new FormatException("Expected a rectangular region.");
            }

            for (var column = 0; column < width; column++)
            {
                var position = (row + 1) * stride + column + 1;
                var tile = positions.Count;
                switch (rows[row][column])
                {
                    case '#': continue;
                    case '@': robots.Add(tile); break;
                    case 'S': shelters.Add(tile); break;
                    case '.': break;
                    default: throw new FormatException("Unknown region tile.");
                }
                tiles[position] = tile;
                positions.Add(position);
            }
        }

        int[] offsets = [-stride, -1, 1, stride];
        var moves = new int[positions.Count][];
        for (var tile = 0; tile < positions.Count; tile++)
        {
            moves[tile] = new int[offsets.Length];
            for (var direction = 0; direction < offsets.Length; direction++)
            {
                var next = tiles[positions[tile] + offsets[direction]];
                moves[tile][direction] = next >= 0 ? next : tile;
            }
        }

        return new Region(moves, robots, shelters);
    }

    private sealed record Region(int[][] Moves, List<int> Robots, List<int> Shelters);

    private sealed record RobotArea(int Robot, int[] LocalTile, int[][][] Incoming, int[] Shelters);

    private sealed record PairDistances(RobotArea First, RobotArea Second, int[] Distances);

    private sealed class PositionComparer : IEqualityComparer<int[]>
    {
        public bool Equals(int[]? first, int[]? second) => first.AsSpan().SequenceEqual(second);

        public int GetHashCode(int[] positions)
        {
            var hash = new HashCode();
            foreach (var position in positions)
            {
                hash.Add(position);
            }
            return hash.ToHashCode();
        }
    }
}
