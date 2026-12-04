using AdventOfCode.Days2024;
using AdventOfCode.Days2025;
using Day10 = AdventOfCode.Days2021.Day10;

namespace AdventOfCode;

class Program
{
    static void Main(string[] args)
    {
        var sessionToken = File.ReadAllText("../../../../session.txt").Trim();
        FileFetch.SetSessionToken(sessionToken);
        
        new Days2026.Day4().Run();
        
        Console.ReadKey();
    }
}