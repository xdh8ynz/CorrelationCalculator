using System;

namespace Core
{
    public class DifferentSamplesSizeException: Exception
    {
        public DifferentSamplesSizeException(string message): base(message) { }
    }
}
