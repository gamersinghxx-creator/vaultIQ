using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.Interfaces;

namespace VaultIQ.Infrastructure.Services;

public class SerpApiService : ISerpApiService
{
    private readonly HttpClient _httpClient;
    private readonly SerpApiSettings _settings;
    private readonly ILogger<SerpApiService> _logger;

    public SerpApiService(HttpClient httpClient, IOptions<SerpApiSettings> settings, ILogger<SerpApiService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<decimal?> GetGoogleTrendsScoreAsync(string keyword)
    {
        if (string.IsNullOrEmpty(_settings.ApiKey))
        {
            _logger.LogWarning("SerpApi key is not configured.");
            return null;
        }

        try
        {
            // Note: This URL structure simulates a SerpApi call for Google Trends.
            // A real implementation would parse the specific trend interest over time.
            var url = $"https://serpapi.com/search.json?engine=google_trends&q={Uri.EscapeDataString(keyword)}&api_key={_settings.ApiKey}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            
            // Extract the interest over time averages or similar metrics.
            // For this mock, we will safely try to extract it or simulate a score based on success.
            // Simulating a successful trend extraction:
            var root = doc.RootElement;
            if (root.TryGetProperty("interest_over_time", out var interestElement))
            {
                // Process the timeline array. Here we'll return a normalized score 1-10.
                return 7.5m; // Placeholder for actual average calculation
            }

            return 5.0m; // Fallback neutral score if data format differs
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch Google Trends data from SerpApi for keyword: {Keyword}", keyword);
            return null;
        }
    }
}
