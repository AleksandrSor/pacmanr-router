using System;

namespace PacmanRelease.Stages.Repository.httpRepository.Exceptions
{
    [Serializable]
    public class StageNotFoundException : StageHttpException
    {
        private const string _message
            = "Stage not found for url:{0}\r\nStatus code:{2}\r\nReason:{1}";

        public StageNotFoundException() { }

        public StageNotFoundException(string message)
            : base(message) { }

        public StageNotFoundException(string message, Exception inner)
            : base(message, inner) { }

        public StageNotFoundException(
            string url,
            string reason,
            string statusCode)
            : base(
                  url,
                  reason,
                  statusCode,
                  String.Format(_message,
                      url,
                      reason,
                      statusCode)
                  )
        { }
    }
}
