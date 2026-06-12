namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Represents a user within a tenant. Users are isolated by TenantId.
/// </summary>
public class User : IMustHaveTenant
{
    /// <summary>
    /// Primary key for the user.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the tenant this user belongs to.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// User's first name.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// User's last name.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Hashed password for authentication.
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>
    /// User's role within the tenant (e.g., "Owner", "Manager", "Employee").
    /// </summary>
    public required string Role { get; set; }

    // Navigation properties
    /// <summary>
    /// Reference to the tenant this user belongs to.
    /// </summary>
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Collection of task assignments for this user.
    /// </summary>
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
}
