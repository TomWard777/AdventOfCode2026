using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

namespace AdventOfCode2026;

public class Year2016Day1
{
    public const string _input = @"R8, R4, R4, R8";

    public void Run()
    {
        var input = FileParser.ReadMultilineStringFromFile("2016Day1.txt");

        //input = _input;
        var x = 0;
        var y = 0;

        var facing = Facing.Up;

        var moves = input.Split(", ")
            .Select(str => (str[0], int.Parse(str.Substring(1))))
            .ToArray();

        var visited = new List<(int, int)> { (x, y) };

        foreach (var move in moves)
        {
            facing = Turn(facing, move.Item1);

            var (xOld, yOld) = (x, y);
            (x, y) = Move(x, y, move.Item2, facing);

            Console.WriteLine($"{x}  {y}");

            visited.AddRange(GetPath(xOld, yOld, x, y));

            var duplicates = visited
        .GroupBy(v => v)
        .Where(g => g.Count() > 1)
        .Select(g => g.Key)
        .ToList();

            if (duplicates.Count > 1)
            {
                //Console.WriteLine($"{x}  {y}");
                var (xx, yy) = duplicates.Last();
                Console.WriteLine($"HEY!!! {xx} {yy}");
                Console.WriteLine(Math.Abs(xx) + Math.Abs(yy));
            }
        }

        Console.WriteLine(Math.Abs(x) + Math.Abs(y));
    }

    public List<(int, int)> GetPath(int x1, int y1, int x2, int y2)
    {
        var path = new List<(int, int)> { };

        if (y1 == y2)
        {
            if(x1 == x2)
                return path;
            
            (x1, x2) = x1 > x2 ? (x2, x1) : (x1, x2);

            for (var x = x1 + 1; x <= x2; x++)
            {
                path.Add((x, y1));
            }
        }
        else
        {
            (y1, y2) = y1 > y2 ? (y2, y1) : (y1, y2);

            for (var y = y1 + 1; y <= y2; y++)
            {
                path.Add((x1, y));
            }
        }

        return path;
    }

    public (int, int) Move(int x, int y, int steps, Facing facing)
    {
        return facing switch
        {
            Facing.Up => (x, y + steps),
            Facing.Right => (x + steps, y),
            Facing.Down => (x, y - steps),
            Facing.Left => (x - steps, y),
            _ => throw new NotSupportedException()
        };
    }

    public Facing Turn(Facing facing, char direction)
    {
        if (direction == 'R')
        {
            return Turn(facing, clockwise: true);
        }
        else if (direction == 'L')
        {
            return Turn(facing, clockwise: false);
        }

        throw new NotSupportedException();
    }

    public Facing Turn(Facing facing, bool clockwise)
    {
        if (clockwise)
        {
            return facing switch
            {
                Facing.Up => Facing.Right,
                Facing.Right => Facing.Down,
                Facing.Down => Facing.Left,
                Facing.Left => Facing.Up,
                _ => throw new NotSupportedException()
            };
        }
        else
        {
            return facing switch
            {
                Facing.Up => Facing.Left,
                Facing.Right => Facing.Up,
                Facing.Down => Facing.Right,
                Facing.Left => Facing.Down,
                _ => throw new NotSupportedException()
            };
        }

    }
}