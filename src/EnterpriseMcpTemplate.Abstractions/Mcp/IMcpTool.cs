namespace EnterpriseMcpTemplate.Abstractions.Mcp;

public interface IMcpTool
{
    ToolDefinition Definition { get; }

    Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context);
}
