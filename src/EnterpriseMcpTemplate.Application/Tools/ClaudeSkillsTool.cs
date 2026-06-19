using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Abstractions.Skills;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class ClaudeSkillsTool : IMcpTool
{
    private readonly IClaudeSkillGateway _claudeSkillGateway;

    public ClaudeSkillsTool(IClaudeSkillGateway claudeSkillGateway)
    {
        _claudeSkillGateway = claudeSkillGateway;
    }

    public ToolDefinition Definition => new(
        Name: "skills.claude.list",
        Description: "Lista as skills mapeadas para integração futura com Claude Console.",
        Parameters: new Dictionary<string, ToolParameterDefinition>(),
        Category: "skills");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var result = await _claudeSkillGateway.ListAsync(context.CancellationToken);
        return new ToolExecutionResult(true, result);
    }
}
