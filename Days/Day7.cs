using System.Runtime.CompilerServices;

namespace AdventOfCode2026;

public class Day7
{
    public readonly string _test = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

    public void Run()
    {
        //var input = _test.Split("\n\r".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        var input = FileParser.ReadEnumerableFromFile("Day7.txt");

        var instructions = input.ToList();
        var points = new List<Point>();
        var k = 0;

    outerloop:
        while (true)
        {
            var instructionsToDelete = new List<string>();

            foreach (var str in instructions)
            {
                var pt = ProcessPoint(str, points);

                if (pt != null)
                {
                    points.Add(pt);
                    instructionsToDelete.Add(str);

                    if(pt.Label == "X")
                        Console.WriteLine("AAAAAAAAAAAAAAAAAH");
                    // if (pt.Label == "SHOVEL")
                    // {
                    //     pt.Print();
                    //     break outerloop;
                    // }
                }
            }

            k++;
            Console.Write($"{k}, ");
            if (instructionsToDelete.Count == 0)
            {
                break;
            }
            instructions.RemoveAll(s => instructionsToDelete.Contains(s));
        }

        Console.WriteLine();
        foreach (var p in points)
            p.Print();

                    foreach (var s in instructions)
                Console.WriteLine(s);

        Console.WriteLine();
        var pointX = points.FirstOrDefault(p => p.Label == "X");
        pointX?.Print();
    }

    public Point? ProcessPoint(string str, List<Point> points)
    {
        Point? pt;

        if (str.Contains("is at"))
        {
            pt = ProcessPointIsAt(str);
        }
        else if (str.Contains("from"))
        {
            pt = ProcessPointFromPoint(str, points);
        }
        else if (str.Contains("between"))
        {
            pt = ProcessPointIsBetween(str, points);
        }
        else
        {
            throw new Exception("Instruction doesn't make sense");
        }

        return pt;
    }

    public Point ProcessPointIsAt(string str)
    {
        var arr = str.Split(" is at ");
        var arr2 = arr[1].Split(",");
        var point = new Point(arr[0], int.Parse(arr2[0]), int.Parse(arr2[1]));
        return point;
    }

    public Point? ProcessPointIsBetween(string str, List<Point> points)
    {
        var arr = str.Split(" is between ");
        var label1 = arr[0];

        var arr2 = arr[1].Split(" and ");
        var label2 = arr2[0];
        var label3 = arr2[1];

        var p2 = points.FirstOrDefault(p => p.Label == label2);
        var p3 = points.FirstOrDefault(p => p.Label == label3);

        if (p2 == null || p3 == null)
        {
            return null;
        }

        return new Point(label1, (p2.X + p3.X) / 2, (p2.Y + p3.Y) / 2);
    }

    public Point? ProcessPointFromPoint(string str, List<Point> points)
    {
        var arr = str.Split(" is ");
        var label1 = arr[0];

        var arr2 = arr[1].Split(" from ");
        var label2 = arr2[1];

        var arr3 = arr2[0].Split(",");
        var x = int.Parse(arr3[0]);
        var y = int.Parse(arr3[1]);

        var p1 = points.FirstOrDefault(p => p.Label == label1);
        var p2 = points.FirstOrDefault(p => p.Label == label2);

        if (p2 != null)
        {
            return new Point(label1, p2.X + x, p2.Y + y);
        }
        else if (p1 != null)
        {
            return new Point(label2, p1.X - x, p1.Y - y);
        }

        return null;
    }
}

public class Point
{
    public Point(string label, int x, int y)
    {
        Label = label;
        X = x;
        Y = y;
    }

    public string Label { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public void Print()
    {
        Console.WriteLine($"{Label} ({X}, {Y})");
    }
}