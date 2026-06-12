using Microsoft.EntityFrameworkCore;
using SaaS.CompanyHub.Entities;

namespace SaaS.CompanyHub.Infrastructure;

/// <summary>
/// Database context for the multi-tenant SaaS application.
/// Applies global query filters to automatically isolate data by TenantId.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    /// <summary>
    /// Initializes a new instance of the AppDbContext.
    /// </summary>
    /// <param name="options">DbContextOptions for configuring the context.</param>
    /// <param name="tenantProvider">Service to resolve the current tenant ID.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
    }

    /// <summary>
    /// DbSet for tenants.
    /// </summary>
    public DbSet<Tenant> Tenants { get; set; }

    /// <summary>
    /// DbSet for users.
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// DbSet for project tasks.
    /// </summary>
    public DbSet<ProjectTask> ProjectTasks { get; set; }

    /// <summary>
    /// DbSet for task comments.
    /// </summary>
    public DbSet<TaskComment> TaskComments { get; set; }

    /// <summary>
    /// DbSet for task assignments (many-to-many between ProjectTask and User).
    /// </summary>
    public DbSet<TaskAssignment> TaskAssignments { get; set; }

    /// <summary>
    /// Configures the model with Fluent API, including entity relationships and global query filters.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Tenant entity
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(t => t.SubscriptionPlan)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Free");

            entity.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(t => t.Users)
                .WithOne(u => u.Tenant)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.ProjectTasks)
                .WithOne(pt => pt.Tenant)
                .HasForeignKey(pt => pt.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => new { u.TenantId, u.Email })
                .IsUnique()
                .HasDatabaseName("IX_Users_TenantId_Email");

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(512);

            entity.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(u => u.Tenant)
                .WithMany(t => t.Users)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Global query filter for multi-tenancy
            entity.HasQueryFilter(u => u.TenantId == _tenantProvider.GetCurrentTenantId());
        });

        // Configure ProjectTask entity
        modelBuilder.Entity<ProjectTask>(entity =>
        {
            entity.HasKey(pt => pt.Id);

            entity.Property(pt => pt.Title)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(pt => pt.Description)
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(pt => pt.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("To Do");

            entity.Property(pt => pt.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(pt => pt.Tenant)
                .WithMany(t => t.ProjectTasks)
                .HasForeignKey(pt => pt.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Global query filter for multi-tenancy
            entity.HasQueryFilter(pt => pt.TenantId == _tenantProvider.GetCurrentTenantId());
        });

        // Configure TaskAssignment entity
        modelBuilder.Entity<TaskAssignment>(entity =>
        {
            entity.HasKey(ta => new { ta.TaskId, ta.UserId });

            entity.HasOne(ta => ta.Task)
                .WithMany(t => t.Assignments)
                .HasForeignKey(ta => ta.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ta => ta.User)
                .WithMany(u => u.TaskAssignments)
                .HasForeignKey(ta => ta.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ta => ta.Tenant)
                .WithMany(t => t.TaskAssignments)
                .HasForeignKey(ta => ta.TenantId)
                .OnDelete(DeleteBehavior.NoAction);

            // Global query filter for multi-tenancy
            entity.HasQueryFilter(ta => ta.TenantId == _tenantProvider.GetCurrentTenantId());
        });

        // Configure TaskComment entity
        modelBuilder.Entity<TaskComment>(entity =>
        {
            entity.HasKey(tc => tc.Id);

            entity.Property(tc => tc.Text)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(tc => tc.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(tc => tc.Task)
                .WithMany(pt => pt.Comments)
                .HasForeignKey(tc => tc.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(tc => tc.Author)
                .WithMany()
                .HasForeignKey(tc => tc.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(tc => tc.Tenant)
                .WithMany(t => t.TaskComments)
                .HasForeignKey(tc => tc.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Global query filter for multi-tenancy
            entity.HasQueryFilter(tc => tc.TenantId == _tenantProvider.GetCurrentTenantId());
        });
    }
}
