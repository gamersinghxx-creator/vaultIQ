using System;
using System.Security.Claims;
using VaultIQ.Domain.Entities;

namespace VaultIQ.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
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
    Task<(string AccessToken, string RefreshToken)?> RefreshTokenAsync(string email, string refreshToken);
    Task<bool> VerifyEmailAsync(string email, string token);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
    Task RevokeRefreshTokenAsync(string email);
}
