using Core.CorrelationComputation;
using System;
using System.Text;

namespace Core.Data
{
    public class CorrelationResult
    {
        public CorrelationDirection Direction
        {
            get;
        }

        public CorrelationForce Force
        {
            get;
        }

        public double CorrelationCoefficient
        {
            get;
        }

        public CoefficientType Type
        {
            get;
        }

        public CorrelationResult(CoefficientType type, double correlationCoefficient, CorrelationForce force, CorrelationDirection direction)
        {
            Type = type;
            CorrelationCoefficient = correlationCoefficient;
            Force = force;
            Direction = direction;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(String.Format("========={0}=========", InterperCoefficientType(Type)));
            stringBuilder.AppendLine(String.Format("Коэффициент: {0:F5}", CorrelationCoefficient));
            stringBuilder.AppendLine(String.Format("Сила связи: {0}", InterpretCorrelationForce()));
            stringBuilder.AppendLine(String.Format("Направление связи: {0}", InterpretCorrelationDirection()));
            return stringBuilder.ToString();
        }

        private string InterperCoefficientType(CoefficientType type)
        {
            switch (type)
            {
                case CoefficientType.Pearson:
                    return "Пирсон";
                case CoefficientType.Spearman:
                    return "Спирмен";
                default:
                    return "тип коэффициента неизвестен";
            }
        }

        private string InterpretCorrelationForce()
        {
            switch (Force)
            {
                case CorrelationForce.Weak:
                    return "слабая связь";
                case CorrelationForce.Moderate:
                    return "умеренная связь";
                case CorrelationForce.Evident:
                    return "заметная связь";
                case CorrelationForce.High:
                    return "высокая связь";
                case CorrelationForce.VeryHigh:
                    return "очень высокая связь";
                default:
                    return "не удалось определить силу связи";
            }
        }

        private string InterpretCorrelationDirection()
        {
            switch(Direction)
            {
                case CorrelationDirection.Negative:
                    return "обратная связь";
                case CorrelationDirection.Positive:
                    return "прямая связь";
                default:
                    return "не удалось определить направление связи";
            }
        }

    }
}
