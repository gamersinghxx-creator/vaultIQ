using System;
using System.Collections.Generic;

namespace VaultIQ.Application.DTOs.Roadmap;

public class RoadmapResponse
{
    public int RoadmapId { get; set; }
    public Guid IdeaId { get; set; }
    public string IdeaTitle { get; set; } = string.Empty;
    public string IdeaDescription { get; set; } = string.Empty;
    public string TechStackJson { get; set; } = "{}";
    public string RevenueModel { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public List<RoadmapPhaseResponse> Phases { get; set; } = new();
}

public class RoadmapPhaseResponse
{
    public int Id { get; set; }
    public int PhaseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedWeeks { get; set; }
    public string Status { get; set; } = "NotStarted";
    public bool IsCompleted { get; set; }
    public string? Notes { get; set; }
}

public class UpdatePhaseRequest
{
    public bool? IsCompleted { get; set; }
    public string? Notes { get; set; }
    public string? Status { get; set; }
}

public class RoadmapChatMessageResponse
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SendChatRequest
{
    public string Message { get; set; } = string.Empty;
}

public class RoadmapListItemResponse
{
    public Guid IdeaId { get; set; }
    public string IdeaTitle { get; set; } = string.Empty;
    public int Progress { get; set; }
    public string CurrentPhase { get; set; } = string.Empty;
    public int PhasesDone { get; set; }
    public int PhasesTotal { get; set; }
    public DateTime GeneratedAt { get; set; }
}
