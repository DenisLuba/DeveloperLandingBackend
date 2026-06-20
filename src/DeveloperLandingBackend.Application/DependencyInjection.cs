using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Common.Options;
using DeveloperLandingBackend.Application.Contacts.Services;
using DeveloperLandingBackend.Application.Health;
using DeveloperLandingBackend.Application.Metrics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperLandingBackend.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitSettings>(configuration.GetSection(RateLimitSettings.SectionName));

        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IRateLimitService, RateLimitService>();
        services.AddScoped<IMetricsService, MetricsService>();
        services.AddScoped<IHealthService, HealthService>();

        return services;
    }
}
