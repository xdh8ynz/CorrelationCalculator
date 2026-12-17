using Core.CorrelationComputation;
using Core.Data;
using Core.Exceptions;
using Core.Tools;
using System;

namespace Core.Statistics
{
    public class PearsonCorrelationCalculator : CorrelationCalculator
    {
        public override CoefficientType Type
        {
            get
            {
                return CoefficientType.Pearson;
            }
        }

        public override double ComputeCoefficient(PairSamples pairSamples)
        {
            double varianceX = StatisticUtil.Variance(pairSamples.X);
            double varianceY = StatisticUtil.Variance(pairSamples.Y);

            if (Math.Abs(varianceX) < 1e-9 || Math.Abs(varianceY) < 1e-9)
            {
                throw new ComputationCoefficientException(
                    "Ошибка: для данных выборок невозможно рассчитать " +
                    "коэффициент Пирсона (у одной из выборок нулевая дисперсия)");
            }

            double meanX = StatisticUtil.Mean(pairSamples.X);
            double meanY = StatisticUtil.Mean(pairSamples.Y);

            int samplesSize = pairSamples.X.Count; 

            double numerator = StatisticUtil.Agregate((pairSamples.X - meanX) * (pairSamples.Y - meanY));
            double denominator = Math.Sqrt(varianceX*samplesSize * varianceY*samplesSize);

            return numerator / denominator;
        }

        public override CorrelationForce DefineCorrelationForce(double correlationCoefficient)
        {
            return StatisticUtil.getForceByChaddockScale(correlationCoefficient);
        }
    }
}
