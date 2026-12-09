using System.Drawing;
using System.Globalization;
using System.Text;
using GiGraph.Dot.Entities.Graphs;
using GiGraph.Dot.Extensions;
using GiGraph.Dot.Types.Graphs.Layout;
using GiGraph.Dot.Types.Nodes.Style;
using MatrixDotNet;
using MatrixDotNet.Extensions.Inverse;
using MatrixDotNet.Extensions.Solver;
using Unity.Mathematics;

namespace AdventOfCode.Days2026;

/// <summary>
/// Losing my mind
/// </summary>
public class Day7 : DayBase
{
    protected override int Day => 7;
    protected override int Year => 2026;

    protected override string GetAocInput()
    {
       // return
       //     "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B";

        return base.GetAocInput();
    }

    public override void Run()
    {
        Part2();
    }

    private void Part2()
    {        
        var input = new List<string>(GetAocInputAsLines());
       // Dictionary<string, int2> points = new Dictionary<string, int2>();

        var inputCopy = new List<string>(input);
        
        // //Lets start by just reading all variables that are known
        // int found = 0;
        // for (var i = inputCopy.Count - 1; i >= 0; i--)
        // {
        //     var line = inputCopy[i];
        //     if (line.Contains("at"))
        //     {
        //         var parts = line.Split(" is at ");
        //         var name = parts[0];
        //         var val = parts[1].Split(",").Select(int.Parse).ToArray();
        //         points.Add(name, new int2(val[0], val[1]));
        //         input.RemoveAt(i);
        //         found++;
        //     }
        // }

        //Console.WriteLine($"Found {found} points from definition");
        
        HashSet<AverageOperation> averageOperations = new HashSet<AverageOperation>();
        HashSet<OffsetOperation> offsetOperations = new HashSet<OffsetOperation>();
        HashSet<AssignOperation> assignOperation = new HashSet<AssignOperation>();
        HashSet<string> allPoints = new HashSet<string>();
        ParseToUsableStuff(input, averageOperations, offsetOperations, assignOperation, allPoints);

        PuzzleData data = new PuzzleData()
        {
            averageOperations = averageOperations,
            offsetOperations = offsetOperations,
            assignOperations = assignOperation,
            allPoints = allPoints,
            //points = points
        };
        
        const string targetValue = "X";
        MatrixSolveV2(data, targetValue);
        
        // for (int i = 0; i < 10; i++)
        // {
        //     //Now this gets tricky because its a set of linear equations
        //     //SimpleSolve(data);
        //     //SolveUsingThatIdeaFromBrigitte(input, points);
        //     
        //     //var xFound = points.TryGetValue(targetValue, out var xVal);
        //     // Console.WriteLine($"Completed iteration. Variables found: {points.Count}/{data.allPoints.Count}");
        //     //
        //     // if (xFound)
        //     // {
        //     //     Console.WriteLine($"{targetValue}: {xVal}");
        //     //     break;
        //     // }
        // }
    }

    public struct PuzzleData
    {
        public HashSet<AverageOperation> averageOperations;
        public HashSet<OffsetOperation> offsetOperations;
        public HashSet<AssignOperation> assignOperations;
        public HashSet<string> allPoints;
        public Dictionary<string, int2> points;

        public int CheckSum => averageOperations.Count + offsetOperations.Count + allPoints.Count + points.Count;
    }
    
    private void ParseToUsableStuff(List<string> input, 
        HashSet<AverageOperation> averageOperations,
        HashSet<OffsetOperation> offsetOperations,
        HashSet<AssignOperation> assignOperations,
        HashSet<string> allPoints)
    {
        //Find all points first
        for (int i = 0; i < input.Count; i++)
        {
            var line = input[i];
                
            var div = line.Split(" is ");
            var xId = div[0];
            var instr = div[1];
        
            allPoints.Add(xId);
            
            if (line.Contains("at"))
            {
                instr = instr.Remove(0, 3);
                var val = instr.Split(",").Select(int.Parse).ToArray();
                var value = new int2(val[0], val[1]);

                assignOperations.Add(new AssignOperation()
                {
                    Value = value,
                    X = xId
                });
            }
            else if (instr.Contains(" from "))
            {
                var parts = instr.Split(" from ");
                var aId = parts[1];
                var numParts = parts[0].Split(",").Select(t => int.Parse(t.Replace("+", ""))).ToArray();
                var o = new int2(numParts[0], numParts[1]);
        
                allPoints.Add(aId);
                
                offsetOperations.Add(new OffsetOperation()
                {
                    Offset = o,
                    X = xId,
                    A = aId
                });
            }
            else if (instr.StartsWith("between"))
            {
                instr = instr.Remove(0, 8);
                var names = instr.Split(" and ");
                var aId = names[0];
                var bId = names[1];
                
                allPoints.Add(aId);
                allPoints.Add(bId);

                averageOperations.Add(new AverageOperation()
                {
                    X = xId,
                    A = aId,
                    B = bId
                });
            }
        }

        Console.WriteLine($"Collected: {offsetOperations.Count} Offset operations");
        Console.WriteLine($"Collected: {averageOperations.Count} Average operations");
    }

