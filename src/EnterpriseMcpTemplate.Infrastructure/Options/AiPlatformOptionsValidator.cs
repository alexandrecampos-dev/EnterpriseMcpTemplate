using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Options;

public sealed class AiPlatformOptionsValidator : IValidateOptions<AiPlatformOptions>
{
    private static readonly HashSet<string> NativeProviderKinds =
    [
        "openai-compatible",
        "azure-openai"
    ];

    public ValidateOptionsResult Validate(string? name, AiPlatformOptions options)
    {
        var failures = new List<string>();
        var allProviders = options.ChatProviders
            .Concat(options.EmbeddingProviders)
            .ToArray();

        if (string.IsNullOrWhiteSpace(options.DefaultChatProvider))
        {
            failures.Add("AiPlatform:DefaultChatProvider é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(options.DefaultEmbeddingProvider))
        {
            failures.Add("AiPlatform:DefaultEmbeddingProvider é obrigatório.");
        }

        if (options.ChatProviders.Count == 0)
        {
            failures.Add("AiPlatform:ChatProviders deve ter ao menos um provider.");
        }

        if (options.EmbeddingProviders.Count == 0)
        {
            failures.Add("AiPlatform:EmbeddingProviders deve ter ao menos um provider.");
        }

        var duplicatedNames = allProviders
            .GroupBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Where(group => !string.IsNullOrWhiteSpace(group.Key) && group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        if (duplicatedNames.Length > 0)
        {
            failures.Add($"AiPlatform contém nomes de provider duplicados: {string.Join(", ", duplicatedNames)}.");
        }

        ValidateProviders(options.ChatProviders, "ChatProviders", failures, expectedRole: "chat");
        ValidateProviders(options.EmbeddingProviders, "EmbeddingProviders", failures, expectedRole: "embedding");

        if (!options.ChatProviders.Any(item =>
                item.Enabled &&
                string.Equals(item.Name, options.DefaultChatProvider, StringComparison.OrdinalIgnoreCase)))
        {
            failures.Add("AiPlatform:DefaultChatProvider deve apontar para um provider de chat habilitado.");
        }

        if (!options.EmbeddingProviders.Any(item =>
                item.Enabled &&
                string.Equals(item.Name, options.DefaultEmbeddingProvider, StringComparison.OrdinalIgnoreCase)))
        {
            failures.Add("AiPlatform:DefaultEmbeddingProvider deve apontar para um provider de embedding habilitado.");
        }

        if (options.Guardrails.MaxPromptTokens <= 0)
        {
            failures.Add("AiPlatform:Guardrails:MaxPromptTokens deve ser maior que zero.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }

    private static void ValidateProviders(
        IEnumerable<LlmProviderOptions> providers,
        string path,
        List<string> failures,
        string expectedRole)
    {
        foreach (var provider in providers)
        {
            if (string.IsNullOrWhiteSpace(provider.Name))
            {
                failures.Add($"AiPlatform:{path}:Name é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(provider.Kind))
            {
                failures.Add($"AiPlatform:{path}:{provider.Name}:Kind é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(provider.Model))
            {
                failures.Add($"AiPlatform:{path}:{provider.Name}:Model é obrigatório.");
            }

            if (!string.Equals(provider.Role, expectedRole, StringComparison.OrdinalIgnoreCase))
            {
                failures.Add($"AiPlatform:{path}:{provider.Name}:Role deve ser '{expectedRole}'.");
            }

            if (provider.MaxInputTokens <= 0)
            {
                failures.Add($"AiPlatform:{path}:{provider.Name}:MaxInputTokens deve ser maior que zero.");
            }

            if (!provider.Enabled || !string.Equals(provider.ExecutionMode, "native", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!NativeProviderKinds.Contains(provider.Kind))
            {
                failures.Add(
                    $"AiPlatform:{path}:{provider.Name}:Kind '{provider.Kind}' não possui adapter nativo registrado.");
                continue;
            }

            if (string.Equals(provider.Kind, "openai-compatible", StringComparison.OrdinalIgnoreCase) &&
                !HasApiKey(provider))
            {
                failures.Add(
                    $"AiPlatform:{path}:{provider.Name}:providers openai-compatible exigem ApiKey ou ApiKeyEnvironmentVariable.");
            }

            if (string.Equals(provider.Kind, "azure-openai", StringComparison.OrdinalIgnoreCase))
            {
                if (!Uri.TryCreate(provider.Endpoint, UriKind.Absolute, out _))
                {
                    failures.Add($"AiPlatform:{path}:{provider.Name}:Endpoint Azure OpenAI deve ser uma URI absoluta.");
                }

                if (string.IsNullOrWhiteSpace(provider.Deployment))
                {
                    failures.Add($"AiPlatform:{path}:{provider.Name}:Deployment é obrigatório para Azure OpenAI.");
                }

                if (!HasApiKey(provider))
                {
                    failures.Add(
                        $"AiPlatform:{path}:{provider.Name}:Azure OpenAI exige ApiKey ou ApiKeyEnvironmentVariable.");
                }
            }
        }
    }

    private static bool HasApiKey(LlmProviderOptions provider)
        => !string.IsNullOrWhiteSpace(provider.ApiKey) ||
           !string.IsNullOrWhiteSpace(provider.ApiKeyEnvironmentVariable);
}
