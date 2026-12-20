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
    class xmldata
    {
        Hashtable _patternData = new Hashtable();
        //csvloader();

   

    public void csvloader()
    {
        //CSVLoader loader = new CSVLoader();
        // loader.setSource(new File(CSVFilePath));
        //Instances data = loader.getDataSet();

        // ArffSaver saver = new ArffSaver();
        // saver.setInstances(data);
        //saver.setFile(new File(outputFilePath));
        //saver.writeBatch();

    } }
}
