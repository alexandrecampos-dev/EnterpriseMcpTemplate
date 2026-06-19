namespace EnterpriseMcpTemplate.Abstractions.Mcp;

public sealed record ToolInvocationContext(
    string TenantId,
    string UserId,
    string CorrelationId,
    IReadOnlyCollection<string> Roles,
    CancellationToken CancellationToken);
