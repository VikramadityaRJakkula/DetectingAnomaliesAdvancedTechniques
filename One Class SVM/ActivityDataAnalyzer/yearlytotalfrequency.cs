using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ActivityDataAnalyzer
{
    class yearlytotalfrequency
    {
        string year;
        string sensor;
        int count = 0;

        public yearlytotalfrequency(string year, string sensor)
        {
            this.year = year;
            this.sensor = sensor;

        }

        public int returnCount(string month, string sensor)
        {
            return this.count;
        }

        public yearlytotalfrequency(string year, string sensor, int count)
        {
            this.year = year;
            this.sensor = sensor;
            this.count = count;
        }

        public string YearName
        {
            get { return year; }
            set { year = value; }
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
}
