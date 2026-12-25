using DocuPulse.Api.Common.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuPulse.Api.Common.Persistence.Configurations;

public sealed class DocumentChunkConfiguration(int embeddingDimensions) : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("DocumentChunks");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(c => c.ChunkIndex).HasColumnType("int");
        builder.Property(c => c.PageNumber).HasColumnType("int");
        builder.Property(c => c.Content).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(c => c.ContentHash).HasColumnType("char(64)").IsRequired();
        builder.Property(c => c.BoundingBoxesJson).HasColumnType("nvarchar(max)").IsRequired();

        // SQL Server 2025 native vector(N) column width is fixed at migration time (1536 OpenAI / 384 Ollama).
        builder.Property(c => c.Embedding).HasColumnType($"vector({embeddingDimensions})");

        builder.HasIndex(c => new { c.TenantId, c.DocumentId, c.ChunkIndex });
        builder.HasIndex(c => new { c.TenantId, c.ContentHash });

        builder.HasOne(c => c.Document)
            .WithMany(d => d.Chunks)
            .HasForeignKey(c => c.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
