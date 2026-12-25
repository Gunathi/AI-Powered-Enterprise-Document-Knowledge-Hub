using DocuPulse.Api.Common.Auth;
using DocuPulse.Api.Common.Persistence.Configurations;
using DocuPulse.Api.Common.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocuPulse.Api.Common.Persistence;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ICurrentTenantService currentTenant,
    IConfiguration configuration) : DbContext(options)
{
    // EF Core parameterizes DbContext properties inside HasQueryFilter per query execution.
    // Returning Guid.Empty when unauthenticated ensures fail-closed isolation (0 rows returned).
    private Guid ActiveTenantId => currentTenant.TenantId ?? Guid.Empty;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var embeddingDimensions = configuration.GetValue<int?>("AiProvider:EmbeddingDimensions") ?? 1536;

        modelBuilder.ApplyConfiguration(new TenantConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentChunkConfiguration(embeddingDimensions));
        modelBuilder.ApplyConfiguration(new ChatSessionConfiguration());
        modelBuilder.ApplyConfiguration(new ChatMessageConfiguration());

        modelBuilder.Entity<User>().HasQueryFilter(e => e.TenantId == ActiveTenantId);
        modelBuilder.Entity<Document>().HasQueryFilter(e => e.TenantId == ActiveTenantId);
        modelBuilder.Entity<DocumentChunk>().HasQueryFilter(e => e.TenantId == ActiveTenantId);
        modelBuilder.Entity<ChatSession>().HasQueryFilter(e => e.TenantId == ActiveTenantId);
        modelBuilder.Entity<ChatMessage>().HasQueryFilter(e => e.TenantId == ActiveTenantId);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateAndStampTenantEntities();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ValidateAndStampTenantEntities();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ValidateAndStampTenantEntities()
    {
        if (currentTenant.TenantId is not Guid activeTenantId || activeTenantId == Guid.Empty)
        {
            return;
        }

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.TenantId == Guid.Empty)
                    {
                        entry.Entity.TenantId = activeTenantId;
                    }
                    else if (entry.Entity.TenantId != activeTenantId)
                    {
                        throw new UnauthorizedAccessException(
                            $"Cross-tenant insert blocked for {entry.Metadata.ClrType.Name}.");
                    }
                    break;

                case EntityState.Modified:
                case EntityState.Deleted:
                    if (entry.Entity.TenantId != activeTenantId)
                    {
                        throw new UnauthorizedAccessException(
                            $"Cross-tenant mutation blocked for {entry.Metadata.ClrType.Name}.");
                    }
                    break;
            }
        }
    }
}
