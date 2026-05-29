using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Application.Interfaces;

namespace VaultIQ.Infrastructure.Services;

public class OpportunityScoreService : IOpportunityScoreService
{
    private readonly ISerpApiService _serpApiService;
    private readonly ILogger<OpportunityScoreService> _logger;

    public OpportunityScoreService(ISerpApiService serpApiService, ILogger<OpportunityScoreService> logger)
    {
        _serpApiService = serpApiService;
        _logger = logger;
    }

    public async Task<ScoreCardDto> CalculateScoreAsync(ScoresDto aiScores, string keyword)
    {
        var scoreCard = new ScoreCardDto
        {
            MarketDemand = aiScores.MarketDemand,
            Competition = aiScores.Competition,
            StartupCost = aiScores.StartupCost,
            Difficulty = aiScores.Difficulty,
            RevenuePotential = aiScores.RevenuePotential
        };

        var trendScore = await _serpApiService.GetGoogleTrendsScoreAsync(keyword);

        if (trendScore.HasValue)
        {
            // 30% real data, 70% AI estimate
            scoreCard.TrendMomentum = (trendScore.Value * 0.3m) + (aiScores.TrendMomentum * 0.7m);
            scoreCard.Confidence = ConfidenceLevel.High;
            _logger.LogInformation("Trend momentum calculated with REAL data for {Keyword}. Score: {Score}", keyword, scoreCard.TrendMomentum);
        }
        else
        {
            scoreCard.TrendMomentum = aiScores.TrendMomentum;
            scoreCard.Confidence = ConfidenceLevel.Medium;
            _logger.LogWarning("Trend momentum relying ONLY on AI estimate for {Keyword}.", keyword);
        }

        // Apply weights:
        // finalScore = (marketDemand * 0.25) + ((10 - competition) * 0.15) + (trendMomentum * 0.20) + (revenuePotential * 0.25) + ((10 - difficulty) * 0.15)
        
        decimal marketDemandWeighted = aiScores.MarketDemand * 0.25m;
        decimal competitionWeighted = (10 - aiScores.Competition) * 0.15m;
        decimal trendWeighted = scoreCard.TrendMomentum * 0.20m;
        decimal revenueWeighted = aiScores.RevenuePotential * 0.25m;
        decimal difficultyWeighted = (10 - aiScores.Difficulty) * 0.15m;

        scoreCard.FinalScore = marketDemandWeighted + competitionWeighted + trendWeighted + revenueWeighted + difficultyWeighted;

        return scoreCard;
    }
}
