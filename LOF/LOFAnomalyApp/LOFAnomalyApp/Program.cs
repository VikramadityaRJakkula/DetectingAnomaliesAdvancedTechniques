using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LOFAnomalyDetection
{
    class Program
    {
        static void Main()
        {
            string path = "Data.txt";
            if (!File.Exists(path)) { Console.WriteLine("Data.txt missing"); return; }
            var lines = File.ReadAllLines(path).Skip(1).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
            var points = new List<DataPoint>();
            var sensorMap = new Dictionary<string, double>();
            double sensorCounter = 0;

            foreach (var line in lines)
            {
                var parts = line.Split(',').Select(p => p.Trim()).ToArray();
                if (parts.Length < 4) continue;
                if (!sensorMap.ContainsKey(parts[1])) sensorMap[parts[1]] = sensorCounter++;
                points.Add(new DataPoint {
                    Time = parts[0], Sensor = parts[1], Status = parts[2], ActualState = parts[3],
                    Features = new double[] { TimeSpan.Parse(parts[0]).TotalSeconds, sensorMap[parts[1]], parts[2].Equals("ON", StringComparison.OrdinalIgnoreCase) ? 1.0 : 0.0 }
                });
            }

            int n = points.Count;
            if (n == 0) return;
            int nf = points[0].Features.Length;

            double[] mins = new double[nf], maxs = new double[nf];
            for (int f = 0; f < nf; f++) {
                mins[f] = points.Min(p => p.Features[f]);
                maxs[f] = points.Max(p => p.Features[f]);
            }
            foreach (var p in points) {
                p.NormFeatures = new double[nf];
                for (int f = 0; f < nf; f++) {
                    double d = maxs[f] - mins[f];
                    p.NormFeatures[f] = d == 0 ? 0.0 : (p.Features[f] - mins[f]) / d;
                }
            }

            double[,] dist = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dist[i, j] = i == j ? 0 : Math.Sqrt(points[i].NormFeatures.Zip(points[j].NormFeatures, (a, b) => (a - b) * (a - b)).Sum());

            int k = 3;
            double[] kDists = new double[n];
            List<int>[] neighbors = new List<int>[n];

            for (int i = 0; i < n; i++) {
                var sorted = Enumerable.Range(0, n).Where(idx => idx != i).OrderBy(idx => dist[i, idx]).ToList();
                double kd = dist[i, sorted[k - 1]];
                kDists[i] = kd;
                neighbors[i] = Enumerable.Range(0, n).Where(idx => idx != i && dist[i, idx] <= kd).ToList();
            }

            double[] lrd = new double[n];
            for (int i = 0; i < n; i++) {
                double sum = neighbors[i].Sum(o => Math.Max(kDists[o], dist[i, o]));
                lrd[i] = sum == 0 ? 0 : (double)neighbors[i].Count / sum;
            }

            double[] lof = new double[n];
            for (int i = 0; i < n; i++) {
                double sum = neighbors[i].Sum(o => lrd[o] / (lrd[i] == 0 ? 0.00001 : lrd[i]));
                lof[i] = sum / neighbors[i].Count;
            }

            Console.WriteLine(string.Format("{0,-10} | {1,-8} | {2,-8} | {3,-12} | {4,-15} | {5,-10}", "Time", "Sensor", "Status", "True State", "LOF Score", "Predicted"));
            Console.WriteLine(new string('-', 76));

            double threshold = 1.45;
            int tp = 0, fp = 0, tn = 0, fn = 0;
            for (int i = 0; i < n; i++) {
                string pred = lof[i] > threshold ? "ANOMALY" : "NORMAL";
                Console.WriteLine(string.Format("{0,-10} | {1,-8} | {2,-8} | {3,-12} | {4,-15:F4} | {5,-10}", points[i].Time, points[i].Sensor, points[i].Status, points[i].ActualState, lof[i], pred));
                
                bool isActualAnomaly = points[i].ActualState.Trim().Equals("ANOMALY", StringComparison.OrdinalIgnoreCase);
                bool isPredictedAnomaly = lof[i] > threshold;
                if (isActualAnomaly && isPredictedAnomaly) tp++;
                else if (!isActualAnomaly && isPredictedAnomaly) fp++;
                else if (!isActualAnomaly && !isPredictedAnomaly) tn++;
                else if (isActualAnomaly && !isPredictedAnomaly) fn++;
            }

            Console.WriteLine("\n================ MODEL EVALUATION METRICS ================");
            Console.WriteLine($"True Positives  (Correctly Flagged Anomaly) : {tp}");
            Console.WriteLine($"False Positives (Normal Misclassified)      : {fp}");
            Console.WriteLine($"True Negatives  (Correctly Flagged Normal)  : {tn}");
            Console.WriteLine($"False Negatives (Anomalies Missed)          : {fn}");
            Console.WriteLine("==========================================================");
            Console.ReadLine();
        }
    }

    public class DataPoint {
        public string Time { get; set; }
        public string Sensor { get; set; }
        public string Status { get; set; }
        public string ActualState { get; set; }
        public double[] Features { get; set; }
        public double[] NormFeatures { get; set; }
    }
}
