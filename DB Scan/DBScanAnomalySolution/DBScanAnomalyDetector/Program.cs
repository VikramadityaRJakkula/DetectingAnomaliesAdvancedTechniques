
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class DataPoint
{
    public double[] Features { get; set; }
    public string ActualState { get; set; }
    public string PredictedState { get; set; } = "NORMAL";
}

class Program
{
    static void Main()
    {
        string filePath = "Data.txt";
        var points = LoadData(filePath);

        DBSCAN dbscan = new DBSCAN(1.5, 2);
        var labels = dbscan.Fit(points.Select(p => p.Features).ToList());

        for (int i = 0; i < points.Count; i++)
        {
            points[i].PredictedState = labels[i] == -1 ? "ANOMALY" : "NORMAL";
        }

        Console.WriteLine("Actual vs Predicted");
        Console.WriteLine("-------------------");
        foreach (var p in points)
        {
            Console.WriteLine($"{p.ActualState,-10} -> {p.PredictedState}");
        }
    }

    static List<DataPoint> LoadData(string file)
    {
        var result = new List<DataPoint>();
        var lines = File.ReadAllLines(file).Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (parts.Length < 4) continue;

            string sensor = parts[1].Trim();
            string status = parts[2].Trim();
            string state = parts[3].Trim();

            double sensorNum = double.Parse(new string(sensor.Where(char.IsDigit).ToArray()));
            double statusNum = status == "ON" ? 1 : 0;

            result.Add(new DataPoint
            {
                Features = new double[] { sensorNum, statusNum },
                ActualState = state
            });
        }
        return result;
    }
}

class DBSCAN
{
    private readonly double eps;
    private readonly int minPts;

    public DBSCAN(double eps, int minPts)
    {
        this.eps = eps;
        this.minPts = minPts;
    }

    public int[] Fit(List<double[]> points)
    {
        int n = points.Count;
        int[] labels = Enumerable.Repeat(0, n).ToArray();
        int clusterId = 0;

        for (int i = 0; i < n; i++)
        {
            if (labels[i] != 0) continue;

            var neighbors = RegionQuery(points, i);

            if (neighbors.Count < minPts)
            {
                labels[i] = -1;
                continue;
            }

            clusterId++;
            ExpandCluster(points, labels, i, neighbors, clusterId);
        }

        return labels;
    }

    private void ExpandCluster(List<double[]> points, int[] labels, int pointIndex, List<int> neighbors, int clusterId)
    {
        labels[pointIndex] = clusterId;

        for (int i = 0; i < neighbors.Count; i++)
        {
            int idx = neighbors[i];

            if (labels[idx] == -1)
                labels[idx] = clusterId;

            if (labels[idx] != 0)
                continue;

            labels[idx] = clusterId;

            var newNeighbors = RegionQuery(points, idx);
            if (newNeighbors.Count >= minPts)
                neighbors.AddRange(newNeighbors.Where(x => !neighbors.Contains(x)));
        }
    }

    private List<int> RegionQuery(List<double[]> points, int pointIndex)
    {
        var neighbors = new List<int>();

        for (int i = 0; i < points.Count; i++)
        {
            if (Distance(points[pointIndex], points[i]) <= eps)
                neighbors.Add(i);
        }

        return neighbors;
    }

    private double Distance(double[] a, double[] b)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++)
            sum += Math.Pow(a[i] - b[i], 2);

        return Math.Sqrt(sum);
    }
}
