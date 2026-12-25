namespace DocuPulse.Api.Common.Persistence.Entities;

public static class ChatRole
{
    public const string User = "User";
    public const string Assistant = "Assistant";
}

public sealed class ChatMessage : ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid SessionId { get; set; }
    public required string Role { get; set; }
    public required string Content { get; set; }
    public string? CitationsJson { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ChatSession Session { get; set; } = null!;
}
