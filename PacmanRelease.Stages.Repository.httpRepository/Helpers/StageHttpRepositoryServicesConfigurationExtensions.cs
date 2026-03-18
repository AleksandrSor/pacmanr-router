using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PacmanRelease.Stages.Repository.Abstractions;

namespace PacmanRelease.Stages.Repository.httpRepository.Helpers;

public static class StageHttpRepositoryServicesConfigurationExtensions
{
    public static IHttpClientBuilder AddStageHttpRepositoryClient(
            this IServiceCollection services,
            IConfiguration configuration)
    {

        services.Configure<StageHttpRepositorySettings>(
                configuration.GetSection(nameof(StageHttpRepositorySettings))
                );
        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<StageHttpRepositorySettings>>().Value
            );
        return services.AddHttpClient<IStageRepository, StageHttpRepositoryClient>();
    }
}
