namespace AdventOfCode2026;

public class Day8
{
    public void Run()
    {
        //RunPart1();
        var seed = "abcde";
        int start = 60, length = 8;

        long part2 = 100000000000000;

        var str = seed;
        Console.WriteLine();

        var k = 1;
        while (true)
        {
            str = Extend(str, k);
            Console.WriteLine(k);

            k++;
            //Console.WriteLine($"Iteration {k} String: {str}");

            if (k > 100)
                break;
            // if (str.Length > start + length)
            // {
            //     break;
            // }
        }

        if(str.Contains("edebcaac"))
        {
            var ind = str.IndexOf("edebcaac");
            Console.WriteLine($"Hey look - {ind}");
        }
        Console.WriteLine(str);
        Console.WriteLine(str.Substring(start - 1, length));
    }

    public void RunPart1()
    {
        var seed = "tqwjdmvk";
        int start = 1622, length = 16;
        var str = seed;
        var k = 1;

        while (true)
        {
            str = Extend(str, k);
            Console.WriteLine(k);
            k++;

            if (str.Length > start + length)
            {
                break;
            }
        }

        Console.WriteLine("\nPart 1 answer:");
        Console.WriteLine(str.Substring(start - 1, length));
    }

    public string Extend(string currentString, int iteration)
    {
        var sub = currentString.Substring(iteration - 1, iteration);
        var subReversed = sub.ToCharArray().Reverse().ToArray();
        return currentString + new string(subReversed);
    }

    public string Extend2(string tail, long iteration)
    {
        //     var substringLength = 
        //     var sub = tail.Substring(iteration - 1, iteration);
        //     var subReversed = sub.ToCharArray().Reverse().ToArray();
        //     return tail + new string(subReversed);
        // }
        return "TODO";
    }
}