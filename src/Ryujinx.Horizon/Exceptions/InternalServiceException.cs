using System;

namespace Ryujinx.Horizon.Exceptions
{
    public class InternalServiceException : Exception
    {
        public InternalServiceException(string message) : base(message) { }
    }
}
