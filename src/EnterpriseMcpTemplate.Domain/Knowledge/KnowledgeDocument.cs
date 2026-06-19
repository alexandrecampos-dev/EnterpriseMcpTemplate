using EnterpriseMcpTemplate.Domain.Common;

namespace EnterpriseMcpTemplate.Domain.Knowledge;

public sealed class KnowledgeDocument : BaseEntity
{
    private readonly List<KnowledgeChunk> _chunks = [];

    private KnowledgeDocument()
    {
    }

    public KnowledgeDocument(
        Guid collectionId,
        string title,
        string sourceUri,
        string contentType,
        string checksum,
        string status)
    {
        InitializeIdentity();
        CollectionId = collectionId;
        Title = title;
        SourceUri = sourceUri;
        ContentType = contentType;
        Checksum = checksum;
        Status = status;
    }

    public Guid CollectionId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string SourceUri { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string Checksum { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public IReadOnlyCollection<KnowledgeChunk> Chunks => _chunks;

    public void AddChunk(KnowledgeChunk chunk)
    {
        _chunks.Add(chunk);
        Touch();
    }
}
