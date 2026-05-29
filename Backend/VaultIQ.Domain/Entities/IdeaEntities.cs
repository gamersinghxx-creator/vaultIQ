using System;
using System.Collections.Generic;

namespace VaultIQ.Domain.Entities;

public class GeneratedIdea
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int DifficultyLevel { get; set; }
    public int StartupCostMin { get; set; }
    public int StartupCostMax { get; set; }
    public string RevenueModel { get; set; } = string.Empty;
    public string TechStackJson { get; set; } = "[]";
    public decimal OpportunityScore { get; set; }
    public decimal MarketDemandScore { get; set; }
    public decimal CompetitionScore { get; set; }
    public decimal TrendScore { get; set; }
    public decimal ProfitPotentialScore { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string PromptVersionUsed { get; set; } = string.Empty;

    public ICollection<IdeaVersion> Versions { get; set; } = new List<IdeaVersion>();
    public ICollection<SavedIdea> SavedByUsers { get; set; } = new List<SavedIdea>();
    public ICollection<Roadmap> Roadmaps { get; set; } = new List<Roadmap>();
}

public class IdeaVersion
{
    public int Id { get; set; }
    public Guid IdeaId { get; set; }
    public GeneratedIdea Idea { get; set; } = null!;
    public int VersionNumber { get; set; }
    public string ChangeSummary { get; set; } = string.Empty;
    public string SnapshotJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class SavedIdea
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid IdeaId { get; set; }
    public GeneratedIdea Idea { get; set; } = null!;
    public string? Notes { get; set; }
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;
}
