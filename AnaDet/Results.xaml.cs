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
using System.Windows.Shapes;

namespace AnaDet
{
    /// <summary>
    /// Interaction logic for Results.xaml
    /// </summary>
    public partial class Results : Window
    {


        public Results()
        {
            InitializeComponent();
    App app = (App)Application.Current;
    //textBlock1.Text = app.FinalResult.ToString();
            //textBlock1.Text
    textBox1.Text = app.FinalResult.ToString();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
