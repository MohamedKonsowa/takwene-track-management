namespace TrackManagement.Application.Settings;

/// <summary>
/// The single demo user that can log in. Bound from the "DemoUser" config section.
/// The password is NOT in appsettings.json: set it with user-secrets or an environment variable.
/// </summary>
public class DemoUserSettings
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
