using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Interfaces;

public interface IArtistService
{
    Task<List<ArtistSummaryResponse>> GetAllAsync(CancellationToken ct);
    Task<ArtistResponse> CreateAsync(CreateArtistRequest request, CancellationToken ct);
}
