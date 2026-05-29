using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VaultIQ.Domain.Entities;
using VaultIQ.Domain.Enums;
using VaultIQ.Infrastructure.Data;
using System.Collections.Generic;

namespace VaultIQ.API.Controllers;

public class SaveProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string PrimaryGoal { get; set; } = string.Empty;
    public int BudgetMax { get; set; }
    public int TimeCommitment { get; set; }
    public List<string> Interests { get; set; } = new();
    public List<SkillRequest> Skills { get; set; } = new();
}

public class SkillRequest 
{
    public string Name { get; set; } = string.Empty;
    public string Proficiency { get; set; } = string.Empty;
}

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly VaultDbContext _context;

    public ProfileController(VaultDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SaveProfile([FromBody] SaveProfileRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

        var user = await _context.Users
            .Include(u => u.Profile)
            .Include(u => u.Skills)
            .Include(u => u.Interests)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return NotFound();

        // Update basic info
        user.Name = request.FullName;

        // Parse enums safely
        Enum.TryParse<Goal>(request.PrimaryGoal.Replace(" ", ""), true, out var parsedGoal);

        // Update Profile
        if (user.Profile == null)
        {
            user.Profile = new UserProfile { UserId = userId };
            _context.UserProfiles.Add(user.Profile);
        }
        user.Profile.Goal = parsedGoal;
        user.Profile.BudgetMin = 0;
        user.Profile.BudgetMax = request.BudgetMax;
        user.Profile.TimePerWeek = request.TimeCommitment;
        user.Profile.UpdatedAt = DateTime.UtcNow;

        // Update Skills
        _context.UserSkills.RemoveRange(user.Skills);
        foreach (var skill in request.Skills)
        {
            Enum.TryParse<ProficiencyLevel>(skill.Proficiency, true, out var parsedProficiency);
            _context.UserSkills.Add(new UserSkill 
            { 
                UserId = userId, 
                SkillName = skill.Name, 
                ProficiencyLevel = parsedProficiency 
            });
        }

        // Update Interests
        _context.UserInterests.RemoveRange(user.Interests);
        foreach (var interest in request.Interests)
        {
            _context.UserInterests.Add(new UserInterest 
            { 
                UserId = userId, 
                InterestName = interest 
            });
        }

        await _context.SaveChangesAsync();

        return Ok(new { Message = "Profile saved successfully." });
    }
}
