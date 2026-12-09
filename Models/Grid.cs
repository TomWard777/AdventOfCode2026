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
    public void Set(int x, int y, char value) => _array[x,y] = value;
    // {
    //     _array[x,y] = value;
    // }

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