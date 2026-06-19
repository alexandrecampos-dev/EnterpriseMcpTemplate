namespace EnterpriseMcpTemplate.Abstractions.AI;

public interface IProviderRegistry
{
    Task<IReadOnlyCollection<LlmProviderDescriptor>> ListAsync(CancellationToken cancellationToken = default);
    Task<LlmProviderDescriptor?> ResolveAsync(string providerName, CancellationToken cancellationToken = default);
}
