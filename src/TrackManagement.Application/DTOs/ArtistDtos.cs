namespace TrackManagement.Application.DTOs;

public record CreateArtistRequest(string Name, string Email, string Country);

public record ArtistResponse(int Id, string Name, string Email, string Country);
