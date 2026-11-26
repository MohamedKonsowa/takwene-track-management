using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Interfaces;

/// <summary>Creates signed JWTs. Implemented in Infrastructure.</summary>
public interface ITokenService
{
    LoginResponse CreateToken(string username);
}
