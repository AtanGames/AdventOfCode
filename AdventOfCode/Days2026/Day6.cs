using Unity.Mathematics;

namespace AdventOfCode.Days2026;

/// <summary>
/// This solution is a mess
/// </summary>
public class Day6 : DayBase
{
    protected override int Day => 6;
    protected override int Year => 2026;

    protected override string GetAocInput()
    {
        //return "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";
        
        return base.GetAocInput();
    }

    public override void Run()
    {
        Part2();
    }

    private void Part1()
    {
        var lines = GetAocInputAsLines();

        Dictionary<int, HashSet<int>> graph = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var nLeft = int.Parse(parts[0]);

            var con = parts[1].Split(',');
            var connections = con.Select(int.Parse).ToHashSet();
            graph.Add(nLeft, connections);
        }
        
        //Verify connections
        var copy = new Dictionary<int, HashSet<int>>(graph);
        foreach (var keyValuePair in copy)
        {
            var own = keyValuePair.Key;

            foreach (var i in keyValuePair.Value)
            {
                if (!graph.ContainsKey(i))
                    graph.Add(i, new HashSet<int>());
                
                graph[i].Add(own);
            }
        }
        
        Console.WriteLine($"Found: {graph.Count} nodes");

        //Idea: Just remove all nodes with less than 4 connections until only 1 is left
        while (graph.Count > 1)
        {
            HashSet<int> toRemove = new HashSet<int>();
            
            foreach (var kvp in graph)
                if (kvp.Value.Count < 4)
                    toRemove.Add(kvp.Key);
                
            foreach (var i in toRemove)
                graph.Remove(i);
            
            foreach (var keyValuePair in graph)
                keyValuePair.Value.RemoveWhere(toRemove.Contains);
            
            Console.WriteLine($"Reduced count to: {graph.Count}");
        }
        
