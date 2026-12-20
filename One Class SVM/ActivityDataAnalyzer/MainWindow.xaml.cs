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


namespace ActivityDataAnalyzer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string filelocation = string.Empty;
        int counter = 0;
        ArrayList sensors = new ArrayList();
        ArrayList uniquesensors = new ArrayList();
        DateTime startdate;
        DateTime enddate;
        Hashtable totalfrequency = new Hashtable();

        List<monthlytotalfrequency> mtf = new List<monthlytotalfrequency>();
        List<yearlytotalfrequency> ytf = new List<yearlytotalfrequency>();

        //Hashtable dateSensor = new Hashtable();
        Dictionary<string, string> dateSensor = new Dictionary<string, string>();
        Hashtable datesensorcount = new Hashtable();
        
        public MainWindow()
        {
            InitializeComponent();
          }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            ActivityVisualizer av = new ActivityVisualizer();
            av.Show();           
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            // Browse Directory to select xml data file
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            // Set filter for file extension and default file extension
            dlg.DefaultExt = ".txt";
            dlg.Filter = "text documents (.txt)|*.txt|All files (*.*)|*.*";

            // Display OpenFileDialog by calling ShowDialog method
            Nullable<bool> result = dlg.ShowDialog();

            // Get the selected file name and display in a TextBox
            if (result == true)
            {
                // Open document
                string filename = dlg.FileName;
                filelocation = filename;
                textBox1.Text = filename;
            }
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            Fileread_UniqueSensors();
            Fileread_StartDate();
            Fileread_EndDate();
            Fileread_SensorFrequency();
            Fileread_MonthsSensorFrequency();
            FileRead_YearlySensorFrequency();
            FileRead_DailySensorFrequency();
            loadglobals();
            MessageBox.Show("Yup!Parsing is complete!");
        }


        public void FileRead_DailySensorFrequency()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            while ((line = file.ReadLine()) != null)
            {
                Char sep = ',';
                string[] sep1 = line.Split(sep);
                string date = (Convert.ToDateTime(sep1[1])).ToString("dd MMMM yyyy");
                string datesensorkey = date + sep1[0];
                if (dateSensor.ContainsKey(datesensorkey))
                {
                    int value = Convert.ToInt16(dateSensor[datesensorkey.ToString()]);
                    int newValue = value + 1;
                    dateSensor[datesensorkey] = newValue.ToString();
                }
                else 
                {
                    dateSensor.Add(datesensorkey.ToString(),"1");
                }
            }
        }

        public void FileRead_YearlySensorFrequency()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            while ((line = file.ReadLine()) != null)
            {
                Char sep = ',';
                string[] sep1 = line.Split(sep);

                string YearName = (Convert.ToDateTime(sep1[1])).ToString("yyyy");

                switch (YearName)
                {
                    case "2006":

                        if (ytf.Count != 0)
                        {
                            yearlytotalfrequency tempYTF;
                            tempYTF = ytf.Find(delegate(yearlytotalfrequency tmtf) { return tmtf.YearName == YearName && tmtf.SensorName == sep1[0]; });

                            if (tempYTF == null)
                            {
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempYTF.Count;
                                ytf.Remove(tempYTF);
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));
                        }
                        break;
                    case "2007":

                        if (ytf.Count != 0)
                        {
                            yearlytotalfrequency tempYTF;
                            tempYTF = ytf.Find(delegate(yearlytotalfrequency tmtf) { return tmtf.YearName == YearName && tmtf.SensorName == sep1[0]; });

                            if (tempYTF == null)
                            {
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempYTF.Count;
                                ytf.Remove(tempYTF);
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));
                        }
                        break;
                    case "2008":

                        if (ytf.Count != 0)
                        {
                            yearlytotalfrequency tempYTF;
                            tempYTF = ytf.Find(delegate(yearlytotalfrequency tmtf) { return tmtf.YearName == YearName && tmtf.SensorName == sep1[0]; });

                            if (tempYTF == null)
                            {
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempYTF.Count;
                                ytf.Remove(tempYTF);
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));
                        }
                        break;
                    case "2009":

                        if (ytf.Count != 0)
                        {
                            yearlytotalfrequency tempYTF;
                            tempYTF = ytf.Find(delegate(yearlytotalfrequency tmtf) { return tmtf.YearName == YearName && tmtf.SensorName == sep1[0]; });

                            if (tempYTF == null)
                            {
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempYTF.Count;
                                ytf.Remove(tempYTF);
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));
                        }
                        break;
                    case "2010":

                        if (ytf.Count != 0)
                        {
                            yearlytotalfrequency tempYTF;
                            tempYTF = ytf.Find(delegate(yearlytotalfrequency tmtf) { return tmtf.YearName == YearName && tmtf.SensorName == sep1[0]; });

                            if (tempYTF == null)
                            {
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempYTF.Count;
                                ytf.Remove(tempYTF);
                                ytf.Add(new yearlytotalfrequency(YearName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            ytf.Add(new yearlytotalfrequency(YearName, sep1[0], 1));
                        }
                        break;
                }
            }

            file.Close();
        }

        
        public void loadglobals()
        {

            App app = (App)Application.Current;
            app.UniqueSensors.AddRange(uniquesensors);
            app.StartDate = startdate;
            app.EndDate = enddate;
            app.TotalEvents = counter;
            app.Freqency = (Hashtable)totalfrequency.Clone();
            string stoutput = string.Empty;
            string s1toutput = string.Empty;
            
            int[,]  monthdata = new int[uniquesensors.Count,5];
            // create a writer and open the file

//            string directoryName = @"C:\TEMP\INTEGRA\";
//2            string fileName = directoryName + Integra.iUtilities.Text.SerialName(nameFile) + ".txt";
//3            
//4
//5            if (!Directory.Exists(directoryName))
//6            {
//7                Directory.CreateDirectory(directoryName);
//8            }
//9
//10            if (!File.Exists(fileName))
//11            {
//12                // Create a file to write to.
//13                using (StreamWriter sw = File.CreateText(fileName))

            StreamWriter tw = File.CreateText("parseroutput.txt");
            //TextWriter tw = new StreamWriter("parseroutput.txt");


            tw.WriteLine("\n");
            tw.WriteLine("Daily  Sensor Stats" + "\n");
            tw.WriteLine("Day -------- SensorName ------- Frequency Count");
            tw.WriteLine("\n");
           
            // Store keys in a List
            List<string> list = new List<string>(dateSensor.Keys);
            // Loop through list
            foreach (string k in list)
            {
                tw.WriteLine(k.Substring(0, k.Length - 4) + "\t" + k.Substring(k.Length - 4) + "\t" + dateSensor[k]);
            }

            tw.WriteLine("\n");
            tw.WriteLine("\n");

            tw.WriteLine("Monthly  Sensor Stats" + "\n");
            tw.WriteLine("MonthName -------- SensorName ------- Frequency Count");
            tw.WriteLine("\n");
            
            mtf.ForEach(delegate(monthlytotalfrequency tempmtf)
            {
                tw.WriteLine(tempmtf.MonthName.ToString() + "\t" + tempmtf.SensorName.ToString() + "\t" + tempmtf.Count.ToString() + "\n");
            
            });

 
            tw.WriteLine("\n");
            tw.WriteLine("Yearly  Sensor Stats" + "\n");

            tw.WriteLine("YearName -------- SensorName ------- Frequency Count");
            tw.WriteLine("\n");

            ytf.ForEach(delegate(yearlytotalfrequency tempYTF)
            {
                tw.WriteLine(tempYTF.YearName.ToString() + "\t" + tempYTF.SensorName.ToString() + "\t" + tempYTF.Count.ToString() + "\n");
            });



            tw.WriteLine("\n");


            tw.Close();

        }




        public void Fileread_MonthsSensorFrequency()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            while ((line = file.ReadLine()) != null)
            {
                Char sep = ',';
                string[] sep1 = line.Split(sep);

                string MonthName = (Convert.ToDateTime(sep1[1])).ToString("MMMM");

                switch(MonthName)
                {

                    case "January":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                    case "February":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                    case "March":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                    case "April":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;



                    case "May":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;


                   case "June":

                        if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;


                   case "July":

                        if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                   case "August":

                        if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                   case "September":

                        if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                   case "October":

                    if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                   case "November":

                        if (mtf.Count != 0)
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));

                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                    case "December":

                        if (mtf.Count !=0 )
                        {
                            monthlytotalfrequency tempMTF;
                            tempMTF = mtf.Find(delegate(monthlytotalfrequency tmtf) { return tmtf.MonthName == MonthName && tmtf.SensorName == sep1[0]; });

                            if (tempMTF == null)
                            {
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                            
                            }
                            else
                            {
                                int countnew = tempMTF.Count;
                                mtf.Remove(tempMTF);
                                mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], countnew + 1));
                            }
                        }
                        else
                        {
                            mtf.Add(new monthlytotalfrequency(MonthName, sep1[0], 1));
                        }
                        break;

                }


            }

            file.Close();
        }


        public void Fileread_SensorFrequency()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            while ((line = file.ReadLine()) != null)
            {
                Char sep = ',';
                string[] sep1 = line.Split(sep);

                if (totalfrequency.ContainsKey(sep1[0]) == false)
                {
                    totalfrequency.Add(sep1[0], 1);
                }
                else
                {
                    int count = (int)totalfrequency[sep1[0]];
                    totalfrequency[sep1[0].ToString()] = count + 1;
                }
                
            }

            file.Close();
        }


        public void Fileread_EndDate()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            //while ((line = file.ReadLine()) != null)
            while(!file.EndOfStream)
            {
                line = file.ReadLine();
                if (file.Peek() == -1)
                {
                    Char sep = ',';
                    string[] sep1 = line.Split(sep);
                    //Console.WriteLine(line);
                    //list.Add( Convert.ToDateTime(sep1[1]),sep1[0]);
                    //sensors.Add(sep1[0]);
                    enddate = Convert.ToDateTime(sep1[1]);
                }
             }

            file.Close();
        }

        public void Fileread_StartDate()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            //while ((line = file.ReadLine()) != null)
                for (int i = 1; i < 2; i++)
            {
                line = file.ReadLine();
                Char sep = ',';
                string[] sep1 = line.Split(sep);
                //Console.WriteLine(line);
                //list.Add( Convert.ToDateTime(sep1[1]),sep1[0]);
                //sensors.Add(sep1[0]);
                    startdate = Convert.ToDateTime(sep1[1]);
            }

            file.Close();
        }

        public void Fileread_UniqueSensors()
        {
            string line = string.Empty;
            System.IO.StreamReader file = new System.IO.StreamReader(filelocation.ToString());
            while ((line = file.ReadLine()) != null)
            {
                Char sep = ',';
                string[] sep1 = line.Split(sep);
                sensors.Add(sep1[0]);
                counter++;
            }

            file.Close();
           
            Hashtable ht = new Hashtable();

            foreach (string item in sensors)
            {
                //set a key in the hashtable for our arraylist value - leaving the hashtable value empty
                ht[item] = null;
            }

            //now grab the keys from that hashtable into another arraylist
           uniquesensors.AddRange((ht.Keys));


        }

        private void button4_Click(object sender, RoutedEventArgs e)
        {
            SensorItems si = new SensorItems();
            si.Show();
        }

    }
}
