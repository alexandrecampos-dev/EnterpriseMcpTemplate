using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Skills;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Platform.Queries;

public sealed class GetPlatformBlueprintQueryHandler : IRequestHandler<GetPlatformBlueprintQuery, PlatformBlueprintDto>
{
    private readonly IProviderRegistry _providerRegistry;
    private readonly IClaudeSkillGateway _claudeSkillGateway;

    public GetPlatformBlueprintQueryHandler(
        IProviderRegistry providerRegistry,
        IClaudeSkillGateway claudeSkillGateway)
    {
        _providerRegistry = providerRegistry;
        _claudeSkillGateway = claudeSkillGateway;
    }

    public async Task<PlatformBlueprintDto> Handle(GetPlatformBlueprintQuery request, CancellationToken cancellationToken)
    {
        var providers = await _providerRegistry.ListAsync(cancellationToken);
        var skills = await _claudeSkillGateway.ListAsync(cancellationToken);

        return new PlatformBlueprintDto(
            SolutionName: "EnterpriseMcpTemplate",
            Transport: "Dedicated MCP host prepared for official SDK integration",
            Retrieval: "PostgreSQL + pgvector with dedicated embedding artifact storage",
            MultiLlm: $"{providers.Count} providers configured via registry and options",
            Guardrails: "Prompt, tool and context evaluation pipeline",
            Projects:
            [
                "EnterpriseMcpTemplate.Abstractions",
                "EnterpriseMcpTemplate.Domain",
                "EnterpriseMcpTemplate.Application",
                "EnterpriseMcpTemplate.Infrastructure",
                "EnterpriseMcpTemplate.Host.Mcp",
                "EnterpriseMcpTemplate.Host.Api",
                "EnterpriseMcpTemplate.Workers.Embedding"
            ],
            OperationalCapabilities:
            [
                "Rate limiting",
                "Audit trail contracts",
                "Background worker for embedding pipeline",
                "Provider registry",
                $"Claude Console skills catalog: {skills.Count}"
            ]);
    }
}
