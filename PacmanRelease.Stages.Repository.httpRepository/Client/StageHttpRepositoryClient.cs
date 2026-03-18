using Microsoft.Extensions.Logging;
using PacmanRelease.Abstractions.HttpRepository;
using PacmanRelease.Stages.Repository.Abstractions;
using PacmanRelease.Stages.Repository.httpRepository.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PacmanRelease.Stages.Repository.httpRepository
{
    public class StageHttpRepositoryClient : PacmanHttpRepositoryClient, IStageRepository
    {
        private readonly ILogger<StageHttpRepositoryClient> logger;

        new StageHttpRepositorySettings settings { get; }
        override protected string _headerUserAgent => nameof(this.GetType);

        public StageHttpRepositoryClient(
            ILogger<StageHttpRepositoryClient> logger,
            StageHttpRepositorySettings settings,
            HttpClient httpClient
            )
            : base(settings, httpClient)
        {
            this.logger = logger;
            this.settings = settings;

            _SetDefRequest();
        }

        public Task<Stage> GetAsync(
            string stageNumber)
        {
            return _GetAsync<Stage>(stageNumber);
        }

        public Task<IEnumerable<Stage>> GetByProductAsync(
            string productName)
        {
            return _GetAsync<IEnumerable<Stage>>(
                string.Format(settings.SearchByProdString, productName)
                );
        }

        public Task<IEnumerable<Stage>> GetByProductAsync(string productName, IStageRepository.SwitchSearchOptions options)
        {
            var builder = new StringBuilder();

            builder.AppendFormat(settings.SearchByProdString, productName);
            builder.Append("&");
            builder.AppendFormat(settings.SearchOptionsParamString, options.ToString("D"));

            return _GetAsync<IEnumerable<Stage>>(
                builder.ToString()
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
                        throw new StageNotFoundException(url,
                            reason,
                            Convert.ToString((int)statusCode)
                        );
                    }
                    else
                    {
                        throw new StageNotGottenException(url,
                            reason,
                            Convert.ToString((int)statusCode)
                        );
                    }

                };
            }
        }
    }
}
