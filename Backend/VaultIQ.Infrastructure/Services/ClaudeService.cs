using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;
using VaultIQ.Infrastructure.Data;

namespace VaultIQ.Infrastructure.Services;

public class ClaudeService : IClaudeService
{
    private readonly HttpClient _httpClient;
    private readonly ClaudeSettings _settings;
    private readonly VaultDbContext _context;
    private readonly IOpenAIService _openAiFallback;
    private readonly ILogger<ClaudeService> _logger;

    private const string SYSTEM_PROMPT = 
@"You are VaultIQ's Innovation Engine. You specialize
in generating hyper-personalized, market-validated business
and startup ideas. You ALWAYS respond in valid JSON only.
No markdown. No preamble. No explanation outside JSON.";

    private const string USER_PROMPT_TEMPLATE = 
@"Generate exactly {count} innovative, buildable startup/product ideas
for this person. Each idea must directly leverage their listed skills
and interests. Ideas must be realistic within their stated budget.

PROFILE:
- Name: {name}
- Country/Market: {country}
- Goal: {goal}
- Interests: {interests_csv}
- Skills: {skills_with_levels}
- Budget: ₹{budgetMin} to ₹{budgetMax}
- Weekly time: {hoursPerWeek} hours
- Active trends in their space: {trendSignals}

OUTPUT FORMAT (strict JSON array, no other text):
[
  {
    ""title"": ""string (5-8 words, punchy)"",
    ""tagline"": ""string (one sentence value prop)"",
    ""category"": ""SaaS | Marketplace | D2C | Agency | Creator | Community | Tool"",
    ""shortDescription"": ""string (2-3 sentences)"",
    ""detailedDescription"": ""string (5-7 sentences with market context)"",
    ""targetAudience"": ""string"",
    ""whyNowSignal"": ""string (why this is timely in 2026)"",
    ""revenueModel"": ""string (specific pricing strategy)"",
    ""estimatedMonthlyRevenuePotential"": ""string (e.g. ₹50k–₹2L)"",
    ""startupCostMin"": 0,
    ""startupCostMax"": 0,
    ""techStack"": {
      ""frontend"": ""string"",
      ""backend"": ""string"",
      ""database"": ""string"",
      ""ai"": ""string"",
      ""hosting"": ""string"",
      ""otherTools"": [""string""]
    },
    ""scores"": {
      ""marketDemand"": 0,
      ""competition"": 0,
      ""startupCost"": 0,
      ""difficulty"": 0,
      ""trendMomentum"": 0,
      ""revenuePotential"": 0,
      ""overallOpportunityScore"": 0.0
    },
    ""competitorExamples"": [""string"", ""string""],
    ""uniqueDifferentiator"": ""string"",
    ""skillsUsed"": [""string""],
    ""quickWins"": [""string"", ""string"", ""string""],
    ""risks"": [""string"", ""string""]
  }
]

RULES:
1. overallOpportunityScore = (marketDemand*0.25 + (10-competition)*0.15 + trendMomentum*0.20 + revenuePotential*0.25 + (10-difficulty)*0.15)
2. startupCostMin and Max must be realistic for Indian market in INR
3. techStack must match the user's stated skills where possible
4. Every idea must have a clear path to first ₹10,000
5. No vague ideas. Every idea must be buildable in 90 days with listed skills";

