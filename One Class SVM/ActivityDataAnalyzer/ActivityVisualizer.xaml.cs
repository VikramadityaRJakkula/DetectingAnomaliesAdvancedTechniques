using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Schema;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Charting;

namespace ActivityDataAnalyzer
{
    /// <summary>
    /// Interaction logic for ActivityVisualizer.xaml
    /// </summary>
    public partial class ActivityVisualizer : Window
    {
        public ActivityVisualizer()
        {
            InitializeComponent();
            this.FillSampleChartData();
        }

        private void FillSampleChartData()
        {

            App app = (App)Application.Current;

            for (int i = 0; i < app.UniqueSensors.Count; i++)
            {
                string temp12 = "sm" + i.ToString();
                string temp10 = "d" + i.ToString();
                SeriesMapping sm1 = new SeriesMapping();
                StackedBarSeriesDefinition d1 = new HorizontalStackedBarSeriesDefinition();
                d1.StackGroupName = "Stack1";
                sm1.SeriesDefinition = d1;
                sm1.LegendLabel = app.UniqueSensors[i].ToString();
                sm1.CollectionIndex = 0;

                ItemMapping im1 = new ItemMapping();
                im1.DataPointMember = DataPointMember.YValue;

                sm1.ItemMappings.Add(im1);
                radChart1.SeriesMappings.Add(sm1);
            }


            DataSeries stackedbarSeries = new DataSeries();
             //Chart Title
            radChart1.DefaultView.ChartTitle.Content = "Activity Density";

            List<double[]> itemsSource = new List<double[]>();

            double[] temp = { 1, 2,8,10,22 }; 
            double[] temp2 = { 2,3,33,34,3, 4 };
            double[] temp3 = { 45,22,12,5, 6 };
            double[] temp4 = { 2,23,13,5, 6 };
            double[] temp5 = { 2, 4, 11, 12, 5, 6 };
            
            
            itemsSource.Add(temp);
            itemsSource.Add(temp2); 
            itemsSource.Add(temp3); 
            itemsSource.Add(temp4);
            itemsSource.Add(temp5);

            radChart1.ItemsSource = itemsSource;
        }
    }
}
