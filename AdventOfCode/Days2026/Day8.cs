using System.Text;
using Unity.Mathematics;

namespace AdventOfCode.Days2026;

public class Day8 : DayBase
{
    protected override int Year => 2026;
    protected override int Day => 8;

    protected override string GetAocInput()
    {
        //return "Seed: abcde\nPassword start: 60\nPassword length: 8";
        
        return base.GetAocInput();
    }

    public override void Run()
    {
        Part2();
    }

    private void Part2()
    {
        var lines = GetAocInputAsLines();

        var seed = lines[0].Remove(0, 6);
        var start = long.Parse(lines[1].Split(":")[1].Trim());
        var length = int.Parse(lines[2].Split(":")[1].Trim());
        var offset = 100000000000000L;
        start += offset;
        var end = start + length;

        Console.WriteLine($"Seed: {seed}");
        Console.WriteLine($"Start: {start}");
        Console.WriteLine($"Length: {length}");
        
        // for (int i = 1; i <= 11; i++)
        // {
        //     Console.WriteLine($"[{i}] String length: {IterationToStringLength(i, seed.Length)}");
        //     Console.WriteLine($"[{i}] Iteration: {IterationsForPosition(IterationToStringLength(i, seed.Length), seed.Length)}");
        //     Console.WriteLine($"[{i}] Offset: {IterationToOffset(i, seed.Length)}");
        // }

        // string testStr = "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc";
        //
        // for (int i = 0; i < testStr.Length; i++)
        // {
        //     var c = GetChar(seed, i + 1);
        //
        //     if (testStr[i] != c)
        //         throw new InvalidOperationException();
        // }

        string password = string.Empty;

        for (long i = start; i < end; i++)
        {
            password += GetChar(seed, i);
        }
        
        Console.WriteLine($"Password: {password}");

        // var isSolution = IsSolution(seed, start, "dceacbed");
        // Console.WriteLine($"Is solution: {isSolution}");

        //Ok first idea: Reverse bruteforcing, as the actual possible
        //values of the password are quite small, but I need a verification function
        //Nvm I dont need bruteforce
    }

    private char GetChar(string seed, long position)
    {
        int seedLength = seed.Length;

        //string testStr = "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc";
        
        // for (int i = 0; i < value.Length; i++)
        // {
             var cPos = position - 1;
        //     var val = value[i];

            // if (testStr[(int)cPos] != val)
            //     throw new InvalidOperationException($"Should not happen. Got {testStr[(int)cPos]} instead of {val}");
            //
            while (cPos >= seedLength)
            {
                var iter = (int)Math.Floor(IterationsForPosition(cPos, seedLength));
                //Console.WriteLine($"[{val}] Needs {iter} Iterations");
                var start = IterationToStringLength(iter, seedLength);
                //Console.WriteLine($"[{val}] Start: {start}, Target: {cPos}");

                var offset = IterationToOffset(iter + 1, seedLength);
                var endOfLast = start - offset;
                //Console.WriteLine($"[{val}] Offset: {offset}, EndOfLast: {endOfLast}");
                cPos = endOfLast - (cPos - start) - 1L;
                //Console.WriteLine($"[{val}] New Position: {cPos}");
                
                // if (testStr[(int)cPos] != val)
                //     throw new InvalidOperationException($"Should not happen. Got {testStr[(int)cPos]} instead of {val}");
            }

            Console.WriteLine($"Final cPos: {cPos}");
            var seedCharacter = seed[(int)cPos];

            return seedCharacter;

            //if (seedCharacter !=)

            //Console.WriteLine($"[{val}] Final Position: {cPos}");
            // var expectedPos = seed.IndexOf(val);
            // var error = expectedPos - cPos;
            //Console.WriteLine($"[{val}] Error: {error}");
            // }
            //
            // return false;
    }

    private long IterationToStringLength(int i, int seedLength)
    {
        //1 = 1
        //2 = 1 + 2 = 3
        //3 = 1 + 2 + 3 = 6

        long n = i;
        return (long)seedLength + (n * (n + 1L)) / 2L;
    }

    private long IterationToOffset(int i, int seedLength)
    {
        //1 => 4
        //2 => 3
        //3 => 3
        //4 => 4
        //5 => 6

        var prevLength = IterationToStringLength(i - 1, seedLength);
        prevLength -= i - 1;
        prevLength -= i;
        return prevLength;
    }
    
    private double IterationsForPosition(long position, int seedLength)
    {
        //1 = 1
        //2 = 1 + 2
        //3 = 1 + 2 + 3
        
        //Sum of numbers 1 to n: (n(n+1))/2
        //f(n) = (n(n + 1)/2)
        //gives the length of the string after n iterations
        //position = (n(n + 1))/2
        //Find n
        //position = (n(n+1))/2
        //position * 2 = (n(n + 1))
        //position * 2 = n^2 + n
        var leftPart = (position - seedLength) * 2L;
        
        //Midnight formula
        //a = 1, b = 1, c = -leftPart

        double ma = 1;
        double mb = 1;
        double mc = leftPart * -1;
        //shut up rider
        // ReSharper disable UselessBinaryOperation
        var denom = Math.Sqrt(mb * mb - 4 * ma * mc);
        var x1 = (-mb + denom) / (2 * ma);
        var x2 = (-mb - denom) / (2 * ma);
        
        return Math.Max(x1, x2);
    }
    
    private void Part1()
    {
        var lines = GetAocInputAsLines();

        var seed = lines[0].Remove(0, 6);
        var start = int.Parse(lines[1].Split(":")[1].Trim());
        var length = int.Parse(lines[2].Split(":")[1].Trim());
        var end = start + length;
        
        Console.WriteLine($"Seed: {seed}");
        Console.WriteLine($"Start: {start}");
        Console.WriteLine($"Length: {length}");

        StringBuilder passwordBuilder = new StringBuilder();
        passwordBuilder.Append(seed);
        
        for (int i = 1; end > passwordBuilder.Length; i++)
        {
            var subString = passwordBuilder.ToString().Substring(i - 1, i);
            subString = new string(subString.Reverse().ToArray());
            Console.WriteLine($"Adding: {subString}");
            passwordBuilder.Append(subString);
            Console.WriteLine($"Iteration {i}: {passwordBuilder.ToString()}");
        }

        var res = passwordBuilder.ToString().Substring(start - 1, length);
        Console.WriteLine($"Result: {res}");
    }
}