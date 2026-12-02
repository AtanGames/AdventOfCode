namespace AdventOfCode.Days2026;

public class Day2 : DayBase
{
    protected override int Day => 2;
    protected override int Year => 2026;

    protected override string GetAocInput()
    {
        //return "groovyyoyo";
        
        return base.GetAocInput();
    }
    
    public override void Run()
    {
        Part2();
    }

    private void Part2()
    {
        var input = GetAocInput();

        const int colorCount = 6;
        var colors = new int[colorCount];
        
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];

            if (String.IsNullOrWhiteSpace(c.ToString()))
                continue;
            
            var val = ColorToIndex(c);
            colors[val]++;
        }

        string newProgram = "";
        int current = 0; //Red
        bool found = true;

        while (found)
        {
            found = false;
            
            for (int i = 0; i < 6; i++)
            {
                int val = current - i;

                if (val < 0)
                    val += colorCount;

                if (colors[val] > 0)
                {
                    colors[val]--;

                    current = val;
                    newProgram += IndexToColor(val);
                    found = true;
                    break;
                }
            }
        }
        
        Console.WriteLine($"New Program: {newProgram}");
        
        Part1(newProgram);
    }

    private void Part1(string input)
    {
        int current = 0; //Red
        const int colorCount = 6;
        int sum = 0;
        
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];

            if (String.IsNullOrWhiteSpace(c.ToString()))
                continue;
            
            var val = ColorToIndex(c);

            if (val <= current)
                val += colorCount;
            
            var distance = val - current;
            current = val % colorCount;
            sum += distance;
        }
        
        Console.WriteLine($"Sum: {sum}");
    }

    private char IndexToColor(int i)
    {
        return i switch
        {
            0 => 'r',
            1 => 'o',
            2 => 'y',
            3 => 'g',
            4 => 'b',
            5 => 'v',
            _ => throw new NotImplementedException($"Not define: {i}")
        };
    }
    
    private int ColorToIndex(char c)
    {
        return c switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new NotImplementedException($"Not define: {c}")
        };
    }
}