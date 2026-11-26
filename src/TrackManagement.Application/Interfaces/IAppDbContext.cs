using Microsoft.EntityFrameworkCore;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Application.Interfaces;

/// <summary>Database access used by the services. Implemented in Infrastructure.</summary>
public interface IAppDbContext
{
    DbSet<Artist> Artists { get; }
    DbSet<Track> Tracks { get; }
    DbSet<Dsp> Dsps { get; }
    DbSet<TrackDistribution> TrackDistributions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
