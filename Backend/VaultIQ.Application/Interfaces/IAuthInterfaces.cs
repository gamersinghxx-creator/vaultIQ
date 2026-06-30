using System;
using System.Security.Claims;
using VaultIQ.Domain.Entities;

namespace VaultIQ.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string GenerateCsrfToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}

public interface IEmailService
{
    Task SendVerificationEmailAsync(string email, string token);
    Task SendPasswordResetEmailAsync(string email, string token);
}

public interface IAuthService
{
    Task<bool> RegisterAsync(string email, string password, string name);
    Task<(string AccessToken, string RefreshToken)?> LoginAsync(string email, string password);

    /// <summary>
    /// Refresh token rotation: resolves user by refresh token (not email).
    /// Returns null on invalid/expired token. Returns a special "theft" sentinel 
    /// if the token was already rotated (reuse detected), after revoking all sessions.
    /// </summary>
    Task<(string AccessToken, string RefreshToken)?> RefreshTokenAsync(string refreshToken);

    Task<bool> VerifyEmailAsync(string email, string token);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword);

    /// <summary>
    /// Revoke by email (legacy, kept for backward compat).
    /// </summary>
    Task RevokeRefreshTokenAsync(string email);

    /// <summary>
    /// Task 8: Revoke by refresh token cookie value — works even when access token is expired.
    /// </summary>
    Task RevokeRefreshTokenByTokenAsync(string refreshToken);

    /// <summary>
    /// Task 2: Revoke ALL refresh tokens for a user — used on theft detection.
    /// </summary>
    Task RevokeAllRefreshTokensAsync(Guid userId);
}
