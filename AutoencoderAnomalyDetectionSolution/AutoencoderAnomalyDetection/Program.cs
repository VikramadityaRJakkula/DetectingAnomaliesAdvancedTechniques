
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Record
{
    public string Sensor="";
    public string Status="";
    public string State="";
}

class SimpleAutoencoder
{
    private readonly int inputSize;
    private readonly int hiddenSize;
    private readonly double[,] W1;
    private readonly double[,] W2;
    private readonly Random rnd = new Random(1);

    public SimpleAutoencoder(int input, int hidden)
    {
        inputSize=input;
        hiddenSize=hidden;
        W1=new double[input,hidden];
        W2=new double[hidden,input];

        for(int i=0;i<input;i++)
            for(int j=0;j<hidden;j++)
                W1[i,j]=(rnd.NextDouble()-0.5)*0.2;

        for(int i=0;i<hidden;i++)
            for(int j=0;j<input;j++)
                W2[i,j]=(rnd.NextDouble()-0.5)*0.2;
    }

    static double Sigmoid(double x)=>1.0/(1.0+Math.Exp(-x));

    public void Train(List<double[]> samples,int epochs=1000,double lr=0.05)
    {
        foreach(var epoch in Enumerable.Range(0,epochs))
        {
            foreach(var x in samples)
            {
                double[] h=new double[hiddenSize];
                double[] y=new double[inputSize];

                for(int j=0;j<hiddenSize;j++)
                {
                    double sum=0;
                    for(int i=0;i<inputSize;i++) sum+=x[i]*W1[i,j];
                    h[j]=Sigmoid(sum);
                }

                for(int k=0;k<inputSize;k++)
                {
                    double sum=0;
                    for(int j=0;j<hiddenSize;j++) sum+=h[j]*W2[j,k];
                    y[k]=Sigmoid(sum);
                }

                double[] outErr=new double[inputSize];
                for(int k=0;k<inputSize;k++)
                    outErr[k]=(x[k]-y[k])*y[k]*(1-y[k]);

                double[] hidErr=new double[hiddenSize];
                for(int j=0;j<hiddenSize;j++)
                {
                    double e=0;
                    for(int k=0;k<inputSize;k++) e+=outErr[k]*W2[j,k];
                    hidErr[j]=e*h[j]*(1-h[j]);
                }

                for(int j=0;j<hiddenSize;j++)
                    for(int k=0;k<inputSize;k++)
                        W2[j,k]+=lr*outErr[k]*h[j];

                for(int i=0;i<inputSize;i++)
                    for(int j=0;j<hiddenSize;j++)
                        W1[i,j]+=lr*hidErr[j]*x[i];
            }
        }
    }

    public double ReconstructionError(double[] x)
    {
        double[] h=new double[hiddenSize];
        double[] y=new double[inputSize];

        for(int j=0;j<hiddenSize;j++)
        {
            double sum=0;
            for(int i=0;i<inputSize;i++) sum+=x[i]*W1[i,j];
            h[j]=Sigmoid(sum);
        }

        for(int k=0;k<inputSize;k++)
        {
            double sum=0;
            for(int j=0;j<hiddenSize;j++) sum+=h[j]*W2[j,k];
            y[k]=Sigmoid(sum);
        }

        double mse=0;
        for(int i=0;i<inputSize;i++)
            mse+=Math.Pow(x[i]-y[i],2);

        return mse/inputSize;
    }
}

class Program
{
    static void Main()
    {
        string filePath="Data.txt";
        if(!File.Exists(filePath))
        {
            Console.WriteLine("Data.txt not found.");
            return;
        }

        var lines=File.ReadAllLines(filePath).Skip(1);
        var records=new List<Record>();

        foreach(var line in lines)
        {
            var p=line.Split(',');
            if(p.Length<4) continue;

            records.Add(new Record{
                Sensor=p[1].Trim(),
                Status=p[2].Trim(),
                State=p[3].Trim()
            });
        }

        var sensors=records.Select(r=>r.Sensor).Distinct().OrderBy(x=>x).ToList();

        var features=new List<double[]>();
        foreach(var r in records)
        {
            double[] x=new double[sensors.Count+1];
            x[sensors.IndexOf(r.Sensor)] = 1.0;
            x[^1] = r.Status.Equals("ON",StringComparison.OrdinalIgnoreCase)?1.0:0.0;
            features.Add(x);
        }

        var normalSamples=features
            .Where((f,i)=>records[i].State.Contains("NORMAL",StringComparison.OrdinalIgnoreCase))
            .ToList();

        var ae=new SimpleAutoencoder(features[0].Length, Math.Max(2,features[0].Length/2));
        ae.Train(normalSamples);

        var trainErrors=normalSamples.Select(ae.ReconstructionError).ToList();
        double threshold=trainErrors.Average()+2*StdDev(trainErrors);

        Console.WriteLine($"Threshold: {threshold:F6}");
        Console.WriteLine("------------------------------------------------");

        for(int i=0;i<features.Count;i++)
        {
            double err=ae.ReconstructionError(features[i]);
            string predicted=err>threshold ? "ANOMALY":"NORMAL";

            Console.WriteLine($"{i+1}: Sensor={records[i].Sensor}, Status={records[i].Status}, Error={err:F6}, Predicted={predicted}, Actual={records[i].State}");
        }
    }

    static double StdDev(List<double> values)
    {
        double avg=values.Average();
        return Math.Sqrt(values.Average(v=>Math.Pow(v-avg,2)));
    }
}
