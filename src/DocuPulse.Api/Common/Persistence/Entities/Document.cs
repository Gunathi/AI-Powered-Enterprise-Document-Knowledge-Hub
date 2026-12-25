namespace DocuPulse.Api.Common.Persistence.Entities;

public static class DocumentStatus
{
    public const string Queued = "Queued";
    public const string Extracting = "Extracting";
    public const string Chunking = "Chunking";
    public const string Embedding = "Embedding";
    public const string Ready = "Ready";
    public const string Failed = "Failed";
}

public sealed class Document : ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public required string FileName { get; set; }
    public required string StorageKey { get; set; }
    public required string ContentHash { get; set; }
    public long FileSizeBytes { get; set; }
    public int PageCount { get; set; }
    public string Status { get; set; } = DocumentStatus.Queued;
    public byte ProgressPercent { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsProtectedDemo { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<DocumentChunk> Chunks { get; set; } = [];
}
