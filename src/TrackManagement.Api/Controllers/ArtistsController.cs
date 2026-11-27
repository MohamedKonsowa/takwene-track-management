using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Interfaces;

namespace TrackManagement.Api.Controllers;

[ApiController]
[Route("api/artists")]
public class ArtistsController(IArtistService artistService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ArtistSummaryResponse>>> GetAll(CancellationToken ct)
    {
        return Ok(await artistService.GetAllAsync(ct));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ArtistResponse>> Create(CreateArtistRequest request, CancellationToken ct)
    {
        var artist = await artistService.CreateAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, artist);
    }
}
