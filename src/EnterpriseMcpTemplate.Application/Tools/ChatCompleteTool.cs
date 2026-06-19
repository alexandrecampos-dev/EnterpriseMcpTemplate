using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Mcp;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class ChatCompleteTool : IMcpTool
{
    private readonly IChatCompletionService _chatCompletionService;

    public ChatCompleteTool(IChatCompletionService chatCompletionService)
    {
        _chatCompletionService = chatCompletionService;
    }

    public ToolDefinition Definition => new(
        Name: "ai.chat_complete",
        Description: "Executa uma chamada de chat protegida por guardrails usando o provider configurado.",
        Parameters: new Dictionary<string, ToolParameterDefinition>
        {
            ["prompt"] = new("string", "Prompt principal do usuário.", true),
            ["systemPrompt"] = new("string", "Instrução de sistema opcional.", false),
            ["providerName"] = new("string", "Provider de chat específico.", false)
        },
        Category: "ai");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var result = await _chatCompletionService.CompleteAsync(
            new ChatCompletionRequest(
                arguments["prompt"]?.ToString() ?? string.Empty,
                arguments.TryGetValue("systemPrompt", out var systemPrompt) ? systemPrompt?.ToString() : null,
                [],
                [],
                arguments.TryGetValue("providerName", out var providerName) ? providerName?.ToString() : null),
            context.CancellationToken);

        return new ToolExecutionResult(result.Allowed, result);
    }
}
