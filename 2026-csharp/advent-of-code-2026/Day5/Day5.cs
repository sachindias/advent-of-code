namespace Day5;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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
        List<int[]> combinations = new List<int[]>();
        
        for (var i = 0; i < calculatorKeys.Length; i++)
        {
            combinations.Add([i]);
            for (var j = 0; j < calculatorKeys.Length; j++)
            {
                combinations.Add([i, j]);
                for (var k = 0; k < calculatorKeys.Length; k++)
                {
                    combinations.Add([i, j, k]);
                }
            }
        }
        
        int totalvalue = 0;
        List<int> acceptedValues = new List<int>();
        for (var i = 0; i < combinations.Count; i++)
        {
            int value = runCalculator(calculatorKeys, combinations[i]);
            
            if (acceptedValues.Contains(value))
            {
                continue;
            }
            
            acceptedValues.Add(value);
            totalvalue += value;
        }       
        
        Console.WriteLine($"The answer to day 5, task 1 is {totalvalue}");
    }

    public static void Task2(string[] calculatorKeys)
    {

        Console.WriteLine($"The answer to day 5, task 2 is {1}");
    }
    
    private static int runCalculator(string[] calculatorKeys, int[] combination)
    {
        int finalValue = 0;
        
        try
        {
            for (var i = 0; i < combination.Length; i++)
            {
                // *
                if (calculatorKeys[combination[i]].Contains('*'))
                {
                    Console.WriteLine($"multiply {i}: {finalValue} * {int.Parse(calculatorKeys[combination[i]].Substring(1))}");
                    finalValue = finalValue * int.Parse(calculatorKeys[combination[i]].Substring(1));
                }
                
                // /
                else if (calculatorKeys[combination[i]].Contains('/'))
                {
                    Console.WriteLine($"divide {i}: {finalValue} / {int.Parse(calculatorKeys[combination[i]].Substring(1))}");
                    finalValue = finalValue / int.Parse(calculatorKeys[combination[i]].Substring(1));
                }
                
                // convert digits
                else if (calculatorKeys[combination[i]].Contains("->"))
                {
                    char initialInt = calculatorKeys[combination[i]][0];
                    char finalInt = calculatorKeys[combination[i]][^1];
                    
                    int newValue = int.Parse(finalValue.ToString().Replace(initialInt, finalInt));
                    
                    finalValue = newValue;
                    Console.WriteLine($"convert digits {i}: {newValue}");
                }
                
                // convert to octal
                else if (calculatorKeys[combination[i]].Contains("oct"))
                {
                    int newValue = int.Parse(Convert.ToString(finalValue, 8));
                    finalValue = newValue;
                    Console.WriteLine($"convert to octal {i}: {newValue}");
                }
                
                // remove last digit
                else if (calculatorKeys[combination[i]].Contains("bksp"))
                {
                    int newValue = int.Parse(finalValue.ToString()[..^1]);
                    finalValue = newValue;
                    Console.WriteLine($"last digit {i}: {newValue}");
                }

                // add digit to end
                else
                {
                    int newValue = int.Parse(finalValue + calculatorKeys[combination[i]]);
                    finalValue = newValue;
                    Console.WriteLine($"add digit {i}: {newValue}");
                }
            }
            
            Console.WriteLine($"{finalValue}");
            return finalValue;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error calculating {string.Join(",", combination.Select(index => calculatorKeys[index]))}: {e.Message}");
            return 0;
        }
    }
}