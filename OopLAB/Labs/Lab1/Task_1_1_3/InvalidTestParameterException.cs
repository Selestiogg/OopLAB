using System;

namespace HospitalSystem
{
    public class InvalidTestParameterException : Exception
    {
        public InvalidTestParameterException(string message) : base(message)
        {
        }
    }
}
