using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.Extensions.Options;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Application.Settings;

namespace TrackManagement.Application.Services;

public class AuthService(
    IOptions<DemoUserSettings> demoUser,
    ITokenService tokenService,
    IValidator<LoginRequest> validator) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var user = demoUser.Value;

        // If no password is configured, nobody can log in.
        var isValid = !string.IsNullOrEmpty(user.Password)
                      && SameText(request.Username, user.Username)
                      && SameText(request.Password, user.Password);

        // Same message for a wrong username or a wrong password.
        if (!isValid)
            throw new UnauthorizedException("Invalid username or password.");

        return tokenService.CreateToken(user.Username);
    }

    // Constant-time comparison, so response time does not leak how many characters matched.
    private static bool SameText(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
