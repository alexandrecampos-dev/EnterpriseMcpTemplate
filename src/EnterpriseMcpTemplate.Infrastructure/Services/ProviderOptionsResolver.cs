using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class ProviderOptionsResolver
{
    private readonly IOptions<AiPlatformOptions> _options;

    public ProviderOptionsResolver(IOptions<AiPlatformOptions> options)
    {
        _options = options;
    }

    public LlmProviderOptions ResolveChat(string? providerName = null)
        => Resolve(
            _options.Value.ChatProviders,
            providerName ?? _options.Value.DefaultChatProvider,
            "chat");

    public LlmProviderOptions ResolveEmbedding(string? providerName = null)
        => Resolve(
            _options.Value.EmbeddingProviders,
            providerName ?? _options.Value.DefaultEmbeddingProvider,
            "embedding");

    private static LlmProviderOptions Resolve(
        IEnumerable<LlmProviderOptions> providers,
        string providerName,
        string role)
    {
        var provider = providers.FirstOrDefault(item =>
            item.Enabled &&
            string.Equals(item.Name, providerName, StringComparison.OrdinalIgnoreCase));

        if (provider is null)
        {
            throw new InvalidOperationException(
                $"Provider '{providerName}' não foi encontrado ou está desabilitado para o papel '{role}'.");
        }

        return provider;
    }
}