    private void MatrixSolveV2(PuzzleData data, string target)
    {
        //My matrix approach gives me a result, but its wrong
        //So I might have some error in the implementation, but instead
        //of searching it Ill just simplify it
        
        //Instead of doing calculations, just hand the complete
        //raw data into the matrix and let it cook
        
        int columnCount = data.allPoints.Count + 1; //1 for constants
        int constantIndex = data.allPoints.Count;
        var allPoints = new List<string>(data.allPoints); //To list so I can get index
        List<int[]> xMatrix = new List<int[]>();
        List<int[]> yMatrix = new List<int[]>();

        foreach (var avgOp in data.averageOperations)
        {
            //x = (a + b) / 2
            //2x = a + b
            //2x - a - b = 0
                
            var aIndex = allPoints.IndexOf(avgOp.A);
            var bIndex = allPoints.IndexOf(avgOp.B);
            var xIndex = allPoints.IndexOf(avgOp.X);
                
            var xLine = new int[columnCount];
            xLine[aIndex] = -1;
            xLine[bIndex] = -1;
            xLine[xIndex] = 2;
            xMatrix.Add(xLine);
                
            var yLine = new int[columnCount];
            yLine[aIndex] = -1;
            yLine[bIndex] = -1;
            yLine[xIndex] = 2;
            yMatrix.Add(yLine);
        }
        
        foreach (var offsetOp in data.offsetOperations)
        {
            var xIndex = allPoints.IndexOf(offsetOp.X);
            var aIndex = allPoints.IndexOf(offsetOp.A);

            var xLine = new int[columnCount];
            xLine[xIndex] = 1;
            xLine[aIndex] = -1;
            xLine[constantIndex] = offsetOp.Offset.x;
            xMatrix.Add(xLine);
                
            var yLine = new int[columnCount];
            yLine[xIndex] = 1;
            yLine[aIndex] = -1;
            yLine[constantIndex] = offsetOp.Offset.y;
            yMatrix.Add(yLine);
        }
        
        foreach (var assignOp in data.assignOperations)
        {
            var xIndex = allPoints.IndexOf(assignOp.X);
            
            var xLine = new int[columnCount];
            xLine[xIndex] = 1;
            xLine[constantIndex] = assignOp.Value.x;
            xMatrix.Add(xLine);
                
            var yLine = new int[columnCount];
            yLine[xIndex] = 1;
            yLine[constantIndex] = assignOp.Value.y;
            yMatrix.Add(yLine);
        }
        
        int rowCount = xMatrix.Count;

        if (rowCount == 0)
        {
            Console.WriteLine("Nothing to solve");
            return;
        }
        
        int colCount = xMatrix[0].Length;

        if (colCount != yMatrix[0].Length || rowCount != yMatrix.Count)
            throw new InvalidOperationException();
        
        double[,] xMatrixFormat = new double[rowCount, colCount];
        double[,] yMatrixFormat = new double[rowCount, colCount];

        for (int y = 0; y < rowCount; y++)
        {
            var lineX = xMatrix[y];
            var lineY = yMatrix[y];
            
            for (int x = 0; x < colCount; x++)
            {
                xMatrixFormat[y, x] = lineX[x];
                yMatrixFormat[y, x] = lineY[x];
            }
        }

        // allPoints.Add("Constant");
        // WriteMatrixCsv(xMatrixFormat, allPoints, "xMatrixInput");
        // WriteMatrixCsv(yMatrixFormat, allPoints, "yMatrixInput");
        xMatrixFormat = GaussJordan(xMatrixFormat);
        yMatrixFormat = GaussJordan(yMatrixFormat);
        // WriteMatrixCsv(xMatrixFormat, allPoints, "xMatrix");
        // WriteMatrixCsv(yMatrixFormat, allPoints, "yMatrix");
        //Console.WriteLine("Written matrix");

        //Console.WriteLine($"Points: {allPoints.Count}");
        
        //Console.WriteLine("Finding X");
        //Now we can check if we found any variables

        var targetCol = allPoints.IndexOf(target);
        
        for (int row = 0; row < rowCount; row++)
        {
            var valX = xMatrixFormat[row, targetCol];
            var valY = yMatrixFormat[row, targetCol];

            if (math.abs(valX + valY) < 0.01f)
                continue;
            
            Console.WriteLine($"Non zero entry at Row: {row}");
            var resX = xMatrixFormat[row, constantIndex];
            var resY = yMatrixFormat[row, constantIndex];
            Console.WriteLine($"Found result: {resX},{resY}");
        }
    }
    
