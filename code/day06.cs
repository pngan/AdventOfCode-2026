

using System.Numerics;

using AdventOfCode_2026.utilities.numeric;

namespace AdventOfCode_2026.code;
using Graph = Dictionary<int, HashSet<int>>;
public class Day06
{
    public const string Day = "06";

    static readonly List<Dictionary<int, int>> s_distances = new();

    public static (Graph whole, List<int> corners) Input()
    {
        Graph whole = new();
        var input = 
            File.ReadLines($"input/2026_{Day}_input.txt")
                .Where(l => !string.IsNullOrEmpty(l));
        foreach (var l in input)
        {
            var parts = l.Split('-');
            int key = int.Parse(parts[0]);
            var inValues = parts[1].Split(',').Select(x => int.Parse(x));
            if (!whole.ContainsKey(key))
            {
                whole[key] = [];
            }

            var values = whole[key];
            foreach (var node in inValues)
            {
                values.Add(node);

                // Add reverse edges
                if (!whole.ContainsKey(node))
                {
                    whole[node] = [];
                }

                whole[node].Add(key);
            }
        }

        var corners = whole.Where(p => p.Value.Count == 2)
            .Select(x => x.Key)
            .ToList();

        return (whole, corners);
    }

    public static object Solve1()
    {
        (Graph whole, List<int> corners) = Input(); 
        foreach (int c in corners)
        {
            var dist = DistanceFrom(whole, c);
            s_distances.Add(dist);
        }

        bool[] matchedDistance = new bool[whole.Keys.Max()];
        Array.Fill(matchedDistance, true);
        // Find the node with the same value
        for (int i = 1; i < s_distances.Count; i++)
        {
            foreach (var d in s_distances[i])
            {
                if (d.Value != s_distances[0][d.Key] &&
                    matchedDistance[d.Key-1])
                    matchedDistance[d.Key-1] = false;
            }
        }

        var centre = matchedDistance.IndexOf(true);
        return centre+1;
    }

    private static Dictionary<int, int> DistanceFrom(Graph graph, int start)
    {
        Queue<int> q = new();
        Dictionary<int, int> dist = new();
        q.Enqueue(start);
        dist[start] = 0;

        while (q.Any())
        {
            var curr = q.Dequeue();
            foreach (var adj in graph[curr])
            {
                // if already visited, exit
                if (dist.TryGetValue(adj, out int _))
                    continue;

                // enqueue adj with distance
                q.Enqueue(adj);
                dist[adj] = dist[curr]+1;
            }
        }
        return dist;
    }



    public static object Solve2()
    {
        var id1 = 1;
        var id2 = 2;
        var id3 = 3;

        // Use coordinates defined by the Manhattan distance
        // with respect to corner 2 and 1.
        var p1 = new Vector2(s_distances[2][id1], s_distances[1][id1]);
        var p2 = new Vector2(s_distances[2][id2], s_distances[1][id2]);
        var p3 = new Vector2(s_distances[2][id3], s_distances[1][id3]);

        // Mapped-to points given the puzzle
        var q1 = new Vector2(47, 30);
        var q2 = new Vector2(29, 59);
        var q3 = new Vector2(56, 35);

        Matrix3x2 transform = AffineTransform.FromTrianglePairs(p1, p2, p3, q1, q2, q3);

        // Transform the point id2026
        var id2026 = 2026;
        Vector2 testPoint = new Vector2(s_distances[2][id2026], s_distances[1][2026]);
        Vector2 mappedPoint = Vector2.Transform(testPoint, transform);

        return $"{mappedPoint.X},{mappedPoint.Y}";
    }
}