namespace AdventOfCode_2026.code;

public class Day05
{
    private const bool Debugoutput = false;
    public const string Day = "05";
    public static int Input()
    {
        var input = File.ReadLines($"input/2026_{Day}_input.txt");
        var numberButtons = input.First().Split(' ').Length;


        return numberButtons;
    }

    public static object Solve1() 
        => SumButtonPresses(maxButtonPresses: 3);

    public static object Solve2() 
        => SumButtonPresses(buttonLimit: 10000);

    private static object SumButtonPresses(int? maxButtonPresses = null, long? buttonLimit = null)
    {
        var numberButtons = Input();
        HashSet<long> visited = [];

        Queue<List<long>> q = new();
        q.Enqueue([]);

        while (q.Any())
        {
            var buttons = q.Dequeue();
            long buttonResult = 0L;
            foreach (var button in buttons)
            {
                buttonResult = ApplyButton(buttonResult, button);
            }
            DebugWriteLine($": {buttonResult}");

            if (buttonResult >= buttonLimit)
                continue; 

            if (!visited.Add(buttonResult))
                continue;

            if (maxButtonPresses.HasValue && buttons.Count == maxButtonPresses.Value)
                continue;
            for (long i = 0; i < numberButtons; i++)
                q.Enqueue([.. buttons, i]);
        }

        return visited.Sum();
    }

    // Hard coded my input
    private static long ApplyButton(long value, long button)
    {
        return button switch
        {
            0 => AppendDigit(value, 1),
            1 => MultiplyBy(value, 6),
            2 => AppendDigit(value, 8),
            3 => SwapDigit(value, 0, 5),
            4 => DivideBy(value, 3),
            5 => ToOct(value),
            6 => Bksp(value),
            7 => SwapDigit(value, 1, 9),
            8 => MultiplyBy(value, 7),
            _ => throw new Exception("unknown button")
        };
    }

    private static long AppendDigit(long value, long newDigit)
    {
        DebugWrite($"[{newDigit}]");
        return value * 10 + newDigit;
    }

    private static long MultiplyBy(long value, long factor)
    {
        DebugWrite($"[*{factor}]");
        return value * factor;
    }

    private static long DivideBy(long value, long denominator)
    {
        DebugWrite($"[/{denominator}]");
        return value / denominator;
    }

    private static long ToOct(long value)
    {
        DebugWrite("[oct]");
        return long.Parse(Convert.ToString(value, 8));
    }

    private static long Bksp(long value)
    {
        DebugWrite("[bksp]");
        return value / 10;
    }

    private static long SwapDigit(long value, long before, long after)
    {
        DebugWrite($"[{before}>{after}]");
        if (value == 0 && before == 0)
            return after;
        long result = 0L;
        var digits = DeconstructSequence(value);
        foreach (long d in digits)
        {
            result *= 10;
            result += d==before ? after : d;
        }

        return result;
    }

    private static void DebugWrite(string s)
    {
        if (Debugoutput)
            Console.Write(s);
    }

    private static void DebugWriteLine(string s)
    {
        if (Debugoutput)
            Console.WriteLine(s);
    }

    private static List<long> DeconstructSequence(long sequence)
    {
        List<long> result = [];
        while (sequence > 0)
        {
            long next = sequence / 10;
            result.Add(sequence-next*10);
            sequence = next;
        }

        result.Reverse();
        return result;
    }
}