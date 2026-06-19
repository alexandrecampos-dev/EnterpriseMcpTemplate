namespace EnterpriseMcpTemplate.Abstractions.AI;

public sealed record ChatCompletionRequest(
    string Prompt,
    string? SystemPrompt,
    IReadOnlyCollection<string> ContextSnippets,
    IReadOnlyCollection<string> RequestedTools,
    string? ProviderName);

public sealed record ChatCompletionResult(
    bool Allowed,
    string ProviderName,
    string Model,
    string Content,
    int EstimatedTokens,
    IReadOnlyCollection<string> Violations);

public interface IChatCompletionService
{
    Task<ChatCompletionResult> CompleteAsync(
        ChatCompletionRequest request,
        CancellationToken cancellationToken = default);
}
