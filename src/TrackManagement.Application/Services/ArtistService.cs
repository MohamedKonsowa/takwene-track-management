using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Application.Services;

public class ArtistService(IAppDbContext db, IValidator<CreateArtistRequest> validator) : IArtistService
{
    public async Task<List<ArtistSummaryResponse>> GetAllAsync(CancellationToken ct)
    {
        // Public endpoint: never include e-mail addresses (personal data).
        return await db.Artists
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new ArtistSummaryResponse(a.Id, a.Name, a.Country))
            .ToListAsync(ct);
    }

    public async Task<ArtistResponse> CreateAsync(CreateArtistRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var email = request.Email.Trim().ToLowerInvariant();

        if (await db.Artists.AnyAsync(a => a.Email == email, ct))
            throw new ConflictException($"An artist with email '{email}' already exists.");

        var artist = new Artist
        {
            Name = request.Name.Trim(),
            Email = email,
            Country = request.Country.ToUpperInvariant()
        };

        db.Artists.Add(artist);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Two requests at the same time can both pass the check above;
            // the unique index on Email then rejects the second one.
            throw new ConflictException($"An artist with email '{email}' already exists.");
        }

        return new ArtistResponse(artist.Id, artist.Name, artist.Email, artist.Country);
    }
}
