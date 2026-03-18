using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PacmanR.Upstreams.Client.Model;
using PacmanRelease.Abstractions.HttpRepository;

namespace PacmanR.Upstreams.Client.Http;

public class UpstreamHttpClient : PacmanHttpRepositoryClient, IUpstreamClientRepository
{
    private readonly ILogger<UpstreamHttpClient> logger;
    new UpstreamHttpClientSettings settings;

    override protected string _headerUserAgent => nameof(this.GetType);

    public UpstreamHttpClient(
        ILogger<UpstreamHttpClient> logger,
        UpstreamHttpClientSettings settings,
        HttpClient httpClient)
    : base(settings, httpClient)
    {
        this.logger = logger;
        this.settings = settings;

        _SetDefRequest();
    }

    public Task<UpstreamClientModel> GetAsync(string name)
    {
        return _GetAsync<UpstreamClientModel>(name);
    }

}
