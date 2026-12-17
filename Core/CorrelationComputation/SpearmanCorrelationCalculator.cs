using Core.Data;
using Core.Exceptions;
using Core.Statistics;
using Core.Tools;
using System;

namespace Core.CorrelationComputation
{
    public class SpearmanCorrelationCalculator : CorrelationCalculator
    {
        public override CoefficientType Type
        {
            get
            {
                return CoefficientType.Spearman;
            }
        }

        public override double ComputeCoefficient(PairSamples pairSamples)
        {
            Sample rankX = StatisticUtil.Rank(pairSamples.X);
            Sample rankY = StatisticUtil.Rank(pairSamples.Y);

            double varianceRankX = StatisticUtil.Variance(rankX);
            double varianceRankY = StatisticUtil.Variance(rankY);

            if (Math.Abs(varianceRankX) < 1e-9 || Math.Abs(varianceRankY) < 1e-9)
            {
                throw new ComputationCoefficientException(
                    "Ошибка: для данных выборок невозможно рассчитать " +
                    "коэффициент Спирмена (у одного из рангов дисперсия 0)");
            }

            double meanRankX = StatisticUtil.Mean(rankX);
            double meanRankY = StatisticUtil.Mean(rankY);

            int samplesSize = pairSamples.X.Count;

            double numerator = StatisticUtil.Agregate((rankX - meanRankX) * (rankY - meanRankY));
            double denominator = Math.Sqrt(varianceRankX*samplesSize * varianceRankY*samplesSize);
            
            return numerator / denominator;
        }

        public override CorrelationForce DefineCorrelationForce(double correlationCoefficient)
        {
            return StatisticUtil.getForceByChaddockScale(correlationCoefficient);
        }
    }
}
