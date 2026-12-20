using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class DataRecord
{
    public double Seconds;
    public double SensorId;
    public double Status;
    public string State = "";
}

class IsolationTree
{
    public int SplitFeature;
    public double SplitValue;
    public IsolationTree? Left;
    public IsolationTree? Right;
    public bool IsLeaf;
    public int Size;

    public static IsolationTree Build(List<double[]> data, int height, int maxHeight, Random rnd)
    {
        if (height >= maxHeight || data.Count <= 1)
            return new IsolationTree { IsLeaf = true, Size = data.Count };

        int feature = rnd.Next(data[0].Length);
        double min = data.Min(x => x[feature]);
        double max = data.Max(x => x[feature]);

        if (min == max)
            return new IsolationTree { IsLeaf = true, Size = data.Count };

        double split = min + rnd.NextDouble() * (max - min);

        var left = data.Where(x => x[feature] < split).ToList();
        var right = data.Where(x => x[feature] >= split).ToList();

        return new IsolationTree
        {
            SplitFeature = feature,
            SplitValue = split,
            Left = Build(left, height + 1, maxHeight, rnd),
            Right = Build(right, height + 1, maxHeight, rnd)
        };
    }

    public double PathLength(double[] row, int depth = 0)
    {
        if (IsLeaf) return depth;
        return row[SplitFeature] < SplitValue
            ? Left!.PathLength(row, depth + 1)
            : Right!.PathLength(row, depth + 1);
    }
}

class Program
{
    static void Main()
    {
        string file = "Data.txt";

        if (!File.Exists(file))
        {
            Console.WriteLine("Place Data.txt beside the executable.");
            return;
        }

        var rows = Load(file);
        var features = rows.Select(r => new[] { r.Seconds, r.SensorId, r.Status }).ToList();

        int trees = 50;
        int maxHeight = 8;
        Random rnd = new Random(42);

        var forest = new List<IsolationTree>();

        for (int i = 0; i < trees; i++)
        {
            var sample = features.OrderBy(_ => rnd.Next()).Take(Math.Min(32, features.Count)).ToList();
            forest.Add(IsolationTree.Build(sample, 0, maxHeight, rnd));
        }

        Console.WriteLine("Prediction Results");
        Console.WriteLine("------------------");

        foreach (var row in rows)
        {
            double[] x = { row.Seconds, row.SensorId, row.Status };

            double avgPath = forest.Average(t => t.PathLength(x));
            string prediction = avgPath < 4 ? "ANOMALY" : "NORMAL";

            Console.WriteLine(
                $"Sensor={row.SensorId}, Time={row.Seconds}, Actual={row.State}, Predicted={prediction}");
        }
    }

    static List<DataRecord> Load(string file)
    {
        var result = new List<DataRecord>();
        var lines = File.ReadAllLines(file).Skip(1);

        foreach (var line in lines)
        {
            var p = line.Split(',');
            if (p.Length < 4) continue;

            TimeSpan ts = TimeSpan.Parse(p[0].Trim());
            string sensor = p[1].Trim();
            string status = p[2].Trim();
            string state = p[3].Trim();

            result.Add(new DataRecord
            {
                Seconds = ts.TotalSeconds,
                SensorId = SensorToNumber(sensor),
                Status = status == "ON" ? 1 : 0,
                State = state
            });
        }
        return result;
    }

    static double SensorToNumber(string sensor)
    {
        string digits = new string(sensor.Where(char.IsDigit).ToArray());
        return double.TryParse(digits, out double n) ? n : 0;
    }
}