    public ClaudeService(
        HttpClient httpClient,
        IOptions<ClaudeSettings> settings,
        VaultDbContext context,
        IOpenAIService openAiFallback,
        ILogger<ClaudeService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _context = context;
        _openAiFallback = openAiFallback;
        _logger = logger;

        _httpClient.DefaultRequestHeaders.Add("x-api-key", _settings.ApiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<IdeaGenerationResult> GenerateIdeasAsync(UserProfile profile, User user, int count = 5)
    {
        var skillsWithLevels = string.Join(", ", user.Skills.Select(s => $"{s.SkillName} ({s.ProficiencyLevel})"));
        var interestsCsv = string.Join(", ", user.Interests.Select(i => i.InterestName));
        
        var prompt = USER_PROMPT_TEMPLATE
            .Replace("{count}", count.ToString())
            .Replace("{name}", user.Name)
            .Replace("{country}", user.Country)
            .Replace("{goal}", profile.Goal.ToString())
            .Replace("{interests_csv}", interestsCsv)
            .Replace("{skills_with_levels}", skillsWithLevels)
            .Replace("{budgetMin}", profile.BudgetMin.ToString())
            .Replace("{budgetMax}", profile.BudgetMax.ToString())
            .Replace("{hoursPerWeek}", profile.TimePerWeek.ToString())
            .Replace("{trendSignals}", "AI, Automation, Remote Work"); // Mocked for now

        var payload = new
        {
            model = _settings.DefaultModel,
            max_tokens = _settings.MaxTokens,
            system = SYSTEM_PROMPT,
            messages = new[] { new { role = "user", content = prompt } }
        };

        try
        {
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.anthropic.com/v1/messages", content);
            
            response.EnsureSuccessStatusCode();
            
            var responseJson = await response.Content.ReadAsStringAsync();
            var result = ParseClaudeResponse(responseJson);

            await LogUsageAsync(user.Id, "GenerateIdeasAsync", _settings.DefaultModel, 2500, 0.02m);

            return result;
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is BrokenCircuitException)
        {
            _logger.LogWarning(ex, "Claude API failed or circuit broken. Falling back to OpenAI.");
            return await _openAiFallback.GenerateIdeasFallbackAsync(profile, user, count);
        }
    }

    private IdeaGenerationResult ParseClaudeResponse(string responseJson)
    {
        // Simple extraction logic: Claude wraps the response in a JSON object with a "content" array.
        using var doc = JsonDocument.Parse(responseJson);
        var textContent = doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString();

        // Ensure we extract just the JSON array from the text, ignoring markdown backticks if they appear
        var json = textContent ?? "[]";
        var startIndex = json.IndexOf('[');
        var endIndex = json.LastIndexOf(']');
        if (startIndex >= 0 && endIndex >= 0)
        {
            json = json.Substring(startIndex, endIndex - startIndex + 1);
        }

        var ideas = JsonSerializer.Deserialize<System.Collections.Generic.List<GeneratedIdeaDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return new IdeaGenerationResult { Ideas = ideas ?? new() };
    }

    private async Task LogUsageAsync(Guid userId, string endpoint, string model, int tokens, decimal cost)
    {
        _context.ApiUsageLogs.Add(new ApiUsageLog
        {
            UserId = userId,
            Endpoint = endpoint,
            ModelUsed = model,
            TokensUsed = tokens,
            CostUsd = cost
        });
        await _context.SaveChangesAsync();
    }



    public async Task<RoadmapResult> GenerateRoadmapAsync(GeneratedIdea idea, User user)
    {
        try 
        {
            // Throwing simulated exception since Claude isn't fully implemented here yet,
            // immediately routing to the Groq fallback which is implemented!
            throw new HttpRequestException("Routing to fallback.");
        }
        catch 
        {
            return await _openAiFallback.GenerateRoadmapFallbackAsync(idea, user);
        }
    }

    public async Task<string> RefineIdeaAsync(GeneratedIdea idea, string userFeedback, User user)
    {
        try { throw new HttpRequestException(); }
        catch { return await _openAiFallback.RefineIdeaFallbackAsync(idea, userFeedback, user); }
    }

    public async Task<string> CompareIdeasAsync(System.Collections.Generic.List<GeneratedIdea> ideas, User user)
    {
        try { throw new HttpRequestException(); }
        catch { return await _openAiFallback.CompareIdeasFallbackAsync(ideas, user); }
    }

    public async Task<string> ChatWithClaudeAsync(GeneratedIdea idea, string message, User user)
    {
        var systemPrompt = @"You are the VaultIQ AI Assistant. You are an expert technical co-founder helping the user build their startup idea. Respond concisely and technically.";
        var userPrompt = $"Context Idea: {idea.Title} - {idea.ShortDescription}\n\nUser Question: {message}";

        var payload = new
        {
            model = _settings.DefaultModel,
            max_tokens = 1000,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = userPrompt } }
        };

        try
        {
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.anthropic.com/v1/messages", content);
            
            response.EnsureSuccessStatusCode();
            
            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            var textContent = doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString();
            
            return textContent ?? "I couldn't generate a response.";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to chat with Claude, routing to fallback.");
            return await _openAiFallback.ChatFallbackAsync(idea, message, user);
        }
    }
}
