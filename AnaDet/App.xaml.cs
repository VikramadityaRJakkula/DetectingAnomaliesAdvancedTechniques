using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;

namespace AnaDet
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
      

        private string finalresult;

        public string FinalResult
        {
            get
            {
                return finalresult;
            }
            set
            {
                finalresult = value;
            }
        }
    }
}
