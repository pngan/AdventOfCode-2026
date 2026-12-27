namespace AdventOfCode_2026.code;

using Entry = (int idx, int count);
public class Day01
{
    public const string Day = "01";

    public static object Input() =>
        File.ReadLines($"input/2026_{Day}_input.txt")
            .Where(x => x.Length > 0)
            .Select(x => int.Parse(x))
            .ToArray();

    public static object Solve1()
    {
        var c = new Entry[1000];
        for (int i = 0; i < 1000; i++)
            c[i].idx = i;
        foreach (int inp in (Input() as int[])!)
            c[inp].count++;

        var o = c.OrderByDescending(x => x.count).Where(x => x.count > 0).ToArray();

        return o.Take(3).Aggregate(1, (acc, x) => acc * x.idx);
    }

    public static object Solve2()
    {
        var c = new Entry[1000];
        for (int i = 0; i < 1000; i++)
            c[i].idx = i;
        foreach (int inp in (Input() as int[])!)
            c[inp].count++;

        var o = c.OrderBy(x => x.count).Where(x=>x.count>0).ToArray();

        return o.Take(3).Aggregate(1, (acc, x) => acc * x.idx);
    }
}