    private void MatrixSolve(PuzzleData data)
    {
        //Idea: Use gauss jordan, represent all relationships between variables
        //inside a large matrix
        //a = b + o
        //a - b = o
        
        //(a + b) = c * 2
        //a + b - 2c = 0
        //a.x + b.x - 2c.x = 0
        //The assumption here is that x and y can be solved independently
        //I hope that is true
        int columnCount = data.allPoints.Count + 1; //1 for constants
        int constantIndex = data.allPoints.Count;
        var allPoints = new List<string>(data.allPoints); //To list so I can get index
        List<int[]> xMatrix = new List<int[]>();
        List<int[]> yMatrix = new List<int[]>();
        
        foreach (var avgOp in data.averageOperations)
        {
            //x = (a + b) / 2
            //2x = a + b
            
            //a + b - 2x = 0
            
            var bExists = data.points.ContainsKey(avgOp.B);
            var aExists = data.points.ContainsKey(avgOp.A);
            var xExists = data.points.ContainsKey(avgOp.X);
            
            if (!aExists && !bExists && !xExists)
            {
                //x = (a + b) / 2
                //2x = a + b
                //2x - a - b = 0
                
                var aIndex = allPoints.IndexOf(avgOp.A);
                var bIndex = allPoints.IndexOf(avgOp.B);
                var xIndex = allPoints.IndexOf(avgOp.X);
                
                var xLine = new int[columnCount];
                xLine[aIndex] = -1;
                xLine[bIndex] = -1;
                xLine[xIndex] = 2;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[aIndex] = -1;
                yLine[bIndex] = -1;
                yLine[xIndex] = 2;
                yMatrix.Add(yLine);
            }
            else if (aExists && !bExists && !xExists)
            {
                //x = (a + b) / 2
                //2x = a + b
                //2x - b = a
                
                var aValue = data.points[avgOp.A];
                var bIndex = allPoints.IndexOf(avgOp.B);
                var xIndex = allPoints.IndexOf(avgOp.X);
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = aValue.x;
                xLine[bIndex] = -1;
                xLine[xIndex] = 2;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = aValue.y;
                yLine[bIndex] = -1;
                yLine[xIndex] = 2;
                yMatrix.Add(yLine);
            }
            else if (!aExists && bExists && !xExists)
            {
                //x = (a + b) / 2
                //2x = a + b
                //2x - a = b
                
                var bValue = data.points[avgOp.B];
                var aIndex = allPoints.IndexOf(avgOp.A);
                var xIndex = allPoints.IndexOf(avgOp.X);
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = bValue.x;
                xLine[aIndex] = -1;
                xLine[xIndex] = 2;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = bValue.y;
                yLine[aIndex] = -1;
                yLine[xIndex] = 2;
                yMatrix.Add(yLine);
            }
            else if (!aExists && !bExists && xExists)
            {
                //a + b = 2x
                var aIndex = allPoints.IndexOf(avgOp.A);
                var bIndex = allPoints.IndexOf(avgOp.B);
                var xValue = data.points[avgOp.X];
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = 2 * xValue.x;
                xLine[aIndex] = 1;
                xLine[bIndex] = 1;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = 2 * xValue.y;
                yLine[aIndex] = 1;
                yLine[bIndex] = 1;
                yMatrix.Add(yLine);
            }
            else if (aExists && bExists && !xExists)
            {
                //x = (a + b) / 2
                var aValue = data.points[avgOp.A];
                var bValue = data.points[avgOp.B];
                var xIndex = allPoints.IndexOf(avgOp.X);
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = (aValue.x + bValue.x) / 2;
                xLine[xIndex] = 1;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = (aValue.y + bValue.y) / 2;
                yLine[xIndex] = 1;
                yMatrix.Add(yLine);
            }
            else if (aExists && !bExists && xExists)
            {
                //2x = a + b
                //b = 2x - a
                var aValue = data.points[avgOp.A];
                var xValue = data.points[avgOp.X];
                var bIndex = allPoints.IndexOf(avgOp.B);
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = 2 * xValue.x - aValue.x;
                xLine[bIndex] = 1;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = 2 * xValue.y - aValue.y;
                yLine[bIndex] = 1;
                yMatrix.Add(yLine);
            }
            else if (!aExists && bExists && xExists)
            {
                //2x = a + b
                //a = 2x - b
                var bValue = data.points[avgOp.B];
                var xValue = data.points[avgOp.X];
                var aIndex = allPoints.IndexOf(avgOp.A);
                
                var xLine = new int[columnCount];
                xLine[constantIndex] = 2 * xValue.x - bValue.x;
                xLine[aIndex] = 1;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[constantIndex] = 2 * xValue.y - bValue.y;
                yLine[aIndex] = 1;
                yMatrix.Add(yLine);
            }
        }
        
        foreach (var offsetOp in data.offsetOperations)
        {
            var aExists = data.points.ContainsKey(offsetOp.A);
            var xExists = data.points.ContainsKey(offsetOp.X);

            //x = a + o
            
            if (xExists && !aExists)
            {
                //a = x - o
                var xValue = data.points[offsetOp.X];
                var aIndex = allPoints.IndexOf(offsetOp.A);

                var xLine = new int[columnCount];
                xLine[aIndex] = 1;
                xLine[constantIndex] = xValue.x - offsetOp.Offset.x;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[aIndex] = 1;
                yLine[constantIndex] = xValue.y - offsetOp.Offset.y;
                yMatrix.Add(yLine);
            }
            else if (!xExists && aExists)
            {
                //x = a + o
                var aValue = data.points[offsetOp.A];
                var xIndex = allPoints.IndexOf(offsetOp.X);

                var xLine = new int[columnCount];
                xLine[xIndex] = 1;
                xLine[constantIndex] = aValue.x + offsetOp.Offset.x;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[xIndex] = 1;
                yLine[constantIndex] = aValue.y + offsetOp.Offset.y;
                yMatrix.Add(yLine);
            }
            else if (!xExists && !aExists)
            {
                //x = a + o
                //x - a = o
                
                var xIndex = allPoints.IndexOf(offsetOp.X);
                var aIndex = allPoints.IndexOf(offsetOp.A);

                //Have to split into x and y
                var xLine = new int[columnCount];
                xLine[xIndex] = 1;
                xLine[aIndex] = -1;
                xLine[constantIndex] = offsetOp.Offset.x;
                xMatrix.Add(xLine);
                
                var yLine = new int[columnCount];
                yLine[xIndex] = 1;
                yLine[aIndex] = -1;
                yLine[constantIndex] = offsetOp.Offset.y;
                yMatrix.Add(yLine);
            }
        }
        
        //Now we have a giant matrix of linear equations that we have to solve
        int rowCount = xMatrix.Count;

        if (rowCount == 0)
        {
            Console.WriteLine("Nothing to solve");
            return;
        }
        
        int colCount = xMatrix[0].Length;

        if (colCount != yMatrix[0].Length || rowCount != yMatrix.Count)
            throw new InvalidOperationException();
        
        // Console.WriteLine($"Matrix columns: {colCount}");
        // Console.WriteLine($"Matrix rows: {rowCount}");
        
        //Gauss jordan type shit
        double[,] xMatrixFormat = new double[rowCount, colCount];
        double[,] yMatrixFormat = new double[rowCount, colCount];

        // double[] xConstants = new double[rowCount];
        // double[] yConstants = new double[rowCount];
        
        for (int y = 0; y < rowCount; y++)
        {
            var lineX = xMatrix[y];
            var lineY = yMatrix[y];
            
            for (int x = 0; x < colCount; x++)
            {
                xMatrixFormat[y, x] = lineX[x];
                yMatrixFormat[y, x] = lineY[x];
            }

            // xConstants[y] = lineX[colCount - 1];
            // yConstants[y] = lineY[colCount - 1];
        }
        
        // var resX = xMatrixFormat.GaussSolve(xConstants);
        // var resY = yMatrixFormat.GaussSolve(yConstants);
        //
        // for (var i = 0; i < allPoints.Count; i++)
        // {
        //     var allPoint = allPoints[i];
        //     var res = new double2(resX[i], resY[i]);
        //     Console.WriteLine($"{allPoint}: {res}");
        // }

        //Console.WriteLine("Starting gauss elimination");
        // Matrix<double> xMatrix2 = xMatrixFormat;
        // Matrix<double> yMatrix2 = yMatrixFormat;

        allPoints.Add("Constant");
        WriteMatrixCsv(xMatrixFormat, allPoints, "xMatrixInput");
        WriteMatrixCsv(yMatrixFormat, allPoints, "yMatrixInput");
        xMatrixFormat = GaussJordan(xMatrixFormat);
        yMatrixFormat = GaussJordan(yMatrixFormat);
        WriteMatrixCsv(xMatrixFormat, allPoints, "xMatrix");
        WriteMatrixCsv(yMatrixFormat, allPoints, "yMatrix");
        Console.WriteLine("Written matrix");

        Dictionary<string, double> foundX = new Dictionary<string, double>();
        Dictionary<string, double> foundY = new Dictionary<string, double>();
        
        //Console.WriteLine($"Points: {allPoints.Count}");
        
        //Console.WriteLine("Finding X");
        //Now we can check if we found any variables

        for (int row = 0; row < rowCount; row++)
        {
            bool foundAny = false;
            int foundIndex = 0;
            double foundValue = 0f;
            
            for (int col = 0; col < colCount - 1; col++)
            {
                var val = xMatrixFormat[row, col];

                if (math.abs(val) < 0.01f)
                    continue;
                
                if (foundAny)
                {
                    //Console.WriteLine($"Discarding row {row}/{rowCount}");
                    foundAny = false;
                    break;
                }
                
                foundAny = true;
                foundIndex = col;
                foundValue = val;
            }

            if (foundAny)
            {
                //Console.WriteLine($"Found unique X value for row {row}/{rowCount}");
                var constant = xMatrixFormat[row, colCount - 1];
                //a*x = c
                //x = c/a
                var xVal = constant / foundValue;
                var name = allPoints[foundIndex];
                foundX.Add(name, xVal);
            }
        }
        
        //Console.WriteLine("Finding Y");
        for (int row = 0; row < rowCount; row++)
        {
            bool foundAny = false;
            int foundIndex = 0;
            double foundValue = 0f;
            
            for (int col = 0; col < colCount - 1; col++)
            {
                var val = yMatrixFormat[row, col];

                if (math.abs(val) < 0.01f)
                    continue;

                if (foundAny)
                {
                    //Console.WriteLine($"Discarding row {row}/{rowCount}");
                    foundAny = false;
                    break;
                }
                
                foundAny = true;
                foundIndex = col;
                foundValue = val;
            }

            if (foundAny)
            {
                //Console.WriteLine($"Found unique Y value for row {row}/{rowCount}");
                var constant = yMatrixFormat[row, colCount - 1];
                //a*y = c
                //y = c/a
                var yVal = constant / foundValue;
                var name = allPoints[foundIndex];
                foundY.Add(name, yVal);
            }
        }
        
        //Console.WriteLine($"Found: {foundX.Count}X and {foundY.Count}Y");
        int totalFound = 0;
        foreach (var keyValuePair in foundX)
        {
            if (!foundY.TryGetValue(keyValuePair.Key, out var yVal))
            {
                Console.WriteLine($"Discarding {keyValuePair.Key}, only one value exists. That value is: {keyValuePair.Value}");
                continue;
            }

            double2 val = new double2(keyValuePair.Value, yVal);
            //Console.WriteLine($"{keyValuePair.Key} = {val}");
            int2 roundedVal = (int2)math.round(val);
            data.points[keyValuePair.Key] = roundedVal;
            data.allPoints.Remove(keyValuePair.Key);
            totalFound++;
        }
        
        Console.WriteLine($"Matrix solve: Resolved {totalFound} variables");
    }

