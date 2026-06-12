namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for tenant registration with admin user creation.
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// Name of the company/tenant being registered.
    /// </summary>
    public required string CompanyName { get; set; }

    /// <summary>
    /// Email address of the admin user being created.
    /// </summary>
    public required string AdminEmail { get; set; }

    /// <summary>
    /// First name of the admin user being created.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Last name of the admin user being created.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Password for the admin user (will be hashed before storage).
    /// </summary>
    public required string Password { get; set; }
}
