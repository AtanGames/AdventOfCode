namespace AdventOfCode.Days2026;

public class Day3 : DayBase
{
    protected override int Day => 3;
    protected override int Year => 2026;
    
    protected override string GetAocInput()
    {
        //return "#######\n#######\n#######\n#######\n#######\n#######\n#######";
        
        return base.GetAocInput();
    }
    
    public override void Run()
    {
        var input = GetAocInputAsLines();
        var rowCount = input.Length;
        int colCount = input[0].Length;
        
        bool[,] grid = new bool[colCount, rowCount];

        for (int y = 0; y < rowCount; y++)
        {
            var line = input[y];
            
            for (int x = 0; x < colCount; x++)
            {
                var c = line[x];
                grid[x, y] = c == '#';
            }
        }

        int sum = 0;

        for (int y = 0; y < rowCount; y++)
        {
            for (int x = 0; x < colCount; x++)
            {
                var val = grid[x, y];

                if (!val)
                    continue;

                for (int dx = x + 1; dx < colCount; dx++)
                {
                    for (int dy = y; dy < rowCount; dy++)
                    {
                        var otherVal = grid[dx, dy];

                        if (!otherVal)
                            continue;
                        
                        int xSize = dx - x;
                        int ySize = dy - y;

                        int y2 = y + xSize;
                        int dy2 = dy + xSize;
                        int x2 = x - ySize;
                        int dx2 = dx - ySize;

                        if (y2 >= rowCount || dy2 >= rowCount)
                            continue;
                        if (x2 < 0 || dx2 < 0)
                            continue;
                    
                        var other1 = grid[x2, y2];

                        if (!other1)
                            continue;
                        
                        var other2 = grid[dx2, dy2];
                    
                        if (!other2)
                            continue;
                        
                        Console.WriteLine($"Found rect: {x}/{y}; {dx}/{dy}; {dx2}/{dy2}; {x2}/{y2}");
                        sum++;
                    }
                }
            }
        }
        
        Console.WriteLine($"Found: {sum}");
    }

    private void Part1()
    {
        var input = GetAocInputAsLines();
        var rowCount = input.Length;
        int colCount = input[0].Length;
        
        bool[,] grid = new bool[colCount, rowCount];

        for (int y = 0; y < rowCount; y++)
        {
            var line = input[y];
            
            for (int x = 0; x < colCount; x++)
            {
                var c = line[x];
                grid[x, y] = c == '#';
            }
        }

        int sum = 0;
        
        for (int x = 0; x < colCount; x++)
        {
            for (int y = 0; y < rowCount; y++)
            {
                var val = grid[x, y];

                if (!val)
                    continue;

                for (int d = 1; (x + d) < colCount && (y + d) < rowCount; d++)
                {
                    int dx = x + d;
                    int dy = y + d;
                    
                    var otherVal = grid[dx, dy];
                    
                    if (!otherVal)
                        continue;

                    var left = grid[x, dy];

                    if (!left)
                        continue;
                        
                    var top = grid[dx, y];

                    if (!top)
                        continue;
                        
                    Console.WriteLine($"Found rect: {x}/{y}; {dx}/{dy}");
                    sum++;
                }
            }
        }
        
        Console.WriteLine($"Found: {sum}");
    }
}