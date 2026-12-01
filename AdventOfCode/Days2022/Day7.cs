namespace AdventOfCode.Days2022;

public class Day7 : DayBase
{
    protected override int Day => 7;
    protected override int Year => 2022;

    private interface INode
    {
        public long GetSize();
    }

    private class File : INode
    {
        public long Size;
        
        public long GetSize()
        {
            return Size;
        }
    }
    
    private class Directory : INode
    {
        public readonly Dictionary<string, INode> Childs;
        public Directory Parent;
        
        public Directory(Directory parent)
        {
            Parent = parent;
            Childs = new Dictionary<string, INode>();
        }
        
        public Directory ChangeDirectory(string[] parts)
        {
            if (parts.Length == 0)
                return this;

            var next = parts[0];

            if (next == "..")
                return Parent.ChangeDirectory(parts.Skip(1).ToArray());
            
            if (Childs.TryGetValue(next, out var node))
            {
                if (node is File)
                {
                    throw new InvalidOperationException();
                }

                return (node as Directory)!.ChangeDirectory(parts.Skip(1).ToArray());
            }
            else
            {
                var newDir = new Directory(this);
                Childs.Add(next, newDir);
                return newDir.ChangeDirectory(parts.Skip(1).ToArray());
            }
        }

        public void AddDirectory(string dirName)
        {
            Childs.Add(dirName, new Directory(this));
        }

        public void AddFile(string name, long size)
        {
            Childs.Add(name, new File()
            {
                Size = size
            });
        }

        public long GetSize()
        {
            long size = 0;
            
            foreach (var keyValuePair in Childs)
            {
                size += keyValuePair.Value.GetSize();
            }

            return size;
        }
    }
    
    protected override string GetAocInput()
    {
       return base.GetAocInput();

        //return
       //     "$ cd /\n$ ls\ndir a\n14848514 b.txt\n8504156 c.dat\ndir d\n$ cd a\n$ ls\ndir e\n29116 f\n2557 g\n62596 h.lst\n$ cd e\n$ ls\n584 i\n$ cd ..\n$ cd ..\n$ cd d\n$ ls\n4060174 j\n8033020 d.log\n5626152 d.ext\n7214296 k";
    }
    
    public override void Run()
    {
        var lines = GetAocInputAsLines();

        Directory rootDirectory = new Directory(null);
        Directory currentDirectory = rootDirectory;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (line.StartsWith("$ cd"))
            {
                var path = line.Remove(0, 5);

                if (path.StartsWith("/"))
                {
                    path = path.Remove(0, 1);
                    var parts = path.Split("/");

                    currentDirectory = rootDirectory.ChangeDirectory(parts);
                }
                else
                {
                    var parts = path.Split("/");

                    currentDirectory = currentDirectory.ChangeDirectory(parts);
                }
            }
            else if (line.StartsWith("$ ls"))
            {
                for (int j = 1; (i + j) < lines.Length; j++)
                {
                    var output = lines[i + j];

                    if (output.StartsWith("$"))
                        break;

                    if (output.StartsWith("dir"))
                    {
                        var dirName = output.Remove(0, 4);
                        currentDirectory.AddDirectory(dirName);
                    }
                    else
                    {
                        var parts = output.Split(" ");
                        var size = long.Parse(parts[0]);
                        var name = parts[1];

                        currentDirectory.AddFile(name, size);
                    }
                }
            }
        }
        
        Console.WriteLine("Total size: " + GetSizeRec(rootDirectory));
    }

    private long GetSizeRec(INode current, int depth = 0)
    {
        if (current is File)
            return 0;

        var size = current.GetSize();
        
        const int minSize = 100000;
        if (size > minSize)
            size = 0;
        
        var dir = current as Directory;
        long total = size;
        
        foreach (var keyValuePair in dir!.Childs)
        {
            Console.WriteLine(new string(' ', depth) + keyValuePair.Key + " " + current.GetSize());
            total += GetSizeRec(keyValuePair.Value, depth + 1);
        }
        
        return total;
    }
}