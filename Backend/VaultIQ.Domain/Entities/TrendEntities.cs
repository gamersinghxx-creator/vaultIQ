using System;
using System.Collections.Generic;
using VaultIQ.Domain.Enums;

namespace VaultIQ.Domain.Entities;

public class TrendSignal
{
    public int Id { get; set; }
    public string Topic { get; set; } = string.Empty;
    public TrendSource Source { get; set; }
    public decimal GrowthPercent { get; set; }
    public decimal RawScore { get; set; }
    public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<UserTrendAlert> Alerts { get; set; } = new List<UserTrendAlert>();
}

public class UserTrendAlert
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public int TrendId { get; set; }
    public TrendSignal Trend { get; set; } = null!;
    public bool Dismissed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
