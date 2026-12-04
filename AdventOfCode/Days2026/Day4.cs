namespace AdventOfCode.Days2026;

public class Day4 : DayBase
{
    protected override int Day => 4;
    protected override int Year => 2026;
    
    private readonly char[] _values = new[] { 'r', 'o', 'y', 'g', 'b', 'v' };
    
    protected override string GetAocInput()
    {
        //return "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r";

        return base.GetAocInput();
    }

    public override void Run()
    {
        Part2();
    }

    private void Part2()
    {
        var input = GetAocInput().Replace("\n", "");

        string pattern = string.Empty;

        //Try each possible length in a more optimized format
        for (int patternLength = 1; ; patternLength++)
        {
            //Idea: Only check parts of the pattern so I dont have to brute force across
            //A character that wont work anyway
            //And also use the input as a mask, since the chars have to match the pattern type shit

            char[] currentPattern = new char[patternLength];
            if (FindPatternRec(input, patternLength, 0, currentPattern))
            {
                Console.WriteLine($"Found pattern: {new string(currentPattern)}, Length={patternLength}");
                break;
            }
        }
    }

    private bool FindPatternRec(string target, int patternLength, int patternIndex, char[] currentPattern)
    {
        if (patternLength == patternIndex)
            return true;
        
        for (int i = 0; i < _values.Length; i++)
        {
            var c = _values[i];
            currentPattern[patternIndex] = c;
            
            if (!TryPartialPattern(target, c, patternIndex, patternLength))
                continue;

            if (FindPatternRec(target, patternLength, patternIndex + 1, currentPattern))
                return true;
        }

        return false;
    }
    
    private void Part1()
    {        
        var input = GetAocInputAsLines();

        var sum = 0;
        
        for (int i = 0; i < input.Length; i++)
        {
            var line = input[i];

            bool found = false;
            
            //Try to find the shortest pattern using brute force (pls work)
            for (int patternLength = 1; patternLength <= line.Length; patternLength++)
            {
                int possiblePatterns = (int)Math.Pow(6, patternLength);
                
                for (int j = 0; j < possiblePatterns; j++)
                {
                    char[] pattern = new char[patternLength];
                    
                    for (int k = 0; k < patternLength; k++)
                    {
                        var c = (j / ((int)Math.Pow(6, k))) % 6;
                        pattern[k] = _values[c];
                    }

                    var patternStr = new string(pattern);
                    
                    if (TryPattern(line, patternStr))
                    {
                        Console.WriteLine($"Found working pattern: {patternStr}");
                        sum += patternLength;
                        found = true;
                        break;
                    }
                    else
                    {
                        //Console.WriteLine($"Pattern: {patternStr} failed");
                    }
                }

                if (found)
                    break;
            }

            if (!found)
                throw new InvalidOperationException($"Failed to find pattern for {line}");
        }
        
        Console.WriteLine($"Sum: {sum}");
    }

    private bool TryPartialPattern(string input, char p, int index, int patternLength)
    {
        for (int i = index; i < input.Length; i += patternLength)
        {
            var expected = input[i];

            if (expected == '?')
                continue;

            if (expected != p)
                return false;
        }

        return true;
    }
    
    private bool TryPattern(string input, string pattern)
    {
        for (int i = 0; i < input.Length; i++)
        {
            var expected = input[i];

            if (expected == '?') //Doesnt matter what pattern is
                continue;
            
            var patternI = i % pattern.Length;
            var got = pattern[patternI];

            if (expected != got)
                return false;
        }

        return true;
    }
}