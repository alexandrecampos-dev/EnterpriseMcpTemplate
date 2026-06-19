namespace EnterpriseMcpTemplate.Abstractions.AI;

public sealed record LlmProviderDescriptor(
    string Name,
    string Kind,
    string Model,
    string Role,
    string ExecutionMode,
    int MaxInputTokens,
    bool Enabled,
    bool SupportsTools,
    bool SupportsStreaming);
