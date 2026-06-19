namespace EnterpriseMcpTemplate.Abstractions.Skills;

public sealed record ClaudeSkillDescriptor(
    string Name,
    string Description,
    string EndpointPath,
    bool Enabled);

public interface IClaudeSkillGateway
{
    Task<IReadOnlyCollection<ClaudeSkillDescriptor>> ListAsync(CancellationToken cancellationToken = default);
}
