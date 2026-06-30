using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;
using VaultIQ.Infrastructure.Data;

namespace VaultIQ.Infrastructure.Services;

public class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly OpenAISettings _settings;
    private readonly VaultDbContext _context;
    private readonly ILogger<OpenAIService> _logger;

    public OpenAIService(
        HttpClient httpClient,
        IOptions<OpenAISettings> settings,
        VaultDbContext context,
        ILogger<OpenAIService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _context = context;
        _logger = logger;
    }

    public async Task<IdeaGenerationResult> GenerateIdeasFallbackAsync(UserProfile profile, User user, int count = 5)
    {
        _logger.LogInformation("Using OpenAI/Groq Fallback for Idea Generation.");
        var prompt = $"Generate exactly {count} startup ideas for a user with skills in {string.Join(", ", user.Skills.Select(s => s.SkillName))} and budget {profile.BudgetMin}-{profile.BudgetMax}. Format strictly as a JSON object containing a single 'ideas' array. Each object in the array must have properties: title, category, shortDescription, detailedDescription, revenueModel, startupCostMin, startupCostMax, difficultyLevel (1-10), techStack (an object with Frontend, Backend, Database), and scores (an object with MarketDemand, Competition, StartupCost, Difficulty, TrendMomentum, RevenuePotential - all integers 1-10).";
        
        var jsonResponse = await MakeChatCompletionRequestAsync(prompt, true);
        
        System.Collections.Generic.List<GeneratedIdeaDto> ideas = new();
        try {
            using var doc = JsonDocument.Parse(jsonResponse);
            if (doc.RootElement.TryGetProperty("ideas", out var ideasElement))
            {
                ideas = JsonSerializer.Deserialize<System.Collections.Generic.List<GeneratedIdeaDto>>(ideasElement.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            else 
            {
                // Fallback if the model ignored the wrapper and returned an array directly
                ideas = JsonSerializer.Deserialize<System.Collections.Generic.List<GeneratedIdeaDto>>(jsonResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
        } catch {
             _logger.LogError($"Failed to parse JSON from Groq: {jsonResponse}");
        }
        return new IdeaGenerationResult { Ideas = ideas ?? new() };
    }

    public async Task<RoadmapResult> GenerateRoadmapFallbackAsync(GeneratedIdea idea, User user)
    {
        _logger.LogInformation("Using OpenAI/Groq Fallback for Roadmap.");
        var prompt = $"Create a 4-phase MVP development roadmap for this idea: {idea.Title} - {idea.ShortDescription}. Format strictly as a JSON object with a 'phases' array. Each phase must have phaseNumber, title, description, estimatedWeeks.";
        
        // Task 7: Retry-then-fail with validation
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var jsonResponse = await MakeChatCompletionRequestAsync(prompt, true);
                var result = JsonSerializer.Deserialize<RoadmapResult>(jsonResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (result != null && result.Phases.Count > 0)
                    return result;
                
                _logger.LogWarning("Roadmap generation attempt {Attempt} returned empty/null result. Retrying...", attempt + 1);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Roadmap generation attempt {Attempt} failed. Retrying...", attempt + 1);
            }
        }
        
        throw new InvalidOperationException("Failed to generate a valid roadmap after 2 attempts. The AI service returned malformed or empty data.");
    }

    public async Task<string> RefineIdeaFallbackAsync(GeneratedIdea idea, string userFeedback, User user)
    {
        var prompt = $"Refine this startup idea: '{idea.Title} - {idea.ShortDescription}' based on this user feedback: '{userFeedback}'. Output just the refined description.";
        return await MakeChatCompletionRequestAsync(prompt, false);
    }

    public async Task<string> CompareIdeasFallbackAsync(System.Collections.Generic.List<GeneratedIdea> ideas, User user)
    {
        var prompt = $"Compare these {ideas.Count} ideas based on difficulty, cost, and momentum. Output a concise text summary of which is best and why. Ideas: " + string.Join(" | ", ideas.Select(i => i.Title));
        return await MakeChatCompletionRequestAsync(prompt, false);
    }

    public async Task<string> ChatFallbackAsync(GeneratedIdea idea, string message, User user)
    {
        var prompt = $"Context Idea: {idea.Title}. User says: {message}. Act as a technical cofounder and answer concisely.";
        return await MakeChatCompletionRequestAsync(prompt, false);
    }

    private async Task<string> MakeChatCompletionRequestAsync(string prompt, bool jsonMode)
    {
        if (string.IsNullOrEmpty(_settings.ApiKey)) return jsonMode ? "[]" : "Missing API Key.";

        using var request = new HttpRequestMessage(HttpMethod.Post, _settings.BaseUrl);
        request.Headers.Add("Authorization", $"Bearer {_settings.ApiKey}");

        var payload = new
        {
            model = _settings.FallbackModel,
            messages = new[] { new { role = "user", content = prompt } },
            response_format = jsonMode ? new { type = "json_object" } : null
        };

        request.Content = JsonContent.Create(payload);
        var response = await _httpClient.SendAsync(request);
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError($"OpenAI/Groq API Error: {response.StatusCode}");
            return jsonMode ? "[]" : "Error connecting to AI service.";
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
        
        return content ?? (jsonMode ? "[]" : "");
    }

    private async Task LogUsageAsync(Guid userId, string endpoint, int tokens, decimal cost)
    {
        _context.ApiUsageLogs.Add(new ApiUsageLog
        {
            UserId = userId,
            Endpoint = endpoint,
            ModelUsed = _settings.FallbackModel,
            TokensUsed = tokens,
            CostUsd = cost
        });
        await _context.SaveChangesAsync();
    }
}
