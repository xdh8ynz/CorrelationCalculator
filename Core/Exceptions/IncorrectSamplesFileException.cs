using System;

namespace Core
{
    public class IncorrectSamplesFileException: Exception
    {
        public IncorrectSamplesFileException(string message) : base(message) { }
    }
}
