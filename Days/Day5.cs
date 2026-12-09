namespace AdventOfCode2026;

public class Day5
{
    // We always have [oct] and [bksp] too
    // private readonly string _test = "[9] [*9] [/2] [1->9]";
    // private readonly string _input = "[4] [*9] [6] [/2] [1->9] [*7] [0->9]";

    public void Run()
    {
        var results = new List<int> { 0 };
        var limit = 30;
        var total = 0;

        for (var k = 1; k <= limit; k++)
        {
            results.AddRange(GetImagesUnderAllButtons(results));
            results = results.Distinct().ToList();

            var newTotal = results.Sum();
            if(newTotal == total)
                break;
            
            total = newTotal;
            Console.WriteLine($"Finished iteration {k} with current total {total}");
        }

        Console.WriteLine($"\nFound {results.Count} different outputs with total = {results.Sum()}");
    }

    public List<int> GetImagesUnderAllButtons(List<int> inputs)
    {
        var outputs = new List<int>();

        foreach (var n in inputs)
        {
            outputs.AddRange(GetImagesUnderAllButtons(n));
        }

        return outputs.Distinct().ToList();
    }

    public List<int> GetImagesUnderAllButtons(int n)
    {
        // Use different list of maps for test and actual.
        //var outputs = new List<int> { Append(n, 9), n * 9, n / 2, MapDigit(n, '1', '9'), Oct(n), Bksp(n) };
        var outputs = new List<int> { Append(n, 4), Append(n, 6), n * 9, n*7, n / 2, MapDigit(n, '0', '9'), MapDigit(n, '1', '9'), Oct(n), Bksp(n) };

        return outputs.Where(m => m < 10000).ToList();
    }

    public int Append(int n, int a) => 10 * n + a;

    public int MapDigit(int n, char From, char To) => int.Parse(n.ToString().Replace(From, To));

    public int Oct(int n) => int.Parse(Convert.ToString(n, 8));

    public int Bksp(int n) => n < 10 ? 0 : n / 10;
}