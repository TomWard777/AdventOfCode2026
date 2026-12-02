namespace AdventOfCode2026;

public class Day2
{
    public const string _sequence = "roygbvroygbv";
    //public readonly char[] _sequence = "roygbvroygbv".ToCharArray();

    public void Run()
    {
        //var program = "roygbvroygbvroygbv";
        var program = FileParser.ReadMultilineStringFromFile("Day2.txt");
        var sum = 0;

        var residue = string.Empty;

        foreach (var colour in "rvbgyo")
        {
            var ct = StringHelper.GetCharCount(program, colour);
            Console.WriteLine($"{colour} {ct}");

            if (ct > 0)
            {
                sum += 6 * (ct - 1);
                residue += colour;
            }
        }

        Console.WriteLine($"\nResidue: {residue}");

        var current = 'r';
        var total = 0;

        foreach (var ch in residue)
        {
            var d = GetDistance(current, ch);
            current = ch;
            total += d;
        }

        Console.WriteLine($"\nMain part total: {sum}");
        Console.WriteLine($"Residue total: {total}");
        Console.WriteLine($"Final answer: {total + sum}");
    }

    public int GetDistance(char current, char next)
    {
        if (current == next)
        {
            return 6;
        }

        var startIndex = _sequence.IndexOf(current);
        return _sequence.Substring(startIndex).IndexOf(next);
    }
}