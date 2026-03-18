using PacmanRelease.Abstractions.HttpRepository.Exceptions;
using System;

namespace PacmanRelease.Stages.Repository.httpRepository.Exceptions
{
    public class StageSettingsHttpException : PacmanHttpRepositoryException
    {
        public StageSettingsHttpException() { }

        public StageSettingsHttpException(string message)
            : base(message) { }

        public StageSettingsHttpException(string message, Exception inner)
            : base(message, inner) { }

        public StageSettingsHttpException(
            string url,
            string reason,
            string statusCode)
            : base(url, reason, statusCode) { }

        public StageSettingsHttpException(
            string url,
            string reason,
            string statusCode,
            string message)
            : base(url, reason, statusCode, message) { }

    }

}
