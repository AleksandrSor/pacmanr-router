using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace PacmanR.Router.Domain.Mongo;

public static class RouterRepositoryMongoHelper
{
    public static IServiceCollection AddRouterRepositoryMongo(
            this IServiceCollection services,
            IConfiguration configuration)
    {
        services.Configure<RouterRepositoryMongoSettings>(
            configuration.GetSection(nameof(RouterRepositoryMongoSettings))
            );
        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<RouterRepositoryMongoSettings>>().Value
            );
        return services.AddSingleton<IRouterRepository, RouterRepositoryMongo>();
    }
}
