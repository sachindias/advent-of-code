using Day1;

public class Program
{
    public static void Main()
    {
        
        //Day 1
        var testNumbers = D1_Tasks.LoadData("testInput.txt");
        var numbers = D1_Tasks.LoadData("input.txt");
        
        Console.WriteLine("TESTING");
        D1_Tasks.Task1(testNumbers);
        D1_Tasks.Task2(testNumbers);
        
        Console.WriteLine("ANSWER");
        D1_Tasks.Task1(numbers);
        D1_Tasks.Task2(numbers);
    }
}