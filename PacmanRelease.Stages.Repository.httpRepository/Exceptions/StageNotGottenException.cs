using System;

namespace PacmanRelease.Stages.Repository.httpRepository.Exceptions
{
    [Serializable]
    public class StageNotGottenException: StageHttpException
    {
        private const string _message
            = "Stage not gotten for url:{0}\r\nStatus code:{2}\r\nReason:{1}";

        public StageNotGottenException() { }

        public StageNotGottenException(string message)
            : base(message) { }

        public StageNotGottenException(string message, Exception inner)
            : base(message, inner) { }

        public StageNotGottenException(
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
