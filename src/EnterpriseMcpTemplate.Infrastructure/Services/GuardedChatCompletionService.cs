using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class GuardedChatCompletionService : IChatCompletionService
{
    private readonly ProviderOptionsResolver _providerResolver;
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuardrailPipeline _guardrailPipeline;
    private readonly ILogger<GuardedChatCompletionService> _logger;

    public GuardedChatCompletionService(
        ProviderOptionsResolver providerResolver,
        IServiceProvider serviceProvider,
        IGuardrailPipeline guardrailPipeline,
        ILogger<GuardedChatCompletionService> logger)
    {
        _providerResolver = providerResolver;
        _serviceProvider = serviceProvider;
        _guardrailPipeline = guardrailPipeline;
        _logger = logger;
    }

    public async Task<ChatCompletionResult> CompleteAsync(
        ChatCompletionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            throw new ArgumentException("O prompt de chat é obrigatório.", nameof(request));
        }

        var provider = _providerResolver.ResolveChat(request.ProviderName);
        var guardrailResult = await _guardrailPipeline.EvaluateAsync(
            new GuardrailRequest(request.Prompt, request.RequestedTools, request.ContextSnippets),
            cancellationToken);

        if (!guardrailResult.Allowed)
        {
            _logger.LogWarning(
                "Chat request blocked by guardrails for provider {ProviderName}. Violations: {@Violations}",
                provider.Name,
                guardrailResult.Violations);

            return new ChatCompletionResult(
                false,
                provider.Name,
                provider.Model,
                string.Empty,
                guardrailResult.EstimatedTokens,
                guardrailResult.Violations);
        }

        if (!string.Equals(provider.ExecutionMode, "native", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"O provider '{provider.Name}' está em modo '{provider.ExecutionMode}' e não suporta execução direta de chat.");
        }

        var client = _serviceProvider.GetRequiredKeyedService<IChatClient>(provider.Name);
        var messages = BuildMessages(request);
        var response = await client.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new ChatCompletionResult(
            true,
            provider.Name,
            provider.Model,
            response.Text ?? string.Empty,
            guardrailResult.EstimatedTokens,
            guardrailResult.Violations);
    }

    private static IReadOnlyCollection<ChatMessage> BuildMessages(ChatCompletionRequest request)
    {
        var messages = new List<ChatMessage>();

        var systemSegments = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            systemSegments.Add(request.SystemPrompt.Trim());
        }

        if (request.ContextSnippets.Count > 0)
        {
            systemSegments.Add(
                "Use o contexto recuperado apenas como suporte factual. Se houver conflito ou insuficiencia, declare a limitacao.");
            systemSegments.Add("Contexto recuperado:");
            systemSegments.AddRange(request.ContextSnippets.Select((item, index) => $"[{index + 1}] {item}"));
        }

        if (systemSegments.Count > 0)
        {
            messages.Add(new ChatMessage(ChatRole.System, string.Join(Environment.NewLine + Environment.NewLine, systemSegments)));
        }

        messages.Add(new ChatMessage(ChatRole.User, request.Prompt));
        return messages;
    }
}
