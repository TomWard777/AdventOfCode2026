namespace AdventOfCode2026;

public class Day6
{
//     private readonly string _test = @"7-8
// 6-9,8
// 1-4,6
// 5-7,6,2
// 9-2,4
// 3-1
// 8-3";

    public void Run()
    {
        var input = FileParser.ReadEnumerableFromFile("Day6.txt");
        //var input = _test.Split("\n\r".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        var edges = input.SelectMany(str => ParseEdges(str)).OrderBy(e => e.Item1).ToList();
        var vertices = GetVertices(edges);

        Console.WriteLine($"Max vertex = {vertices.Max()}");

        while (true)
        {
            // Keep only interior vertices
            vertices = GetVerticesOfDegree(vertices, edges, 4);

            if(vertices.Count == 1)
                break;

            edges = edges
            .Where(e => vertices.Contains(e.Item1) && vertices.Contains(e.Item2))
            .ToList();
        }

        foreach (var v in vertices)
            Console.WriteLine($"\nResult = {v}");
    }

    public List<int> GetVerticesOfDegree(List<int> vertices, List<(int, int)> edges, int degree)
    => vertices.Where(v => GetDegree(v, edges) == degree).ToList();

    public int GetDegree(int vertex, List<(int, int)> edges)
    => edges.Count(e => e.Item1 == vertex || e.Item2 == vertex);

    public List<int> GetVertices(List<(int, int)> edges)
    {
        return edges.Select(e => e.Item1)
        .Union(edges.Select(e => e.Item2))
        .Distinct()
        .Order()
        .ToList();
    }

    public List<(int, int)> ParseEdges(string edgeStr)
    {
        var halves = edgeStr.Split("-");
        var v = int.Parse(halves[0]);

        var edges = halves[1].Split(",")
        .Select(str => int.Parse(str))
        .Select(w => v < w ? (v, w) : (w, v));

        return edges.OrderBy(vw => vw.Item1).ToList();
    }
}