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
using JLib.LibSVM;
using weka;
using weka.classifiers.functions.supportVector;
using weka.classifiers.evaluation;
using IKVM;
using IKVM.Internal;
using ICSharpCode;
using ikvm;
using weka.classifiers.functions;
using libsvm;
using System.IO;


namespace AnaDet
{
   

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// Data Types
        /// 
        string output = string.Empty;
        // Progress Bar Control
        private delegate void UpdateProgressBarDelegate(System.Windows.DependencyProperty dp, Object value);
        // Validation Error Count
        static int ErrorsCount = 0;
        // Validation Error Message
        static string ErrorMessage = "Please check XML file for validity";
        static bool isValid = true;
        string trainFilePath = string.Empty;
        string testFilePath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            // Browse Directory to select xml data file
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            // Set filter for file extension and default file extension
            dlg.DefaultExt = ".arff";
            dlg.Filter = "Arff documents (.arff)|*.arff|All files (*.*)|*.*";
            //dlg.DefaultExt = ".xml";
            //dlg.Filter = "xml documents (.xml)|*.xml|All files (*.*)|*.*";

            // Display OpenFileDialog by calling ShowDialog method
            Nullable<bool> result = dlg.ShowDialog();

            // Get the selected file name and display in a TextBox
            if (result == true)
            {
                // Open document
                string filename = dlg.FileName;
                textBox1.Text = filename;
                trainFilePath = filename;
            }
        }



        private void Validate(String filename, XmlSchemaCollection xsc)
        {
            XmlTextReader reader = null;
            XmlValidatingReader vreader = null;
            reader = new XmlTextReader(filename);
            vreader = new XmlValidatingReader(reader);
            vreader.Schemas.Add(xsc);
            vreader.ValidationEventHandler += new ValidationEventHandler(ValidationCallBack);
            try
            {
                while (vreader.Read()) { }
            }
            catch
            {

            }
            vreader.Close();
        }

        public void ValidationCallBack(object sender, ValidationEventArgs args)
        {
            isValid = false;
        }

        public void xmlread()
        {
 
        }


        public  string classifyTest()
        {
            int percentSplit = 66;
            try
            {
                weka.core.Instances insts = new weka.core.Instances(new java.io.FileReader(trainFilePath));
                insts.setClassIndex(insts.numAttributes() - 1);
                weka.classifiers.Classifier cl = new weka.classifiers.functions.LibSVM();
                String[] options = new String[8];
                options[0] = "-S";
                options[1] = "2";
                options[2] = "-K";
                options[3] = "3";
                options[4] = "-D";
                options[5] = "3";
                options[6] = "-G";
                options[7] = "0.0";
                //options[9] = "-R";
                //options[10] = "0.0";
                //options[11] = "-N";
                //options[12] = "0.5"; 
                //options[13] = "-M";
                //options[14] = "40.0"; 
                //options[15] = "-C"; 
                //options[16] = "1.0"; 
                //options[17] = "-E"; 
                //options[18] = "0.0010";
                //options[19] = "-P";
                //options[20] = "0.1";

                cl.setOptions(options);
                cl.buildClassifier(insts);

                // string testFileName "C:\\Users\\Vikramaditya\\Desktop\\Bosch1.arff"
                weka.core.Instances isTestingSet = new weka.core.Instances(new java.io.FileReader(testFilePath));
                isTestingSet.setClassIndex(insts.numAttributes() - 1);
                weka.classifiers.Evaluation eTest = new weka.classifiers.Evaluation(insts);
                eTest.evaluateModel(cl, isTestingSet);
                //eTest.crossValidateModel(cl,insts,10, new Random(1));
                eTest.predictions();
                String strSummary = eTest.toSummaryString();
                strSummary = strSummary + eTest.toClassDetailsString();

                strSummary = strSummary + "\n" + eTest.toCumulativeMarginDistributionString();
                strSummary = strSummary + "\n" + eTest.toMatrixString();

                double pred;

                strSummary = strSummary + "\n" + "ID-----Frequency-----Actual-----Predicted" +"\n";

                for (int i = 0; i < isTestingSet.numInstances(); i++)
                {
                    pred = cl.classifyInstance(isTestingSet.instance(i));
             
                           strSummary = strSummary + "\n" +i.ToString()+"\t"+ isTestingSet.instance(i).value(0);
                           strSummary = strSummary + "\t" + isTestingSet.classAttribute().value((int)isTestingSet.instance(i).classValue());
                           if (pred.ToString() == "NaN")
                               strSummary = strSummary + "\t" + pred.ToString();
                           else
                               strSummary = strSummary + "\t" + isTestingSet.classAttribute().value((int)pred).ToString();

                }

   //             StreamWriter filewrite = new StreamWriter("output.txt");
   //             filewrite.WriteLine(eTest.toSummaryString());
   //             //filewrite.WriteLine(eTest.toClassDetailsString());
   //             //filewrite.WriteLine(eTest.toMatrixString());
   //             filewrite.WriteLine("# - actual - predicted - error - distribution");
   //             for (int i = 0; i < eTest.numInstances(); i++)
   //             {
   //                 double pred = eTest.classifyInstance(eTest.instance(i));
   //       strSummary = strSummary + "\n" + "ID: " + eTest.instance(i).value(0));
   //System.out.print(", actual: " + test.classAttribute().value((int) test.instance(i).classValue()));
   //System.out.println(", predicted: " + test.classAttribute().value((int) pred));


   //                 double pred = cl.classifyInstance(eTest.instance(i));
   //                 double[] dist = cls.distributionForInstance(test.instance(i));
   //   System.out.print((i+1));
   //   System.out.print(" - ");
   //   System.out.print(test.instance(i).toString(test.classIndex()));
   //   System.out.print(" - ");
   //   System.out.print(test.classAttribute().value((int) pred));
   //   System.out.print(" - ");
   //   if (pred != test.instance(i).classValue())
   // System.out.print("yes");
   //   else
   // System.out.print("no");
   //   System.out.print(" - ");
   //   System.out.print(Utils.arrayToString(dist));
   //   System.out.println();


                //filewrite.WriteLine(eTest.predictions());
                //filewrite.WriteLine(eTest.confusionMatrix());

                return(strSummary.ToString());
                //MessageBox.Show(strSummary.ToString());
               // double[] fDistribution = cl.distributionForInstance(isTestingSet);

                
                
                
                ////Console.WriteLine("Performing " + percentSplit + "% split evaluation.");

                ////randomize the order of the instances in the dataset.
                //weka.filters.Filter myRandom = new weka.filters.unsupervised.instance.Randomize();
                //myRandom.setInputFormat(insts);
                //insts = weka.filters.Filter.useFilter(insts, myRandom);

                //int trainSize = insts.numInstances() * percentSplit / 100;
                //int testSize = insts.numInstances() - trainSize;
                //weka.core.Instances train = new weka.core.Instances(insts, 0, trainSize);

                //cl.buildClassifier(train);
                //int numCorrect = 0;
                //for (int i = trainSize; i < insts.numInstances(); i++)
                //{
                //    weka.core.Instance currentInst = insts.instance(i);
                //    double predictedClass = cl.classifyInstance(currentInst);
                //    if (predictedClass == insts.instance(i).classValue())
                //        numCorrect++;
                //}
         //       MessageBox.Show(numCorrect + " out of " + testSize + " correct (" +(double)((double)numCorrect / (double)testSize * 100.0) + "%)");
               // Console.WriteLine(numCorrect + " out of " + testSize + " correct (" +
               //            (double)((double)numCorrect / (double)testSize * 100.0) + "%)");
            }
            catch (java.lang.Exception ex)
            {
                MessageBox.Show("ErrorMessage:" + ex.getMessage());
                return (string.Empty);
            }
        }
        
        private void button1_Click(object sender, RoutedEventArgs e)
        {

            //xml process
            progressBar1.Minimum = 0;
            progressBar1.Maximum = short.MaxValue;
            progressBar1.Value = 0;


            if (textBox1.Text.ToString() == string.Empty)
                MessageBox.Show("Data File not Found", "File Error",MessageBoxButton.OK, MessageBoxImage.Warning);
            else
            {
                if (comboBox1.SelectedValue == null)
                    MessageBox.Show("Select an Algorithm", "Algorithm Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                else 
                {
                    progressBar1.Visibility = Visibility.Visible;
                    label5.Visibility = Visibility.Visible;

                    double value = 0;

                    //Create a new instance of our ProgressBar Delegate that points
                    // to the ProgressBar's SetValue method.
                    
                    UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(progressBar1.SetValue);

                    XmlSchemaCollection xsc = new XmlSchemaCollection();
                    xsc.Add("generic", "C:\\Users\\Vikramaditya\\Desktop\\Cook\\AnaDet\\AnaDet\\sample.xsd");
                   if(textBox1.Text.Substring(textBox1.Text.Length-3) == "xml")
                    Validate(textBox1.Text.ToString(), xsc); 

                    //Tight Loop: Loop until the PrextogressBar.Value reaches the max
                    do
                    {
                        value += 1;
                        /*Update the Value of the ProgressBar: */
                        Dispatcher.Invoke(updatePbDelegate, System.Windows.Threading.DispatcherPriority.Background,new object[] { ProgressBar.ValueProperty, value });
                        
                    }
                    while (progressBar1.Value != progressBar1.Maximum);

                    //NavigationService ns = new NavigationService();
                    output = classifyTest();

                    if (isValid)
                    {
                       // MessageBox.Show("success");
                        label5.Content = "Finished Processing";
                        textBox2.Text = output.ToString();
                        //NavigationService.Navigate("Results.xaml?output=" + output.ToString());
                       // ns.Navigate("Results.xaml?output=" + output.ToString());
                        //textBox2.Visibility = Visibility.Visible;
                        //Results r = new Results();
                        ////r.Parent = this;
                        //r.Show();

                        

                    }
                    else
                    {
                        //MessageBox.Show("error in file");
                        //ns.Navigate("Results.xaml?algo=" + comboBox1.SelectedItem.ToString());
                        label5.Content = "Finished Processing";
                        textBox2.Text = output.ToString();

                        
                        //NavigationService.Navigate("Results.xaml?output=" + output.ToString());
                        //ns.Navigate("Results.xaml?output=" + output.ToString());
                      
                        //textBox2.Visibility = Visibility.Visible;
                       
              
                    }




                }
            }

        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            App app = (App)Application.Current;
            //App app = new App();
            app.FinalResult = output.ToString();
            Results r = new Results();
            r.Show();
            
        }

        private void button4_Click(object sender, RoutedEventArgs e)
        {
            // Browse Directory to select xml data file
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            // Set filter for file extension and default file extension
            dlg.DefaultExt = ".arff";
            dlg.Filter = "Arff documents (.arff)|*.arff|All files (*.*)|*.*";
            //dlg.DefaultExt = ".xml";
            //dlg.Filter = "xml documents (.xml)|*.xml|All files (*.*)|*.*";

            // Display OpenFileDialog by calling ShowDialog method
            Nullable<bool> result = dlg.ShowDialog();

            // Get the selected file name and display in a TextBox
            if (result == true)
            {
                // Open document
                string filename = dlg.FileName;
                textBox3.Text = filename;
                testFilePath = filename;
            }
        }

        
    }
}
