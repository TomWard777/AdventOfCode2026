namespace AdventOfCode2026;

public class Day1
{
    public const string _input = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";

    public void Run()
    {
        var input = FileParser.ReadEnumerableFromFile("Day1.txt")
        .Select(str => int.Parse(str))
        .ToArray();

        var test = _input
        .Split("\n\r".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)
        .Select(str => int.Parse(str))
        .ToArray();

        var results = input
        .GroupBy(n => n)
        .OrderBy(g => g.Count())
        .Take(3)
        .Select(g => g.Key);

        Console.WriteLine(results);

        foreach (var n in results)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine(Maths.Product(results));
    }
}
