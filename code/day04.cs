using System.Globalization;

namespace AdventOfCode_2026.code;

public class Day04
{
    public const string Day = "04";
    public static IEnumerable<string> Input()
    {
        var input = File.ReadLines($"input/2026_{Day}_input.txt")
            .Where(l => !string.IsNullOrEmpty(l));

        return input;
    }

    public static object Solve1()
    {
        var input = Input();
        int result = 0;
        foreach (var item in input)
        {
            int len = MinimumPrinterPattern(item);
            result += len;
        }

        return result;
    }

    private static int MinimumPrinterPattern(string item)
    {
        int patternLength = 0;

    longerPattern:

        patternLength++;
        char[] pattern = new char[patternLength];
        Array.Fill(pattern, '?');

        int i = -1;

        foreach (var c in item)
        {
            i++;
            if (c == '?') continue;
            int j = i % patternLength;
            if (pattern[j] == '?')
                pattern[j] = c; // Mark pattern at pos j for char c
            else if (pattern[j] == c)
                continue; // Pattern at pos j is already marked for c
            else
            {
                goto longerPattern; // Intractable pattern, go one longer
            }
        }

        return patternLength;
    }

    public static object Solve2()
    {
        var input = String.Concat(Input());
        int result = MinimumPrinterPattern(input);
        return result;
    }
}