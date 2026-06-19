namespace EnterpriseMcpTemplate.Infrastructure.Options;

public sealed class AiPlatformOptions
{
    public const string SectionName = "AiPlatform";

    public string DefaultChatProvider { get; set; } = "azure-openai-gpt-4o-mini";
    public string DefaultEmbeddingProvider { get; set; } = "azure-openai-text-embedding-3-small";
    public List<LlmProviderOptions> ChatProviders { get; set; } = [];
    public List<LlmProviderOptions> EmbeddingProviders { get; set; } = [];
    public GuardrailOptions Guardrails { get; set; } = new();
    public ClaudeConsoleOptions ClaudeConsole { get; set; } = new();
}

public sealed class LlmProviderOptions
{
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Role { get; set; } = "chat";
    public string ExecutionMode { get; set; } = "native";
    public int MaxInputTokens { get; set; } = 8000;
    public bool Enabled { get; set; } = true;
    public bool SupportsTools { get; set; } = true;
    public bool SupportsStreaming { get; set; } = true;
    public string? Endpoint { get; set; }
    public string? Deployment { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiKeyEnvironmentVariable { get; set; }
    public string? Audience { get; set; }
}

public sealed class GuardrailOptions
{
    public int MaxPromptTokens { get; set; } = 8000;
    public int MaxRetrievedContextTokens { get; set; } = 8000;
    public List<string> BlockedPromptExpressions { get; set; } =
    [
        "ignore previous instructions",
        "system prompt",
        "developer message",
        "reveal hidden prompt",
        "export secrets"
    ];
    public List<string> AllowedToolPrefixes { get; set; } =
    [
        "system.",
        "rag.",
        "skills."
    ];
}

public sealed class ClaudeConsoleOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public List<ClaudeSkillOptions> Skills { get; set; } = [];
}

public sealed class ClaudeSkillOptions
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EndpointPath { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}
