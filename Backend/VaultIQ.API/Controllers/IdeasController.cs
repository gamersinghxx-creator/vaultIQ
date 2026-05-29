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
using VaultIQ.Application.Interfaces;
using VaultIQ.Domain.Entities;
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

    [HttpGet("{id}/roadmap")]
    public async Task<IActionResult> GetRoadmap(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized();

        var idea = await _context.GeneratedIdeas.FirstOrDefaultAsync(i => i.Id == id && i.UserId == user.Id);
        if (idea == null) return NotFound();

        var roadmap = await _claudeService.GenerateRoadmapAsync(idea, user);
        return Ok(roadmap);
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
