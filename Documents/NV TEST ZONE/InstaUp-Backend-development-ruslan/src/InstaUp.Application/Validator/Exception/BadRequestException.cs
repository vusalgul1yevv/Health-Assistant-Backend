using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Validator
{
    public sealed class BadRequestException : Exception
    {
      

        public BadRequestException(string? message) : base(message)
        {
        }

        public BadRequestException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public BadRequestException(string? message, System.Exception? innerException) : base(message, innerException)
        {
        }
    }
}
