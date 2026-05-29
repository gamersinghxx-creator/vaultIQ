using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VaultIQ.Application.DTOs.Idea;

public class RefineIdeaRequest
{
    [Required]
    public string Feedback { get; set; } = string.Empty;
}

public class CompareIdeasRequest
{
    [Required]
    [MinLength(2, ErrorMessage = "At least two ideas are required for comparison.")]
    public List<Guid> IdeaIds { get; set; } = new();
}

public class GenerateIdeasRequest
{
    // The profile will be pulled from the DB based on the logged-in user,
    // but the controller might allow overriding some constraints.
    // For now, it can be empty and relies on DB profile.
}
