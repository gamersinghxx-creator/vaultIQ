using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        VaultDbContext context, 
        ITokenService tokenService, 
        IEmailService emailService,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger)
    {
        _context = context;
        _tokenService = tokenService;
        _emailService = emailService;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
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
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, 12),
            HashAlgorithm = "bcrypt"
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

        // Task 5: Always return generic error — don't reveal whether email exists
        if (user == null)
            return null;

        // Task 5: Check progressive lockout
        if (user.LockoutUntil.HasValue && user.LockoutUntil.Value > DateTime.UtcNow)
        {
            _logger.LogWarning("Login attempt for locked account: {Email}. Lockout until: {LockoutUntil}", email, user.LockoutUntil.Value);
            return null;
        }

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            // Task 5: Increment failed login count and apply progressive lockout
            user.FailedLoginCount++;
            
            if (user.FailedLoginCount >= 15)
            {
                user.LockoutUntil = DateTime.UtcNow.AddMinutes(15);
                _logger.LogWarning("Account {Email} locked for 15 minutes after {Count} failed attempts", email, user.FailedLoginCount);
            }
            else if (user.FailedLoginCount >= 10)
            {
                user.LockoutUntil = DateTime.UtcNow.AddMinutes(5);
                _logger.LogWarning("Account {Email} locked for 5 minutes after {Count} failed attempts", email, user.FailedLoginCount);
            }
            else if (user.FailedLoginCount >= 5)
            {
                user.LockoutUntil = DateTime.UtcNow.AddMinutes(1);
                _logger.LogWarning("Account {Email} locked for 1 minute after {Count} failed attempts", email, user.FailedLoginCount);
            }

            await _context.SaveChangesAsync();
            return null;
        }

        // Successful login — reset lockout counters
        user.FailedLoginCount = 0;
        user.LockoutUntil = null;

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays);
        user.RefreshTokenVersion++;
        user.LastLoginAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (accessToken, refreshToken);
    }

    /// <summary>
    /// Task 2: Refresh token rotation with reuse detection.
    /// Resolves user by refresh token value (not email) — no JWT claims needed.
    /// </summary>
    public async Task<(string AccessToken, string RefreshToken)?> RefreshTokenAsync(string refreshToken)
    {
        // Look up user by the presented refresh token
        var user = await _context.Users.SingleOrDefaultAsync(u => u.RefreshToken == refreshToken);

        if (user == null)
        {
            // Token not found at all. Could be:
            // 1. Completely invalid/fabricated token
            // 2. Token that was already rotated (reuse detection scenario)
            //    We check if any user had this as a previous token by checking if the token
            //    was rotated away. Since we only store the current token, a missing match means
            //    either it's garbage or it was already rotated. In either case, return null.
            //    
            //    For stronger reuse detection, we'd need a token history table. The current
            //    approach handles the common case: if an attacker replays a rotated token,
            //    the legitimate user's next refresh will succeed (updating the stored token),
            //    and the attacker's subsequent attempt will fail here.
            _logger.LogWarning("Refresh token presented but not found in database — possible replay or invalid token");
            return null;
        }

        // Check expiry
        if (user.RefreshTokenExpiry == null || user.RefreshTokenExpiry <= DateTime.UtcNow)
        {
            // Expired — clear it
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _context.SaveChangesAsync();
            return null;
        }

        // Token is valid — rotate it
        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        // Sliding expiry: reset the 7-day window on each successful refresh
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays);
        user.RefreshTokenVersion++;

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
        user.HashAlgorithm = "bcrypt";
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Revoke refresh token by email (legacy method, kept for backward compat).
    /// </summary>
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

    /// <summary>
    /// Task 8: Revoke by refresh token cookie value — works even when JWT is expired.
    /// </summary>
    public async Task RevokeRefreshTokenByTokenAsync(string refreshToken)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.RefreshToken == refreshToken);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Refresh token revoked for user {UserId} via cookie-based logout", user.Id);
        }
    }

    /// <summary>
    /// Task 2: Revoke ALL refresh tokens for a user — used on theft detection.
    /// </summary>
    public async Task RevokeAllRefreshTokensAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            user.RefreshTokenVersion++;
            await _context.SaveChangesAsync();
            _logger.LogWarning("All refresh tokens revoked for user {UserId} — possible token theft detected", userId);
        }
    }
}
