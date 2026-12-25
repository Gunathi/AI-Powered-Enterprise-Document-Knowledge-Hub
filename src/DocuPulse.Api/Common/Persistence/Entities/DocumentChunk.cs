using Microsoft.Data.SqlTypes;

namespace DocuPulse.Api.Common.Persistence.Entities;

public sealed class DocumentChunk : ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid DocumentId { get; set; }
    public int ChunkIndex { get; set; }
    public int PageNumber { get; set; }
    public required string Content { get; set; }
    public required string ContentHash { get; set; }
    public required string BoundingBoxesJson { get; set; }

    /// <summary>
    /// SQL Server 2025 native vector(N) embedding column. Nullable during pre-embedding stages.
    /// </summary>
    public SqlVector<float>? Embedding { get; set; }

    public Document Document { get; set; } = null!;
}
