using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Application.Knowledge.Commands;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class RagRegisterDocumentTool : IMcpTool
{
    private readonly IMediator _mediator;

    public RagRegisterDocumentTool(IMediator mediator)
    {
        _mediator = mediator;
    }

    public ToolDefinition Definition => new(
        Name: "rag.register_document",
        Description: "Indexa um documento textual em uma coleção RAG com pgvector.",
        Parameters: new Dictionary<string, ToolParameterDefinition>
        {
            ["tenantId"] = new("string", "Identificador do tenant dono da coleção.", true),
            ["collectionName"] = new("string", "Nome lógico da coleção vetorial.", true),
            ["title"] = new("string", "Título do documento.", true),
            ["sourceUri"] = new("string", "Origem lógica do documento.", true),
            ["content"] = new("string", "Conteúdo textual bruto a ser indexado.", true),
            ["contentType"] = new("string", "Tipo do conteúdo. Padrão: text/plain.", false),
            ["embeddingProviderName"] = new("string", "Provider de embedding específico.", false)
        },
        Category: "rag");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var result = await _mediator.Send(
            new RegisterTextDocumentCommand(
                arguments["tenantId"]?.ToString() ?? string.Empty,
                arguments["collectionName"]?.ToString() ?? string.Empty,
                arguments["title"]?.ToString() ?? string.Empty,
                arguments["sourceUri"]?.ToString() ?? string.Empty,
                arguments["content"]?.ToString() ?? string.Empty,
                arguments.TryGetValue("contentType", out var contentType) ? contentType?.ToString() ?? "text/plain" : "text/plain",
                arguments.TryGetValue("embeddingProviderName", out var providerName) ? providerName?.ToString() : null),
            context.CancellationToken);

        return new ToolExecutionResult(true, result);
    }
}
