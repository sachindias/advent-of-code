namespace Day3;
using System;

public class D3Tasks
{
    private static string repeatPattern = "roygbv";
    
    public static List<int[]> LoadData(string fileName)
    {
        string rawInput = File.ReadAllText($"C:\\Users\\dias01s\\SafeDownloads\\advent-of-code\\2026-csharp\\advent-of-code-2026\\Day3\\{fileName}");
        string[] rawforestPostions = rawInput.Split(new char[] {'\n'}, StringSplitOptions.RemoveEmptyEntries);
        
        string[][] forestPostions = new string[rawforestPostions.Length][];
        for (int n = 0; n < rawforestPostions.Length; n++)
        {
            string forestLine = rawforestPostions[n];
            forestPostions[n] = forestLine.Select(c => c.ToString()).ToArray();
        }
        
        var treePositions = new List<int[]>();
        for (int i = 0; i < forestPostions.Length; i++)
        {
            for (int j = 0; j < forestPostions[i].Length; j++)
            {
                if (forestPostions[i][j] == "#")
                {
                    treePositions.Add([i, j]);
                }
            }
        }
        
        return treePositions;
    }
    
    public static void Task1(List<int[]> treePositions)
    {
        int squareCount = 0;
        foreach (var treePosition in treePositions)
        {
            var bPositions = treePositions.Where(pos => pos[1] == treePosition[1] && pos[0] > treePosition[0])?.ToArray();
            var cPositions = treePositions.Where(pos => pos[0] == treePosition[0] && pos[1] > treePosition[1])?.ToArray();
            if (bPositions == null || cPositions == null)
            {
                continue;
            }
            
            foreach(var bPosition in bPositions)
            {
                foreach(var cPosition in cPositions)
                {
                    var dPositions = treePositions.Where(pos => pos[0] == bPosition[0] 
                          && pos[1] == cPosition[1] 
                          && pos[0] - cPosition[0] == pos[1] - bPosition[1])?.ToArray();

                    if (dPositions != null)
                    {
                        squareCount += dPositions.Length;
                    }
                }
            }
        }
        
        Console.WriteLine($"The answer to day 3, task 1 is {squareCount}");
    }
    
    public static void Task2(List<int[]> treePositions)
    {
        int squareCount = 0;
        foreach (var treePosition in treePositions)
        {
            var higherXPositions = treePositions.Where(pos => pos[1] > treePosition[1])?.ToArray();
            
            if (higherXPositions == null)
            {
                continue;
            }
            
            foreach (var higherXPosition in higherXPositions)
            {
                if (higherXPosition[0] < treePosition[0])
                {
                    continue;
                }
                
                var rise = higherXPosition[0] - treePosition[0];
                var run = higherXPosition[1] - treePosition[1];
                var cPositionExists = treePositions.Any(pos => pos[1] == treePosition[1] - rise && pos[0] == treePosition[0] + run);
                var dPositionExists = treePositions.Any(pos => pos[1] == higherXPosition[1] - rise && pos[0] == higherXPosition[0] + run);
                
                if (cPositionExists && dPositionExists)
                {
                    squareCount++;
                }
            }
        }
        Console.WriteLine($"The answer to day 3, task 2 is {squareCount}");
    }
}