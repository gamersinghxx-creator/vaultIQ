using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;
using VaultIQ.Infrastructure.Data;
using BCrypt.Net;

namespace VaultIQ.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly VaultDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        VaultDbContext context, 
        ITokenService tokenService, 
        IEmailService emailService,
        IOptions<JwtSettings> jwtSettings)
    {
        _context = context;
        _tokenService = tokenService;
        _emailService = emailService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<bool> RegisterAsync(string email, string password, string name)
    {
        if (await _context.Users.AnyAsync(u => u.Email == email))
            return false;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Name = name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, 12)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // In a real app, generate a secure verification token and save it.
        // For simplicity, we are sending a fake token.
        var verifyToken = "dummy-verify-token"; 
        await _emailService.SendVerificationEmailAsync(email, verifyToken);

        return true;
    }

    public async Task<(string AccessToken, string RefreshToken)?> LoginAsync(string email, string password)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays);
        user.LastLoginAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (accessToken, refreshToken);
    }

    public async Task<(string AccessToken, string RefreshToken)?> RefreshTokenAsync(string email, string refreshToken)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiry <= DateTime.UtcNow)
            return null;

        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays);

        await _context.SaveChangesAsync();

        return (newAccessToken, newRefreshToken);
    }

    public async Task<bool> VerifyEmailAsync(string email, string token)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null) return false;

        // In a real app, validate the token here
        user.IsEmailVerified = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ForgotPasswordAsync(string email)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null) return true; // Don't reveal user existence

        var resetToken = "dummy-reset-token";
        await _emailService.SendPasswordResetEmailAsync(email, resetToken);
        return true;
    }

    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null) return false;

        // Validate token here
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 12);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task RevokeRefreshTokenAsync(string email)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _context.SaveChangesAsync();
        }
    }
}
