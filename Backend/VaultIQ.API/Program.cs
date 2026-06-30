using System;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.Interfaces;
using VaultIQ.Infrastructure.Data;
using VaultIQ.Infrastructure.Services;
using VaultIQ.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Performance Optimization: Output Caching
builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(builder => 
        builder.Expire(TimeSpan.FromSeconds(30)));
        
    options.AddPolicy("IdeasCache", builder => 
        builder.Expire(TimeSpan.FromSeconds(30))
               .SetVaryByHeader("Authorization")
               .SetVaryByQuery("page", "pageSize"));
});

// Performance Optimization: Response Compression (Brotli)
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
});

// Configure strongly-typed settings objects
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<ClaudeSettings>(builder.Configuration.GetSection(ClaudeSettings.SectionName));
builder.Services.Configure<OpenAISettings>(builder.Configuration.GetSection(OpenAISettings.SectionName));
builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection(RedisSettings.SectionName));
builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection(StripeSettings.SectionName));
builder.Services.Configure<SendGridSettings>(builder.Configuration.GetSection(SendGridSettings.SectionName));
builder.Services.Configure<SerpApiSettings>(builder.Configuration.GetSection(SerpApiSettings.SectionName));
builder.Services.Configure<RateLimitSettings>(builder.Configuration.GetSection(RateLimitSettings.SectionName));

// Configure EF Core DbContext (Using SQLite for persistent local prototype execution)
builder.Services.AddDbContext<VaultDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI for Services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailService, SendGridEmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOpportunityScoreService, OpportunityScoreService>();
builder.Services.AddScoped<ISimilarIdeaCacheService, SimilarIdeaCacheService>();
builder.Services.AddScoped<IPlanCacheService, PlanCacheService>();

// Configure Cache (Use In-Memory for local dev instead of Redis)
builder.Services.AddDistributedMemoryCache();

// AI Services Configuration
builder.Services.AddHttpClient<ISerpApiService, SerpApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
})
.AddPolicyHandler(VaultIQ.Infrastructure.ResiliencePolicies.GetRetryPolicy())
.AddPolicyHandler(VaultIQ.Infrastructure.ResiliencePolicies.GetCircuitBreakerPolicy());
builder.Services.AddHttpClient<IOpenAIService, OpenAIService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<IClaudeService, ClaudeService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(VaultIQ.Infrastructure.ResiliencePolicies.GetRetryPolicy())
.AddPolicyHandler(VaultIQ.Infrastructure.ResiliencePolicies.GetCircuitBreakerPolicy());

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings?.Issuer,
        ValidAudience = jwtSettings?.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Secret ?? string.Empty)),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var result = JsonSerializer.Serialize(new { Message = "You are not authorized to access this resource." });
            return context.Response.WriteAsync(result);
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            var result = JsonSerializer.Serialize(new { Message = "You do not have permission to access this resource." });
            return context.Response.WriteAsync(result);
        }
    };
});

// Configure Rate Limiting (Task 5: brute-force / credential-stuffing protection)
builder.Services.AddRateLimiter(options =>
{
    // Task 5: Tightened from 500 to 5 attempts per 15 minutes per IP
    options.AddFixedWindowLimiter("LoginLimiter", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(15);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });

    // Task 5: Rate limit registration to prevent mass account creation
    options.AddFixedWindowLimiter("RegisterLimiter", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(15);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });

    // Task 5: Rate limit roadmap generations to prevent AI billing abuse
    options.AddFixedWindowLimiter("RoadmapLimiter", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(10);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });

    // Task 5: Rate limit roadmap chat messaging
    options.AddFixedWindowLimiter("ChatLimiter", opt =>
    {
        opt.PermitLimit = 30;
        opt.Window = TimeSpan.FromMinutes(30);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });

    options.AddPolicy("IdeasLimiter", context =>
    {
        var planClaim = context.User.FindFirst("Plan")?.Value ?? "Free";
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? context.Connection.Id;

        if (planClaim == "Agency")
        {
            return System.Threading.RateLimiting.RateLimitPartition.GetNoLimiter(userId);
        }

        if (planClaim == "Pro")
        {
            return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(userId, _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 1,
                Window = TimeSpan.FromSeconds(2),
                QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
        }

        // Free Plan (10s cooldown)
        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(userId, _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
        {
            PermitLimit = 1,
            Window = TimeSpan.FromSeconds(10),
            QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        });
    });
    
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        
        if (context.Lease.TryGetMetadata(System.Threading.RateLimiting.MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        }

        await context.HttpContext.Response.WriteAsJsonAsync(new { Message = "Rate limit exceeded. Please wait before trying again." }, token);
    };
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var env = builder.Environment;
        if (env.IsDevelopment())
        {
            policy.SetIsOriginAllowed(origin => true)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // For HttpOnly Cookies
        }
        else
        {
            policy.WithOrigins("https://vaultiq.com") // Replace with actual production domain
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Auto-create SQLite database for local prototype
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<VaultDbContext>();
    dbContext.Database.EnsureCreated();
}
else
{
    app.UseHsts(); // HSTS Headers
}

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.UseResponseCompression(); // Performance Optimization

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter(); // Apply Rate Limiting before endpoints
app.UseOutputCache(); // Apply Output Caching

app.MapControllers();

app.Run();
