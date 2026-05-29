using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace VaultIQ.Infrastructure.Services;

public interface IPlanCacheService
{
    Task<string?> GetUserPlanAsync(string userId);
    Task SetUserPlanAsync(string userId, string plan);
}

public class PlanCacheService : IPlanCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<PlanCacheService> _logger;

    public PlanCacheService(IDistributedCache cache, ILogger<PlanCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<string?> GetUserPlanAsync(string userId)
    {
        var key = $"vaultiq:plan:{userId}";
        var plan = await _cache.GetStringAsync(key);
        
        if (!string.IsNullOrEmpty(plan))
        {
            _logger.LogInformation("Plan cache hit for {UserId}: {Plan}", userId, plan);
        }
        else
        {
            _logger.LogInformation("Plan cache miss for {UserId}", userId);
        }
        
        return plan;
    }

    public async Task SetUserPlanAsync(string userId, string plan)
    {
        var key = $"vaultiq:plan:{userId}";
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };
        
        await _cache.SetStringAsync(key, plan, options);
        _logger.LogInformation("Plan cache updated for {UserId}: {Plan}", userId, plan);
    }
}
