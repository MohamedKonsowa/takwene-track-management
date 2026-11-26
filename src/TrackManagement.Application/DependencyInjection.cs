using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TrackManagement.Application.Interfaces;
using TrackManagement.Application.Services;

namespace TrackManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registers every validator in this project.
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();

        return services;
    }
}
