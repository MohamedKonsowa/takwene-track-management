using Microsoft.EntityFrameworkCore;
using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Infrastructure.Persistence;

/// <summary>
/// Demo data based on trending Arabic artists and tracks (2025–2026).
/// Artist and track names are real; everything else is placeholder demo data:
/// e-mails use example.com, ISRCs use a fake "DEM" registrant code, release dates are
/// approximate, and statuses/distributions are invented for the demo workflow.
///
/// All values are fixed (IDs and dates). Never use DateTime.Now here:
/// EF Core would see a different model on every build and create a new migration each time.
/// </summary>
public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dsp>().HasData(
            new Dsp { Id = 1, Name = "Spotify" },
            new Dsp { Id = 2, Name = "Apple Music" },
            new Dsp { Id = 3, Name = "YouTube" });

        modelBuilder.Entity<Artist>().HasData(
            new Artist { Id = 1, Name = "TUL8TE", Email = "tul8te@example.com", Country = "EG" },
            new Artist { Id = 2, Name = "Lege-Cy", Email = "lege-cy@example.com", Country = "EG" },
            new Artist { Id = 3, Name = "Saint Levant", Email = "saint.levant@example.com", Country = "PS" },
            new Artist { Id = 4, Name = "Marwan Pablo", Email = "marwan.pablo@example.com", Country = "EG" });

        modelBuilder.Entity<Track>().HasData(
            // TUL8TE
            new Track { Id = 1, Title = "Heseeny", ArtistId = 1, Isrc = "EGDEM2500001", ReleaseDate = new DateOnly(2025, 9, 12), Genre = "Arabic Pop", Status = TrackStatus.Distributed },
            new Track { Id = 2, Title = "El Hob Gany", ArtistId = 1, Isrc = "EGDEM2500002", ReleaseDate = new DateOnly(2025, 11, 7), Genre = "Arabic Pop", Status = TrackStatus.Distributed },
            new Track { Id = 3, Title = "Garee2a Awy", ArtistId = 1, Isrc = "EGDEM2600003", ReleaseDate = new DateOnly(2026, 7, 3), Genre = "Arabic Pop", Status = TrackStatus.Submitted },
            new Track { Id = 4, Title = "Men Gheir Kalam", ArtistId = 1, Isrc = "EGDEM2600004", ReleaseDate = new DateOnly(2026, 12, 18), Genre = "Arabic Pop", Status = TrackStatus.Draft },
            // Lege-Cy
            new Track { Id = 5, Title = "3alam Kadaba", ArtistId = 2, Isrc = "EGDEM2500005", ReleaseDate = new DateOnly(2025, 3, 14), Genre = "Hip-Hop", Status = TrackStatus.Distributed },
            new Track { Id = 6, Title = "Wala Meen", ArtistId = 2, Isrc = "EGDEM2500006", ReleaseDate = new DateOnly(2025, 10, 24), Genre = "Hip-Hop", Status = TrackStatus.Submitted },
            new Track { Id = 7, Title = "AMARA", ArtistId = 2, Isrc = "EGDEM2600007", ReleaseDate = new DateOnly(2026, 12, 5), Genre = "Hip-Hop", Status = TrackStatus.Draft },
            // Saint Levant
            new Track { Id = 8, Title = "Nano", ArtistId = 3, Isrc = "PSDEM2600001", ReleaseDate = new DateOnly(2026, 5, 22), Genre = "Alternative", Status = TrackStatus.Distributed },
            // Marwan Pablo
            new Track { Id = 9, Title = "BARBARY", ArtistId = 4, Isrc = "EGDEM2600009", ReleaseDate = new DateOnly(2026, 2, 13), Genre = "Trap", Status = TrackStatus.Distributed });

        // Consistent with track status: draft → none, submitted → pending/rejected, distributed → at least one live.
        modelBuilder.Entity<TrackDistribution>().HasData(
            Distribution(1, trackId: 1, dspId: 1, new DateOnly(2025, 9, 1), DistributionStatus.Live),
            Distribution(2, trackId: 1, dspId: 2, new DateOnly(2025, 9, 1), DistributionStatus.Live),
            Distribution(3, trackId: 1, dspId: 3, new DateOnly(2025, 9, 1), DistributionStatus.Live),
            Distribution(4, trackId: 2, dspId: 1, new DateOnly(2025, 10, 27), DistributionStatus.Live),
            Distribution(5, trackId: 2, dspId: 3, new DateOnly(2025, 10, 27), DistributionStatus.Live),
            Distribution(6, trackId: 3, dspId: 1, new DateOnly(2026, 6, 20), DistributionStatus.Pending),
            Distribution(7, trackId: 3, dspId: 2, new DateOnly(2026, 6, 20), DistributionStatus.Pending),
            Distribution(8, trackId: 5, dspId: 1, new DateOnly(2025, 3, 1), DistributionStatus.Live),
            Distribution(9, trackId: 5, dspId: 2, new DateOnly(2025, 3, 1), DistributionStatus.Rejected),
            Distribution(10, trackId: 5, dspId: 3, new DateOnly(2025, 3, 1), DistributionStatus.Live),
            Distribution(11, trackId: 6, dspId: 1, new DateOnly(2025, 10, 10), DistributionStatus.Pending),
            Distribution(12, trackId: 6, dspId: 3, new DateOnly(2025, 10, 10), DistributionStatus.Rejected),
            Distribution(13, trackId: 8, dspId: 1, new DateOnly(2026, 5, 8), DistributionStatus.Live),
            Distribution(14, trackId: 8, dspId: 2, new DateOnly(2026, 5, 8), DistributionStatus.Live),
            Distribution(15, trackId: 9, dspId: 1, new DateOnly(2026, 2, 1), DistributionStatus.Live),
            Distribution(16, trackId: 9, dspId: 3, new DateOnly(2026, 2, 1), DistributionStatus.Pending));
    }

    private static TrackDistribution Distribution(int id, int trackId, int dspId, DateOnly date, DistributionStatus status) =>
        new()
        {
            Id = id,
            TrackId = trackId,
            DspId = dspId,
            SubmittedAt = new DateTimeOffset(date, new TimeOnly(9, 0), TimeSpan.Zero),
            Status = status
        };
}