        Console.WriteLine($"Last: {graph.First().Key}");
    }

    private void Part2()
    {
        var lines = GetAocInputAsLines();
        
        Dictionary<int, HashSet<int>> graph = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var nLeft = int.Parse(parts[0]);
        
            var con = parts[1].Split(',');
            var connections = con.Select(int.Parse).ToHashSet();
            graph.Add(nLeft, connections);
        }
        
        //Verify connections
        var copy = new Dictionary<int, HashSet<int>>(graph);
        foreach (var keyValuePair in copy)
        {
            var own = keyValuePair.Key;
        
            foreach (var i in keyValuePair.Value)
            {
                if (!graph.ContainsKey(i))
                    graph.Add(i, new HashSet<int>());
                
                graph[i].Add(own);
            }
        }
        
        Console.WriteLine($"Found: {graph.Count} nodes");
        
        //Since its square we can calculate some stuff
        //1 => 1
        //9 => 3
        //25 => 5
        var size = (int)math.sqrt(graph.Count);
        Console.WriteLine($"Grid size: {size}x{size}");

        var layers = (int)math.ceil(size / 2f);
        List<HashSet<int>> gridLayers = new List<HashSet<int>>();
        
        var graphCopy = new Dictionary<int, HashSet<int>>();
        
        foreach (var keyValuePair in graph)
        {
            HashSet<int> nCopy = new HashSet<int>(keyValuePair.Value);
            graphCopy.Add(keyValuePair.Key, nCopy);
        }
        
        for (int i = 0; i < layers; i++)
        {
            const int maxConnections = 3;
            
            HashSet<int> toRemove = new HashSet<int>();
            
            foreach (var kvp in graphCopy)
                if (kvp.Value.Count <= maxConnections)
                    toRemove.Add(kvp.Key);
            
            foreach (var j in toRemove)
                graphCopy.Remove(j);
            
            foreach (var keyValuePair in graphCopy)
                keyValuePair.Value.RemoveWhere(toRemove.Contains);
            
            gridLayers.Add(toRemove);
            
            Console.WriteLine($"Removed layer {i}/{layers}");
        }

        if (graphCopy.Count != 0)
            throw new InvalidOperationException("Type shit");
        
        //Build from inside out
        int[,] grid = new int[size, size];

        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                grid[i, j] = int.MaxValue;
        
        var center = (int)math.floor(size / 2f);

        int centerOffset = 0;
        gridLayers.Reverse();
        for (var i = 0; i < gridLayers.Count; i++)
        {
            var gridLayer = gridLayers[i];
            if (gridLayer.Count == 1)
            {
                grid[center, center] = gridLayer.First();
            }
            else if (gridLayer.Count == 8)
            {
                //Second layer needs special treatment as well
                
                var innerLayer = gridLayers[i - 1];
                var edges = gridLayer.Where(t => !graph[t].Overlaps(innerLayer)).ToArray();
                
                if (edges.Length != 4)
                    throw new InvalidOperationException($"Should not happen, count is: {edges.Length}");

                var nonEdges = gridLayer.Where(t => !edges.Contains(t)).ToArray();

                var firstNonEdge = nonEdges.First();
                //Place this anywhere
                grid[center - 1, center] = firstNonEdge;
                //Find any edge
                var firstEdges = edges.Where(t => graph[t].Contains(firstNonEdge)).ToArray();
                //Cant now if it goes up or down, this sucks so much
                grid[center - 1, center + 1] = firstEdges[0];
                grid[center - 1, center - 1] = firstEdges[1];

                var upperNonEdge = nonEdges.First(t => graph[t].Contains(firstEdges[0]) && t != firstNonEdge);
                grid[center, center + 1] = upperNonEdge;
                
                var lowerNonEdge = nonEdges.First(t => graph[t].Contains(firstEdges[1]) && t != firstNonEdge);
                grid[center, center - 1] = lowerNonEdge;

                grid[center + 1, center] = nonEdges.First(t => t != firstNonEdge && t != upperNonEdge && t != lowerNonEdge);
                grid[center + 1, center + 1] = edges.First(t => graph[t].Contains(grid[center + 1, center])
                                                                && graph[t].Contains(grid[center, center + 1]));
                grid[center + 1, center - 1] = edges.First(t => graph[t].Contains(grid[center + 1, center])
                                                                && graph[t].Contains(grid[center, center - 1]));
            }
            else
            {
                var innerLayer = gridLayers[i - 1];
                var innerInnerLayer = gridLayers[i - 2];
                var innerEdges = innerLayer.Where(t => !graph[t].Overlaps(innerInnerLayer)).ToArray();
                
                if (innerEdges.Length != 4)
                    throw new InvalidOperationException($"Should not happen, count is: {innerEdges.Length}");
                
                var min = new int2(center - centerOffset, center - centerOffset);
                var max = new int2(center + centerOffset, center + centerOffset);

                HashSet<int> placed = new HashSet<int>();
                bool innerStuffDone = false;
                
                //Do this three times so that edges are sure to be filled up
                while (gridLayer.Count > 0)
                {
                    var foundCount = 0;
                    
                    for (int x = min.x; x <= max.x; x++)
                    {
                        for (int y = min.y; y <= max.y; y++)
                        {
                            var gridPos = grid[x, y];

                            if (gridPos != int.MaxValue)
                                continue; //Has already been set

                            HashSet<int> neighbours = new HashSet<int>();
                        
                            if (x > min.x && grid[x - 1, y] != int.MaxValue)
                                neighbours.Add(grid[x - 1, y]);
                            if (x < max.x && grid[x + 1, y] != int.MaxValue)
                                neighbours.Add(grid[x + 1, y]);
                            if (y > min.y && grid[x, y - 1] != int.MaxValue)
                                neighbours.Add(grid[x, y - 1]);
                            if (y < max.y && grid[x, y + 1] != int.MaxValue)
                                neighbours.Add(grid[x, y + 1]);

                            if (!innerStuffDone)
                            {
                                //Remove any neighboar that is a inner edge because those have multiple neighboars on an outer layer
                                neighbours.RemoveWhere(t => innerEdges.Contains(t));
                                neighbours.RemoveWhere(placed.Contains);
                            }
                            
                            if (neighbours.Count < 1)
                                continue; //Needs only 1 because it only uses nodes that are known to have 1 neighboar on outer layer

                            var id = gridLayer.Where(t => graph[t].IsSupersetOf(neighbours)).ToArray();

                            if (id.Length != 1)
                            {
                                for (int xx = 0; xx < size; xx++)
                                {
                                    bool wroteAny = false;
                                    
                                    for (int yy = 0; yy < size; yy++)
                                    {
                                        if (grid[xx, yy] == int.MaxValue)
                                            continue;
                                        
                                        Console.Write("- " + grid[xx, yy] + " - ");
                                        wroteAny = true;
                                    }

                                    if (wroteAny)
                                        Console.WriteLine();
                                }
                                
                                throw new InvalidOperationException($"id not found, count is: {id.Length}");
                            }
                            
                            grid[x, y] = id[0];
                            gridLayer.Remove(id[0]);
                            placed.Add(id[0]);
                            foundCount++;
                        }
                    }

                    if (foundCount == 0)
                    {
                        if (!innerStuffDone)
                        {
                            innerStuffDone = true;
                            continue;
                        }
                        
                        for (int xx = 0; xx < size; xx++)
                        {
                            bool wroteAny = false;
                                    
                            for (int yy = 0; yy < size; yy++)
                            {
                                if (grid[xx, yy] == int.MaxValue)
                                    continue;
                                        
                                Console.Write("- " + grid[xx, yy] + " - ");
                                wroteAny = true;
                            }

                            if (wroteAny)
                                Console.WriteLine();
                        }
                        
                        throw new InvalidOperationException();
                    }
                }
                
                foreach (var i1 in placed)
                    gridLayer.Add(i1);
            }

            Console.WriteLine($"Completed rebuild with offset: {centerOffset}");
            centerOffset++;
        }

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
                Console.Write("- " + grid[x, y] + " - ");
            
            Console.WriteLine();
        }
        
        //Finally actually do the calculations
        var id1Pos = float2.zero;
        var id2Pos = float2.zero;
        var id3Pos = float2.zero;
        
        var idXPos = float2.zero;
        int idX = 2026;
        
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                var val = grid[x, y];

                if (val == 1)
                    id1Pos = new float2(x, y);
                else if (val == 2)
                    id2Pos = new float2(x, y);
                else if (val == 3)
                    id3Pos = new float2(x, y);
                else if (val == idX)
                    idXPos = new float2(x, y);
            }
        }

        var id1Target = new int2(47, 30);
        var id2Target = new int2(29, 59);
        var id3Target = new int2(56, 35);
        // var id1Target = new float2(11, 20);
        // var id2Target = new float2(10, 22);
        // var id3Target = new float2(12, 20);
        
        //try 2, just treat it as two triangles, build two unit axis and done
        var fromTrisA = id1Pos;
        var fromTrisB = id2Pos;
        var fromTrisC = id3Pos;

        var toTrisA = id1Target;
        var toTrisB = id2Target;
        var toTrisC = id3Target;

        var fromAtB = fromTrisB - fromTrisA;
        var toAtB = toTrisB - toTrisA;

        var fromAtC = fromTrisC - fromTrisA;
        var toAtC = toTrisC - toTrisA;
        var fromPrimaryAxis = fromAtB;
        var toPrimaryAxis = toAtB;
        
        //Build a affine matrix
        float3x3 fromLocalToWorld = new float3x3(new float3(fromPrimaryAxis, 0), new float3(fromAtC, 0), new float3(fromTrisA, 1));
        float3x3 toLocalToWorld = new float3x3(new float3(toPrimaryAxis, 0), new float3(toAtC, 0), new float3(toTrisA, 1));
        
        //We want to move from to, so invert from to get a worldToLocal matrix
        fromLocalToWorld = math.inverse(fromLocalToWorld);
        //Why we have to invert from and not to, idk, I just trial and errored this

        var id1World = math.mul(fromLocalToWorld, new float3(id1Pos, 1));
        var id1Res = math.mul(toLocalToWorld, id1World).xy;
        var id2World = math.mul(fromLocalToWorld, new float3(id2Pos, 1));
        var id2Res = math.mul(toLocalToWorld, id2World).xy;
        var id3World = math.mul(fromLocalToWorld, new float3(id3Pos, 1));
        var id3Res = math.mul(toLocalToWorld, id3World).xy;
        var idXWorld = math.mul(fromLocalToWorld, new float3(idXPos, 1));
        var idXRes = math.mul(toLocalToWorld, idXWorld).xy;
        
        Console.WriteLine($"Input: {id1Pos}, Target: {id1Target}, World: {id1World}, Result: {id1Res}");
        Console.WriteLine($"Input: {id2Pos}, Target: {id2Target}, World: {id2World}, Result: {id2Res}");
        Console.WriteLine($"Input: {id3Pos}, Target: {id3Target}, World: {id3World}, Result: {id3Res}");
        Console.WriteLine($"Input: {idXPos}, World: {idXWorld}, Result: {idXRes}");

        //Note to self: I should quit Aoc
        //Idea: Use each point to find one of the transformation components
        //First point used for translation
        // var offset = id1Target - id1Pos;
        // Console.WriteLine($"Offset: {offset}");
        // id1Pos += offset;
        // id2Pos += offset;
        // id3Pos += offset;
        // //Second one for rotation
        // //They can be used as vectors since id1 is now (0, 0)
        // var angle = SignedAngle(math.normalize(id2Pos), math.normalize(id2Target));
        // Console.WriteLine($"Rotation Angle: {angle}");
        //
        // float2x2 rotationMatrix = new float2x2()
        // {
        //     c0 = new float2(math.cos(angle), math.sin(angle)),
        //     c1 = new float2(-math.sin(angle), math.cos(angle))
        // };
        //
        // id2Pos = math.mul(rotationMatrix, id2Pos);
        // id3Pos = math.mul(rotationMatrix, id3Pos);
        //
        // if (math.all(id2Pos != id2Target))
        //     throw new InvalidOperationException("Rotation failed");
        //
        // //Last one for scale
        // //Since we only care about how the thing is mirrored we can just read that from the angle I think
        // var scaleOffset = id3Target - id3Pos;
        //
        // float2 scale = new float2(1f, 1f);
        //
        // if (math.abs(scaleOffset.x) > 0f)
        //     scale = new float2(-1f, 1f);
        // if (math.abs(scaleOffset.y) > 0f)
        //     scale = new float2(scale.x, -1f);
        //
        // id3Pos *= scale;
        //
        // if (math.all(id3Pos != id3Target))
        //     throw new InvalidOperationException("Scaling failed");
        //
        // idXPos += offset;
        // idXPos = (int2)math.mul(rotationMatrix, idXPos);
        // idXPos *= scale;
        // idXPos += initialOffset;
        //
        // // idXPos += 1;
        // // idXPos = math.ceil(idXPos);
        //
        // Console.WriteLine($"{idX} became {idXPos}");
    }
    
    // public static float SignedAngle(float2 from, float2 to)
    // {
    //     float cross = from.x * to.y - from.y * to.x;
    //     return math.atan2(cross, math.dot(from, to));
    // }
    
    //This failed terribly
    // private void Part2()
    // {
    //     var lines = GetAocInputAsLines();
    //
    //     Dictionary<int, HashSet<int>> graph = new Dictionary<int, HashSet<int>>();
    //     foreach (var line in lines)
    //     {
    //         var parts = line.Split('-');
    //         var nLeft = int.Parse(parts[0]);
    //
    //         var con = parts[1].Split(',');
    //         var connections = con.Select(int.Parse).ToHashSet();
    //         graph.Add(nLeft, connections);
    //     }
    //     
    //     //Verify connections
    //     var copy = new Dictionary<int, HashSet<int>>(graph);
    //     foreach (var keyValuePair in copy)
    //     {
    //         var own = keyValuePair.Key;
    //
    //         foreach (var i in keyValuePair.Value)
    //         {
    //             if (!graph.ContainsKey(i))
    //                 graph.Add(i, new HashSet<int>());
    //             
    //             graph[i].Add(own);
    //         }
    //     }
    //     
    //     Console.WriteLine($"Found: {graph.Count} nodes");
    //
    //     //ok ok, we just take the grid apart 1 by 1 to figure out where the center is and then
    //     //put it back together type shit
    //
    //     Queue<int> removalOrder = new Queue<int>();
    //
    //     var graphCopy = new Dictionary<int, HashSet<int>>();
    //     
    //     foreach (var keyValuePair in graph)
    //     {
    //         HashSet<int> nCopy = new HashSet<int>(keyValuePair.Value);
    //         graphCopy.Add(keyValuePair.Key, nCopy);
    //     }
    //     
    //     while (graph.Count > 0)
    //     {
    //         //Try removing any with 1 connection, than 2, ...
    //         //+ only remove one at a time for correct ordering
    //         for (int conCount = 0; conCount <= 4; conCount++)
    //         {
    //             HashSet<int> toRemove = new HashSet<int>();
    //         
    //             foreach (var kvp in graph)
    //                 if (kvp.Value.Count <= conCount)
    //                     toRemove.Add(kvp.Key);
    //
    //             if (toRemove.Count == 0) //Needs more con
    //                 continue;
    //
    //             foreach (var i in toRemove)
    //                 graph.Remove(i);
    //         
    //             foreach (var keyValuePair in graph)
    //                 keyValuePair.Value.RemoveWhere(toRemove.Contains);
    //         
    //             foreach (var i in toRemove)
    //                 removalOrder.Enqueue(i);
    //             
    //             break;
    //         }
    //         
    //         Console.WriteLine($"Reduced count to: {graph.Count}");
    //     }
    //
    //     graph = graphCopy;
    //
    //     removalOrder = new Queue<int>(removalOrder.Reverse());
    //     var center = removalOrder.Dequeue();
    //     //Ok and now??
    //     
    //     Console.WriteLine($"{center} at 0/0/0");
    //     
    //     Dictionary<int, int2> numToPos = new Dictionary<int, int2>();
    //     Dictionary<int2, int> posToNum = new Dictionary<int2, int>();
    //     
    //     numToPos.Add(center, int2.zero);
    //     posToNum.Add(int2.zero, center);
    //
    //     int candidateAllowance = 1;
    //     List<int> skipped = new List<int>();
    //     
    //     while (removalOrder.TryDequeue(out var toAdd) || skipped.Count > 0)
    //     {
    //         if (removalOrder.Count == 0)
    //         {
    //             //Means we skipped everything because of to low allowance, I hate this code
    //             candidateAllowance++;
    //             skipped.Reverse();
    //             removalOrder = new Queue<int>(skipped);
    //             skipped.Clear();
    //         }
    //         
    //         //But where? Maybe just guess for the first one and then align other ones?
    //
    //         var neighbours = graph[toAdd];
    //
    //         HashSet<int2> gridNeighbours = new HashSet<int2>();
    //         
    //         foreach (var neighbour in neighbours)
    //             if (numToPos.TryGetValue(neighbour, out var val))
    //                 gridNeighbours.Add(val);
    //
    //         if (gridNeighbours.Count == 0)
    //         {
    //             //Skip for now
    //             skipped.Add(toAdd);
    //             continue;
    //         }
    //
    //         HashSet<int2> candidates = new HashSet<int2>();
    //         bool candidatesSet = false;
    //         
    //         foreach (var gridNeighbour in gridNeighbours)
    //         {
    //             HashSet<int2> possiblePlacements = new HashSet<int2>();
    //             
    //             for (int ort = 0; ort < 4; ort++)
    //             {
    //                 int2 offset = new int2(ort % 2, (ort + 1) % 2);
    //                 if (ort > 1)
    //                     offset *= -1;
    //
    //                 var pos = gridNeighbour + offset;
    //
    //                 if (posToNum.ContainsKey(pos))
    //                     continue; //Already set, cant be used
    //
    //                 possiblePlacements.Add(pos);
    //             }
    //
    //             //If no other tile was run yet, add all possible positions
    //             if (!candidatesSet)
    //             {
    //                 candidatesSet = true;
    //                 foreach (var possiblePlacement in possiblePlacements)
    //                 {
    //                     candidates.Add(possiblePlacement);
    //                 }
    //             }
    //             else
    //             {
    //                 //Otherwise only keep the ones that match
    //                 candidates = candidates.Intersect(possiblePlacements).ToHashSet();
    //             }
    //         }
    //
    //         if (candidates.Count == 0)
    //         {
    //             Console.WriteLine($"Failed, candidate count for {toAdd} is: {candidates.Count}");
    //             return;
    //         }
    //
    //         if (candidates.Count > candidateAllowance)
    //         {
    //             //Skip for now
    //             skipped.Add(toAdd);
    //             continue;
    //         }
    //
    //         candidateAllowance = 1;
    //         if (skipped.Count > 0)
    //         {
    //             skipped.Reverse();
    //             foreach (var i in skipped)
    //                 removalOrder.Enqueue(i);
    //         }
    //         
    //         var finalPos = candidates.First();
    //         Console.WriteLine($"{toAdd} at {finalPos} with {candidates.Count} candidates");
    //         posToNum.Add(finalPos, toAdd);
    //         numToPos.Add(toAdd, finalPos);
    //     }
    //     
    //     Console.WriteLine("Completed");
    // }
}