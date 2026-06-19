namespace EnterpriseMcpTemplate.Abstractions.AI;

public sealed record GuardrailRequest(
    string Prompt,
    IReadOnlyCollection<string> RequestedTools,
    IReadOnlyCollection<string> ContextSnippets);

public sealed record GuardrailEvaluationResult(
    bool Allowed,
    int EstimatedTokens,
    IReadOnlyCollection<string> Violations);

public interface IGuardrailPipeline
{
    Task<GuardrailEvaluationResult> EvaluateAsync(
        GuardrailRequest request,
        CancellationToken cancellationToken = default);
}
