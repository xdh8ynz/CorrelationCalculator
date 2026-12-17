using System;

namespace Core.Exceptions
{
    public class EmptySampleException: Exception
    {
        public EmptySampleException(string message): base(message) { }
    }
}
