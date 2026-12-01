namespace AdventOfCode2026;

public static class FileParser
{
    public static string ReadMultilineStringFromFile(string fileName)
    {
        var path = GetFilePath(fileName);
        return File.ReadAllText(path);
    }
    public static IEnumerable<string> ReadEnumerableFromFile(string fileName)
    {
        var path = GetFilePath(fileName);
        return File.ReadLines(path);
    }

    public static StreamReader GetStreamReaderFromFile(string fileName)
    {
        var path = GetFilePath(fileName);
        return new StreamReader(path);
    }

    private static string GetFilePath(string fileName)
    {
        return Path.Combine(Directory.GetCurrentDirectory(), "PuzzleInput", fileName);
    }
}
