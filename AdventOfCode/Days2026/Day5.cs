using System.Diagnostics;

namespace AdventOfCode.Days2026;

public class Day5 : DayBase
{
    protected override int Day => 5;
    protected override int Year => 2026;

    protected override string GetAocInput()
    {
        //return "[9] [*9] [/2] [1->9] [oct] [bksp]";

        return base.GetAocInput();
    }
    
    public override void Run()
    {
        var parts = GetAocInput().Split(" ");

        Queue<string[]> searchQueue = new Queue<string[]>();
        var res = new HashSet<int>();

        for (int i = 0; i < parts.Length; i++)
            searchQueue.Enqueue([parts[i]]);

        Stopwatch sw = Stopwatch.StartNew();
        
        while (searchQueue.TryDequeue(out var val))
        {
            var r = GetResult(val);

            if (val.Length > 3)
            {
                var last = val[..^1];
                var lastVal = GetResult(last);

                if (lastVal == r)
                {
                    //No changes anymore, stop path
                    continue;
                }
            }

            if (res.Add(r))
                Console.WriteLine($"{r}: " + string.Join(' ', val));
            else
                continue; //The path was already searched I think

            // if (val.Length == 3)
            //     continue;
            
            for (int i = 0; i < parts.Length; i++)
            {
                var nVal = val.Append(parts[i]).ToArray();
                searchQueue.Enqueue(nVal);
            }
        }

        long sum = 0;
        
        foreach (var re in res)
            sum += (long)re;
        
        Console.WriteLine($"Sum: {sum}");
    }

    private int GetResult(IEnumerable<string> instructions)
    {
        int val = 0;

        foreach (var instruction in instructions)
            val = PerformInstruction(val, instruction);
        
        return val;
    }

    private int PerformInstruction(int current, string instruction)
    {
        instruction = instruction.Trim();
        
        try
        {
            int nVal = current;
            
            if (instruction == "[oct]")
            {
                nVal = int.Parse(Convert.ToString(nVal, 8));
            }
            else if (instruction == "[bksp]")
                nVal /= 10;
            else if (instruction.Contains('*'))
            {
                var num = int.Parse(instruction.Substring(2, instruction.Length - 3));
                nVal *= num;
            }
            else if (instruction.Contains('/'))
            {
                var num = int.Parse(instruction.Substring(2, instruction.Length - 3));
                nVal /= num;
            }
            else if (instruction.Contains("->"))
            {
                var parts = instruction.Split("->");
                var num1 = int.Parse(parts[0].Substring(1, parts[0].Length - 1));
                var num2 = int.Parse(parts[1].Substring(0, parts[1].Length - 1));

                var str = nVal.ToString();
                str = str.Replace(num1.ToString(), num2.ToString());
                nVal = int.Parse(str);
            }
            else
            {
                nVal *= 10;
                nVal += int.Parse(instruction.Substring(1, instruction.Length - 2));
            }

            var ss = nVal.ToString();

            if (ss.Length > 4)
                return current;
            
            return nVal;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed instruction: {instruction}");
            throw;
        }
    }
}