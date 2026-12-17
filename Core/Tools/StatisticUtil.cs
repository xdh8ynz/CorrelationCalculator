using Core.Data;
using System;
using System.Collections.Generic;

namespace Core.Tools
{
    public static class StatisticUtil
    {
        public static double Mean(Sample sample)
        {
            return Agregate(sample) / sample.Count;
        }

        public static double Variance(Sample sample)
        {
            Sample sampleCentered = sample - Mean(sample);
            Sample sampleCenteredSquare = Pow(sampleCentered, 2);
            return Agregate(sampleCenteredSquare) / sample.Count;
        }

        public static double Agregate(Sample sample)
        {
            double sum = 0;
            for (int i=0; i<sample.Count; ++i)
            {
                sum += sample[i]; 
            }
            return sum;
        }

        public static Sample Pow(Sample sample, double power)
        {
            List<double> result = new List<double>();
            for (int i=0; i<sample.Count; ++i)
            {
                result.Add(Math.Pow(sample[i], power));
            }
            return new Sample(result);
        }

        public static Sample Rank(Sample sample)
        {
            double[] ranks = new double[sample.Values.Count];
            List<double> sortedValues = new List<double>(sample.Values);
            int countEquals=1;
            long sumRank;
            double finalRank;

            sortedValues.Sort();

            for (int i=0; i<sortedValues.Count; i += countEquals)
            {
                sumRank = i+1;
                countEquals = 1;

                for (int j=i+1; j<sortedValues.Count; ++j)
                {
                    if (sortedValues[i] == sortedValues[j])
                    {
                        sumRank += j+1;
                        countEquals += 1;
                    }
                    else
                    {
                        break;
                    }
                }

                finalRank = (double)sumRank / countEquals;

                for (int j=0; j<sample.Values.Count; ++j)
                {
                    if (sample[j] == sortedValues[i])
                    {
                        ranks[j] = finalRank;
                    }
                }
            }

            return new Sample(new List<double>(ranks));
        }

        public static CorrelationForce getForceByChaddockScale(double correlationCoefficient)
        {
            double absoluteCoefficient = Math.Abs(correlationCoefficient);

            if (absoluteCoefficient < 0.3)
            {
                return CorrelationForce.Weak;
            }
            else if (absoluteCoefficient < 0.5)
            {
                return CorrelationForce.Moderate;
            }
            else if (absoluteCoefficient < 0.7)
            {
                return CorrelationForce.Evident;
            }
            else if (absoluteCoefficient < 0.9)
            {
                return CorrelationForce.High;
            }
            else
            {
                return CorrelationForce.VeryHigh;
            }
        }
    }
}
