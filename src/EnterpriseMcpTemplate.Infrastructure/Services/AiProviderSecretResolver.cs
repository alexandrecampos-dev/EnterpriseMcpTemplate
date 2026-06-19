using EnterpriseMcpTemplate.Infrastructure.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class AiProviderSecretResolver
{
    public string Resolve(LlmProviderOptions provider)
    {
        if (!string.IsNullOrWhiteSpace(provider.ApiKey))
        {
            return provider.ApiKey;
        }

        if (!string.IsNullOrWhiteSpace(provider.ApiKeyEnvironmentVariable))
        {
            var value = Environment.GetEnvironmentVariable(provider.ApiKeyEnvironmentVariable);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            throw new InvalidOperationException(
                $"A variável de ambiente '{provider.ApiKeyEnvironmentVariable}' não foi encontrada para o provider '{provider.Name}'.");
        }

        throw new InvalidOperationException(
            $"Nenhum segredo foi configurado para o provider '{provider.Name}'.");
    }
}
