using DocuPulse.Api.Common.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuPulse.Api.Common.Persistence.Configurations;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(d => d.FileName).HasMaxLength(260).IsRequired();
        builder.Property(d => d.StorageKey).HasMaxLength(500).IsRequired();
        builder.Property(d => d.ContentHash).HasColumnType("char(64)").IsRequired();
        builder.Property(d => d.FileSizeBytes).HasColumnType("bigint");
        builder.Property(d => d.PageCount).HasColumnType("int");
        builder.Property(d => d.Status).HasMaxLength(20).IsRequired();
        builder.Property(d => d.ProgressPercent).HasColumnType("tinyint");
        builder.Property(d => d.ErrorMessage).HasMaxLength(1000);
        builder.Property(d => d.IsProtectedDemo).HasDefaultValue(false);
        builder.Property(d => d.CreatedAtUtc).HasColumnType("datetime2");
        builder.Property(d => d.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(d => new { d.TenantId, d.ContentHash }).IsUnique();
        builder.HasIndex(d => new { d.TenantId, d.Status, d.CreatedAtUtc });

        builder.HasOne(d => d.Tenant)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
