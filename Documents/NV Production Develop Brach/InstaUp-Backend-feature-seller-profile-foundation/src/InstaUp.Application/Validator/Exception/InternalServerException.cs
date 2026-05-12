using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Validator
{
    public sealed class InternalServerException : Exception
    {
        

        public InternalServerException(string? message) : base(message)
        {
        }

        public InternalServerException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public InternalServerException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
