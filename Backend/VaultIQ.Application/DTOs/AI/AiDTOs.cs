using System.Collections.Generic;

namespace VaultIQ.Application.DTOs.AI;

public class GeneratedIdeaDto
{
    public string Title { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string TargetAudience { get; set; } = string.Empty;
    public string WhyNowSignal { get; set; } = string.Empty;
    public string RevenueModel { get; set; } = string.Empty;
    public string EstimatedMonthlyRevenuePotential { get; set; } = string.Empty;
    public int StartupCostMin { get; set; }
    public int StartupCostMax { get; set; }
    public TechStackDto TechStack { get; set; } = new();
    public ScoresDto Scores { get; set; } = new();
    public List<string> CompetitorExamples { get; set; } = new();
    public string UniqueDifferentiator { get; set; } = string.Empty;
    public List<string> SkillsUsed { get; set; } = new();
    public List<string> QuickWins { get; set; } = new();
    public List<string> Risks { get; set; } = new();
}

public class TechStackDto
{
    public string Frontend { get; set; } = string.Empty;
    public string Backend { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string Ai { get; set; } = string.Empty;
    public string Hosting { get; set; } = string.Empty;
    public List<string> OtherTools { get; set; } = new();
}

public class ScoresDto
{
    public int MarketDemand { get; set; }
    public int Competition { get; set; }
    public int StartupCost { get; set; }
    public int Difficulty { get; set; }
    public int TrendMomentum { get; set; }
    public int RevenuePotential { get; set; }
    public decimal OverallOpportunityScore { get; set; }
}

public class IdeaGenerationResult
{
    public List<GeneratedIdeaDto> Ideas { get; set; } = new();
}

public enum ConfidenceLevel
{
    Low,
    Medium,
    High
}

public class ScoreCardDto
{
    public int MarketDemand { get; set; }
    public int Competition { get; set; }
    public int StartupCost { get; set; }
    public int Difficulty { get; set; }
    public decimal TrendMomentum { get; set; }
    public int RevenuePotential { get; set; }
    public decimal FinalScore { get; set; }
    public ConfidenceLevel Confidence { get; set; }
}

public class RoadmapResult
{
    public List<RoadmapPhaseDto> Phases { get; set; } = new();
}

public class RoadmapPhaseDto
{
    public int PhaseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedWeeks { get; set; }
}
