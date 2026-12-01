namespace AdventOfCode.Days2026;

public class Day1 : DayBase
{
    protected override int Day =>1;
    protected override int Year => 2026;

    protected override string GetAocInput()
    {
        //return "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";
        
        return base.GetAocInput();
    }

    public override void Run()
    {
        var input = GetAocInputAsLines();

        Dictionary<int, int> counts = new Dictionary<int, int>();
        
        foreach (var se in input)
        {
            var val = int.Parse(se);

            counts.TryAdd(val, 0);
            counts[val]++;
        }

        var sorted = counts.OrderBy(t => t.Value).ToArray();

        var c1 = sorted[0].Key;
        var c2 = sorted[1].Key;
        var c3 = sorted[2].Key;

        var prod = c1 * c2 * c3;
        Console.WriteLine($"C1: {c1} with {sorted[0].Value} ocr");
        Console.WriteLine($"C2: {c2} with {sorted[1].Value} ocr");
        Console.WriteLine($"C3: {c3} with {sorted[2].Value} ocr");
        Console.WriteLine($"Product: {prod}");
    }
}