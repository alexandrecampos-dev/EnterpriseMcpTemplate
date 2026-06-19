using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Application.Knowledge.Queries;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class RagSearchTool : IMcpTool
{
    private readonly IMediator _mediator;

    public RagSearchTool(IMediator mediator)
    {
        _mediator = mediator;
    }

    public ToolDefinition Definition => new(
        Name: "rag.search",
        Description: "Executa busca vetorial em uma coleção RAG corporativa.",
        Parameters: new Dictionary<string, ToolParameterDefinition>
        {
            ["tenantId"] = new("string", "Identificador do tenant dono da coleção.", true),
            ["collectionName"] = new("string", "Nome lógico da coleção vetorial.", true),
            ["query"] = new("string", "Consulta semântica a ser vetorizada.", true),
            ["topK"] = new("number", "Quantidade máxima de chunks retornados.", false),
            ["embeddingProviderName"] = new("string", "Provider de embedding específico.", false),
            ["maxDistance"] = new("number", "Filtro opcional por distância máxima.", false)
        },
        Category: "rag");

    public async Task<ToolExecutionResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        ToolInvocationContext context)
    {
        var topK = arguments.TryGetValue("topK", out var topKValue) && int.TryParse(topKValue?.ToString(), out var parsedTopK)
            ? parsedTopK
            : 5;
        double? maxDistance = arguments.TryGetValue("maxDistance", out var maxDistanceValue) &&
                              double.TryParse(maxDistanceValue?.ToString(), out var parsedMaxDistance)
            ? parsedMaxDistance
            : null;

        var result = await _mediator.Send(
            new SearchKnowledgeQuery(
                arguments["tenantId"]?.ToString() ?? string.Empty,
                arguments["collectionName"]?.ToString() ?? string.Empty,
                arguments["query"]?.ToString() ?? string.Empty,
                topK,
                arguments.TryGetValue("embeddingProviderName", out var providerName) ? providerName?.ToString() : null,
                maxDistance),
            context.CancellationToken);

        return new ToolExecutionResult(true, result);
    }
}
