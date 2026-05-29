using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace VaultIQ.API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        await _next(context);

        sw.Stop();

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Anonymous";
        var endpoint = context.Request.Path;
        var method = context.Request.Method;
        var statusCode = context.Response.StatusCode;

        _logger.LogInformation(
            "Request finished: {Method} {Endpoint} - Status: {StatusCode} - UserId: {UserId} - Duration: {Duration}ms",
            method, endpoint, statusCode, userId, sw.ElapsedMilliseconds);
    }
}
