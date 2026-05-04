// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> data = new List<int>
        {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        data.Sort();
        int n = data.Count;

        double mean = data.Average();

        double median = GetPercentile(data, 50);
        double p20 = GetPercentile(data, 20);
        double p50 = median;
        double q1 = GetPercentile(data, 25);
        double q2 = median;
        double q3 = GetPercentile(data, 75);

        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;
        double stdDev = Math.Sqrt(variance);

        int range = data.Max() - data.Min();
        double iqr = q3 - q1;

        var mode = data
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First().Key;

        Console.WriteLine("Sorted Data: " + string.Join(", ", data));
        Console.WriteLine($"Mean: {mean}");
        Console.WriteLine($"Mode: {mode}");
        Console.WriteLine($"Median: {median}");
        Console.WriteLine($"Variance: {variance}");
        Console.WriteLine($"Standard Deviation: {stdDev}");
        Console.WriteLine($"P20: {p20}");
        Console.WriteLine($"P50: {p50}");
        Console.WriteLine($"Q1: {q1}");
        Console.WriteLine($"Q2: {q2}");
        Console.WriteLine($"Q3: {q3}");
        Console.WriteLine($"Range: {range}");
        Console.WriteLine($"Interquartile Range (IQR): {iqr}");

        // Outlier Detection
        double lowerBound = q1 - 1.5 * iqr;
        double upperBound = q3 + 1.5 * iqr;

        Console.WriteLine("\nOutliers:");
        foreach (var x in data)
        {
            if (x < lowerBound || x > upperBound)
                Console.WriteLine(x);
        }
    }

    static double GetPercentile(List<int> sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Count + 1);

        if (position < 1)
            return sortedData.First();
        if (position >= sortedData.Count)
            return sortedData.Last();

        int lowerIndex = (int)position - 1;
        double fraction = position - Math.Floor(position);

        return sortedData[lowerIndex] +
               fraction * (sortedData[lowerIndex + 1] - sortedData[lowerIndex]);
    }
}
