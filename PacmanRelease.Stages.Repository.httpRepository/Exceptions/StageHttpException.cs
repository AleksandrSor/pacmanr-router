using PacmanRelease.Abstractions.HttpRepository.Exceptions;
using System;

namespace PacmanRelease.Stages.Repository.httpRepository.Exceptions
{
    public class StageHttpException : PacmanHttpRepositoryException
    {
        public StageHttpException() { }

        public StageHttpException(string message)
            : base(message) { }

        public StageHttpException(string message, Exception inner)
            : base(message, inner) { }

        public StageHttpException(
            string url,
            string reason,
            string statusCode)
            : base(url, reason, statusCode) { }

        public StageHttpException(
            string url,
            string reason,
            string statusCode,
            string message)
            : base(url, reason, statusCode, message) { }
    }
}