    private void SolveUsingThatIdeaFromBrigitte(List<string> input, Dictionary<string, int2> points)
    {
        //a1 - b1 - c1
        //|         |
        //a2 - b2 - c2
        
        //2 * b1 = a1 + c1
        //2 * b2 = a2 + c2
        
        //a1 = a2 + o1
        //c1 = c2 + o2
        
        //2 * b2 = a2 + c2
        //2 * b1 = (a2 + o1) + (c2 + o2)
        
        //b2 + (o1 + o2) =  b1 ???
        //(a2 + c2) * 0.5 + (o1 + o2) = b1
        
        //Calculated on paper
        //b1 = b2 + (o1 + o2) * 0.5
        
        //Idk how to programm this because there can be multiple offsets chained together. 
        //But what if I draw a graph and just check it myself

        List<OffsetOperation> offsetOperations = new List<OffsetOperation>();
        List<AverageOperation> averageOperations = new List<AverageOperation>();
        
        List<string> allPoints = new List<string>();
        
        //Find all points first
        for (int i = 0; i < input.Count; i++)
        {
            var line = input[i];
                
            var div = line.Split(" is ");
            var aId = div[0];
            var instr = div[1];
        
            if (!allPoints.Contains(aId))
                allPoints.Add(aId);
            
            if (instr.Contains(" from "))
            {
                var parts = instr.Split(" from ");
                var bId = parts[1];
                var numParts = parts[0].Split(",").Select(t => int.Parse(t.Replace("+", ""))).ToArray();
                var o = new int2(numParts[0], numParts[1]);
        
                if (!allPoints.Contains(bId))
                    allPoints.Add(bId);
                
                offsetOperations.Add(new OffsetOperation()
                {
                    Offset = o,
                    X = aId,
                    A = bId
                });
            }
            else if (instr.StartsWith("between"))
            {
                instr = instr.Remove(0, 8);
                var names = instr.Split(" and ");
                var bId = names[0];
                var cId = names[1];
                
                if (!allPoints.Contains(bId))
                    allPoints.Add(bId);
                if (!allPoints.Contains(cId))
                    allPoints.Add(cId);

                averageOperations.Add(new AverageOperation()
                {
                    X = aId,
                    A = bId,
                    B = cId
                });
            }
        }

        // Console.WriteLine($"Collected: {offsetOperations.Count} Offset operations");
        // Console.WriteLine($"Collected: {averageOperations.Count} Average operations");
        
        //Filter out everything not relevant for X
        HashSet<string> relevant = new HashSet<string>();
        HashSet<AverageOperation> relevantAvg = new HashSet<AverageOperation>();
        HashSet<OffsetOperation> relevantOffsets = new HashSet<OffsetOperation>();
        relevant.Add("X");
        
        while (true)
        {
            int preSum = relevant.Count + relevantAvg.Count + relevantOffsets.Count;

            foreach (var averageOperation in averageOperations)
            {
                if (relevant.Contains(averageOperation.A) ||
                    relevant.Contains(averageOperation.B) ||
                    relevant.Contains(averageOperation.X))
                {
                    relevant.Add(averageOperation.A);
                    relevant.Add(averageOperation.B);
                    relevant.Add(averageOperation.X);
                    
                    relevantAvg.Add(averageOperation);
                }
            }
            
            foreach (var offsetOperation in offsetOperations)
            {
                if (relevant.Contains(offsetOperation.X) ||
                    relevant.Contains(offsetOperation.A))
                {
                    relevant.Add(offsetOperation.X);
                    relevant.Add(offsetOperation.A);

                    relevantOffsets.Add(offsetOperation);
                }
            }
            
            int postSum = relevant.Count + relevantAvg.Count + relevantOffsets.Count;
            
            if (preSum == postSum)
                break;
        }

        allPoints = relevant.ToList();
        averageOperations = relevantAvg.ToList();
        offsetOperations = relevantOffsets.ToList();
        
        var graph = new DotGraph(directed: true);
        graph.Layout.Direction = DotLayoutDirection.LeftToRight;
        
        foreach (var point in allPoints)
        {
            var known = points.TryGetValue(point, out var val);
            
            graph.Nodes.Add(point, node =>
            {
                node.Style.FillStyle = DotNodeFillStyle.Regular;
                node.Style.FillColor = known ? Color.Red : Color.White;

                if (point == "X")
                    node.Style.FillColor = Color.Blue;
                
                node.Label = point + ": " + (known ? val.ToString() : "Unknown");
            });
        }
        
        foreach (var offsetOperation in offsetOperations)
        {
            var intermediateNodeId = $"Offset {offsetOperation.Offset.x}|{offsetOperation.Offset.y}";
            graph.Edges.Add(offsetOperation.A, intermediateNodeId);
            graph.Edges.Add(intermediateNodeId, offsetOperation.X);
        }
        
        foreach (var averageOperation in averageOperations)
        {
            var intermediateNodeId = $"Avg {averageOperation.A}|{averageOperation.B}";
            graph.Nodes.Add(intermediateNodeId);
            graph.Edges.Add(averageOperation.A, intermediateNodeId);
            graph.Edges.Add(averageOperation.B, intermediateNodeId);
            graph.Edges.Add(intermediateNodeId, averageOperation.X);
        }
        
        graph.Save("graph.gv");
    }

