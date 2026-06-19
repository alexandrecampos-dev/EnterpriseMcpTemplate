namespace EnterpriseMcpTemplate.Abstractions.AI;

public sealed record RagDocumentRegistrationRequest(
    string TenantId,
    string CollectionName,
    string Title,
    string SourceUri,
    string Content,
    string ContentType,
    string? EmbeddingProviderName);

public sealed record RagDocumentRegistrationResult(
    Guid CollectionId,
    Guid DocumentId,
    int ChunkCount,
    string EmbeddingProviderName,
    string Status);

public sealed record RagSearchRequest(
    string TenantId,
    string CollectionName,
    string Query,
    int TopK,
    string? EmbeddingProviderName,
    double? MaxDistance);

public sealed record RagSearchHit(
    Guid ChunkId,
    Guid DocumentId,
    string Title,
    string SourceUri,
    string Content,
    string SourceReference,
    double Distance);

public sealed record RagSearchResult(
    string Query,
    string EmbeddingProviderName,
    IReadOnlyCollection<RagSearchHit> Hits);

public interface IRagKnowledgeService
{
    Task<RagDocumentRegistrationResult> RegisterTextDocumentAsync(
        RagDocumentRegistrationRequest request,
        CancellationToken cancellationToken = default);

    Task<RagSearchResult> SearchAsync(
        RagSearchRequest request,
        CancellationToken cancellationToken = default);

    Task<int> BackfillEmbeddingsAsync(
        int batchSize,
        CancellationToken cancellationToken = default);
}
