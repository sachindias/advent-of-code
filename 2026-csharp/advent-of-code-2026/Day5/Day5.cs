namespace Day5;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;

public class D5Tasks
{
    public static string[] LoadData(string fileName)
    {
        string rawInput =
            File.ReadAllText(
                $"C:\\Users\\dias01s\\SafeDownloads\\advent-of-code\\2026-csharp\\advent-of-code-2026\\Day5\\{fileName}");
        return rawInput.Split(" ").Select(str => str.Replace("[", "").Replace("]", "")).ToArray();

    }
    
    public static void Task1(string[] calculatorKeys)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        
        List<int> allNumbers = new List<int>() { 0 };
        List<int> foundNumbers = new List<int>();
        List<int> numbersToExplore = new List<int> { 0 };

        for (int iteration = 0; iteration < 3; iteration++)
        {
            foundNumbers.Clear();
            for (var i = 0; i < numbersToExplore.Count; i++)
            {
                for (var j = 0; j < calculatorKeys.Length; j++)
                {
                    int newValue = CalculatorLogic(calculatorKeys[j], numbersToExplore[i]);
                    if (!allNumbers.Contains(newValue))
                    {
                        allNumbers.Add(newValue);
                        foundNumbers.Add(newValue);
                    }

                }
            }
            numbersToExplore = new List<int>(foundNumbers);
        }
        
        int totalvalue = allNumbers.Sum();

        
        Console.WriteLine($"The answer to day 5, task 1 is {totalvalue}: Time taken: {stopwatch.ElapsedMilliseconds/1000}.{stopwatch.ElapsedMilliseconds % 1000} s");
    }

    public static void Task2(string[] calculatorKeys)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        
        List<int> allNumbers = new List<int>() { 0 };
        List<int> foundNumbers = new List<int>();
        List<int> numbersToExplore = new List<int> { 0 };

        while (numbersToExplore.Count > 0)
        {
            foundNumbers.Clear();
            for (var i = 0; i < numbersToExplore.Count; i++)
            {
                for (var j = 0; j < calculatorKeys.Length; j++)
                {
                    int newValue = CalculatorLogic(calculatorKeys[j], numbersToExplore[i]);
                    if (!allNumbers.Contains(newValue) && newValue.ToString().Count() <= 4)
                    {
                        allNumbers.Add(newValue);
                        foundNumbers.Add(newValue);
                    }

                }
            }
            numbersToExplore = new List<int>(foundNumbers);
        }
        
        int totalvalue = allNumbers.Sum();
        
        Console.WriteLine($"The answer to day 5, task 2 is {totalvalue}: Time taken: {stopwatch.ElapsedMilliseconds/1000}.{stopwatch.ElapsedMilliseconds % 1000} s");
    }

    private static int CalculatorLogic(string key, int finalValue)
    {
        // *
        if (key.Contains('*'))
        {
            return finalValue * int.Parse(key.Substring(1));
        }
        
        // /
        if (key.Contains('/'))
        {
            return finalValue / int.Parse(key.Substring(1));
        }
        
        // convert digits
        if (key.Contains("->"))
        {
            char initialInt = key[0];
            char finalInt = key[^1];
            
            return int.Parse(finalValue.ToString().Replace(initialInt, finalInt));
        }
        
        // convert to octal
        if (key.Contains("oct"))
        {
            return int.Parse(Convert.ToString(finalValue, 8));
        }
        
        // remove last digit
        if (key.Contains("bksp"))
        {
            if (finalValue == 0 || finalValue.ToString().Length <= 1 )
            {
                return 0;
            }
            
            return int.Parse(finalValue.ToString()[..^1]);
        }

        // add digit to end
        {
            return int.Parse(finalValue + key);
        }
    }
}