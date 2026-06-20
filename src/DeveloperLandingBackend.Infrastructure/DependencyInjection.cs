using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Infrastructure.Ai;
using DeveloperLandingBackend.Infrastructure.Email;
using DeveloperLandingBackend.Infrastructure.Metrics;
using DeveloperLandingBackend.Infrastructure.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperLandingBackend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(configuration);

        services.AddHttpClient<IAiAnalysisService, OpenAiAnalysisService>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IMetricsRepository, FileMetricsRepository>();
        services.AddScoped<IRateLimitRepository, FileRateLimitRepository>();

        return services;
    }
}
