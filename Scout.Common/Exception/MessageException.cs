using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public class MessageException : Exception
    {
        public MessageException(string message) : base(message)
        {
        }
    }
}
