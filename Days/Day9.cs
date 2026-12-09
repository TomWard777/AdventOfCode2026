namespace AdventOfCode2026;

public class Day9
{
    private readonly string _test = @"...#..
......
F...F.
L..7..
......
...#..";

    public void Run()
    {
        var grid = new Grid(_test);

        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                //  Console.Write(grid.Value(x, y));
            }
            Console.WriteLine();
        }
        grid.Print();

        FillCorners(grid);
        Console.WriteLine();
        grid.Print();
    }

    public void FillCorners(Grid grid)
    {
        grid.Set(0, 0, 'L');
        grid.Set(0, grid.YMax, 'F');
        grid.Set(grid.XMax, 0, 'J');
        grid.Set(grid.XMax, grid.YMax, '7');
    }
}