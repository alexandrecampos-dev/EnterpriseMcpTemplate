namespace EnterpriseMcpTemplate.Abstractions.AI;

public interface IRagBlueprintService
{
    Task<object> DescribeAsync(CancellationToken cancellationToken = default);
}
