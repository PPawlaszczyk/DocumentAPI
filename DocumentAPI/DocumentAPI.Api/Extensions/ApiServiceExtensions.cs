using DocumentAPI.Api.Middleware;
using DocumentAPI.Api.Security;
using Microsoft.AspNetCore.Authentication;
using System.Text.Json.Serialization;

namespace DocumentAPI.Api.Extensions;

public static class ApiServiceExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddEndpointsApiExplorer();
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info.Title = "DocumentAPI";
                document.Info.Description =
                    "Use header 'X-Api-Key: local-secret-key' for local client endpoints. " +
                    "Use 'X-Api-Key: integrator-secret-key' for integrator endpoints.";

                return Task.CompletedTask;
            });
        });

        services.AddAuthentication("ApiKey")
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("ApiKey", _ => { });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("LocalClient", policy => policy.RequireRole("local"));
            options.AddPolicy("Integrator", policy => policy.RequireRole("integrator"));
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
