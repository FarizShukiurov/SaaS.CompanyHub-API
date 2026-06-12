namespace SaaS.CompanyHub_API.Exceptions;

/// <summary>
/// Thrown when a requested resource cannot be found, typically because it
/// does not exist or belongs to a different tenant (blocked by the Global Query Filter).
/// The GlobalExceptionHandler maps this to a 404 Problem Details response.
/// </summary>
public sealed class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}
