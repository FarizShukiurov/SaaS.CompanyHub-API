namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for the login response containing the JWT token.
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// JWT bearer token for authenticated requests.
    /// </summary>
    public required string Token { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// User's role within the tenant.
    /// </summary>
    public required string Role { get; set; }

    /// <summary>
    /// User's tenant ID.
    /// </summary>
    public required Guid TenantId { get; set; }
}
