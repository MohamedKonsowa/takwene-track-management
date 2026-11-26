using Microsoft.EntityFrameworkCore;
using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Infrastructure.Persistence;

/// <summary>
/// Demo data with fictional MENA artists.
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
            new Artist { Id = 1, Name = "Nour El Sayed", Email = "nour.elsayed@example.com", Country = "EG" },
            new Artist { Id = 2, Name = "Faisal Al-Harbi", Email = "faisal.alharbi@example.com", Country = "SA" },
            new Artist { Id = 3, Name = "Layla Haddad", Email = "layla.haddad@example.com", Country = "LB" });

        modelBuilder.Entity<Track>().HasData(
            new Track { Id = 1, Title = "Cairo Nights", ArtistId = 1, Isrc = "EGA0A2400001", ReleaseDate = new DateOnly(2024, 3, 15), Genre = "Arabic Pop", Status = TrackStatus.Distributed },
            new Track { Id = 2, Title = "Wust El Balad", ArtistId = 1, Isrc = "EGA0A2400002", ReleaseDate = new DateOnly(2024, 9, 1), Genre = "Mahraganat", Status = TrackStatus.Distributed },
            new Track { Id = 3, Title = "Sahra", ArtistId = 1, Isrc = "EGA0A2500003", ReleaseDate = new DateOnly(2025, 6, 20), Genre = "Arabic Pop", Status = TrackStatus.Submitted },
            new Track { Id = 4, Title = "Desert Wind", ArtistId = 2, Isrc = "SAB1C2400001", ReleaseDate = new DateOnly(2024, 11, 10), Genre = "Khaleeji", Status = TrackStatus.Distributed },
            new Track { Id = 5, Title = "Ya Hala", ArtistId = 2, Isrc = "SAB1C2500002", ReleaseDate = new DateOnly(2025, 8, 5), Genre = "Khaleeji", Status = TrackStatus.Submitted },
            new Track { Id = 6, Title = "Beirut Rain", ArtistId = 3, Isrc = "LBD2E2500001", ReleaseDate = new DateOnly(2025, 2, 14), Genre = "Indie", Status = TrackStatus.Distributed },
            new Track { Id = 7, Title = "Hamra Street", ArtistId = 3, Isrc = "LBD2E2600002", ReleaseDate = new DateOnly(2026, 12, 12), Genre = "Hip-Hop", Status = TrackStatus.Draft },
            new Track { Id = 8, Title = "Oud Sessions", ArtistId = 3, Isrc = "LBD2E2600003", ReleaseDate = new DateOnly(2026, 5, 1), Genre = "Tarab", Status = TrackStatus.Draft });

        // Consistent with track status: draft → none, submitted → pending/rejected, distributed → at least one live.
        modelBuilder.Entity<TrackDistribution>().HasData(
            Distribution(1, trackId: 1, dspId: 1, new DateOnly(2024, 3, 1), DistributionStatus.Live),
            Distribution(2, trackId: 1, dspId: 2, new DateOnly(2024, 3, 1), DistributionStatus.Live),
            Distribution(3, trackId: 1, dspId: 3, new DateOnly(2024, 3, 1), DistributionStatus.Live),
            Distribution(4, trackId: 2, dspId: 1, new DateOnly(2024, 8, 20), DistributionStatus.Live),
            Distribution(5, trackId: 2, dspId: 2, new DateOnly(2024, 8, 20), DistributionStatus.Rejected),
            Distribution(6, trackId: 3, dspId: 1, new DateOnly(2025, 6, 1), DistributionStatus.Pending),
            Distribution(7, trackId: 3, dspId: 2, new DateOnly(2025, 6, 1), DistributionStatus.Pending),
            Distribution(8, trackId: 4, dspId: 1, new DateOnly(2024, 10, 25), DistributionStatus.Live),
            Distribution(9, trackId: 4, dspId: 3, new DateOnly(2024, 10, 25), DistributionStatus.Pending),
            Distribution(10, trackId: 5, dspId: 1, new DateOnly(2025, 7, 20), DistributionStatus.Rejected),
            Distribution(11, trackId: 5, dspId: 3, new DateOnly(2025, 7, 20), DistributionStatus.Pending),
            Distribution(12, trackId: 6, dspId: 1, new DateOnly(2025, 2, 1), DistributionStatus.Live),
            Distribution(13, trackId: 6, dspId: 2, new DateOnly(2025, 2, 1), DistributionStatus.Live));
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
