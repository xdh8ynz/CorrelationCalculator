using Core.Data;

namespace Core.Statistics
{
    public interface ICorrelationCalculate
    {
        CorrelationResult Calculate(PairSamples pairSamples);
    }
}
