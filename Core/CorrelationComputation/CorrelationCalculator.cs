using Core.CorrelationComputation;
using Core.Data;
using Core.Exceptions;
using System;

namespace Core.Statistics
{
    public abstract class CorrelationCalculator : ICorrelationCalculate
    {
        public CorrelationResult Calculate(PairSamples pairSamples)
        {
            Validate(pairSamples);
            double correlationCoefficient = ComputeCoefficient(pairSamples);
            return new CorrelationResult(
                Type,
                correlationCoefficient, 
                DefineCorrelationForce(correlationCoefficient),
                DefineCorrelationDirection(correlationCoefficient));
        }
        public abstract double ComputeCoefficient(PairSamples pairSamples);
        public abstract CorrelationForce DefineCorrelationForce(double correlationCoefficient);

        public abstract CoefficientType Type
        {
            get;
        }

        private void Validate(PairSamples pairSamples)
        {
            if (pairSamples == null)
            {
                throw new EmptyPairSamplesException("Ошибка: пара выборок еще неизвестна");
            }

            if (pairSamples.X == null || pairSamples.Y == null)
            {
                throw new EmptySampleException("Ошибка: хотя бы одна из выборок еще неизвеста");
            }

            if (pairSamples.X.IsEmpty || pairSamples.Y.IsEmpty)
            {
                throw new EmptySampleException("Ошибка: обнаружена пустая выборка");
            }

            if (pairSamples.X.Count != pairSamples.Y.Count) {
                throw new DifferentSamplesSizeException(String.Format("Ошибка: переданы выборки" +
                    " размера {0} и {1}. Для определения коррелируемости выборки должны быть " +
                    "равных размеров", pairSamples.X.Count, pairSamples.Y.Count));
            }
        }

        public CorrelationDirection DefineCorrelationDirection(double correlationCoefficient)
        {
            if (correlationCoefficient < 0)
            {
                return CorrelationDirection.Negative;
            }
            else
            {
                return CorrelationDirection.Positive;
            }
        }
    }
}
