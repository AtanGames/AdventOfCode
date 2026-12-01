namespace AdventOfCode.Days2021;

public class Day10 : DayBase
{
    protected override int Year => 2021;
    protected override int Day => 10;

    private List<(char start, char end)> chunks = new List<(char start, char end)>()
    {
        ('(', ')'),
        ('[', ']'),
        ('{', '}'),
        ('<', '>')
    };

    private Dictionary<char, int> _errorValue = new Dictionary<char, int>()
    {
        { ')', 3 },
        { ']', 57 },
        { '}', 1197 },
        { '>', 25137 }
    };
    
    public override void Run()
    {
        var input = GetAocInputAsLines();

        long totalError = 0;
        
        foreach (var line in input)
        {
            Stack<char> stack = new Stack<char>();
            bool valid = true;
            
            for (int i = 0; i < line.Length; i++)
            {
                var c = line[i];

                foreach (var valueTuple in chunks)
                {
                    if (c == valueTuple.end)
                    {
                        if (!stack.TryPop(out var last) || last != valueTuple.start)
                        {
                            valid = false;
                            totalError += _errorValue[c];
                            break;
                        }
                    }
                    else if (c == valueTuple.start)
                        stack.Push(c);
                }

                if (!valid)
                    break;
            }
            
            var res = valid ? "Valid" : "Invalid";
            
            Console.WriteLine(res + ": " + line);
        }
        
        Console.WriteLine("Total Error: " + totalError);
    }
}