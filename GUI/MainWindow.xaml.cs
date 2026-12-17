using Core;
using Core.CorrelationComputation;
using Core.Data;
using Core.Exceptions;
using Core.Statistics;
using Core.Tools;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Windows;

namespace GUI
{
    public partial class MainWindow : Window
    {
        private PairSamples pairSamples;
        private PearsonCorrelationCalculator pearsonCalculator = new PearsonCorrelationCalculator();
        private SpearmanCorrelationCalculator spearmanCalculator = new SpearmanCorrelationCalculator();
        private string correlationReport;

        private class GridSample
        {
            public int ObservationNumber
            {
                get;   
            }

            public double X
            {
                get;
            }

            public double Y
            {
                get;
            }

            public GridSample(int observationNumber, double x, double y)
            {
                ObservationNumber = observationNumber;
                X = x;
                Y = y;
            }
        }

        public MainWindow()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            InitializeComponent();
        }

        private List<GridSample> createGridSamples()
        {
            List<GridSample> gridSamples = new List<GridSample>();
            
            for (int i=0; i<pairSamples.X.Count; ++i)
            {
                gridSamples.Add(new GridSample(i+1, pairSamples.X[i],  pairSamples.Y[i]));
            }

            return gridSamples;
        }

        private void loadSamplesButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = System.IO.Path.GetFullPath(@"..\..\..\");
            openFileDialog.DefaultExt = ".txt";
            openFileDialog.Filter = "Text documents (.txt)|*.txt";
            openFileDialog.CheckFileExists = true;
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == false)
            {
                return;
            }

            pairSamples = null;
            correlationReport = "";

            gridSamples.ItemsSource = null;
            correlationResultBlock.Text = "";

            try
            {
                pairSamples = FileManager.LoadSamples(openFileDialog.FileName);
                gridSamples.ItemsSource = createGridSamples();
            }
            catch (IncorrectSamplesFileException incorrectSamplesFileException)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport(incorrectSamplesFileException.Message);
                correlationResultBlock.Text = correlationReport;
            }
            catch (Exception)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport("Ошибка: не удалось считать выборки из файла");
                correlationResultBlock.Text = correlationReport;
            }
        }

        private void defineCorrelationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<CorrelationResult> correlations = new List<CorrelationResult>();

                CorrelationResult pearsonResult = pearsonCalculator.Calculate(pairSamples);
                correlations.Add(pearsonResult);

                CorrelationResult spearmanResult = spearmanCalculator.Calculate(pairSamples);
                correlations.Add(spearmanResult);

                correlationReport = CorrelationReportBuilder.buildCorrelationResultReport(correlations);
                correlationResultBlock.Text = correlationReport;
            }
            catch (EmptyPairSamplesException emptyPairSamplesException)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport(emptyPairSamplesException.Message);
                correlationResultBlock.Text = correlationReport;
            }
            catch (EmptySampleException emptySampleException)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport(emptySampleException.Message);
                correlationResultBlock.Text = correlationReport;
            }
            catch (DifferentSamplesSizeException differentSamplesSizeException)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport(differentSamplesSizeException.Message);
                correlationResultBlock.Text = correlationReport;
            }
            catch (ComputationCoefficientException computationCoefficientException)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport(computationCoefficientException.Message);
                correlationResultBlock.Text = correlationReport;
            }
            catch (Exception)
            {
                correlationReport = CorrelationReportBuilder
                    .buildErrorReport("Ошибка: не удалось оценить степень коррелируемости двух выборок");
                correlationResultBlock.Text = correlationReport;
            }
        }

        private void saveCorrelationResult_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = System.IO.Path.GetFullPath(@"..\..\..\");
            saveFileDialog.DefaultExt = ".txt";
            saveFileDialog.Filter = "Text documents (.txt)|*.txt";

            if(saveFileDialog.ShowDialog() == false)
            {
                return;
            }

            FileManager.WriteCorrelationResult(saveFileDialog.FileName, correlationReport);
        }
    }
}
