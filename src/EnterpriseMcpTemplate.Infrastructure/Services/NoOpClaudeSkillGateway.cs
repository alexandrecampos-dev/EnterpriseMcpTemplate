using EnterpriseMcpTemplate.Abstractions.Skills;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class NoOpClaudeSkillGateway : IClaudeSkillGateway
{
    private readonly IOptions<AiPlatformOptions> _options;

    public NoOpClaudeSkillGateway(IOptions<AiPlatformOptions> options)
    {
        _options = options;
    }

    public Task<IReadOnlyCollection<ClaudeSkillDescriptor>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = _options.Value.ClaudeConsole.Skills
            .Select(skill => new ClaudeSkillDescriptor(
                skill.Name,
                skill.Description,
                skill.EndpointPath,
                skill.Enabled))
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<ClaudeSkillDescriptor>>(result);
    }
}
