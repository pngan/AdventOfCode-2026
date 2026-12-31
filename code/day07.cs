using System.Text.RegularExpressions;

using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

using RawMatrix = System.Collections.Generic.List<(int row, int col, double val)>;

namespace AdventOfCode_2026.code;

public class Day07
{
    public const string Day = "07";
    public static (SparseMatrix Asparse, Vector<double> bx, Vector<double> by, int resultIdx) Input(string startNode)
    {
        var input = File.ReadLines($"input/2026_{Day}_input.txt")
            .Where(l => !string.IsNullOrEmpty(l))
            .ToList();

        // Construct entire graph, verbatim
        Dictionary<string, List<string>> graph = new();
        foreach (var row in input)
        {
            var locations = Regex.Matches(row, @"\b[A-Z]{1,}\b")
                .Select(m => m.Value)
                .ToArray();
            var node = locations[0];
            graph.TryAdd(node, []);
            graph[node].AddRange(locations.AsSpan(1));
        }

        HashSet<string> participatingNodes = new();
        // Use BFS start at SHOVEL and find all connected
        // locations
        Queue<string> q = new();
        q.Enqueue(startNode);
        participatingNodes.Add(startNode);

        while (q.Any())
        {
            var curr = q.Dequeue();
            bool added = participatingNodes.Add(curr);

            if (graph.TryGetValue(curr, out var dependent))
            {
                dependent.ForEach(n => q.Enqueue(n));
            }

            // For part2, but also works for part 1.
            // Enqueue values for which PSV is also a dependent
            foreach (var codependent in
                     graph.Where(n
                         => n.Value.Contains(curr)))
            {
                if (!participatingNodes.Contains(codependent.Key))
                    q.Enqueue(codependent.Key);
            }
        }
        // Set up matrix. Only add participating rows
        Dictionary<string, int> nodeIndex = [];
        foreach (var (index, node) in participatingNodes.Index())
        {
            nodeIndex[node] = index;
        }

        RawMatrix Asparse = new();
        int matrixSize = nodeIndex.Count;
        var rhsr = new double[input.Count];
        var rhsc = new double[input.Count];

        int idx = -1;
        foreach (var inp in input)
        {
            string[] tokens = inp.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
            if (!nodeIndex.ContainsKey(tokens[0]))
                continue; // ignore non-participating nodes in input

            idx++;
            switch (tokens)
            {
                // eg A is at 10606,13707
                case [var node, "is", "at", var r, var c]:
                    {
                        Asparse.Add((idx, nodeIndex[node], 1));
                        rhsr[idx] = int.Parse(r);
                        rhsc[idx] = int.Parse(c);
                        break;
                    }
                // eg B is +17,-161 from A
                case [var dest, "is", var r, var c, "from", var source]:
                    {
                        Asparse.Add((idx, nodeIndex[dest], 1));
                        Asparse.Add((idx, nodeIndex[source], -1));
                        rhsr[idx] = int.Parse(r);
                        rhsc[idx] = int.Parse(c);
                        break;
                    }
                //eg SHOVEL is between F and C
                case [var dest, "is", "between", var x, "and", var y]:
                    {
                        Asparse.Add((idx, nodeIndex[dest], 1));
                        Asparse.Add((idx, nodeIndex[x], -0.5));
                        Asparse.Add((idx, nodeIndex[y], -0.5));
                        rhsr[idx] = 0;
                        rhsc[idx] = 0;
                        break;
                    }

                default:
                    Console.WriteLine("Unrecognized expression");
                    break;
            }
        }

        // Many referenced nodes are never defined, so there are fewer equations
        // than unknowns. The matrix must be (equations x unknowns), not square,
        // otherwise it contains all-zero rows and is singular.
        int equationCount = idx + 1;
        var A = SparseMatrix.OfIndexed(equationCount, matrixSize, Asparse);
        var bx = Vector<double>.Build.Dense(rhsr[..equationCount]);
        var by = Vector<double>.Build.Dense(rhsc[..equationCount]);
        return (A, bx, by, nodeIndex[startNode]);
    }

    public static object Solve1Ex()
    {
        var Asparse = new List<(int row, int col, double val)>();
        Asparse.Add((0, 0, 1));
        Asparse.Add((0, 3, -0.5));
        Asparse.Add((0, 6, -0.5));
        Asparse.Add((1, 1, 1));
        Asparse.Add((2, 1, -1));
        Asparse.Add((2, 2, 1));
        Asparse.Add((3, 3, 1));
        Asparse.Add((3, 4, -1));
        Asparse.Add((4, 4, 1));
        Asparse.Add((4, 2, -0.5));
        Asparse.Add((4, 5, -0.5));
        Asparse.Add((5, 5, 1));
        Asparse.Add((6, 6, 1));

        int matrixSize = 7;
        double[] bx_raw = [0, 10606, 17, -91, 0, 10379, 9960];
        double[] by_raw = [0, 13707,-161,60,0,13888,13817];

        SparseMatrix A = SparseMatrix.OfIndexed(matrixSize, matrixSize, Asparse);
        Vector<double> bx = Vector<double>.Build.Dense(bx_raw);
        var by = Vector<double>.Build.Dense(by_raw);

        // Solve A * x = b
        Vector<double> xx = A.Solve(bx);
        Vector<double> xy = A.Solve(by);

        Console.WriteLine(string.Join(", ", xx));
        Console.WriteLine(string.Join(", ", xy));
        return 0;
    }

    public static object Solve1()
    {
        var (A,bx,by, resultIdx) = Input("SHOVEL");
        // Part 1 is a completely determined system:
        // Number of unknowns = number of equation,
        // So us LU decomposition to solve A x = b
        Vector<double> xx = A.Solve(bx);
        Vector<double> xy = A.Solve(by);

        return $"{xx[resultIdx]},{xy[resultIdx]}";
    }

    // Note: This is an AI answer. I did not know a. that 
    // the system was underdetermined; and if I did not,
    // I would not have thought that it was solvable. This
    // algebra is beyond me.
    public static object Solve2()
    {
        var (A, bx, by, resultIdx) = Input("X");
        // The system is underdetermined (rank-deficient), so LU gives NaN.
        // The pseudo-inverse gives the minimum-norm solution x = A⁺b; X is uniquely
        // determined by the equations, so its value is the same in every solution.
        var pinv = DenseMatrix.OfMatrix(A).PseudoInverse();
        Vector<double> xx = pinv * bx;
        Vector<double> xy = pinv * by;

        return $"{Math.Round(xx[resultIdx])},{Math.Round(xy[resultIdx])}";
    }
}