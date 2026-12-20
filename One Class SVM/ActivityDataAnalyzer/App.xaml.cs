using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;

namespace ActivityDataAnalyzer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        ArrayList uniquesensors = new ArrayList();
        DateTime startdate;
        DateTime enddate;
        Hashtable frequency = new Hashtable();
        int totalevents;
        double[] july;
        double[] aug;
        double[] sep;
        double[] oct;
        double[] nov;
        double[] dec;

        public double[] July
        {
            get { return july; }
            set { july = value; }
        }

        public double[] Aug
        {
            get { return aug; }
            set { aug = value; }
        }

        public double[] Sep
        {
            get { return sep; }
            set { sep = value; }
        }

        public double[] Oct
        {
            get { return oct; }
            set { oct = value; }
        }

        public double[] Nov
        {
            get { return nov; }
            set { nov = value; }
        }

        public double[] Dec
        {
            get { return dec; }
            set { dec = value; }
        }

        public class monthlytotalfrequency
        {
            string month;
            string sensor;
            int count = 0;

            public monthlytotalfrequency(string month, string sensor)
            {
                this.month = month;
                this.sensor = sensor;

            }

            public int returnCount(string month, string sensor)
            {
                return this.count;
            }

            public monthlytotalfrequency(string month, string sensor, int count)
            {
                this.month = month;
                this.sensor = sensor;
                this.count = count;
            }

            public string MonthName
            {
                get { return month; }
                set { month = value; }
            }

            public string SensorName
            {
                get { return sensor; }
                set { sensor = value; }
            }

            public int Count
            {
                get { return count; }
                set { count = value; }
            }

        }

        List<monthlytotalfrequency> globalmtf = new List<monthlytotalfrequency>();

        public List<monthlytotalfrequency> GlobalMtf
        {
            get { return globalmtf; }
            set { globalmtf = value; }
        }

        public ArrayList UniqueSensors
        {
            get
            {
                return uniquesensors;
            }
            set
            {
                uniquesensors.AddRange(value);
            }
        }

        public DateTime StartDate
        {
            get { return startdate; }
            set { startdate = value; }
        }

        public DateTime EndDate
        {
            get { return enddate; }
            set { enddate = value;  }
        }


        public Hashtable Freqency
        {
            get { return frequency; }
            set { frequency = (Hashtable)value.Clone();}
        }

        public int TotalEvents
        {
            get { return totalevents; }
            set { totalevents = value; }
        }
    }
}
