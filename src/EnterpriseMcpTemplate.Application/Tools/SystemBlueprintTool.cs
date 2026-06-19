using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Application.Platform.Queries;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class SystemBlueprintTool : IMcpTool
{
    private readonly IMediator _mediator;

    public SystemBlueprintTool(IMediator mediator)
    {
        _mediator = mediator;
    }

    public ToolDefinition Definition => new(
        Name: "system.blueprint",
        Description: "Descreve a arquitetura base do template MCP corporativo.",
        Parameters: new Dictionary<string, ToolParameterDefinition>(),
        Category: "system");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var result = await _mediator.Send(new GetPlatformBlueprintQuery(), context.CancellationToken);
        return new ToolExecutionResult(true, result);
    }
}
