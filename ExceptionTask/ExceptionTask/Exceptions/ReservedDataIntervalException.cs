using System;
using System.Threading.Channels;

namespace ExceptionTask.Classes
{
    public class ReservedDateIntervalException : Exception
    {
        public ReservedDateIntervalException(string message) : base(message)
        {
            message = "This Date was reserved for Mr.Qasimli";
        }
    }
}
