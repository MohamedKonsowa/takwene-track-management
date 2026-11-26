using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Application.Services;

public class ArtistService(IAppDbContext db, IValidator<CreateArtistRequest> validator) : IArtistService
{
    public async Task<List<ArtistResponse>> GetAllAsync(CancellationToken ct)
    {
        return await db.Artists
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new ArtistResponse(a.Id, a.Name, a.Email, a.Country))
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
        await db.SaveChangesAsync(ct);

        return new ArtistResponse(artist.Id, artist.Name, artist.Email, artist.Country);
    }
}
