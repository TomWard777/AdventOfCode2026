namespace AdventOfCode2026;

public class Day10
{

    public void Run()
    {
        var grid = GetTest1();
    }

    private void TraverseAll(Grid grid)
    {
        var starts = GetStartPoints(grid);
    }

    private void Traverse(Grid grid, int xStart, int yStart)
    {
        var path = new Stack<(int, int)>();
    }

    private (int, int)? GetNextStep(Grid grid, int x, int y, List<(int, int)> visited)
    {
        var neighbours = grid.Neighbours(x, y);

        var finishes = neighbours.Where(p => grid.Value(p) == 'S')
        .ToArray();

        if (finishes.Any())
            return finishes.First();

        var nextSteps = neighbours.Where(p => grid.Value(p) == '.' && !visited.Contains(p))
        .ToArray();

        if (nextSteps.Any())
        {
            return nextSteps.First();
        }
        else
        {
            return null;
        }
    }

    private List<(int, int)> GetStartPoints(Grid grid)
    {
        var list = new List<(int, int)>();

        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                if (grid.Value(x, y) == '@')
                    list.Add((x, y));
            }
        }

        return list;
    }

    private Grid GetTest1()
    {
        return new Grid(
@"###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################");
    }

    private Grid GetTest2()
    {
        return new Grid(
@"#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################");
    }

    private Grid GetTest3()
    {
        return new Grid(
@"#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################");
    }
}