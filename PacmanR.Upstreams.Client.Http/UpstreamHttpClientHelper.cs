using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using PacmanR.Upstreams.Client.Model;

namespace PacmanR.Upstreams.Client.Http;

public static class UpstreamHttpClientHelper
{
    public static IHttpClientBuilder AddUpstreamHttpClient(
            this IServiceCollection services,
            IConfiguration configuration)
    {
        services.Configure<UpstreamHttpClientSettings>(
            configuration.GetSection(nameof(UpstreamHttpClientSettings))
            );
        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<UpstreamHttpClientSettings>>().Value
            );
        return services.AddHttpClient<IUpstreamClientRepository, UpstreamHttpClient>();
    }
}
