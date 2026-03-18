using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PacmanR.Router.Delivery.Abstraction;

namespace PacmanR.Router.Delivery.Gitlab;

public static class DeliveryGitlabIServicesHelper
{
    public static IServiceCollection AddDeliveryGitlab(
            this IServiceCollection services,
            IConfiguration configuration)
    {

        return services.AddScoped<IDelivery, DeliveryGitlab>();
    }
}
