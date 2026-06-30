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
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IAuthService authService, ITokenService tokenService, IOptions<JwtSettings> jwtSettings)
    {
        _authService = authService;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
    }

    [HttpPost("register")]
    [EnableRateLimiting("RegisterLimiter")]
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
            return Unauthorized(new { Message = "Invalid email or password." });

        SetRefreshTokenCookie(result.Value.RefreshToken);

        // Task 3: Generate CSRF token and set it in a non-HttpOnly cookie
        var csrfToken = _tokenService.GenerateCsrfToken();
        SetCsrfTokenCookie(csrfToken);

        return Ok(new AuthResponse 
        { 
            AccessToken = result.Value.AccessToken,
            CsrfToken = csrfToken
        });
    }

    /// <summary>
    /// Task 2: Refresh token rotation endpoint.
    /// Resolves user from the refresh cookie (no JWT claims needed).
    /// Task 3: Validates CSRF double-submit token.
    /// </summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { Message = "Refresh token is missing." });

        // Task 3: Validate CSRF double-submit pattern
        if (!ValidateCsrfToken())
            return StatusCode(StatusCodes.Status403Forbidden, new { Message = "CSRF validation failed." });

        var result = await _authService.RefreshTokenAsync(refreshToken);
        if (result == null)
        {
            // Token invalid, expired, or reuse detected — clear cookies and force re-login
            DeleteAuthCookies();
            return Unauthorized(new { Message = "Invalid or expired refresh token. Please log in again." });
        }

        // Set the new rotated refresh token cookie
        SetRefreshTokenCookie(result.Value.RefreshToken);

        // Issue a new CSRF token as well
        var csrfToken = _tokenService.GenerateCsrfToken();
        SetCsrfTokenCookie(csrfToken);

        return Ok(new AuthResponse 
        { 
            AccessToken = result.Value.AccessToken,
            CsrfToken = csrfToken
        });
    }

    /// <summary>
    /// Task 8: Logout resolves user from refresh cookie, not JWT claims.
    /// No [Authorize] — works even when access token is expired.
    /// Task 3: Validates CSRF double-submit token.
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        // Task 3: Validate CSRF double-submit pattern
        if (!ValidateCsrfToken())
            return StatusCode(StatusCodes.Status403Forbidden, new { Message = "CSRF validation failed." });

        if (!string.IsNullOrEmpty(refreshToken))
        {
            // Task 8: Revoke by token value — no JWT claims needed
            await _authService.RevokeRefreshTokenByTokenAsync(refreshToken);
        }

        // Task 8: Delete cookies with matching attributes to ensure browser actually removes them
        DeleteAuthCookies();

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

    // ─── Cookie Helpers ────────────────────────────────────────────────────────

    private void SetRefreshTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            // Task 4: Changed from SameSite=Strict to Lax.
            // Strict blocks the cookie on top-level navigations from external links
            // (e.g. clicking an email link into the app), which would force an unnecessary re-login.
            // Lax still blocks cross-site POST/XHR forgery (the common CSRF vector).
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays)
        };
        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }

    /// <summary>
    /// Task 3: Set a non-HttpOnly CSRF cookie so the frontend JavaScript can read it
    /// and echo it back in the X-CSRF-Token header (double-submit pattern).
    /// </summary>
    private void SetCsrfTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = false, // Must be readable by frontend JS
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpiryDays)
        };
        Response.Cookies.Append("X-CSRF-Token", token, cookieOptions);
    }

    /// <summary>
    /// Task 8: Delete cookies with attributes that exactly match how they were set.
    /// Mismatched Path/Domain/SameSite/Secure is the most common reason cookie deletion silently fails.
    /// </summary>
    private void DeleteAuthCookies()
    {
        var deletionOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };
        Response.Cookies.Delete("refreshToken", deletionOptions);

        var csrfDeletionOptions = new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };
        Response.Cookies.Delete("X-CSRF-Token", csrfDeletionOptions);
    }

    /// <summary>
    /// Task 3: Validate the double-submit CSRF pattern.
    /// The frontend reads the X-CSRF-Token cookie and sends its value in the X-CSRF-Token header.
    /// We compare the two. Both must be present and match.
    /// </summary>
    private bool ValidateCsrfToken()
    {
        var cookieToken = Request.Cookies["X-CSRF-Token"];
        var headerToken = Request.Headers["X-CSRF-Token"].FirstOrDefault();

        if (string.IsNullOrEmpty(cookieToken) || string.IsNullOrEmpty(headerToken))
            return false;

        return string.Equals(cookieToken, headerToken, StringComparison.Ordinal);
    }
}
