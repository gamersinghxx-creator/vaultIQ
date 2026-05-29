using System;

namespace VaultIQ.Domain.Entities;

public class ApiUsageLog
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Endpoint { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public string ModelUsed { get; set; } = string.Empty;
    public decimal CostUsd { get; set; }
    public DateTime CalledAt { get; set; } = DateTime.UtcNow;
}
