namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Represents a tenant (organization) in the multi-tenant SaaS system.
/// Each tenant has isolated data through the TenantId column.
/// </summary>
public class Tenant
{
    /// <summary>
    /// Primary key for the tenant.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Name of the tenant organization.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Current subscription plan for the tenant.
    /// </summary>
    public string SubscriptionPlan { get; set; } = "Free";

    /// <summary>
    /// Timestamp when the tenant was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    /// <summary>
    /// Collection of users belonging to this tenant.
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();

    /// <summary>
    /// Collection of project tasks belonging to this tenant.
    /// </summary>
    public ICollection<ProjectTask> ProjectTasks { get; set; } = new List<ProjectTask>();

    /// <summary>
    /// Collection of task comments belonging to this tenant.
    /// </summary>
    public ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();

    /// <summary>
    /// Collection of task assignments belonging to this tenant.
    /// </summary>
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
}
