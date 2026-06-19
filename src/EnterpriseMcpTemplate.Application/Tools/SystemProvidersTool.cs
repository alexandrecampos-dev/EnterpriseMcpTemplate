using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Mcp;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class SystemProvidersTool : IMcpTool
{
    private readonly IProviderRegistry _providerRegistry;

    public SystemProvidersTool(IProviderRegistry providerRegistry)
    {
        _providerRegistry = providerRegistry;
    }

    public ToolDefinition Definition => new(
        Name: "system.providers",
        Description: "Lista os providers de chat e embedding registrados para a plataforma.",
        Parameters: new Dictionary<string, ToolParameterDefinition>(),
        Category: "system");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var result = await _providerRegistry.ListAsync(context.CancellationToken);
        return new ToolExecutionResult(true, result);
    }
}
