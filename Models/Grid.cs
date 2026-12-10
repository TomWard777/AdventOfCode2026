using Microsoft.Extensions.Options;

namespace AdventOfCode2026;

public class Grid //: IEnumerable<IEnumerable<T>>
{
    private int _xMax { get; set; }
    private int _yMax { get; set; }
    private char[,] _array;

    public Grid(string multipleLineInput)
    {
        var allLines = multipleLineInput.Split("\n\r".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        _yMax = allLines.Count() - 1;
        _xMax = allLines.First().Length - 1;

        _array = new char[_xMax + 1, _yMax + 1];

        for (int y = _yMax; y >= 0; y--)
        {
            var line = allLines[_yMax - y].ToCharArray();

            for (int x = 0; x <= _xMax; x++)
            {
                _array[x, y] = line[x];
            }
        }
    }

    public Grid(IEnumerable<string> stringEnumerable)
    {
        var allLines = stringEnumerable.ToArray();

        _yMax = allLines.Count() - 1;
        _xMax = allLines.First().Length - 1;

        _array = new char[_xMax + 1, _yMax + 1];

        for (int y = _yMax; y >= 0; y--)
        {
            var line = allLines[_yMax - y].ToCharArray();

            for (int x = 0; x <= _xMax; x++)
            {
                _array[x, y] = line[x];
            }
        }
    }

    public int XMax { get { return _xMax; } }
    public int YMax { get { return _yMax; } }
    public int Width { get { return _xMax + 1; } }
    public int Height { get { return _yMax + 1; } }
    public char Value(int x, int y) => _array[x, y];
    public char Value((int, int) p) => _array[p.Item1, p.Item2];
    public void Set(int x, int y, char value) => _array[x,y] = value;
    public void Set((int, int) p, char value) => _array[p.Item1, p.Item2] = value;

    public List<(int, int)> Neighbours(int x, int y)
    {
        var list = new List<(int,int)>
        {
            (x+1,y),
            (x-1,y),
            (x,y+1),
            (x,y-1),
        };

        return list
        .Where(p => p.Item1 >= 0 && p.Item2 >= 0 && p.Item1 < Width && p.Item2 < Height)
        .ToList();
    }

    public void Print()
    {
        for (int y = _yMax; y >= 0; y--)
        {
            for (int x = 0; x <= _xMax; x++)
            {
                Console.Write(_array[x, y]);
            }
            Console.Write("\n");
        }
        Console.WriteLine();
    }
}