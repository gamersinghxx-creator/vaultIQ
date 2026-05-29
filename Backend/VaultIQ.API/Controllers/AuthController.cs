using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.DTOs.Auth;
using VaultIQ.Application.Interfaces;

namespace VaultIQ.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IAuthService authService, IOptions<JwtSettings> jwtSettings)
    {
        _authService = authService;
        _jwtSettings = jwtSettings.Value;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var success = await _authService.RegisterAsync(request.Email, request.Password, request.Name);
        if (!success)
            return Conflict(new { Message = "Email already in use." });

        return StatusCode(StatusCodes.Status201Created, new { Message = "User registered successfully. Please check your email to verify." });
    }

    [HttpPost("login")]
    [EnableRateLimiting("LoginLimiter")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Email, request.Password);
        if (result == null)
            return Unauthorized(new { Message = "Invalid credentials." });

        SetRefreshTokenCookie(result.Value.RefreshToken);

        return Ok(new AuthResponse { AccessToken = result.Value.AccessToken });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { Message = "Refresh token is missing." });

        // We need the email from the access token. Even if expired, we can extract it if we have it.
        // For security, it's better to pass it or extract from claims if available.
        // If the access token is fully missing, we can't easily know who is refreshing.
        // In a real app, you might look up the user by the refresh token alone, or require the expired access token in the header.
        // Let's assume the client sends the expired JWT in the Authorization header.
        var email = User.FindFirstValue(ClaimTypes.Email); 
        if (string.IsNullOrEmpty(email))
        {
            // Fallback: decode it from the expired token in the header manually if needed
            return Unauthorized(new { Message = "Invalid access token context." });
        }

        var result = await _authService.RefreshTokenAsync(email, refreshToken);
        if (result == null)
            return Unauthorized(new { Message = "Invalid refresh token." });

        SetRefreshTokenCookie(result.Value.RefreshToken);

        return Ok(new AuthResponse { AccessToken = result.Value.AccessToken });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (!string.IsNullOrEmpty(email))
        {
            await _authService.RevokeRefreshTokenAsync(email);
        }

        Response.Cookies.Delete("refreshToken");
        return Ok(new { Message = "Logged out successfully." });
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var success = await _authService.VerifyEmailAsync(request.Email, request.Token);
        if (!success)
            return BadRequest(new { Message = "Invalid verification token or email." });

        return Ok(new { Message = "Email verified successfully." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        await _authService.ForgotPasswordAsync(request.Email);
        return Ok(new { Message = "If an account exists, a password reset link has been sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var success = await _authService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);
        if (!success)
            return BadRequest(new { Message = "Invalid reset token." });

        return Ok(new { Message = "Password reset successfully." });
    }

    private void SetRefreshTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true, // Must be true over HTTPS
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays)
        };
        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}
