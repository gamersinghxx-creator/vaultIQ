using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VaultIQ.Application.DTOs.Idea;
using VaultIQ.Application.DTOs.Roadmap;
using VaultIQ.Application.DTOs.AI;
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;
using VaultIQ.Domain.Enums;
using VaultIQ.Infrastructure.Data;

namespace VaultIQ.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class IdeasController : ControllerBase
{
    private readonly VaultDbContext _context;
    private readonly IClaudeService _claudeService;
    private readonly IOpportunityScoreService _opportunityScoreService;
    private readonly ISimilarIdeaCacheService _cacheService;

    public IdeasController(
        VaultDbContext context,
        IClaudeService claudeService,
        IOpportunityScoreService opportunityScoreService,
        ISimilarIdeaCacheService cacheService)
    {
        _context = context;
        _claudeService = claudeService;
        _opportunityScoreService = opportunityScoreService;
        _cacheService = cacheService;
    }

    private async Task<User?> GetCurrentUserAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return null;
        
        return await _context.Users
            .Include(u => u.Profile)
            .Include(u => u.Skills)
            .Include(u => u.Interests)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    [HttpPost("generate")]
    [EnableRateLimiting("IdeasLimiter")]
    public async Task<IActionResult> GenerateIdeas([FromBody] GenerateIdeasRequest request)
    {
        var user = await GetCurrentUserAsync();
        if (user == null || user.Profile == null)
            return BadRequest(new { Message = "User profile not found. Please complete onboarding." });

        // Enforce Monthly Quota for Free Plan
        if (user.Plan == VaultIQ.Domain.Enums.Plan.Free)
        {
            var currentMonth = DateTime.UtcNow.Month;
            var currentYear = DateTime.UtcNow.Year;
            
            var generatedThisMonth = await _context.GeneratedIdeas
                .CountAsync(i => i.UserId == user.Id && 
                                 i.GeneratedAt.Month == currentMonth && 
                                 i.GeneratedAt.Year == currentYear);

            if (generatedThisMonth >= 5)
            {
                return StatusCode(402, new { Message = "Monthly limit reached on Free plan. Please upgrade to Pro for unlimited generation." });
            }
        }

        // Check Cache first
        var cachedIdeas = await _cacheService.GetSimilarIdeasAsync(user.Profile);
        if (cachedIdeas != null && cachedIdeas.Ideas.Any())
        {
            return Ok(new { Cached = true, Ideas = cachedIdeas.Ideas });
        }

        // Generate via AI
        var result = await _claudeService.GenerateIdeasAsync(user.Profile, user, 5);

        // Score and save
        var generatedEntities = new System.Collections.Generic.List<GeneratedIdea>();
        foreach (var ideaDto in result.Ideas)
        {
            // Calculate actual score with Google Trends
            var scoreCard = await _opportunityScoreService.CalculateScoreAsync(ideaDto.Scores, ideaDto.Category);

            var entity = new GeneratedIdea
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Title = ideaDto.Title,
                ShortDescription = ideaDto.ShortDescription,
                DetailedDescription = ideaDto.DetailedDescription,
                Category = ideaDto.Category,
                DifficultyLevel = scoreCard.Difficulty,
                StartupCostMin = ideaDto.StartupCostMin,
                StartupCostMax = ideaDto.StartupCostMax,
                RevenueModel = ideaDto.RevenueModel,
                TechStackJson = System.Text.Json.JsonSerializer.Serialize(ideaDto.TechStack),
                OpportunityScore = scoreCard.FinalScore,
                MarketDemandScore = scoreCard.MarketDemand,
                CompetitionScore = scoreCard.Competition,
                TrendScore = scoreCard.TrendMomentum,
                ProfitPotentialScore = scoreCard.RevenuePotential,
                GeneratedAt = DateTime.UtcNow,
                PromptVersionUsed = "v1.0"
            };
            
            generatedEntities.Add(entity);
            _context.GeneratedIdeas.Add(entity);
        }

