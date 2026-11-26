using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrackManagement.Application.Interfaces;
using TrackManagement.Application.Services;
using TrackManagement.Application.Settings;

namespace TrackManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        // Registers every validator in this project.
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.Configure<DemoUserSettings>(configuration.GetSection("DemoUser"));

        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
