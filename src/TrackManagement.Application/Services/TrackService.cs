using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Application.Services;

public class TrackService(
    IAppDbContext db,
    IValidator<CreateTrackRequest> createValidator,
    IValidator<TrackFilter> filterValidator,
    IValidator<DistributeTrackRequest> distributeValidator,
    IValidator<UpdateTrackStatusRequest> statusValidator) : ITrackService
{
    public async Task<List<TrackResponse>> GetAllAsync(TrackFilter filter, CancellationToken ct)
    {
        await filterValidator.ValidateAndThrowAsync(filter, ct);

        var query = db.Tracks.AsNoTracking();

        if (filter.ArtistId.HasValue)
            query = query.Where(t => t.ArtistId == filter.ArtistId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Genre))
        {
            var genre = filter.Genre.Trim().ToLower();
            query = query.Where(t => t.Genre.ToLower() == genre);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = Enum.Parse<TrackStatus>(filter.Status.Trim(), ignoreCase: true);
            query = query.Where(t => t.Status == status);
        }

        return await query
            .OrderByDescending(t => t.ReleaseDate)
            .Select(t => new TrackResponse(
                t.Id, t.Title, t.ArtistId, t.Artist!.Name, t.Isrc, t.ReleaseDate, t.Genre, t.Status))
            .ToListAsync(ct);
    }

    public async Task<TrackDetailsResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var track = await db.Tracks
            .AsNoTracking()
            .Include(t => t.Artist)
            .Include(t => t.Distributions).ThenInclude(d => d.Dsp)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (track is null)
            throw new NotFoundException($"Track {id} was not found.");

        return ToDetails(track);
    }

    public async Task<TrackDetailsResponse> CreateAsync(CreateTrackRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);

        if (!await db.Artists.AnyAsync(a => a.Id == request.ArtistId, ct))
            throw new NotFoundException($"Artist {request.ArtistId} was not found.");

        if (await db.Tracks.AnyAsync(t => t.Isrc == request.Isrc, ct))
            throw new ConflictException($"A track with ISRC '{request.Isrc}' already exists.");

        var track = new Track
        {
            Title = request.Title.Trim(),
            ArtistId = request.ArtistId,
            Isrc = request.Isrc,
            ReleaseDate = request.ReleaseDate,
            Genre = request.Genre.Trim(),
            Status = TrackStatus.Draft // every new track starts as a draft
        };

        db.Tracks.Add(track);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Two requests at the same time can both pass the ISRC check above;
            // the unique index on Isrc then rejects the second one.
            throw new ConflictException($"A track with ISRC '{request.Isrc}' already exists.");
        }

        return await GetByIdAsync(track.Id, ct);
    }

    public async Task<TrackDetailsResponse> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken ct)
    {
        await distributeValidator.ValidateAndThrowAsync(request, ct);

        var track = await db.Tracks
            .Include(t => t.Distributions)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (track is null)
            throw new NotFoundException($"Track {id} was not found.");

        // All DSP ids must exist.
        var existingDspIds = await db.Dsps
            .Where(d => request.DspIds.Contains(d.Id))
            .Select(d => d.Id)
            .ToListAsync(ct);

        var unknownDspIds = request.DspIds.Except(existingDspIds).ToList();
        if (unknownDspIds.Count > 0)
            throw new BusinessRuleException($"Unknown DSP id(s): {string.Join(", ", unknownDspIds)}.");

        // A track can be sent to each DSP only once.
        var alreadySent = track.Distributions
            .Where(d => request.DspIds.Contains(d.DspId))
            .Select(d => d.DspId)
            .ToList();

        if (alreadySent.Count > 0)
            throw new ConflictException($"Track {id} was already sent to DSP id(s): {string.Join(", ", alreadySent)}.");

        var now = DateTimeOffset.UtcNow;
        foreach (var dspId in request.DspIds)
        {
            track.Distributions.Add(new TrackDistribution
            {
                DspId = dspId,
                SubmittedAt = now,
                Status = DistributionStatus.Pending
            });
        }

        // Sending a draft to a DSP means it has been submitted.
        if (track.Status == TrackStatus.Draft)
            track.Status = TrackStatus.Submitted;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Two requests at the same time can both pass the "already sent" check above;
            // the unique (TrackId, DspId) index then rejects the second one.
            throw new ConflictException($"Track {id} was already sent to one of these DSPs.");
        }

        return await GetByIdAsync(id, ct);
    }

    public async Task<TrackDetailsResponse> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken ct)
    {
        await statusValidator.ValidateAndThrowAsync(request, ct);

        var track = await db.Tracks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (track is null)
            throw new NotFoundException($"Track {id} was not found.");

        var newStatus = Enum.Parse<TrackStatus>(request.Status.Trim(), ignoreCase: true);

        // Status only moves forward, one step at a time: draft → submitted → distributed.
        var allowed =
            (track.Status == TrackStatus.Draft && newStatus == TrackStatus.Submitted) ||
            (track.Status == TrackStatus.Submitted && newStatus == TrackStatus.Distributed);

        if (!allowed)
            throw new BusinessRuleException(
                $"Cannot change status from '{track.Status}' to '{newStatus}'. Allowed: draft → submitted → distributed.");

        track.Status = newStatus;
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    private static TrackDetailsResponse ToDetails(Track track) => new(
        track.Id,
        track.Title,
        track.ArtistId,
        track.Artist?.Name ?? string.Empty,
        track.Isrc,
        track.ReleaseDate,
        track.Genre,
        track.Status,
        track.Distributions
            .OrderBy(d => d.Dsp?.Name)
            .Select(d => new TrackDistributionResponse(d.DspId, d.Dsp?.Name ?? string.Empty, d.Status, d.SubmittedAt))
            .ToList());
}
