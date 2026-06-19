namespace EnterpriseMcpTemplate.Abstractions.Mcp;

public sealed record ToolDefinition(
    string Name,
    string Description,
    IReadOnlyDictionary<string, ToolParameterDefinition> Parameters,
    string Category);

public sealed record ToolParameterDefinition(
    string Type,
    string Description,
    bool Required);
