namespace EnterpriseMcpTemplate.Abstractions.Audit;

public interface IAuditTrailWriter
{
    Task WriteAsync(
        string eventType,
        string tenantId,
        string userId,
        string correlationId,
        object payload,
        CancellationToken cancellationToken = default);
}
