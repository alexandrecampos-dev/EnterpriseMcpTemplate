using Azure.AI.OpenAI;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;
using System.ClientModel;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

internal static class AiProviderRuntimeRegistration
{
    public static IServiceCollection AddAiProviderRuntime(
        this IServiceCollection services,
        AiPlatformOptions aiPlatformOptions)
    {
        services.AddSingleton<AiProviderSecretResolver>();
        var nativeProviders = aiPlatformOptions.ChatProviders
            .Concat(aiPlatformOptions.EmbeddingProviders)
            .Where(item => item.Enabled && string.Equals(item.ExecutionMode, "native", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        foreach (var provider in nativeProviders.Where(item => string.Equals(item.Role, "chat", StringComparison.OrdinalIgnoreCase)))
        {
            services.AddKeyedChatClient(provider.Name, serviceProvider =>
                BuildChatClient(
                    provider,
                    serviceProvider.GetRequiredService<AiProviderSecretResolver>(),
                    serviceProvider.GetRequiredService<ILoggerFactory>()));
        }

        foreach (var provider in nativeProviders.Where(item => string.Equals(item.Role, "embedding", StringComparison.OrdinalIgnoreCase)))
        {
            services.AddKeyedEmbeddingGenerator<string, Embedding<float>>(provider.Name, serviceProvider =>
                BuildEmbeddingGenerator(
                    provider,
                    serviceProvider.GetRequiredService<AiProviderSecretResolver>(),
                    serviceProvider.GetRequiredService<ILoggerFactory>()));
        }

        return services;
    }

    private static IChatClient BuildChatClient(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver,
        ILoggerFactory loggerFactory)
    {
        IChatClient client = string.Equals(provider.Kind, "azure-openai", StringComparison.OrdinalIgnoreCase)
            ? BuildAzureChatClient(provider, secretResolver)
            : BuildOpenAiCompatibleChatClient(provider, secretResolver);

        return new ChatClientBuilder(client)
            .UseLogging(loggerFactory)
            .Build();
    }

    private static IEmbeddingGenerator<string, Embedding<float>> BuildEmbeddingGenerator(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver,
        ILoggerFactory loggerFactory)
    {
        IEmbeddingGenerator<string, Embedding<float>> generator =
            string.Equals(provider.Kind, "azure-openai", StringComparison.OrdinalIgnoreCase)
                ? BuildAzureEmbeddingGenerator(provider, secretResolver)
                : BuildOpenAiCompatibleEmbeddingGenerator(provider, secretResolver);

        return new EmbeddingGeneratorBuilder<string, Embedding<float>>(generator)
            .UseLogging(loggerFactory)
            .Build();
    }

    private static IChatClient BuildOpenAiCompatibleChatClient(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver)
    {
        var credential = new ApiKeyCredential(secretResolver.Resolve(provider));
        var options = CreateOpenAiClientOptions(provider);
        return new ChatClient(provider.Model, credential, options).AsIChatClient();
    }

    private static IEmbeddingGenerator<string, Embedding<float>> BuildOpenAiCompatibleEmbeddingGenerator(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver)
    {
        var credential = new ApiKeyCredential(secretResolver.Resolve(provider));
        var options = CreateOpenAiClientOptions(provider);
        return new EmbeddingClient(provider.Model, credential, options).AsIEmbeddingGenerator();
    }

    private static OpenAIClientOptions CreateOpenAiClientOptions(LlmProviderOptions provider)
    {
        var options = new OpenAIClientOptions();
        if (Uri.TryCreate(provider.Endpoint, UriKind.Absolute, out var endpoint))
        {
            options.Endpoint = endpoint;
        }

        return options;
    }

    private static IChatClient BuildAzureChatClient(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver)
    {
        var client = CreateAzureOpenAiClient(provider, secretResolver);
        return client.GetChatClient(provider.Deployment ?? provider.Model).AsIChatClient();
    }

    private static IEmbeddingGenerator<string, Embedding<float>> BuildAzureEmbeddingGenerator(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver)
    {
        var client = CreateAzureOpenAiClient(provider, secretResolver);
        return client.GetEmbeddingClient(provider.Deployment ?? provider.Model).AsIEmbeddingGenerator();
    }

    private static AzureOpenAIClient CreateAzureOpenAiClient(
        LlmProviderOptions provider,
        AiProviderSecretResolver secretResolver)
    {
        return new AzureOpenAIClient(
            new Uri(provider.Endpoint!, UriKind.Absolute),
            new ApiKeyCredential(secretResolver.Resolve(provider)));
    }
}
