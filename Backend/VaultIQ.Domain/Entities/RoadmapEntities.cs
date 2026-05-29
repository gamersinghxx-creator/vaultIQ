using System;
using System.Collections.Generic;
using VaultIQ.Domain.Enums;

namespace VaultIQ.Domain.Entities;

public class Roadmap
{
    public int Id { get; set; }
    public Guid IdeaId { get; set; }
    public GeneratedIdea Idea { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RoadmapPhase> Phases { get; set; } = new List<RoadmapPhase>();
}

public class RoadmapPhase
{
    public int Id { get; set; }
    public int RoadmapId { get; set; }
    public Roadmap Roadmap { get; set; } = null!;
    public int PhaseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedWeeks { get; set; }
    public RoadmapStatus Status { get; set; } = RoadmapStatus.NotStarted;
    public DateTime? CompletedAt { get; set; }
}
