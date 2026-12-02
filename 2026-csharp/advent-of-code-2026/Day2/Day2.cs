namespace Day2;

public class D2_Tasks
{
    private static string repeatPattern = "roygbv";
    
    public static string[] LoadData(string fileName)
    {
        string program = File.ReadAllText($"C:\\Users\\dias01s\\SafeDownloads\\advent-of-code\\2026-csharp\\advent-of-code-2026\\Day2\\{fileName}");
        string[] programColours = program.Select(c => c.ToString()).ToArray();
        return programColours;
    }
    
    public static void Task1(string[] program)
    {
        int distance = DistanceCalculator(program);
        Console.WriteLine($"The answer to day 2, task 1 is {distance}");
    }
    
    public static void Task2(string[] program)
    {
        var customOrder = new List<string> { "r", "v", "b", "g", "y", "o" };
        string[] reorderedProgram = program.OrderBy(c => customOrder.IndexOf(c)).ToArray();
        
        int distance = DistanceCalculator(reorderedProgram);
        Console.WriteLine($"The answer to day 2, task 2 is {distance}");
    }
    
    public static int DistanceCalculator(string[] program)
    {
        int distance = 0;
        int currentPosition = 0;
        
        foreach (var colour in program)
        {
            int waypointPosition = repeatPattern.IndexOf(colour);
            int distanceMoved = waypointPosition - currentPosition > 0 
                ? waypointPosition - currentPosition
                : repeatPattern.Length + (waypointPosition - currentPosition);
            
            distance += distanceMoved;
            currentPosition = waypointPosition;
        }
        
        return distance;
    }
}