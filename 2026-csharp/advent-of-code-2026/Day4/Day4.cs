namespace Day4;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class D4Tasks
{
    public static string[] LoadData(string fileName)
    {
        string rawInput =
            File.ReadAllText(
                $"C:\\Users\\dias01s\\SafeDownloads\\advent-of-code\\2026-csharp\\advent-of-code-2026\\Day4\\{fileName}");
        return rawInput.Split("\n");

    }

    public static void Task1(string[] barcodes)
    {

        int totalLength = 0;
        foreach (var barcode in barcodes)
        {
            var trimmedBarcode = barcode.TrimEnd('\r');
            totalLength += GetMinBarcodeRepeatingLength(trimmedBarcode);
        }

        Console.WriteLine($"The answer to day 4, task 1 is {totalLength}");
    }

    public static void Task2(string[] barcodes)
    {
        string totalBarcode = "";
        foreach (var barcode in barcodes)
        {
            totalBarcode += barcode.TrimEnd('\r');
        }
        
        int totalLength = GetMinBarcodeRepeatingLength(totalBarcode);

        Console.WriteLine($"The answer to day 4, task 2 is {totalLength}");
    }

    private static int GetMinBarcodeRepeatingLength(string trimmedBarcode)
    {
        Boolean found = false;
        int lengthOfSubCode = 1;

        while (!found)
        {
            var splitBarcode = trimmedBarcode
                .Chunk(lengthOfSubCode)
                .Select(c => new string(c))
                .ToArray();

            if (splitBarcode[^1].Length != lengthOfSubCode)
            {
                splitBarcode[^1] += new string('?', lengthOfSubCode - splitBarcode[^1].Length);
            }

            List<int> uniqueCounts = new List<int>();
            for (var j = 0; j < lengthOfSubCode; j++)
            {
                var downString = "";
                for (var i = 0; i < splitBarcode.Length; i++)
                {
                    if (splitBarcode[i][j] == '?')
                    {
                        continue;
                    }

                    downString += splitBarcode[i][j];
                }

                int uniqueCount = downString.Distinct().Count();
                uniqueCounts.Add(uniqueCount);
            }

            if (uniqueCounts.All(count => count == 1 || count == 0))
            {
                found = true;
            }
            else
            {
                lengthOfSubCode++;
            }
        }
        
        return lengthOfSubCode;
    }
}