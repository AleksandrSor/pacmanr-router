using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static PacmanRelease.Identity.ClientAuthorization.JWT.ControllerAuthorizationSettings;

namespace PacmanRelease.Identity.ClientAuthorization.JWT
{
    static public class ServiceAuthenticationExtension
    {
        public static IServiceCollection AddPacmanDefaultAuth(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var controllerAuthorizationSettings = new ControllerAuthorizationSettings();
            configuration.Bind(nameof(ControllerAuthorizationSettings), controllerAuthorizationSettings);
            services.AddSingleton(controllerAuthorizationSettings);

            services.AddPacmanIdentityAuthentication(controllerAuthorizationSettings);

            return services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(
                        controllerAuthorizationSettings.DefaultSchemeName)
                    .Build();

                options.AddPolicy(PolicyNaming.AdminPolicyName, policy =>
                    policy.RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(
                        controllerAuthorizationSettings.DefaultSchemeName)
                    .RequireAssertion(context => context.User.IsInRole(PolicyNaming.AdminAccessRole)
                        || context.User.IsInRole(PolicyNaming.ServiceTokenRole))
                    );
            }
            );
        }


        public static AuthenticationBuilder AddPacmanIdentityAuthentication(this IServiceCollection services,
            ControllerAuthorizationSettings authenticationShemes)
        {
            var authenticationBuilder = services.AddAuthentication(x =>
                {
                    x.DefaultScheme = authenticationShemes.DefaultSchemeName;
                    x.DefaultAuthenticateScheme = authenticationShemes.DefaultSchemeName;
                    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                }
                );

            foreach (var scheme in authenticationShemes.AuthorizationShemes.Where(s => s.Value != null))
            {
                authenticationBuilder.AddJwtBearer(scheme.Key, o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.SaveToken = true;
                    o.Audience = scheme.Value.Audience;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        /// workaround with bug
                        /// https://stackoverflow.com/questions/67663848/idx10503-signature-validation-failed-token-does-not-have-a-kid-keys-tried-s
                        /// 
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.ASCII.GetBytes(scheme.Value.SharedKey.PadRight((512 / 8), '\0'))),
                        ValidateIssuer = false,
                        ValidateAudience = true
                        ,
                        ValidateLifetime = true
                    };
                }
                );
            }

            return authenticationBuilder;
        }
    }
}
