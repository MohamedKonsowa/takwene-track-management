using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Interfaces;

public interface ITrackService
{
    Task<List<TrackResponse>> GetAllAsync(TrackFilter filter, CancellationToken ct);
    Task<TrackDetailsResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<TrackDetailsResponse> CreateAsync(CreateTrackRequest request, CancellationToken ct);
    Task<TrackDetailsResponse> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken ct);
    Task<TrackDetailsResponse> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken ct);
}
