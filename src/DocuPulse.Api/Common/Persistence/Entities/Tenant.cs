namespace DocuPulse.Api.Common.Persistence.Entities;

public sealed class Tenant
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public bool IsDemoTenant { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<User> Users { get; set; } = [];
    public ICollection<Document> Documents { get; set; } = [];
    public ICollection<ChatSession> ChatSessions { get; set; } = [];
}
