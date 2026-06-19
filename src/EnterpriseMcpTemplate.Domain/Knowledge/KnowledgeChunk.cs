using EnterpriseMcpTemplate.Domain.Common;

namespace EnterpriseMcpTemplate.Domain.Knowledge;

public sealed class KnowledgeChunk : BaseEntity
{
    private KnowledgeChunk()
    {
    }

    public KnowledgeChunk(
        Guid documentId,
        int chunkIndex,
        string content,
        int tokenCount,
        string sourceReference)
    {
        InitializeIdentity();
        DocumentId = documentId;
        ChunkIndex = chunkIndex;
        Content = content;
        TokenCount = tokenCount;
        SourceReference = sourceReference;
    }

    public Guid DocumentId { get; private set; }
    public int ChunkIndex { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public int TokenCount { get; private set; }
    public string SourceReference { get; private set; } = string.Empty;
}
