namespace AdventOfCode2026;

public class Day4
{
    private readonly List<string> _testList;

    public Day4()
    {
        _testList = new List<string>()
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????","???"
        };
    }

    public void Run()
    {
        // PART 1
        var input = FileParser.ReadEnumerableFromFile("Day4.txt");
        //var input = _testList;

        var total = 0;

        foreach (var pattern in input)
        {
            var n = GetNumberOfInstructionsNeeded(pattern);
            total += n;
        }

        Console.WriteLine($"Part 1 result = {total}");

        // PART 2
        var bigPattern = FileParser.ReadMultilineStringFromFile("Day4.txt").ReplaceLineEndings("");
        var result = GetNumberOfInstructionsNeeded(bigPattern);
        
        Console.WriteLine($"Part 2 result = {result}");
    }

    public int GetNumberOfInstructionsNeeded(string pattern)
    {
        pattern = pattern.Trim('?');
        var colours = GetDistinctColours(pattern);

        if (colours.Length < 2)
        {
            return 1;
        }

        if (pattern.Length == colours.Length)
        {
            return pattern.Length;
        }

        if (!pattern.Contains('?'))
        {
            return RemoveRepetitions(pattern).Length;
        }

        var gaps = GetDistinctLetterGaps(pattern);

        // foreach (var g in gaps)
        //     Console.WriteLine(g);

        var periodGuess = colours.Length;

        do
        {
            var periodGuessDividesAGap = gaps.Any(gap => gap % periodGuess == 0);

            if (!periodGuessDividesAGap)
            {
                break;
            }

            periodGuess++;
        }
        while (true);

        return periodGuess;
    }

    public string RemoveRepetitions(string pattern)
    {
        // This method is intended for a pattern with NO QUESTION MARKS!
        // If the first n characters of the pattern can be repeated to generate the rest
        // (possibly running over at the end) then return only the leading n.
        for (int n = 1; n < pattern.Length; n++)
        {
            var subStr = pattern.Substring(0, n);
            var numberOfReps = (pattern.Length / n) + 1;

            var bigString = StringHelper.Repeat(pattern.Substring(0, n), numberOfReps);

            if (bigString.Contains(pattern))
            {
                return subStr;
            }
        }

        return pattern;
    }

    public int[] GetDistinctLetterGaps(string pattern)
    {
        var length = pattern.Length;
        var gaps = new List<int>();

        for (int i = 0; i < length - 1; i++)
        {
            for (int j = i + 1; j < length; j++)
            {
                if (pattern[i] != '?' && pattern[j] != '?' && pattern[i] != pattern[j])
                {
                    // If we identify a gap between two distinct colours like this, what it means is:
                    // The period cannot divide the gap length. 
                    gaps.Add(j - i);
                }
            }
        }

        gaps.Sort();
        return gaps.ToArray();
    }

    public char[] GetDistinctColours(string pattern)
    {
        return pattern.ToCharArray()
        .Where(ch => ch != '?')
        .Distinct()
        .ToArray();
    }
}