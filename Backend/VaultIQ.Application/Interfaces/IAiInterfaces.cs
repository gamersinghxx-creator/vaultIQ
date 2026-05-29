using System.Threading.Tasks;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Domain.Entities;

namespace VaultIQ.Application.Interfaces;

public interface IClaudeService
{
    Task<IdeaGenerationResult> GenerateIdeasAsync(UserProfile profile, User user, int count = 5);
    Task<RoadmapResult> GenerateRoadmapAsync(GeneratedIdea idea, User user);
    Task<string> RefineIdeaAsync(GeneratedIdea idea, string userFeedback, User user);
    Task<string> CompareIdeasAsync(System.Collections.Generic.List<GeneratedIdea> ideas, User user);
    Task<string> ChatWithClaudeAsync(GeneratedIdea idea, string message, User user);
}

public interface IOpportunityScoreService
{
    Task<ScoreCardDto> CalculateScoreAsync(ScoresDto aiScores, string keyword);
}

public interface ISerpApiService
{
    Task<decimal?> GetGoogleTrendsScoreAsync(string keyword);
}

public interface ISimilarIdeaCacheService
{
    Task<IdeaGenerationResult?> GetSimilarIdeasAsync(UserProfile profile);
    Task SetSimilarIdeasAsync(UserProfile profile, IdeaGenerationResult result);
}

public interface IOpenAIService
{
    Task<IdeaGenerationResult> GenerateIdeasFallbackAsync(UserProfile profile, User user, int count = 5);
    Task<RoadmapResult> GenerateRoadmapFallbackAsync(GeneratedIdea idea, User user);
    Task<string> RefineIdeaFallbackAsync(GeneratedIdea idea, string userFeedback, User user);
    Task<string> CompareIdeasFallbackAsync(System.Collections.Generic.List<GeneratedIdea> ideas, User user);
    Task<string> ChatFallbackAsync(GeneratedIdea idea, string message, User user);
}
