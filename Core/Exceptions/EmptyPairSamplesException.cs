using System;

namespace Core.Exceptions
{
    public class EmptyPairSamplesException: Exception
    {
       public EmptyPairSamplesException(string message): base(message) { }
    }
}
