using System;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using PacmanR.Router.Domain.Mongo;
using PacmanR.Router.Packager;
using PacmanR.Router.Packager.Abstraction;
using PacmanR.Upstreams.Client.Http;
using PacmanRelease.Stages.Repository.httpRepository.Helpers;
using PacmanRelease.Identity.ClientAuthorization.JWT;
using PacmanR.Router.Delivery.Gitlab;

namespace PacmanR.Router.Service;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRouting(o => o.LowercaseUrls = true);

        services.AddControllers()
            .AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.WriteIndented = true;
                o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

        // PacmanRelease.Identity.ClientAuthorization.JWT

        services.AddPacmanDefaultAuth(Configuration);

        // PacmanR.Router.Domain.Mongo

        services.AddRouterRepositoryMongo(Configuration);

        // PacmanRelease.Stages.Repository.httpRepository

        services.AddStageHttpRepositoryClient(Configuration);

        // PacmanR.Upstreams.Client.Http

        services.AddUpstreamHttpClient(Configuration);

        // PacmanR.Router.Delivery.Gitlab

        services.AddDeliveryGitlab(Configuration);

        // PacmanR.Router.Service

        services.AddScoped<IPackager, RouterPackager>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.UseCors(x => x
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());

        app.UseAuthentication();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}