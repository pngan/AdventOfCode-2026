using System.Security.Cryptography;

using AdventOfCode_2026.utilities.image;

using AdventureOfCode.Utilities.Image;

namespace AdventOfCode_2026.code;

public class Day03
{
    public const string Day = "03";

    public static CharImage2 Input() =>
        CharImage2.Parse(
            File.ReadLines($"input/2026_{Day}_input.txt")
            .Where(l => !string.IsNullOrEmpty(l)));

    public static object Solve1()
    {
        var im = Input();
        int count = 0;
        for (int r = 0; r < im.ROWS - 1; r++)
        {
            for (int c = 0; c < im.COLS - 1; c++)
            {
                if (im[(r, c)] == '#')
                {
                    var tl = (r, c);
                    for (int r2 = r + 1; r2 < im.ROWS; r2++)
                    {
                        if (im[(r2, c)] == '#')
                        {
                            // Found top-left and bottom-left points. 
                            // Now look for top-right and bottom-right corners.
                            int delta = r2 - r;

                            var tr = tl.Add((0, delta));
                            var br = tl.Add((delta, delta));

                            if (im.InBounds(tr) && im[tr] == '#'
                                                && im.InBounds(br) && im[br] == '#')
                                count++;
                        }
                    }
                }
            }
        }

        return count;
    }

    public static object Solve2()
    {
        var im = Input();
        int count = 0;
        for (int r = 0; r < im.ROWS - 1; r++)
        {
            for (int c = 0; c < im.COLS - 1; c++)
            {
                if (im[(r, c)] == '#')
                {
                    var p1 = (r, c);
                    for (int r2 = r; r2 < im.ROWS; r2++)
                    {
                        for (int c2 = c+1; c2 < im.COLS; c2++)
                        {
                            if (p1 == (r2, c2))
                                continue;
                            if (im[(r2, c2)] == '#')
                            {
                                // Found p1 and p2 points. 
                                // Now look for p3 and p4 corners.
                                var p2 = (r2, c2);
                                var delta = p2.Subtract(p1);
                                var p3 = p2.Add(delta.Rot270());
                                var p4 = p3.Add(delta.Rot180());

                                if (im.InBounds(p3) && im[p3] == '#'
                                                    && im.InBounds(p4) && im[p4] == '#')
                                {
                                    count++;
                                }
                            }
                        }
                    }
                }
            }
        }

        return count;
    }
}