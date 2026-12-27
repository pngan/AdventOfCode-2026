namespace AdventOfCode_2026.utilities.image;

public class CharImage2(int rows, int cols) : Image2<char>(rows, cols)
{
    public CharImage2(CharImage2 old) : this(old.ROWS, old.COLS)
    {
        for (int r = 0; r < ROWS; r++)
        {
            for (int c = 0; c < COLS; c++)
            {
                this[(r, c)] = old[(r,c)];
            }
        }
    }

    public static CharImage2 Parse(IEnumerable<string> input)
    {
        IEnumerable<string> enumerable = input as string[] ?? input.ToArray();
        int rows = enumerable.Count();
        int cols = enumerable.First().Length;
        CharImage2 result = new(rows,cols);

        int r = 0;
        foreach (var row in enumerable)
        {
            int c = 0;
            foreach (var ch in row)
            {
                result[(r, c)] = ch;
                c++;
            }
            r++;
        }
        return (CharImage2) result;
    }

    public void DrawMap(Dictionary<char, ConsoleColor>? colorMap = null)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        
        for (int r = 0; r < ROWS; r++)
        {
            for (int c = 0; c < COLS; c++)
            {
                char ch = this[(r, c)];
                
                if (colorMap != null && colorMap.TryGetValue(ch, out ConsoleColor color))
                {
                    Console.ForegroundColor = color;
                }
                
                Console.Write(ch);
                
                if (colorMap != null)
                {
                    Console.ForegroundColor = originalColor;
                }
            }
            Console.WriteLine();
        }
        
        Console.ForegroundColor = originalColor;
    }
}
