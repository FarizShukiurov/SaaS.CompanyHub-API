namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for creating a new employee user within the current tenant.
/// </summary>
public class CreateEmployeeRequest
{
    /// <summary>
    /// Email address for the new employee.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// First name of the new employee.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Last name of the new employee.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Role for the new employee. Defaults to "Employee" if not provided.
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// Password for the new employee account.
    /// </summary>
    public required string Password { get; set; }
}
