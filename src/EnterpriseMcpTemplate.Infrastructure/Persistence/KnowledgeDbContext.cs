using EnterpriseMcpTemplate.Domain.Knowledge;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pgvector.EntityFrameworkCore;

namespace EnterpriseMcpTemplate.Infrastructure.Persistence;

public sealed class KnowledgeDbContext : DbContext
{
    private readonly PersistenceOptions _persistenceOptions;

    public KnowledgeDbContext(
        DbContextOptions<KnowledgeDbContext> options,
        IOptions<PersistenceOptions> persistenceOptions)
        : base(options)
    {
        _persistenceOptions = persistenceOptions.Value;
    }

    public DbSet<KnowledgeCollection> Collections => Set<KnowledgeCollection>();
    public DbSet<KnowledgeDocument> Documents => Set<KnowledgeDocument>();
    public DbSet<KnowledgeChunk> Chunks => Set<KnowledgeChunk>();
    public DbSet<ChunkEmbeddingRecord> Embeddings => Set<ChunkEmbeddingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var isNpgsql = Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true;
        if (isNpgsql)
        {
            modelBuilder.HasPostgresExtension("vector");
        }

        modelBuilder.Entity<KnowledgeCollection>(entity =>
        {
            entity.ToTable("knowledge_collections", _persistenceOptions.Schema);
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.OwnerTenantId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.EmbeddingProfile).HasMaxLength(100).IsRequired();
            entity.HasIndex(item => new { item.OwnerTenantId, item.Name }).IsUnique();
        });

        modelBuilder.Entity<KnowledgeDocument>(entity =>
        {
            entity.ToTable("knowledge_documents", _persistenceOptions.Schema);
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Title).HasMaxLength(300).IsRequired();
            entity.Property(item => item.SourceUri).HasMaxLength(500).IsRequired();
            entity.Property(item => item.ContentType).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Checksum).HasMaxLength(128).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(40).IsRequired();
            entity.HasIndex(item => new { item.CollectionId, item.Checksum });
        });

        modelBuilder.Entity<KnowledgeChunk>(entity =>
        {
            entity.ToTable("knowledge_chunks", _persistenceOptions.Schema);
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Content).IsRequired();
            entity.Property(item => item.SourceReference).HasMaxLength(300).IsRequired();
            entity.HasIndex(item => new { item.DocumentId, item.ChunkIndex }).IsUnique();
        });

        modelBuilder.Entity<ChunkEmbeddingRecord>(entity =>
        {
            entity.ToTable("knowledge_chunk_embeddings", _persistenceOptions.Schema);
            entity.HasKey(item => item.ChunkId);
            entity.Property(item => item.ProviderName).HasMaxLength(120).IsRequired();
            entity.Property(item => item.ModelName).HasMaxLength(120).IsRequired();

            if (isNpgsql)
            {
                entity.Property(item => item.Embedding)
                    .HasColumnType($"vector({_persistenceOptions.EmbeddingDimensions})");
                entity.HasIndex(item => item.Embedding)
                    .HasMethod("hnsw")
                    .HasOperators("vector_cosine_ops");
            }
            else
            {
                entity.Ignore(item => item.Embedding);
            }
        });
    }
}
