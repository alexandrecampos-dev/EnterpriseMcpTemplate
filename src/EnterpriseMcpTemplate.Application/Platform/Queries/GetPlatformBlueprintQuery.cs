using MediatR;

namespace EnterpriseMcpTemplate.Application.Platform.Queries;

public sealed record GetPlatformBlueprintQuery : IRequest<PlatformBlueprintDto>;

public sealed record PlatformBlueprintDto(
    string SolutionName,
    string Transport,
    string Retrieval,
    string MultiLlm,
    string Guardrails,
    IReadOnlyCollection<string> Projects,
    IReadOnlyCollection<string> OperationalCapabilities);
