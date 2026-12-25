namespace DocuPulse.Api.Common.Auth;

/// <summary>
/// Provides the authenticated tenant and user context for the current request scope.
/// </summary>
public interface ICurrentTenantService
{
    Guid? TenantId { get; }
    Guid? UserId { get; }
    string? Role { get; }
    bool HasTenant { get; }
}
