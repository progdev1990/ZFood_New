using System;

namespace Application.Exceptions
{
    public class BusinessException : Exception
    {
        public string ErrorCode { get; }
        public BusinessException(string message, string errorCode = "BadRequest") : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
