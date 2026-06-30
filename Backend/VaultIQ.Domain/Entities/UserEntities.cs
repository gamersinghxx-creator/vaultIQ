using System;
using System.Collections.Generic;
using VaultIQ.Domain.Enums;

namespace VaultIQ.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public Plan Plan { get; set; } = Plan.Free;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsEmailVerified { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    // Refresh token rotation: incremented on each rotation. Stale version = theft.
    public int RefreshTokenVersion { get; set; }

    // Progressive lockout (Task 5)
    public int FailedLoginCount { get; set; }
    public DateTime? LockoutUntil { get; set; }

    // Hash algorithm identifier for future upgrade path (Task 6 — not yet active)
    public string HashAlgorithm { get; set; } = "bcrypt";

    // Usage quota counters (Task 5)
    public int RoadmapGenerationsCount { get; set; }
    public int ChatMessagesCount { get; set; }
    public DateTime? QuotaResetAt { get; set; }

    public UserProfile? Profile { get; set; }
    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<UserInterest> Interests { get; set; } = new List<UserInterest>();
    public ICollection<GeneratedIdea> GeneratedIdeas { get; set; } = new List<GeneratedIdea>();
    public ICollection<SavedIdea> SavedIdeas { get; set; } = new List<SavedIdea>();
    public ICollection<Roadmap> Roadmaps { get; set; } = new List<Roadmap>();
    public ICollection<UserTrendAlert> TrendAlerts { get; set; } = new List<UserTrendAlert>();
    public ICollection<ApiUsageLog> ApiUsageLogs { get; set; } = new List<ApiUsageLog>();
}

public class UserProfile
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Goal Goal { get; set; }
    public int BudgetMin { get; set; }
    public int BudgetMax { get; set; }
    public int TimePerWeek { get; set; }
    public string Market { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class UserSkill
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string SkillName { get; set; } = string.Empty;
    public ProficiencyLevel ProficiencyLevel { get; set; }
}

public class UserInterest
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string InterestName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
