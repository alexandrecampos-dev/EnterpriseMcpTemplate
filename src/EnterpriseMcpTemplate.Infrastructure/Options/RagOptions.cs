namespace EnterpriseMcpTemplate.Infrastructure.Options;

public sealed class RagOptions
{
    public const string SectionName = "Rag";

    public int ChunkSizeWords { get; set; } = 320;
    public int ChunkOverlapWords { get; set; } = 48;
    public int DefaultTopK { get; set; } = 5;
    public int BackfillBatchSize { get; set; } = 25;
}
