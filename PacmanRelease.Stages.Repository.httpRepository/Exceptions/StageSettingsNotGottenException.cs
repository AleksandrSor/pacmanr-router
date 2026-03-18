using System;

namespace PacmanRelease.Stages.Repository.httpRepository.Exceptions
{
    [Serializable]
    public class StageSettingsNotGottenException: StageSettingsHttpException
    {
        private const string _message
            = "Stage settings not gotten for url:{0}\r\nStatus code:{2}\r\nReason:{1}";

        public StageSettingsNotGottenException() { }

        public StageSettingsNotGottenException(string message)
            : base(message) { }

        public StageSettingsNotGottenException(string message, Exception inner)
            : base(message, inner) { }

        public StageSettingsNotGottenException(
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
