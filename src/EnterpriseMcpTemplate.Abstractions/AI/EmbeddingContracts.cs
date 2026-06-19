namespace EnterpriseMcpTemplate.Abstractions.AI;

public sealed record EmbeddingVectorResult(
    string ProviderName,
    string Model,
    IReadOnlyList<float> Values);

public interface ITextEmbeddingService
{
    Task<EmbeddingVectorResult> GenerateAsync(
        string content,
        string? providerName = null,
        CancellationToken cancellationToken = default);
}
