namespace DocuPulse.Api.Common.Persistence;

/// <summary>
/// Marks an entity as strictly scoped to a single tenant for automatic EF Core query filtering and write validation.
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; set; }
}
