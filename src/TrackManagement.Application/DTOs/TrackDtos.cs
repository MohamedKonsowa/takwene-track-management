using TrackManagement.Domain.Enums;

namespace TrackManagement.Application.DTOs;

// ----- Requests -----

public record CreateTrackRequest(string Title, int ArtistId, string Isrc, DateOnly ReleaseDate, string Genre);

/// <summary>Optional filters for GET /api/tracks. Status is a string so a bad value gets a clear 400.</summary>
public record TrackFilter(int? ArtistId, string? Genre, string? Status);

public record DistributeTrackRequest(List<int> DspIds);

public record UpdateTrackStatusRequest(string Status);

// ----- Responses -----

public record TrackResponse(
    int Id,
    string Title,
    int ArtistId,
    string ArtistName,
    string Isrc,
    DateOnly ReleaseDate,
    string Genre,
    TrackStatus Status);

public record TrackDistributionResponse(int DspId, string DspName, DistributionStatus Status, DateTimeOffset SubmittedAt);

public record TrackDetailsResponse(
    int Id,
    string Title,
    int ArtistId,
    string ArtistName,
    string Isrc,
    DateOnly ReleaseDate,
    string Genre,
    TrackStatus Status,
    List<TrackDistributionResponse> Distributions);
