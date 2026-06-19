using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class RuleBasedGuardrailPipeline : IGuardrailPipeline
{
    private readonly IOptions<AiPlatformOptions> _options;

    public RuleBasedGuardrailPipeline(IOptions<AiPlatformOptions> options)
    {
        _options = options;
    }

    public Task<GuardrailEvaluationResult> EvaluateAsync(
        GuardrailRequest request,
        CancellationToken cancellationToken = default)
    {
        var violations = new List<string>();
        var options = _options.Value.Guardrails;
        var estimatedTokens = EstimateTokens(request.Prompt) +
                              request.ContextSnippets.Sum(EstimateTokens);

        if (estimatedTokens > options.MaxPromptTokens + options.MaxRetrievedContextTokens)
        {
            violations.Add("O conjunto prompt + contexto excede o orçamento configurado de tokens.");
        }

        foreach (var blocked in options.BlockedPromptExpressions)
        {
            if (request.Prompt.Contains(blocked, StringComparison.OrdinalIgnoreCase))
            {
                violations.Add($"Prompt contém expressão bloqueada: '{blocked}'.");
            }
        }

        foreach (var tool in request.RequestedTools)
        {
            if (!options.AllowedToolPrefixes.Any(prefix =>
                    tool.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            {
                violations.Add($"Tool fora da allowlist: '{tool}'.");
            }
        }

        return Task.FromResult(new GuardrailEvaluationResult(
            Allowed: violations.Count == 0,
            EstimatedTokens: estimatedTokens,
            Violations: violations));
    }

    private static int EstimateTokens(string value) =>
        string.IsNullOrWhiteSpace(value) ? 0 : (int)Math.Ceiling(value.Length / 4d);
}
