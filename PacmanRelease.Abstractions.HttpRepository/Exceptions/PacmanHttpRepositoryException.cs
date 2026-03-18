using System;
using System.Collections.Generic;
using System.Text;

namespace PacmanRelease.Abstractions.HttpRepository.Exceptions
{
    public class PacmanHttpRepositoryException : Exception
    {
        public string StatusCode { get; }
        public string ReasonPhrase { get; }

        private const string _message
            = "Response has error code.\r\nPath:{0}\r\nStatusCode:{1}\r\nReason:{2}";


        public PacmanHttpRepositoryException()
            : base() { }

        public PacmanHttpRepositoryException(string message)
            : base(message) { }

        public PacmanHttpRepositoryException(string message, Exception inner)
            : base(message, inner) { }

        public PacmanHttpRepositoryException(
            string url,
            string reason,
            string statusCode)
            : this(String.Format(_message,url,statusCode,reason))
        {

            StatusCode = statusCode;
            ReasonPhrase = reason;
        }

        public PacmanHttpRepositoryException(
            string url,
            string reason,
            string statusCode,
            string message)
            : this(message)
        {
            StatusCode = statusCode;
            ReasonPhrase = reason;
        }
    }
}
