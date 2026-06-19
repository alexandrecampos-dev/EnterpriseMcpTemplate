namespace EnterpriseMcpTemplate.Abstractions.Mcp;

public sealed record ToolExecutionResult(
    bool Success,
    object? Data,
    string? Error = null);
