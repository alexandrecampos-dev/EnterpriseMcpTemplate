using Pgvector;

namespace EnterpriseMcpTemplate.Infrastructure.Persistence;

public sealed class ChunkEmbeddingRecord
{
    public Guid ChunkId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public Vector? Embedding { get; set; }
}
