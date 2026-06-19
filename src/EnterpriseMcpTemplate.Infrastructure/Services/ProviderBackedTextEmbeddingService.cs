using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class ProviderBackedTextEmbeddingService : ITextEmbeddingService
{
    private readonly ProviderOptionsResolver _providerResolver;
    private readonly IServiceProvider _serviceProvider;
    private readonly IOptions<PersistenceOptions> _persistenceOptions;

    public ProviderBackedTextEmbeddingService(
        ProviderOptionsResolver providerResolver,
        IServiceProvider serviceProvider,
        IOptions<PersistenceOptions> persistenceOptions)
    {
        _providerResolver = providerResolver;
        _serviceProvider = serviceProvider;
        _persistenceOptions = persistenceOptions;
    }

    public async Task<EmbeddingVectorResult> GenerateAsync(
        string content,
        string? providerName = null,
        CancellationToken cancellationToken = default)
    {
        var provider = _providerResolver.ResolveEmbedding(providerName);
        if (!string.Equals(provider.ExecutionMode, "native", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"O provider '{provider.Name}' está em modo '{provider.ExecutionMode}' e não suporta embeddings diretos.");
        }

        var generator = _serviceProvider
            .GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>(provider.Name);
        var embedding = await generator.GenerateVectorAsync(
            content,
            new EmbeddingGenerationOptions
            {
                Dimensions = _persistenceOptions.Value.EmbeddingDimensions,
                ModelId = provider.Deployment ?? provider.Model
            },
            cancellationToken);

        return new EmbeddingVectorResult(
            provider.Name,
            provider.Model,
            embedding.ToArray());
    }
}
