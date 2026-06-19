using EnterpriseMcpTemplate.Infrastructure.Options;

namespace EnterpriseMcpTemplate.Tests;

public class AiPlatformOptionsValidatorTests
{
    [Fact]
    public void Should_Fail_When_Providers_Are_Missing()
    {
        var validator = new AiPlatformOptionsValidator();
        var options = new AiPlatformOptions
        {
            ChatProviders = [],
            EmbeddingProviders = []
        };

        var result = validator.Validate(string.Empty, options);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void Should_Succeed_When_Native_Providers_Are_Configured()
    {
        var validator = new AiPlatformOptionsValidator();
        var options = new AiPlatformOptions
        {
            DefaultChatProvider = "azure-chat",
            DefaultEmbeddingProvider = "azure-embedding",
            ChatProviders =
            [
                new LlmProviderOptions
                {
                    Name = "azure-chat",
                    Kind = "azure-openai",
                    Model = "gpt-4o-mini",
                    Role = "chat",
                    ExecutionMode = "native",
                    Endpoint = "https://example.openai.azure.com/",
                    Deployment = "gpt-4o-mini",
                    ApiKeyEnvironmentVariable = "AZURE_OPENAI_API_KEY"
                }
            ],
            EmbeddingProviders =
            [
                new LlmProviderOptions
                {
                    Name = "azure-embedding",
                    Kind = "azure-openai",
                    Model = "text-embedding-3-small",
                    Role = "embedding",
                    ExecutionMode = "native",
                    SupportsTools = false,
                    SupportsStreaming = false,
                    Endpoint = "https://example.openai.azure.com/",
                    Deployment = "text-embedding-3-small",
                    ApiKeyEnvironmentVariable = "AZURE_OPENAI_API_KEY"
                }
            ]
        };

        var result = validator.Validate(string.Empty, options);

        Assert.True(result.Succeeded);
    }
}
