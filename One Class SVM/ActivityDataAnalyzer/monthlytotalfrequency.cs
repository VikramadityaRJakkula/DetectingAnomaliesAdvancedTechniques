using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ActivityDataAnalyzer
{
    class monthlytotalfrequency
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
}
