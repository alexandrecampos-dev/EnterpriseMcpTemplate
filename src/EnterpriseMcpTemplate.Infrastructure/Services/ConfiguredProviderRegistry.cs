using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class ConfiguredProviderRegistry : IProviderRegistry
{
    private readonly IOptions<AiPlatformOptions> _options;

    public ConfiguredProviderRegistry(IOptions<AiPlatformOptions> options)
    {
        _options = options;
    }

    public Task<IReadOnlyCollection<LlmProviderDescriptor>> ListAsync(CancellationToken cancellationToken = default)
    {
        var providers = _options.Value.ChatProviders
            .Concat(_options.Value.EmbeddingProviders)
            .Select(provider => new LlmProviderDescriptor(
                provider.Name,
                provider.Kind,
                provider.Model,
                provider.Role,
                provider.ExecutionMode,
                provider.MaxInputTokens,
                provider.Enabled,
                provider.SupportsTools,
                provider.SupportsStreaming))
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<LlmProviderDescriptor>>(providers);
    }

    public async Task<LlmProviderDescriptor?> ResolveAsync(string providerName, CancellationToken cancellationToken = default)
    {
        var providers = await ListAsync(cancellationToken);
        return providers.FirstOrDefault(item => string.Equals(item.Name, providerName, StringComparison.OrdinalIgnoreCase));
    }
}