        await _context.SaveChangesAsync();

        // Update Cache
        await _cacheService.SetSimilarIdeasAsync(user.Profile, result);

        return Ok(new { Cached = false, Ideas = result.Ideas });
    }

    [HttpGet]
    [OutputCache(PolicyName = "IdeasCache")]
    public async Task<IActionResult> GetIdeas([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var query = _context.GeneratedIdeas
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.GeneratedAt);

        var total = await query.CountAsync();
        var ideas = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { Total = total, Page = page, PageSize = pageSize, Data = ideas });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetIdea(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var idea = await _context.GeneratedIdeas
            .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

        if (idea == null) return NotFound();

        return Ok(idea);
    }

    [HttpPost("{id}/save")]
    public async Task<IActionResult> SaveIdea(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var idea = await _context.GeneratedIdeas.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
        if (idea == null) return NotFound();

        var exists = await _context.SavedIdeas.AnyAsync(s => s.UserId == userId && s.IdeaId == id);
        if (!exists)
        {
            _context.SavedIdeas.Add(new SavedIdea
            {
                UserId = userId,
                IdeaId = id,
                SavedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        return Ok(new { Message = "Idea saved to vault." });
    }

    [HttpDelete("{id}/save")]
    public async Task<IActionResult> UnsaveIdea(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var savedIdea = await _context.SavedIdeas.FirstOrDefaultAsync(s => s.UserId == userId && s.IdeaId == id);
        if (savedIdea != null)
        {
            _context.SavedIdeas.Remove(savedIdea);
            await _context.SaveChangesAsync();
        }

        return Ok(new { Message = "Idea removed from vault." });
    }

    [HttpPost("{id}/refine")]
    public async Task<IActionResult> RefineIdea(Guid id, [FromBody] RefineIdeaRequest request)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized();

        var idea = await _context.GeneratedIdeas.FirstOrDefaultAsync(i => i.Id == id && i.UserId == user.Id);
        if (idea == null) return NotFound();

        // Save current version to history
        _context.IdeaVersions.Add(new IdeaVersion
        {
            IdeaId = idea.Id,
            VersionNumber = await _context.IdeaVersions.CountAsync(v => v.IdeaId == idea.Id) + 1,
            SnapshotJson = System.Text.Json.JsonSerializer.Serialize(idea),
            CreatedAt = DateTime.UtcNow
        });

        // Refine using Claude
        var refinedContent = await _claudeService.RefineIdeaAsync(idea, request.Feedback, user);
        
        // Update idea logic here (omitted detailed parsing for brevity)
        idea.DetailedDescription += "\n\nRefined: " + refinedContent;
        
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Idea refined successfully.", Idea = idea });
    }

    private async Task<(User? User, GeneratedIdea? Idea, Roadmap? Roadmap)> ValidateOwnershipAsync(Guid ideaId)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return (null, null, null);

        var idea = await _context.GeneratedIdeas.FirstOrDefaultAsync(i => i.Id == ideaId && i.UserId == user.Id);
        if (idea == null) return (user, null, null);

        var roadmap = await _context.Roadmaps
            .Include(r => r.Phases)
            .FirstOrDefaultAsync(r => r.IdeaId == ideaId && r.UserId == user.Id);

        return (user, idea, roadmap);
    }

    [HttpGet("/api/roadmaps")]
    public async Task<IActionResult> GetUserRoadmaps()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized();

        var roadmaps = await _context.Roadmaps
            .Include(r => r.Idea)
            .Include(r => r.Phases)
            .Where(r => r.UserId == user.Id)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();

        var response = roadmaps.Select(r => {
            var phasesTotal = r.Phases.Count;
            var phasesDone = r.Phases.Count(p => p.IsCompleted || p.Status == RoadmapStatus.Done);
            var currentPhaseEntity = r.Phases
                .OrderBy(p => p.PhaseNumber)
                .FirstOrDefault(p => !p.IsCompleted && p.Status != RoadmapStatus.Done);
            var currentPhase = currentPhaseEntity?.Title ?? (phasesTotal > 0 ? "Completed" : "Not Started");
            var progress = phasesTotal > 0 ? (phasesDone * 100) / phasesTotal : 0;

            return new RoadmapListItemResponse
            {
                IdeaId = r.IdeaId,
                IdeaTitle = r.Idea.Title,
                Progress = progress,
                CurrentPhase = currentPhase,
                PhasesDone = phasesDone,
                PhasesTotal = phasesTotal,
                GeneratedAt = r.GeneratedAt
            };
        });

        return Ok(response);
    }

    [HttpGet("{id}/roadmap")]
    public async Task<IActionResult> GetRoadmap(Guid id)
    {
        var (user, idea, roadmap) = await ValidateOwnershipAsync(id);
        if (user == null) return Unauthorized();
        if (idea == null) return NotFound(new { Message = "Idea not found." });

        if (roadmap == null)
            return NotFound(new { Message = "No roadmap generated for this idea yet." });

        return Ok(new RoadmapResponse
        {
            RoadmapId = roadmap.Id,
            IdeaId = roadmap.IdeaId,
            IdeaTitle = idea.Title,
            IdeaDescription = idea.ShortDescription,
            TechStackJson = idea.TechStackJson,
            RevenueModel = idea.RevenueModel,
            GeneratedAt = roadmap.GeneratedAt,
            Phases = roadmap.Phases.OrderBy(p => p.PhaseNumber).Select(p => new RoadmapPhaseResponse
            {
                Id = p.Id,
                PhaseNumber = p.PhaseNumber,
                Title = p.Title,
                Description = p.Description,
                EstimatedWeeks = p.EstimatedWeeks,
                Status = p.Status.ToString(),
                IsCompleted = p.IsCompleted,
                Notes = p.Notes
            }).ToList()
        });
    }

    [HttpPost("{id}/roadmap/generate")]
    [EnableRateLimiting("RoadmapLimiter")]
    public async Task<IActionResult> GenerateRoadmap(Guid id)
    {
        var (user, idea, roadmap) = await ValidateOwnershipAsync(id);
        if (user == null) return Unauthorized();
        if (idea == null) return NotFound(new { Message = "Idea not found." });

        // Task 5: Check and Reset Quotas
        if (user.QuotaResetAt == null || user.QuotaResetAt < DateTime.UtcNow)
        {
            user.RoadmapGenerationsCount = 0;
            user.ChatMessagesCount = 0;
            user.QuotaResetAt = DateTime.UtcNow.AddDays(30);
        }

        // Task 5: Enforce Limits
        if (user.Plan == Plan.Free && user.RoadmapGenerationsCount >= 3)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new { Message = "Monthly roadmap generation limit (3) reached on Free plan. Please upgrade to Pro or Agency." });
        }
        else if (user.Plan == Plan.Pro && user.RoadmapGenerationsCount >= 50)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new { Message = "Monthly roadmap generation limit (50) reached on Pro plan. Please upgrade to Agency." });
        }

        // If roadmap already exists, clear existing phases and chat messages first
        if (roadmap != null)
        {
            _context.RoadmapPhases.RemoveRange(roadmap.Phases);
            var chats = await _context.RoadmapChatMessages.Where(c => c.RoadmapId == roadmap.Id).ToListAsync();
            _context.RoadmapChatMessages.RemoveRange(chats);
            _context.Roadmaps.Remove(roadmap);
            await _context.SaveChangesAsync();
        }

        RoadmapResult generatedResult;
        try
        {
            generatedResult = await _claudeService.GenerateRoadmapAsync(idea, user);
            user.RoadmapGenerationsCount++;
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { Message = "Failed to generate roadmap via AI: " + ex.Message });
        }

        var newRoadmap = new Roadmap
        {
            IdeaId = idea.Id,
            UserId = user.Id,
            GeneratedAt = DateTime.UtcNow
        };

        _context.Roadmaps.Add(newRoadmap);
        await _context.SaveChangesAsync(); // Generates Roadmap.Id

        var phases = generatedResult.Phases.Select(p => new RoadmapPhase
        {
            RoadmapId = newRoadmap.Id,
            PhaseNumber = p.PhaseNumber,
            Title = p.Title,
            Description = p.Description,
            EstimatedWeeks = p.EstimatedWeeks,
            Status = p.PhaseNumber == 1 ? RoadmapStatus.InProgress : RoadmapStatus.NotStarted,
            IsCompleted = false,
            Notes = string.Empty
        }).ToList();

        _context.RoadmapPhases.AddRange(phases);
        await _context.SaveChangesAsync();

        return Ok(new RoadmapResponse
        {
            RoadmapId = newRoadmap.Id,
            IdeaId = newRoadmap.IdeaId,
            IdeaTitle = idea.Title,
            IdeaDescription = idea.ShortDescription,
            TechStackJson = idea.TechStackJson,
            RevenueModel = idea.RevenueModel,
            GeneratedAt = newRoadmap.GeneratedAt,
            Phases = phases.OrderBy(p => p.PhaseNumber).Select(p => new RoadmapPhaseResponse
            {
                Id = p.Id,
                PhaseNumber = p.PhaseNumber,
                Title = p.Title,
                Description = p.Description,
                EstimatedWeeks = p.EstimatedWeeks,
                Status = p.Status.ToString(),
                IsCompleted = p.IsCompleted,
                Notes = p.Notes
            }).ToList()
        });
    }

    [HttpPatch("{id}/roadmap/phases/{phaseId}")]
    public async Task<IActionResult> UpdateRoadmapPhase(Guid id, int phaseId, [FromBody] UpdatePhaseRequest request)
    {
        var (user, idea, roadmap) = await ValidateOwnershipAsync(id);
        if (user == null) return Unauthorized();
        if (idea == null) return NotFound(new { Message = "Idea not found." });
        if (roadmap == null) return NotFound(new { Message = "Roadmap not found." });

        var phase = roadmap.Phases.FirstOrDefault(p => p.Id == phaseId);
        if (phase == null) return NotFound(new { Message = "Phase not found." });

        if (request.IsCompleted.HasValue)
        {
            phase.IsCompleted = request.IsCompleted.Value;
            phase.Status = phase.IsCompleted ? RoadmapStatus.Done : RoadmapStatus.InProgress;
            if (phase.IsCompleted)
            {
                phase.CompletedAt = DateTime.UtcNow;
            }
            else
            {
                phase.CompletedAt = null;
            }
        }

        if (request.Status != null && Enum.TryParse<RoadmapStatus>(request.Status, true, out var parsedStatus))
        {
            phase.Status = parsedStatus;
            phase.IsCompleted = parsedStatus == RoadmapStatus.Done;
            if (phase.IsCompleted) phase.CompletedAt = DateTime.UtcNow;
            else phase.CompletedAt = null;
        }

        if (request.Notes != null)
        {
            phase.Notes = request.Notes;
        }

        await _context.SaveChangesAsync();
        return Ok(new { Message = "Phase updated successfully." });
    }

    [HttpGet("{id}/roadmap/chat")]
    public async Task<IActionResult> GetRoadmapChatHistory(Guid id)
    {
        var (user, idea, roadmap) = await ValidateOwnershipAsync(id);
        if (user == null) return Unauthorized();
        if (idea == null) return NotFound(new { Message = "Idea not found." });
        if (roadmap == null) return NotFound(new { Message = "Roadmap not found." });

        var messages = await _context.RoadmapChatMessages
            .Where(m => m.RoadmapId == roadmap.Id)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new RoadmapChatMessageResponse
            {
                Role = m.Role,
                Content = m.Content,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost("{id}/roadmap/chat")]
    [EnableRateLimiting("ChatLimiter")]
    public async Task<IActionResult> SendRoadmapChatMessage(Guid id, [FromBody] SendChatRequest request)
    {
        var (user, idea, roadmap) = await ValidateOwnershipAsync(id);
        if (user == null) return Unauthorized();
        if (idea == null) return NotFound(new { Message = "Idea not found." });
        if (roadmap == null) return NotFound(new { Message = "Roadmap not found." });

        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { Message = "Message cannot be empty." });

        // Task 5: Check and Reset Quotas
        if (user.QuotaResetAt == null || user.QuotaResetAt < DateTime.UtcNow)
        {
            user.RoadmapGenerationsCount = 0;
            user.ChatMessagesCount = 0;
            user.QuotaResetAt = DateTime.UtcNow.AddDays(30);
        }

        // Task 5: Enforce Chat Limits
        if (user.Plan == Plan.Free && user.ChatMessagesCount >= 10)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new { Message = "Monthly roadmap chat message limit (10) reached on Free plan. Please upgrade to Pro or Agency." });
        }
        else if (user.Plan == Plan.Pro && user.ChatMessagesCount >= 500)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new { Message = "Monthly roadmap chat message limit (500) reached on Pro plan. Please upgrade to Agency." });
        }

        // Save User Message
        var userMsg = new RoadmapChatMessage
        {
            RoadmapId = roadmap.Id,
            Role = "user",
            Content = request.Message,
            CreatedAt = DateTime.UtcNow
        };
        _context.RoadmapChatMessages.Add(userMsg);
        user.ChatMessagesCount++;
        await _context.SaveChangesAsync();

        // Get AI response
        var response = await _claudeService.ChatWithClaudeAsync(idea, request.Message, user);

        // Save Assistant Message
        var assistantMsg = new RoadmapChatMessage
        {
            RoadmapId = roadmap.Id,
            Role = "assistant",
            Content = response,
            CreatedAt = DateTime.UtcNow
        };
        _context.RoadmapChatMessages.Add(assistantMsg);
        await _context.SaveChangesAsync();

        return Ok(new { Reply = response });
    }

    [HttpGet("{id}/versions")]
    public async Task<IActionResult> GetVersions(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        // Verify ownership
        var ownsIdea = await _context.GeneratedIdeas.AnyAsync(i => i.Id == id && i.UserId == userId);
        if (!ownsIdea) return NotFound();

        var versions = await _context.IdeaVersions
            .Where(v => v.IdeaId == id)
            .OrderByDescending(v => v.VersionNumber)
            .ToListAsync();

        return Ok(versions);
    }

    [HttpPost("compare")]
    public async Task<IActionResult> CompareIdeas([FromBody] CompareIdeasRequest request)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized();

        var ideas = await _context.GeneratedIdeas
            .Where(i => request.IdeaIds.Contains(i.Id) && i.UserId == user.Id)
            .ToListAsync();

        if (ideas.Count < 2)
            return BadRequest(new { Message = "At least two valid ideas belonging to you are required for comparison." });

        var comparisonResult = await _claudeService.CompareIdeasAsync(ideas, user);
        return Ok(new { Comparison = comparisonResult });
    }

    [HttpPost("{id}/chat")]
    public async Task<IActionResult> ChatWithClaude(Guid id, [FromBody] ChatRequest request)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized();

        var idea = await _context.GeneratedIdeas.FirstOrDefaultAsync(i => i.Id == id && i.UserId == user.Id);
        if (idea == null) return NotFound();

        var response = await _claudeService.ChatWithClaudeAsync(idea, request.Message, user);
        return Ok(new { Reply = response });
    }
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
}
