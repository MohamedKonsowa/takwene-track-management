using Microsoft.AspNetCore.Mvc;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Interfaces;

namespace TrackManagement.Api.Controllers;

[ApiController]
[Route("api/tracks")]
public class TracksController(ITrackService trackService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TrackResponse>>> GetAll([FromQuery] TrackFilter filter, CancellationToken ct)
    {
        return Ok(await trackService.GetAllAsync(filter, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrackDetailsResponse>> GetById(int id, CancellationToken ct)
    {
        return Ok(await trackService.GetByIdAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<TrackDetailsResponse>> Create(CreateTrackRequest request, CancellationToken ct)
    {
        var track = await trackService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = track.Id }, track);
    }

    [HttpPost("{id:int}/distribute")]
    public async Task<ActionResult<TrackDetailsResponse>> Distribute(int id, DistributeTrackRequest request, CancellationToken ct)
    {
        return Ok(await trackService.DistributeAsync(id, request, ct));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TrackDetailsResponse>> UpdateStatus(int id, UpdateTrackStatusRequest request, CancellationToken ct)
    {
        return Ok(await trackService.UpdateStatusAsync(id, request, ct));
    }
}