    public struct AssignOperation : IEquatable<AssignOperation>
    {
        public bool Equals(AssignOperation other)
        {
            return X == other.X && Value.Equals(other.Value);
        }

        public override bool Equals(object? obj)
        {
            return obj is AssignOperation other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Value);
        }

        public string X;
        public int2 Value;
    }
    
    public struct OffsetOperation : IEquatable<OffsetOperation>
    {
        //A = B + Offset
        public string X;
        public string A;
        public int2 Offset;

        public bool Equals(OffsetOperation other)
        {
            return X == other.X && A == other.A && Offset.Equals(other.Offset);
        }

        public override bool Equals(object? obj)
        {
            return obj is OffsetOperation other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, A, Offset);
        }
    }

    public struct AverageOperation : IEquatable<AverageOperation>
    {
        //X = (A + B) * 0.5
        public string X;
        public string A;
        public string B;

        public bool Equals(AverageOperation other)
        {
            return X == other.X && A == other.A && B == other.B;
        }

        public override bool Equals(object? obj)
        {
            return obj is AverageOperation other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, A, B);
        }
    }

    private double[,] GaussJordan(double[,] matrix)
    {
        matrix = GaussElimination(matrix);
        
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        int pivotRow = -1;
        
        //Hacky and not accurate impl of Gauss Jordan
        //Bring ref into rref form
        for (int col = 0; col < cols; col++)
        {
            int lastValueRow = -1;
            
            for (int row = 0; row < rows; row++)
            {
                var value = matrix[row, col];

                if (math.abs(value) > 0.01f)
                    lastValueRow = row;
            }

            if (lastValueRow <= pivotRow)
            {
                //No pivot
                continue;
            }

            pivotRow = lastValueRow;

            var pivotValue = matrix[lastValueRow, col];
            //Get the pivot element to 1
            //current * x = 1
            //x = 1 / current
            
            for (int innerCol = 0; innerCol < cols; innerCol++)
                matrix[lastValueRow, innerCol] /= pivotValue;
            
            for (int row = lastValueRow - 1; row >= 0; row--)
            {
                var rowVal = matrix[row, col];

                if (math.abs(rowVal) < 0.01f)
                    continue;
                
                //rowVal
                //pivot
                
                //rowVal + pivot * t = 0
                //pivot * t = -rowVal
                //t = -rowVal/pivot
                
                AddRow(matrix, lastValueRow, -rowVal, row);
            }
        }

        return matrix;
    }
    
    //Copied from last year
    private double[,] GaussElimination(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int pivotRow = 0;
        
        for (int col = 0; col < cols - 1 && pivotRow < rows; col++)
        {
            //Console.WriteLine($"{col}/{cols - 1}");
            
            double largestElement = 0;
            int largestRowIndex = -1;

            for (int r = pivotRow; r < rows; r++)
            {
                if (Math.Abs(matrix[r, col]) > largestElement)
                {
                    largestElement = Math.Abs(matrix[r, col]);
                    largestRowIndex = r;
                }
            }
            
            if (largestRowIndex == -1 || Math.Abs(largestElement) < 1e-5)
                continue;
            
            matrix = SwapRows(matrix, pivotRow, largestRowIndex);

            for (int i = (pivotRow + 1); i < rows; i++)
            {
                double factor = matrix[i, col] / matrix[pivotRow, col];
                
                matrix[i, col] = 0.0;
                
                for (int j = (col + 1); j < cols; j++)
                {
                    matrix[i, j] -= factor * matrix[pivotRow, j];
                }
            }
            
            // Console.WriteLine();
            // DisplayMatrix(matrix);
            // Console.WriteLine();
            pivotRow++;
        }
        
        return matrix;
    }
    
    /// <summary>
    /// Elementare zeilenoperation nr 1 ofc
    /// </summary>
    private double[,] SwapRows(double[,] matrix, int row1, int row2)
    {
        int cols = matrix.GetLength(1);
        
        for (int c = 0; c < cols; c++)
        {
            (matrix[row1, c], matrix[row2, c]) = (matrix[row2, c], matrix[row1, c]);
        }
        
        return matrix;
    }
    
    private void AddRow(double[,] matrix, int origin, double multi, int target)
    {
        int cols = matrix.GetLength(1);

        for (int col = 0; col < cols; col++)
            matrix[target, col] += matrix[origin, col] * multi;
    }
    
    private void WriteMatrixCsv(double[,] matrix, List<string> variables, string name)
    {
        StringBuilder csvData = new StringBuilder();
        const string seperator = ",";
        
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        Console.WriteLine("Starting write");
        for (var i = 0; i < variables.Count; i++)
        {
            if (i != 0)
                csvData.Append(seperator);
            
            var v = variables[i];
            csvData.Append(v);
        }

        for (var x = 0; x < rows; x++)
        {
            csvData.AppendLine();

            for (var i = 0; i < cols; i++)
            {
                if (i != 0)
                    csvData.Append(seperator);

                csvData.Append(matrix[x, i].ToString(CultureInfo.InvariantCulture));
            }
        }

        var path = AppDomain.CurrentDomain.BaseDirectory;
        path = Path.Combine(path, name + ".csv");
        File.WriteAllText(path, csvData.ToString());
        Console.WriteLine($"Written to {path}");
    }
    
    // private void ComplexSolve(List<string> input, Dictionary<string, int2> points)
    // {
    //     //Everything connected by an offset can be seen as associated
    //     
    //     //Idea: In order to solve the linear system we need to remove those additions
    //     //(a + o1) + (b + o2) = (c + o3) * 2
    //     //a + b + (o1 + o2) = 2c + 2o3
    //     //a + b - 2c = 2o3 - o1 - o2
    //     
    //     //Find all points that are not connected
    //     HashSet<string> allPoints = new HashSet<string>();
    //
    //     //Find all points first
    //     for (int i = 0; i < input.Count; i++)
    //     {
    //         var line = input[i];
    //             
    //         var div = line.Split(" is ");
    //         var aId = div[0];
    //         var instr = div[1];
    //
    //         allPoints.Add(aId);
    //         
    //         if (instr.Contains(" from "))
    //         {
    //             var parts = instr.Split(" from ");
    //             var bId = parts[1];
    //
    //             allPoints.Add(bId);
    //         }
    //         else if (instr.StartsWith("between"))
    //         {
    //             var names = instr.Split(" and ");
    //             var bId = names[0];
    //             var cId = names[1];
    //             
    //             allPoints.Add(bId);
    //             allPoints.Add(cId);
    //         }
    //     }
    //
    //     List<OffsetNumbers> connections = new List<OffsetNumbers>();
    //     
    //     Console.WriteLine($"Remaining: {allPoints.Count} variables");
    //     
    //     //Now filter
    //     foreach (var point in allPoints)
    //     {
    //         for (int i = 0; i < input.Count; i++)
    //         {
    //             var line = input[i];
    //             
    //             var div = line.Split(" is ");
    //             var aId = div[0];
    //             var instr = div[1];
    //         
    //             //a = o + b
    //             if (instr.Contains(" from "))
    //             {
    //                 var parts = instr.Split(" from ");
    //                 var bId = parts[1];
    //                 var numParts = parts[0].Split(",").Select(t => int.Parse(t.Replace("+", ""))).ToArray();
    //                 var o = new int2(numParts[0], numParts[1]);
    //
    //                 if (point == aId)
    //                 {
    //                     bool foundAssoc = false;
    //                     
    //                     foreach (var num in connections)
    //                     {
    //                         //Check if b already in some set
    //                         if (num.Names.Contains(bId))
    //                         {
    //                             if (foundAssoc)
    //                                 throw new InvalidOperationException("Should not happen");
    //                             
    //                             var index = num.Names.IndexOf(bId);
    //                             var bOffset = num.Offsets[index];
    //                             num.Names.Add(bId);
    //                             num.Offsets.Add(bOffset + o);
    //                             foundAssoc = true;
    //                         }
    //                     }
    //
    //                     if (!foundAssoc)
    //                     {
    //                         //Add as new
    //                         var on = new OffsetNumbers()
    //                         {
    //                             Names = new List<string>(),
    //                             Offsets = new List<int2>()
    //                         };
    //                         
    //                         on.Names.Add(point);
    //                         on.Offsets.Add(0);
    //                         connections.Add(on);
    //                     }
    //                 }
    //
    //                 if (point == bId)
    //                 {
    //                     bool foundAssoc = false;
    //                     
    //                     foreach (var num in connections)
    //                     {
    //                         if (num.Names.Contains(aId))
    //                         {
    //                             if (foundAssoc)
    //                                 throw new InvalidOperationException("Should not happen");
    //                             
    //                             var index = num.Names.IndexOf(aId);
    //                             var aOffset = num.Offsets[index];
    //                             num.Names.Add(bId);
    //                             num.Offsets.Add(aOffset - o);
    //                             foundAssoc = true;
    //                         }
    //                     }
    //
    //                     if (!foundAssoc)
    //                     {
    //                         //Add as new
    //                         var on = new OffsetNumbers()
    //                         {
    //                             Names = new List<string>(),
    //                             Offsets = new List<int2>()
    //                         };
    //                         
    //                         on.Names.Add(point);
    //                         on.Offsets.Add(0);
    //                         connections.Add(on);
    //                     }
    //                 }
    //             }
    //         }
    //     }
    //     
    //     Console.WriteLine($"Found {connections.Count} unique variables from {allPoints.Count}");
    // }

    private void SimpleSolve(PuzzleData inputData)
    {
        //Just brute force
        var points = inputData.points;
        int totalFound = 0;
            
        while (true)
        {
            var totalSum = inputData.CheckSum;

            var avgCopy = new HashSet<AverageOperation>(inputData.averageOperations);
            foreach (var avgOps in avgCopy)
            {
                var xExists = points.ContainsKey(avgOps.X);
            
                //x = (a + b) / 2
                //2x = a + b
                //a = 2x - b
                //b = 2x - a
                var aExists = points.ContainsKey(avgOps.A);
                var bExists = points.ContainsKey(avgOps.B);

                if (aExists && bExists && xExists)
                {
                    //No unknowns, so its not relevant
                    inputData.averageOperations.Remove(avgOps);
                    totalFound++;
                }
                else if (bExists && xExists)
                {
                    var bVal = points[avgOps.B];
                    var xVal = points[avgOps.X];
                    points[avgOps.A] = xVal * 2 - bVal;
                    inputData.averageOperations.Remove(avgOps);
                    totalFound++;
                }
                else if (aExists && bExists)
                {
                    var bVal = points[avgOps.B];
                    var aVal = points[avgOps.A];
                    points[avgOps.X] = (bVal + aVal) / 2;
                    inputData.averageOperations.Remove(avgOps);
                    totalFound++;
                }
                else if (aExists && xExists)
                {
                    var xVal = points[avgOps.X];
                    var aVal = points[avgOps.A];
                    points[avgOps.B] = xVal * 2 - aVal;
                    inputData.averageOperations.Remove(avgOps);
                    totalFound++;
                }
            }

            var offsetCopy = new HashSet<OffsetOperation>(inputData.offsetOperations);
            foreach (var offsetOp in offsetCopy)
            {
                //X = O + A
                var xExists = points.ContainsKey(offsetOp.X);
                var aExists = points.ContainsKey(offsetOp.A);

                if (xExists && aExists)
                {
                    //No unknowns, so its not relevant
                    inputData.offsetOperations.Remove(offsetOp);
                    totalFound++;
                }
                else if (xExists && !aExists)
                {
                    var x = points[offsetOp.X];
                    var a = x - offsetOp.Offset;
                    points.Add(offsetOp.A, a);
                    inputData.offsetOperations.Remove(offsetOp);
                    totalFound++;
                }
                else if (!xExists && aExists)
                {
                    var a = points[offsetOp.A];
                    var x = offsetOp.Offset + a;
                    points.Add(offsetOp.X, x);
                    inputData.offsetOperations.Remove(offsetOp);
                    totalFound++;
                }
            }

            var allPointsCopy = new HashSet<string>(inputData.allPoints);
            foreach (var se in allPointsCopy)
            {
                bool isUsed = false;

                foreach (var avgOp in inputData.averageOperations)
                {
                    if (avgOp.A == se || avgOp.B == se || avgOp.X == se)
                    {
                        isUsed = true;
                        break;
                    }
                }
                
                foreach (var offsetOp in inputData.offsetOperations)
                {
                    if (offsetOp.X == se || offsetOp.A == se)
                    {
                        isUsed = true;
                        break;
                    }
                }
                
                if (!isUsed)
                {
                    inputData.allPoints.Remove(se);
                    totalFound++;
                }
            }
            
            if (totalSum == inputData.CheckSum)
               break; //nothing changed
        }
        
        Console.WriteLine($"SimpleSolve: Resolved {totalFound} things");
    }
    
    private void Part1()
    {
        var input = GetAocInputAsLines();
        
        Dictionary<string, int2> points = new Dictionary<string, int2>();

        int iter = 0;
        
        while (true)
        {
            Console.WriteLine($"[{points.Count}/{input.Length}] Iteration {iter}");
            iter++;
            
            for (int i = 0; i < input.Length; i++)
            {
                var line = input[i];
                var res = TryGetPoint(line, points);
            }
            
            if (points.TryGetValue("X", out var point))
            {
                Console.WriteLine($"X at: {point}");
                break;
            }
        }
    }
    
    private string TryGetPoint(string input, Dictionary<string, int2> points)
    {
        var parts = input.Split(" is ");
        var name = parts[0];
        var instr = parts[1];

        if (instr.StartsWith("at"))
        {
            instr = instr.Remove(0, 3);
            var nums = instr.Split(",").Select(int.Parse).ToArray();
            points[name] = new int2(nums[0], nums[1]);
        }
        else if (instr.StartsWith("between"))
        {
            instr = instr.Remove(0, 8);
            var names = instr.Split(" and ");

            if (points.ContainsKey(names[0]))
            {
                if (points.ContainsKey(names[1]))
                {
                    points[name] = (points[names[0]] + points[names[1]]) / 2;
                }
                else if (points.TryGetValue(name, out int2 result))
                {
                    var p2 = result * 2 - points[names[0]];
                    points[names[1]] = p2;
                }
            }
            else
            {
                if (points.TryGetValue(names[1], out int2 p2) &&
                    points.TryGetValue(name, out int2 result))
                {
                    //res = (a + b) / 2
                    //res * 2 = a + b
                    //a = res * 2 - b
                    var p1 = result * 2 - p2;
                    points[names[0]] = p1;
                }
            }
        }
        else if (instr.Contains(" from "))
        {
            var p = instr.Split(" from ");
            var refNode = p[1];

            var numParts = p[0].Split(",").Select(t => int.Parse(t.Replace("+", ""))).ToArray();
            var offset = new int2(numParts[0], numParts[1]);
            
            if (!points.TryGetValue(refNode, out int2 value))
            {
                if (points.TryGetValue(name, out var existingPoint))
                {
                    //Reverse logic
                    points[refNode] = existingPoint - offset;
                }
                
                return name;
            }
            
            points[name] = value + offset;
        }
        
        return name;
    }
}