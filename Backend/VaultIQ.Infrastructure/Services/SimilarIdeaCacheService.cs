using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;

namespace VaultIQ.Infrastructure.Services;

public class SimilarIdeaCacheService : ISimilarIdeaCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<SimilarIdeaCacheService> _logger;

    public SimilarIdeaCacheService(IDistributedCache cache, ILogger<SimilarIdeaCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<IdeaGenerationResult?> GetSimilarIdeasAsync(UserProfile profile)
    {
        var cacheKey = GenerateCacheKey(profile);
        var cachedData = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedData))
        {
            _logger.LogInformation("SimilarIdeaCache hit for key: {CacheKey}", cacheKey);
            var result = JsonSerializer.Deserialize<IdeaGenerationResult>(cachedData);
            
            // Note: the frontend can identify this as cached by the result structure or headers.
            return result;
        }

        _logger.LogInformation("SimilarIdeaCache miss for key: {CacheKey}", cacheKey);
        return null;
    }

    public async Task SetSimilarIdeasAsync(UserProfile profile, IdeaGenerationResult result)
    {
        var cacheKey = GenerateCacheKey(profile);
        var serializedData = JsonSerializer.Serialize(result);

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(6)
        };

        await _cache.SetStringAsync(cacheKey, serializedData, options);
        _logger.LogInformation("SimilarIdeaCache updated for key: {CacheKey}", cacheKey);
    }

    private string GenerateCacheKey(UserProfile profile)
    {
        // Bucket budgets
        string budgetBucket;
        if (profile.BudgetMax < 10000) budgetBucket = "<10k";
        else if (profile.BudgetMax <= 50000) budgetBucket = "10k-50k";
        else if (profile.BudgetMax <= 200000) budgetBucket = "50k-2L";
        else budgetBucket = ">2L";

        var category = profile.Goal.ToString();
        var country = profile.User?.Country ?? "Unknown";
        
        var top3Interests = "";
        if (profile.User?.Interests != null) 
        {
            top3Interests = string.Join(",", profile.User.Interests.Take(3).Select(i => i.InterestName).OrderBy(i => i));
        }

        var rawString = $"{country}_{category}_{budgetBucket}_{top3Interests}";
        
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(rawString);
        var hash = Convert.ToHexString(sha256.ComputeHash(bytes)).ToLower();

        return $"vaultiq:ideas:similar:{hash}";
    }
}
