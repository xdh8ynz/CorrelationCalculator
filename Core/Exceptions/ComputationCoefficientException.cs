using System;

namespace Core.Exceptions
{
    public class ComputationCoefficientException: Exception
    {
        public ComputationCoefficientException(string message): base(message) { }
    }
}
