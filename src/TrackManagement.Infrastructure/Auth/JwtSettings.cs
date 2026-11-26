namespace TrackManagement.Infrastructure.Auth;

/// <summary>
/// Bound from the "Jwt" config section.
/// Key is NOT in appsettings.json: set it with user-secrets or the Jwt__Key environment variable.
/// </summary>
public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
