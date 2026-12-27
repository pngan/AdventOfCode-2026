namespace AdventOfCode_2026.code;

public class Day02
{
    public const string Day = "02";
    private static readonly List<int> s_input;
    public static int ToDistance(char c) => c switch
    {
        'r' => 6,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(c), $"Not expected colour value: {c}"),
    };

    public static object Input()
    { 
        List<int> input = new();
        var raw = File.ReadLines($"input/2026_{Day}_input.txt");
        foreach (char c in raw.First().Trim())
        {
            input.Add(ToDistance(c));
        }

        return input;
    }

    static Day02()
    {
        s_input = new List<int>();
        var raw = File.ReadLines($"input/2026_{Day}_input.txt");
        s_input.Add(6);
        foreach (char c in raw.First().Trim())
        {
            s_input.Add(ToDistance(c));
        }
    }

    public static object Solve1()
    {
        int distance = 0;
        for (int i = 0; i < s_input.Count - 1; i++)
        {
            int a = s_input[i];
            int b = s_input[i + 1];
            int delta = b-a;
            distance += delta == 0 ? 6 : (delta + 6) % 6;
        }

        return distance;
    }

    public static object Solve2()
    {
        int distance = 0;
        var sorted = s_input.OrderByDescending(x => x).ToArray();
        for (int i = 0; i < sorted.Length - 1; i++)
        {
            int a = sorted[i];
            int b = sorted[i + 1];
            int delta = b - a;
            distance += delta == 0 ? 6 : (delta + 6) % 6;
        }

        return distance;
    }
}