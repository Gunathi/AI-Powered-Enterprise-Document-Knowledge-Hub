using DocuPulse.Api.Common.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuPulse.Api.Common.Persistence.Configurations;

public sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("ChatMessages", t =>
            t.HasCheckConstraint("CK_ChatMessages_Role", "[Role] IN ('User', 'Assistant')"));

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(m => m.Role).HasMaxLength(20).IsRequired();
        builder.Property(m => m.Content).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(m => m.CitationsJson).HasColumnType("nvarchar(max)");
        builder.Property(m => m.CreatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(m => new { m.TenantId, m.SessionId, m.CreatedAtUtc });

        builder.HasOne(m => m.Session)
            .WithMany(s => s.Messages)
            .HasForeignKey(m => m.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
