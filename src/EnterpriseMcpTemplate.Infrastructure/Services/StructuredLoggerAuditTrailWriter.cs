using EnterpriseMcpTemplate.Abstractions.Audit;
using Microsoft.Extensions.Logging;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class StructuredLoggerAuditTrailWriter : IAuditTrailWriter
{
    private readonly ILogger<StructuredLoggerAuditTrailWriter> _logger;

    public StructuredLoggerAuditTrailWriter(ILogger<StructuredLoggerAuditTrailWriter> logger)
    {
        _logger = logger;
    }

    public Task WriteAsync(
        string eventType,
        string tenantId,
        string userId,
        string correlationId,
        object payload,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Audit event {EventType} for tenant {TenantId} user {UserId} correlation {CorrelationId}: {@Payload}",
            eventType,
            tenantId,
            userId,
            correlationId,
            payload);

        return Task.CompletedTask;
    }
}
