using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Dsp> Dsps => Set<Dsp>();
    public DbSet<TrackDistribution> TrackDistributions => Set<TrackDistribution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>(e =>
        {
            e.Property(a => a.Name).HasMaxLength(200).IsRequired();
            e.Property(a => a.Email).HasMaxLength(254).IsRequired();
            e.Property(a => a.Country).HasMaxLength(2).IsRequired();
            e.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<Track>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(200).IsRequired();
            e.Property(t => t.Isrc).HasMaxLength(12).IsRequired();
            e.Property(t => t.Genre).HasMaxLength(50).IsRequired();
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(t => t.Isrc).IsUnique();

            e.HasOne(t => t.Artist)
                .WithMany(a => a.Tracks)
                .HasForeignKey(t => t.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Dsp>(e =>
        {
            e.Property(d => d.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(d => d.Name).IsUnique();
        });

        modelBuilder.Entity<TrackDistribution>(e =>
        {
            e.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);

            // A track can be sent to each DSP only once.
            e.HasIndex(d => new { d.TrackId, d.DspId }).IsUnique();

            e.HasOne(d => d.Track)
                .WithMany(t => t.Distributions)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(d => d.Dsp)
                .WithMany()
                .HasForeignKey(d => d.DspId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData.Seed(modelBuilder);
    }
}
