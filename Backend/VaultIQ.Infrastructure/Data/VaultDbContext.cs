using Microsoft.EntityFrameworkCore;
using VaultIQ.Domain.Entities;

namespace VaultIQ.Infrastructure.Data;

public class VaultDbContext : DbContext
{
    public VaultDbContext(DbContextOptions<VaultDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<UserInterest> UserInterests => Set<UserInterest>();
    public DbSet<GeneratedIdea> GeneratedIdeas => Set<GeneratedIdea>();
    public DbSet<IdeaVersion> IdeaVersions => Set<IdeaVersion>();
    public DbSet<SavedIdea> SavedIdeas => Set<SavedIdea>();
    public DbSet<Roadmap> Roadmaps => Set<Roadmap>();
    public DbSet<RoadmapPhase> RoadmapPhases => Set<RoadmapPhase>();
    public DbSet<RoadmapChatMessage> RoadmapChatMessages => Set<RoadmapChatMessage>();
    public DbSet<TrendSignal> TrendSignals => Set<TrendSignal>();
    public DbSet<UserTrendAlert> UserTrendAlerts => Set<UserTrendAlert>();
    public DbSet<ApiUsageLog> ApiUsageLogs => Set<ApiUsageLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One-to-One User -> UserProfile
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // UNIQUE CONSTRAINT on SavedIdeas (UserId, IdeaId)
        modelBuilder.Entity<SavedIdea>()
            .HasIndex(si => new { si.UserId, si.IdeaId })
            .IsUnique();

        // Indexes for UserId FKs (conventionally EF does this, but good to be explicit for performance)
        modelBuilder.Entity<UserProfile>().HasIndex(x => x.UserId);
        modelBuilder.Entity<UserSkill>().HasIndex(x => x.UserId);
        modelBuilder.Entity<UserInterest>().HasIndex(x => x.UserId);
        modelBuilder.Entity<GeneratedIdea>().HasIndex(x => x.UserId);
        modelBuilder.Entity<SavedIdea>().HasIndex(x => x.UserId);
        modelBuilder.Entity<Roadmap>().HasIndex(x => x.UserId);
        modelBuilder.Entity<UserTrendAlert>().HasIndex(x => x.UserId);
        modelBuilder.Entity<ApiUsageLog>().HasIndex(x => x.UserId);

        // Required indexes from prompt
        modelBuilder.Entity<GeneratedIdea>().HasIndex(x => x.GeneratedAt);
        modelBuilder.Entity<GeneratedIdea>().HasIndex(x => x.OpportunityScore).IsDescending();

        modelBuilder.Entity<Roadmap>().HasIndex(x => x.GeneratedAt);

        // Roadmap chat message indexes
        modelBuilder.Entity<RoadmapChatMessage>().HasIndex(x => x.RoadmapId);
    }
}
