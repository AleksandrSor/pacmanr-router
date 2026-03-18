using Microsoft.Extensions.Logging;
using PacmanRelease.Abstractions.HttpRepository;
using PacmanRelease.Stages.Repository.Abstractions;
using PacmanRelease.Stages.Repository.httpRepository.Exceptions;
using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PacmanRelease.Stages.Repository.httpRepository
{
    public class StageSettingsHttpRepositoryClient : PacmanHttpRepositoryClient, IStageSettingsRepository
    {
        private readonly ILogger<StageSettingsHttpRepositoryClient> logger;

        new StageSettingsHttpRepositorySettings settings { get; }
        override protected string _headerUserAgent => nameof(this.GetType);

        public StageSettingsHttpRepositoryClient(
            ILogger<StageSettingsHttpRepositoryClient> logger,
            StageSettingsHttpRepositorySettings settings,
            HttpClient httpClient)
            : base(settings, httpClient)
        {
            this.logger = logger;

            logger.LogWarning("Initialize {object} with {settings}", nameof(this.GetType), settings);

            this.settings = settings;

            _SetDefRequest();
        }

        public Task<StageSettings> GetAsync(
            string stageNumber)
        {
            return _GetAsync<StageSettings>(
                String.Format(
                    settings.StageSettingsLocationString,
                    stageNumber)
                );
        }

        override protected Action<string, string, HttpStatusCode>
            _GetErrorAction
        {
            get
            {
                return (url, reason, statusCode) =>
                {

                    if (statusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new StageSettingsNotFoundException(url,
                            reason,
                            Convert.ToString((int)statusCode)
                        );
                    }
                    else
                    {
                        throw new StageSettingsNotGottenException(url,
                            reason,
                            Convert.ToString((int)statusCode)
                        );
                    }

                };
            }
        }
    }
}
