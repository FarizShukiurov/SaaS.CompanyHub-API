namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Interface that marks entities as tenant-aware. All entities implementing this interface
/// will be automatically filtered by the current tenant in EF Core Global Query Filters.
/// </summary>
public interface IMustHaveTenant
{
    Guid TenantId { get; set; }
}
