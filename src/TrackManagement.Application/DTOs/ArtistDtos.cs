namespace TrackManagement.Application.DTOs;

public record CreateArtistRequest(string Name, string Email, string Country);

/// <summary>Full artist data, returned only to an authenticated caller who just created the artist.</summary>
public record ArtistResponse(int Id, string Name, string Email, string Country);

/// <summary>Public artist data for the list endpoint: no e-mail, because the list needs no token.</summary>
public record ArtistSummaryResponse(int Id, string Name, string Country);
