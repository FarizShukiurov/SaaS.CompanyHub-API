namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Explicit join entity for the many-to-many relationship between ProjectTask and User.
/// </summary>
public class TaskAssignment : IMustHaveTenant
{
    /// <summary>
    /// Foreign key to the project task.
    /// </summary>
    public Guid TaskId { get; set; }

    /// <summary>
    /// Foreign key to the assigned user.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Foreign key to the tenant this assignment belongs to.
    /// </summary>
    public Guid TenantId { get; set; }

    // Navigation properties
    /// <summary>
    /// Reference to the project task.
    /// </summary>
    public ProjectTask Task { get; set; } = null!;

    /// <summary>
    /// Reference to the assigned user.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Reference to the tenant this assignment belongs to.
    /// </summary>
    public Tenant Tenant { get; set; } = null!;
}
