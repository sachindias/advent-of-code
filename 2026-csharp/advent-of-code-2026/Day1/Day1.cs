namespace Day1;

public class D1_Tasks
{
    public static List<int> LoadData(string fileName)
    {
        string lines = File.ReadAllText($"C:\\Users\\dias01s\\SafeDownloads\\advent-of-code\\2026-csharp\\advent-of-code-2026\\Day1\\{fileName}");
        List<int> numbers = new List<int>();
        
        foreach (var line in lines.Split('\n'))
        {
            int entryOne = Convert.ToInt32(line);
            numbers.Add(entryOne);
        } 
        return (numbers);
    }
    
    public static void Task1(List<int> numbers)
    {
        var occurrences = numbers.GroupBy(x => x);
        var occurrencesOrdered = occurrences.OrderByDescending(x => x.Count());

        var totalNumber = 1;
        for (int n = 0; n < 3; n++)
        {
            totalNumber *= occurrencesOrdered.ElementAt(n).Key;
        }
        
        Console.WriteLine($"The answer to day 1, task 1 is {totalNumber}");
    }
    
    public static void Task2(List<int> numbers)
    {
        var occurrences = numbers.GroupBy(x => x);
        var occurrencesOrdered = occurrences.OrderBy(x => x.Count());

        var totalNumber = 1;
        for (int n = 0; n < 3; n++)
        {
            totalNumber *= occurrencesOrdered.ElementAt(n).Key;
        }
        
        Console.WriteLine($"The answer to day 1, task 2 is {totalNumber}");
    }
}