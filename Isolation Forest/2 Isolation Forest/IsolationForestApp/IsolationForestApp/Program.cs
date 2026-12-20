using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace IsolationForestAnomalyDetection
{
    class Program
    {
        static void Main(string[] args)
        {
            string dataPath = "Data.txt";
            if (!File.Exists(dataPath))
            {
                Console.WriteLine($"Error: {dataPath} not found.");
                return;
            }

            var lines = File.ReadAllLines(dataPath).Skip(1).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
            var dataPoints = new List<DataPoint>();
            var sensorMap = new Dictionary<string, double>();
            double sensorIdCounter = 0;

            foreach (var line in lines)
            {
                var parts = line.Split(',').Select(p => p.Trim()).ToArray();
                if (parts.Length < 4) continue;

                string timeStr = parts[0];
                string sensorStr = parts[1];
                string statusStr = parts[2];
                string stateStr = parts[3];

                if (!sensorMap.ContainsKey(sensorStr))
                {
                    sensorMap[sensorStr] = sensorIdCounter++;
                }

                double timeSec = TimeSpan.Parse(timeStr).TotalSeconds;
                double statusVal = statusStr.Equals("ON", StringComparison.OrdinalIgnoreCase) ? 1.0 : 0.0;

                dataPoints.Add(new DataPoint
                {
                    Time = timeStr,
                    Sensor = sensorStr,
                    Status = statusStr,
                    ActualState = stateStr,
                    Features = new double[] { timeSec, sensorMap[sensorStr], statusVal }
                });
            }

            double[][] featureMatrix = dataPoints.Select(d => d.Features).ToArray();
            IsolationForest forest = new IsolationForest(100, 32);
            forest.Fit(featureMatrix);

            Console.WriteLine(string.Format("{0,-10} | {1,-8} | {2,-8} | {3,-12} | {4,-15} | {5,-10}", "Time", "Sensor", "Status", "True State", "Anomaly Score", "Predicted"));
            Console.WriteLine(new string('-', 76));

            double anomalyThreshold = 0.53; 
            foreach (var p in dataPoints)
            {
                double score = forest.ComputeAnomalyScore(p.Features);
                string predicted = score > anomalyThreshold ? "ANOMALY" : "NORMAL";
                Console.WriteLine(string.Format("{0,-10} | {1,-8} | {2,-8} | {3,-12} | {4,-15:F4} | {5,-10}", 
                    p.Time, p.Sensor, p.Status, p.ActualState, score, predicted));
            }
        }
    }

    public class DataPoint
    {
        public string Time { get; set; }
        public string Sensor { get; set; }
        public string Status { get; set; }
        public string ActualState { get; set; }
        public double[] Features { get; set; }
    }

    public class IsolationForest
    {
        private List<IsolationTree> _trees = new List<IsolationTree>();
        private int _numTrees;
        private int _subSampleSize;
        private int _maxHeight;

        public IsolationForest(int numTrees, int subSampleSize)
        {
            _numTrees = numTrees;
            _subSampleSize = subSampleSize;
        }

        public void Fit(double[][] data)
        {
            _subSampleSize = Math.Min(_subSampleSize, data.Length);
            _maxHeight = (int)Math.Ceiling(Math.Log2(_subSampleSize));
            Random rand = new Random();

            for (int i = 0; i < _numTrees; i++)
            {
                var subsample = data.OrderBy(x => rand.Next()).Take(_subSampleSize).ToArray();
                var tree = new IsolationTree { Root = BuildTree(subsample, 0, _maxHeight, rand) };
                _trees.Add(tree);
            }
        }

        private Node BuildTree(double[][] data, int currentHeight, int maxHeight, Random rand)
        {
            if (currentHeight >= maxHeight || data.Length <= 1)
                return new Node { Size = data.Length, IsLeaf = true };

            int featureIndex = rand.Next(data[0].Length);
            double min = data.Min(x => x[featureIndex]);
            double max = data.Max(x => x[featureIndex]);

            if (min == max) return new Node { Size = data.Length, IsLeaf = true };

            double splitValue = min + rand.NextDouble() * (max - min);
            var left = data.Where(x => x[featureIndex] < splitValue).ToArray();
            var right = data.Where(x => x[featureIndex] >= splitValue).ToArray();

            return new Node
            {
                FeatureIndex = featureIndex,
                SplitValue = splitValue,
                IsLeaf = false,
                Left = BuildTree(left, currentHeight + 1, maxHeight, rand),
                Right = BuildTree(right, currentHeight + 1, maxHeight, rand)
            };
        }

        public double ComputeAnomalyScore(double[] x)
        {
            double totalPathLength = _trees.Sum(t => PathLength(x, t.Root, 0));
            double avgPathLength = totalPathLength / _trees.Count;
            double c_n = AveragePathLength(_subSampleSize);
            return c_n == 0 ? 0 : Math.Pow(2, -(avgPathLength / c_n));
        }

        private double PathLength(double[] x, Node node, int currentHeight)
        {
            if (node == null) return currentHeight;
            if (node.IsLeaf) return currentHeight + AveragePathLength(node.Size);
            return x[node.FeatureIndex] < node.SplitValue 
                ? PathLength(x, node.Left, currentHeight + 1) 
                : PathLength(x, node.Right, currentHeight + 1);
        }

        private double AveragePathLength(int n)
        {
            if (n <= 1) return 0;
            if (n == 2) return 1;
            return 2.0 * (Math.Log(n - 1) + 0.5772156649) - (2.0 * (n - 1) / n);
        }
    }

    public class IsolationTree { public Node Root { get; set; } }
    public class Node
    {
        public int FeatureIndex { get; set; }
        public double SplitValue { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }
        public int Size { get; set; }
        public bool IsLeaf { get; set; }
    }
}
