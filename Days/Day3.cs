using System.Security.Cryptography;

namespace AdventOfCode2026;

public class Day3
{
    private readonly string _test = @"#######
#######
#######
#######
#######
#######
#######";

    public void Run()
    {
        var grid = FileParser.ReadGridFromFile("Day3.txt");
        //grid = new Grid(_test);

        var trees = GetOccupiedPoints(grid).ToList();
        var squareCount = 0;

        foreach (var rotationDegree in Enumerable.Range(-grid.Width, 2*grid.Width))
        {
            foreach ((int x0, int y0) in trees)
            {
                var topRightCorners = GetTopRightCorners(trees, x0, y0, rotationDegree);

                foreach ((int x1, int y1) in topRightCorners)
                {
                    if (trees.Contains((x0 + rotationDegree, y1 + rotationDegree)) && trees.Contains((x1 - rotationDegree, y0 - rotationDegree)))
                    {
                        squareCount++;
                    }
                }
            }
        }

        //grid.Print();
        Console.WriteLine($"Square count = {squareCount}");
    }

    public IEnumerable<(int, int)> GetTopRightCorners(
        IEnumerable<(int, int)> trees,
        int x0,
        int y0,
        int rotationDegree = 0)
    {
        //// var topRightCorners = trees.Where(p => p.Item1 > x0 && p.Item2 > y0 && p.Item1 - x0 == p.Item2 - y0);
        //// k = side length of square
        //// x1 = x0 + k
        //// (y1+ rot) = (y0-rot) + k
        //// y1 - y0 = k - 2*rot
        //// y1 - y0 = x1 - x0 - 2*rot
        return trees.Where(p => p.Item1 > x0 && p.Item2 >= y0 && p.Item1 - x0 - 2 * rotationDegree == p.Item2 - y0);
    }

    public IEnumerable<(int, int)> GetOccupiedPoints(Grid grid)
    {
        foreach (var x in Enumerable.Range(0, grid.Width))
        {
            foreach (var y in Enumerable.Range(0, grid.Height))
            {
                if (grid.Value(x, y) == '#')
                    yield return (x, y);
            }
        }
    }
}