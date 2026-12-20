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
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Charting;


namespace ActivityDataAnalyzer
{
    /// <summary>
    /// Interaction logic for ActivityPlot.xaml
    /// </summary>
    public partial class ActivityPlot : Page
    {
        public ActivityPlot()
        {
            InitializeComponent();
            this.FillSampleChartData();
        }

        private void FillSampleChartData()
        {
            SeriesMapping sm1 = new SeriesMapping();
            StackedBarSeriesDefinition d1 = new HorizontalStackedBarSeriesDefinition();
            d1.StackGroupName = "Stack1";
            sm1.SeriesDefinition = d1;
            sm1.LegendLabel = "Stacked Bar 1";
            sm1.CollectionIndex = 0;

            ItemMapping im1 = new ItemMapping();
            im1.DataPointMember = DataPointMember.YValue;

            sm1.ItemMappings.Add(im1);

            SeriesMapping sm2 = new SeriesMapping();
            StackedBarSeriesDefinition d2 = new HorizontalStackedBarSeriesDefinition();
            d2.StackGroupName = "Stack1";
            sm2.SeriesDefinition = d2;
            sm2.LegendLabel = "Stacked Bar 2";
            sm2.CollectionIndex = 1;

            ItemMapping im2 = new ItemMapping();
            im2.DataPointMember = DataPointMember.YValue;

            sm2.ItemMappings.Add(im2);

            SeriesMapping sm3 = new SeriesMapping();
            StackedBarSeriesDefinition d3 = new HorizontalStackedBarSeriesDefinition();
            d3.StackGroupName = "Stack1";
            sm3.SeriesDefinition = d3;
            sm3.LegendLabel = "Stacked Bar 3";
            sm3.CollectionIndex = 2;

            ItemMapping im3 = new ItemMapping();
            im3.DataPointMember = DataPointMember.YValue;

            sm3.ItemMappings.Add(im3);

            SeriesMapping sm4 = new SeriesMapping();
            StackedBarSeriesDefinition d4 = new HorizontalStackedBarSeriesDefinition();
            d4.StackGroupName = "Stack2";
            sm4.SeriesDefinition = d4;
            sm4.LegendLabel = "Stacked Bar 4";
            sm4.CollectionIndex = 3;

            ItemMapping im4 = new ItemMapping();
            im4.DataPointMember = DataPointMember.YValue;

            sm4.ItemMappings.Add(im4);

            SeriesMapping sm5 = new SeriesMapping();
            StackedBarSeriesDefinition d5 = new HorizontalStackedBarSeriesDefinition();
            d5.StackGroupName = "Stack2";
            sm5.SeriesDefinition = d5;
            sm5.LegendLabel = "Stacked Bar 5";
            sm5.CollectionIndex = 4;

            ItemMapping im5 = new ItemMapping();
            im5.DataPointMember = DataPointMember.YValue;

            sm5.ItemMappings.Add(im5);

            radChart1.SeriesMappings.Add(sm1);
            radChart1.SeriesMappings.Add(sm2);
            radChart1.SeriesMappings.Add(sm3);
            radChart1.SeriesMappings.Add(sm4);
            radChart1.SeriesMappings.Add(sm5);

            List<double[]> itemsSource = new List<double[]>();
            double[] temp = { 20, 2 };
            for (int i = 0; i < 5; i++)
            {
                itemsSource.Add(temp);
            }

            radChart1.ItemsSource = itemsSource;
        }
    }
}
